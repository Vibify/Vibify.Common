#!/bin/bash
# Creates the topics that several services share. Services that start together would otherwise
# race to create them, and a consumer that loses the race never recovers.
set -euo pipefail

username="${KAFKA_USERNAME:-$(cat /run/secrets/kafka_username 2>/dev/null)}"
password="${KAFKA_PASSWORD:-$(cat /run/secrets/kafka_password 2>/dev/null)}"

umask 077
cat > /tmp/client.properties <<PROPERTIES
security.protocol=SASL_PLAINTEXT
sasl.mechanism=PLAIN
sasl.jaas.config=org.apache.kafka.common.security.plain.PlainLoginModule required username="$username" password="$password";
PROPERTIES

topics() {
  /opt/kafka/bin/kafka-topics.sh --bootstrap-server "$1" --command-config /tmp/client.properties "${@:2}"
}

for topic in $KAFKA_TOPICS; do
  topics "${KAFKA_BROKERS%% *}" --create --if-not-exists --topic "$topic"
done

# Every broker has to know every topic, because a service can connect to any of them.
for broker in $KAFKA_BROKERS; do
  for topic in $KAFKA_TOPICS; do
    for attempt in $(seq 30); do
      if topics "$broker" --describe --topic "$topic" > /dev/null 2>&1; then
        break
      fi
      if [[ "$attempt" == 30 ]]; then
        echo "$broker does not know $topic" >&2
        exit 1
      fi
      sleep 1
    done
  done
done

echo "Topics ready"
