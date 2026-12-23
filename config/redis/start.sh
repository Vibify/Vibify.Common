#!/bin/sh
set -eu

password="$(cat /run/secrets/redis_password)"

exec docker-entrypoint.sh redis-server \
  --requirepass "$password" \
  --masterauth "$password" \
  --cluster-enabled yes \
  --cluster-config-file nodes.conf \
  --cluster-node-timeout 5000 \
  --cluster-announce-hostname "$(hostname)" \
  --cluster-preferred-endpoint-type hostname \
  --appendonly yes
