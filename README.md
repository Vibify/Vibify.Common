# <img src="https://raw.githubusercontent.com/Vibify/.github/master/assets/logo.svg" alt="" width="40" align="top"> Vibify.Infrastructure

[![CI](https://github.com/Vibify/Vibify.Infrastructure/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/Vibify/Vibify.Infrastructure/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Docker Compose stacks that run the Vibify platform. Part of [Vibify](https://github.com/Vibify), a microservices-based social media platform.

| Stack | File | Use it for |
|---|---|---|
| Full | `compose.yaml` | Running the whole platform: replicated MongoDB, Redis cluster, three Kafka brokers, Grafana, all services and the gateway |
| Light | `compose.dev.yaml` | Single-node dependencies, included by the `compose.yaml` of each service repository |

## Run the full stack

1. Give Docker at least 12 GB of memory.
2. Create the secrets and `.env`. On Windows, run this in Git Bash:

   ```bash
   ./scripts/create-secrets.sh
   ```

   It generates passwords and never overwrites an existing file.
3. Put your own values in these files, and set `ANTHROPIC_MODEL` in `.env`:

   | File in `secrets/` | Source |
   |---|---|
   | `admin_email` | Your choice. The password is generated in `admin_password` |
   | `send_grid_sender`, `send_grid_api_key` | [SendGrid](https://sendgrid.com/) |
   | `cloudinary_cloud_name`, `cloudinary_api_key`, `cloudinary_api_secret` | [Cloudinary](https://cloudinary.com/) |
   | `anthropic_api_key` | [Anthropic](https://platform.claude.com/) |

4. Start it:

   ```bash
   docker compose up --detach
   ```

| Endpoint | Address |
|---|---|
| Gateway | http://localhost |
| Grafana (logs, traces, metrics) | http://localhost:3000 |

Databases are not reachable from the host in this stack. Use the light stack when you need that.

Never change `KAFKA_CLUSTER_ID` in `.env` after the first start, because the Kafka volumes belong to that cluster.

To check that everything works together, run `./scripts/smoke-test.sh`. It restarts the stack and leaves a test user behind.

## How it fits together

- The `*-init` containers run once per start and then exit with code 0. They create the replica set, the Redis cluster and the outbox connector, and are safe to repeat.
- Services read secrets from `/run/secrets`. A file named `Section__Key` sets the configuration value `Section:Key`.
- The gateway shares only the `edge` network with the services. Data stores are on `backend`.
- Redis nodes authenticate each other with a certificate that `create-secrets.sh` generates. It is valid for ten years.
- Changing a password after the first start does not change it inside MongoDB. Do both, or start with new volumes.

### Kafka topics

The `kafka-init` container creates the topics that several services consume, before any service starts. Add a topic to `KAFKA_TOPICS` in [compose/compose.kafka.yaml](compose/compose.kafka.yaml) and [compose.dev.yaml](compose.dev.yaml) when a second service starts to consume it. Other topics are created on first use with the broker defaults. An existing topic is never changed, so adding partitions means running `kafka-topics.sh --alter --partitions <n>`, which moves existing keys to new partitions.

## Releasing

Push a `v<version>` tag. Service repositories include the light stack from a tag, so raise the tag in their `compose.yaml` to pick up a change.

## Repositories

| Repository | Purpose |
|---|---|
| [Vibify.Common](https://github.com/Vibify/Vibify.Common) | Shared building blocks and test helpers, published as NuGet packages |
| [Vibify.Identity](https://github.com/Vibify/Vibify.Identity) | Users, authentication (JWT and refresh tokens), email confirmation and password reset |
| [Vibify.Posts](https://github.com/Vibify/Vibify.Posts) | Posts, comments and likes |
| [Vibify.Chats](https://github.com/Vibify/Vibify.Chats) | Chats and real-time messaging (SignalR) |
| [Vibify.Follows](https://github.com/Vibify/Vibify.Follows) | Follower relationships and real-time follow notifications (SignalR) |
| [Vibify.Gateway](https://github.com/Vibify/Vibify.Gateway) | The nginx gateway in front of all Vibify services |

## License

This project is licensed under the [MIT License](LICENSE).
