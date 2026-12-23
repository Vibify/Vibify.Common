#!/bin/bash
# Creates the files in secrets/ and .env. Existing files are never overwritten.
set -euo pipefail
cd "$(dirname "$0")/.."

random() {
  openssl rand -hex "$1"
}

write() {
  if [[ ! -s "secrets/$1" ]]; then
    printf '%s' "$2" > "secrets/$1"
    echo "created secrets/$1"
  fi
}

[[ -f .env ]] || cp .env.example .env

write mongo_username vibify
write mongo_password "$(random 24)"
write mongo_keyfile "$(random 64)"
write redis_password "$(random 24)"
write kafka_username vibify
write kafka_password "$(random 24)"
write access_token_security_key "$(random 48)"
write admin_password "$(random 12)Aa1!"

# The Redis nodes use this certificate to recognise each other. It is its own authority.
if [[ ! -s secrets/redis_certificate ]]; then
  # MSYS_NO_PATHCONV stops Git Bash from rewriting /CN=... into a Windows path.
  MSYS_NO_PATHCONV=1 openssl req -x509 -newkey rsa:2048 -nodes -days 3650 -subj "/CN=vibify-redis" \
    -keyout secrets/redis_certificate_key -out secrets/redis_certificate 2> /dev/null
  echo "created secrets/redis_certificate and secrets/redis_certificate_key"
fi

mongo="$(cat secrets/mongo_username):$(cat secrets/mongo_password)@mongo:27017,mongo-2:27017,mongo-3:27017"
options="replicaSet=rs0&authSource=admin&maxPoolSize=200&minPoolSize=10&retryWrites=true&retryReads=true&connectTimeoutMS=5000&serverSelectionTimeoutMS=5000"
for service in identity posts chats follows; do
  write "mongo_connection_string_$service" "mongodb://$mongo/vibify_$service?$options"
done
# allowAdmin lets the health check of the services ask the cluster for its state.
write redis_connection_string "redis:6379,redis-2:6379,redis-3:6379,redis-4:6379,redis-5:6379,redis-6:6379,password=$(cat secrets/redis_password),abortConnect=False,allowAdmin=True"

for example in secrets/*.example; do
  name="$(basename "$example" .example)"
  if [[ ! -s "secrets/$name" ]]; then
    cp "$example" "secrets/$name"
    echo "created secrets/$name: replace the placeholder with your own value"
  fi
done
