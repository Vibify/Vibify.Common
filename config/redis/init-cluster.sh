#!/bin/sh
# Creates the cluster only when every node is empty. Existing data is never flushed.
set -eu

REDISCLI_AUTH="$(cat /run/secrets/redis_password)"
export REDISCLI_AUTH

address() {
  getent hosts "$1" | awk '{ print $1; exit }'
}

info() {
  redis-cli -h "$1" cluster info | tr -d '\r' | sed -n "s/^$2://p"
}

configured=0
for node in $REDIS_NODES; do
  if [ "$(info "$node" cluster_known_nodes)" != "1" ] || [ "$(info "$node" cluster_slots_assigned)" != "0" ]; then
    configured=1
  fi
done

if [ "$configured" = "0" ]; then
  echo "Creating the cluster"
  addresses=""
  for node in $REDIS_NODES; do
    addresses="$addresses $(address "$node"):6379"
  done
  # shellcheck disable=SC2086
  redis-cli --cluster create $addresses --cluster-replicas 1 --cluster-yes
else
  # Containers can get new addresses when they are recreated, so introduce the nodes to each other again.
  echo "Reconnecting the existing cluster"
  for node in $REDIS_NODES; do
    for peer in $REDIS_NODES; do
      redis-cli -h "$node" cluster meet "$(address "$peer")" 6379 > /dev/null
    done
  done
fi

attempt=0
while [ "$attempt" -lt 60 ]; do
  ready=1
  for node in $REDIS_NODES; do
    [ "$(info "$node" cluster_state)" = "ok" ] || ready=0
  done
  if [ "$ready" = "1" ]; then
    echo "Cluster ready"
    exit 0
  fi
  attempt=$((attempt + 1))
  sleep 1
done

echo "The cluster did not become healthy. Nothing was deleted; check the redis logs." >&2
exit 1
