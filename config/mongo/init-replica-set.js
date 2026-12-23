const members = process.env.MONGO_MEMBERS.split(",");
const primary = members[0];
const credentials = `${encodeURIComponent(process.env.MONGO_USERNAME)}:${encodeURIComponent(process.env.MONGO_PASSWORD)}`;

const admin = connect(`mongodb://${credentials}@${primary}/admin?directConnection=true`);

const waitFor = (description, condition) => {
  for (let attempt = 0; attempt < 60; attempt++) {
    if (condition()) {
      return;
    }
    sleep(1000);
  }
  throw new Error(`Timed out waiting for ${description}`);
};

const isInitiated = () => {
  try {
    return admin.adminCommand({ replSetGetStatus: 1 }).ok === 1;
  } catch (error) {
    if (error.codeName === "NotYetInitialized") {
      return false;
    }
    throw error;
  }
};

const replicaSetConfig = () => admin.adminCommand({ replSetGetConfig: 1 }).config;

if (!isInitiated()) {
  admin.adminCommand({ replSetInitiate: { _id: "rs0", members: [{ _id: 0, host: primary, priority: 2 }] } });
}

const hasPrimary = () =>
  admin.adminCommand({ replSetGetStatus: 1 }).members.some((member) => member.stateStr === "PRIMARY");

waitFor("a primary", hasPrimary);

for (const host of members) {
  if (replicaSetConfig().members.some((member) => member.host === host)) {
    continue;
  }

  // Only the primary accepts a new member, and only one can be added at a time.
  waitFor(`${primary} to become primary`, () => admin.hello().isWritablePrimary);

  const config = replicaSetConfig();
  const nextId = Math.max(...config.members.map((member) => member._id)) + 1;
  config.members.push({ _id: nextId, host, priority: 1 });
  config.version++;

  waitFor(`${host} to join`, () => {
    try {
      return admin.adminCommand({ replSetReconfig: config }).ok === 1;
    } catch (error) {
      print(`Retrying ${host}: ${error.message}`);
      return false;
    }
  });
}

waitFor("a primary", hasPrimary);
print(`Replica set ready with ${replicaSetConfig().members.length} member(s)`);
