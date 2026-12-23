#!/bin/bash
set -euo pipefail

username="${KAFKA_USERNAME:-$(cat /run/secrets/kafka_username 2>/dev/null)}"
password="${KAFKA_PASSWORD:-$(cat /run/secrets/kafka_password 2>/dev/null)}"
unset KAFKA_USERNAME KAFKA_PASSWORD
module=org.apache.kafka.common.security.plain.PlainLoginModule

export KAFKA_LISTENER_NAME_INTERNAL_PLAIN_SASL_JAAS_CONFIG="$module required username=\"$username\" password=\"$password\" user_$username=\"$password\";"
if [[ "$KAFKA_LISTENERS" == *EXTERNAL* ]]; then
  export KAFKA_LISTENER_NAME_EXTERNAL_PLAIN_SASL_JAAS_CONFIG="$module required user_$username=\"$password\";"
fi

# Used by the health check.
umask 077
cat > /tmp/client.properties <<PROPERTIES
security.protocol=SASL_PLAINTEXT
sasl.mechanism=PLAIN
sasl.jaas.config=$module required username="$username" password="$password";
PROPERTIES

exec /etc/kafka/docker/run
