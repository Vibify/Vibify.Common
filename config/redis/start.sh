#!/bin/sh
# The nodes authenticate each other with a shared certificate (tls-cluster).
# Clients use the password on port 6379.
set -eu

password="$(cat /run/secrets/redis_password)"

mkdir -p /etc/redis-tls
cp /run/secrets/redis_certificate /run/secrets/redis_certificate_key /etc/redis-tls/
chown -R redis:redis /etc/redis-tls
chmod 500 /etc/redis-tls
chmod 400 /etc/redis-tls/*

exec docker-entrypoint.sh redis-server \
  --requirepass "$password" \
  --masterauth "$password" \
  --port 6379 \
  --tls-port 6380 \
  --tls-cluster yes \
  --tls-ca-cert-file /etc/redis-tls/redis_certificate \
  --tls-cert-file /etc/redis-tls/redis_certificate \
  --tls-key-file /etc/redis-tls/redis_certificate_key \
  --cluster-enabled yes \
  --cluster-port 16379 \
  --cluster-config-file nodes.conf \
  --cluster-node-timeout 5000 \
  --cluster-announce-hostname "$(hostname)" \
  --cluster-preferred-endpoint-type hostname \
  --appendonly yes
