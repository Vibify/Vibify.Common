#!/bin/bash
# mongod only accepts a key file that it owns and nobody else can read.
set -euo pipefail

if [[ -n "${MONGO_KEYFILE_CONTENT:-}" ]]; then
  printf '%s' "$MONGO_KEYFILE_CONTENT" > /etc/mongo-keyfile
else
  cp /run/secrets/mongo_keyfile /etc/mongo-keyfile
fi
chmod 400 /etc/mongo-keyfile
chown mongodb:mongodb /etc/mongo-keyfile

exec docker-entrypoint.sh "$@"
