#!/bin/bash
# Creates the replica set on first start, and adds missing members on later starts.
set -euo pipefail

MONGO_USERNAME="${MONGO_USERNAME:-$(cat /run/secrets/mongo_username 2>/dev/null)}"
MONGO_PASSWORD="${MONGO_PASSWORD:-$(cat /run/secrets/mongo_password 2>/dev/null)}"
export MONGO_USERNAME MONGO_PASSWORD

exec mongosh --quiet --nodb /config/init-replica-set.js
