#!/bin/bash
# Creates or updates the outbox connector, then waits until it runs.
set -euo pipefail

url=http://kafka-connect:8083/connectors/outbox

for _ in $(seq 60); do
  if curl -sf -o /dev/null -X PUT -H "Content-Type: application/json" --data @/config/outbox-connector.json "$url/config"; then
    break
  fi
  sleep 2
done

for _ in $(seq 60); do
  status="$(curl -s "$url/status" || true)"
  if [[ "$(grep -o '"state":"RUNNING"' <<< "$status" | wc -l)" -ge 2 ]]; then
    echo "Outbox connector is running"
    exit 0
  fi
  sleep 2
done

echo "The outbox connector did not start: $status" >&2
exit 1
