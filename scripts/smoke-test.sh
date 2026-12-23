#!/bin/bash
# Checks a running full stack: registers a user through the gateway, waits until the user
# reaches the other services through Kafka, restarts everything and checks the data is still there.
# Restarts the stack and leaves one test user behind, so do not point it at a stack in use.
set -euo pipefail
cd "$(dirname "$0")/.."

port="$(docker compose port gateway-svc 80 | sed 's/.*://')"
gateway="http://localhost:$port"
name="smoke-$(date +%s)"

fail() {
  echo "FAILED: $1" >&2
  exit 1
}

retry() {
  local description="$1"
  shift
  for _ in $(seq 60); do
    if "$@"; then
      echo "ok: $description"
      return
    fi
    sleep 2
  done
  fail "$description"
}

service_is_routed() {
  [[ "$(curl -s -o /dev/null -w '%{http_code}' "$gateway/$1/healthz")" == "200" ]]
}

user_count() {
  # The variables belong to the container's shell.
  # shellcheck disable=SC2016
  docker compose exec -T -e DATABASE="vibify_$1" -e USER_NAME="$name" mongo sh -c '
    mongosh --quiet -u "$(cat /run/secrets/mongo_username)" -p "$(cat /run/secrets/mongo_password)" \
      --authenticationDatabase admin "mongodb://mongo:27017,mongo-2:27017,mongo-3:27017/?replicaSet=rs0" \
      --eval "print(JSON.stringify(db.getSiblingDB(process.env.DATABASE).users.find().toArray()).split(process.env.USER_NAME).length > 1 ? 1 : 0)"'
}

user_exists() {
  [[ "$(user_count "$1" | tail -1 | tr -d '\r')" == "1" ]]
}

check_services() {
  for service in identity posts chats follows; do
    retry "gateway reaches $service" service_is_routed "$service"
  done
}

check_users() {
  for service in identity posts chats follows; do
    retry "user is in $service" user_exists "$service"
  done
}

check_services

status="$(curl -s -o /tmp/smoke-response -w '%{http_code}' -X POST "$gateway/identity/api/v1.0/users" \
  -F "Name=$name" -F "Email=$name@example.com" -F "Password=Smoke-Test-1!" -F "ConfirmPassword=Smoke-Test-1!" \
  -F "FirstName=SmokeTest" -F "LastName=SmokeTest")"
[[ "$status" == "201" ]] || fail "registration returned $status: $(cat /tmp/smoke-response)"
echo "ok: registered $name"

check_users

echo "Recreating all containers"
docker compose down
docker compose up --detach

check_services
check_users
echo "Smoke test passed"
