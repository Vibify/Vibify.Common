#!/bin/bash
set -euo pipefail

kafka_username="${KAFKA_USERNAME:-$(cat /run/secrets/kafka_username 2>/dev/null)}"
kafka_password="${KAFKA_PASSWORD:-$(cat /run/secrets/kafka_password 2>/dev/null)}"
unset KAFKA_USERNAME KAFKA_PASSWORD
jaas="org.apache.kafka.common.security.plain.PlainLoginModule required username=\"$kafka_username\" password=\"$kafka_password\";"

for prefix in CONNECT CONNECT_PRODUCER; do
  export "${prefix}_SECURITY_PROTOCOL=SASL_PLAINTEXT"
  export "${prefix}_SASL_MECHANISM=PLAIN"
  export "${prefix}_SASL_JAAS_CONFIG=$jaas"
done

# The connector configuration reads these through the env config provider.
export CONNECT_CONFIG_PROVIDERS=env
export CONNECT_CONFIG_PROVIDERS_ENV_CLASS=org.apache.kafka.common.config.provider.EnvVarConfigProvider
export MONGO_USERNAME="${MONGO_USERNAME:-$(cat /run/secrets/mongo_username 2>/dev/null)}"
export MONGO_PASSWORD="${MONGO_PASSWORD:-$(cat /run/secrets/mongo_password 2>/dev/null)}"

exec /docker-entrypoint.sh start
