# <img src="https://raw.githubusercontent.com/Vibify/.github/master/assets/logo.svg" alt="" width="40" align="top"> Vibify.Common

[![CI](https://github.com/Vibify/Vibify.Common/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/Vibify/Vibify.Common/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)

Shared building blocks and test helpers, published as NuGet packages, and the Docker Compose file with the databases, Kafka and Grafana that every service needs. Part of [Vibify](https://github.com/Vibify), a microservices-based social media platform.

## Structure

```text
server/   the shared .NET libraries
docker/   Docker Compose file with MongoDB, Redis, Kafka, Kafka Connect and Grafana
```

To run the whole platform, follow [Vibify.Gateway](https://github.com/Vibify/Vibify.Gateway#run).

## Packages

| Package | Contents |
|---|---|
| `Vibify.Common.Events`, `.Domain`, `.Application`, `.Infrastructure`, `.Presentation` | Building blocks for the matching layer of each service |
| `Vibify.Common.Tests` and `Vibify.Common.<Layer>.Tests` | Test helpers: builders, assertions, data attributes and test containers |

The `.Tests` packages are libraries. This repository has no runnable tests of its own.

## Development

Run these in `server/`:

```bash
dotnet tool restore
dotnet build Vibify.Common.sln
dotnet format Vibify.Common.sln
```

## Shared Docker Compose file

[docker/docker-compose.yml](docker/docker-compose.yml) starts a MongoDB replica set, a Redis cluster, three Kafka brokers, Kafka Connect and Grafana. It knows nothing about the services. Each repository includes it from a tag in its own `docker/docker-compose.yml` and adds its services:

```yaml
include:
  - https://github.com/Vibify/Vibify.Common.git#docker-v1.0.0:docker/docker-compose.yml
```

The repository that includes it sets these values in `docker/.env`: `MONGO_USERNAME`, `MONGO_PASSWORD`, `REDIS_PASSWORD`, `KAFKA_USERNAME`, `KAFKA_PASSWORD` and `KAFKA_CLUSTER_ID`.

- **Outbox:** Kafka Connect publishes the `outbox_events` collection of every database whose name starts with `vibify_`.
- **Topics:** they are created on first use. A consumer creates its topics with the `PartitionCount` and `ReplicationFactor` set under `KafkaConfiguration:Consumers` in its `appsettings.json`; a topic created by a producer first gets the broker defaults. Keep both in sync. An existing topic is never changed, so raising its partition count means running `kafka-topics.sh --alter --partitions <n>`, which moves existing keys to new partitions.

## Shared CI

The service repositories list their own CI jobs, and each job runs one of these actions from `.github/actions/`:

| Action | What it does |
|---|---|
| `check-dotnet` | Checks the formatting and looks for vulnerable packages |
| `discover-tests` | Lists the test projects as a job matrix |
| `test-dotnet` | Builds and runs one test project |
| `report-coverage` | Combines the coverage of all test jobs |
| `build-image` | Builds the Docker image, and pushes it from `master` and version tags |
| `publish-packages` | Publishes the events package |
| `setup-dotnet` | Installs .NET, the package cache and the local tools. The other actions and the CI of this repository use it |

The workflow that uses them sets `VIBIFY_PACKAGES_TOKEN`, so that packages can be restored. The actions load `setup-dotnet` from a `ci-v*` tag too. When it changes, release it first, then raise the tag in the other actions and release again.

The contributing guide, security policy, issue forms and pull request template are shared from [Vibify/.github](https://github.com/Vibify/.github).

## Releasing

Each part is released separately:

| Tag | Releases |
|---|---|
| `server-v<version>` | All ten NuGet packages with that version |
| `docker-v<version>` | A fixed version of the Docker Compose file, which the other repositories include |
| `ci-v<version>` | A fixed version of the shared CI actions, which the service repositories use |

Services pick up a release by raising `VibifyCommonVersion` in their `server/Directory.Packages.props`. To try a change before releasing it, pack it into a local folder and restore the service from there:

```bash
dotnet pack Vibify.Common.sln -c Release -p:Version=0.0.1-local -o <folder>
```

## Repositories

| Repository | Purpose |
|---|---|
| [Vibify.Identity](https://github.com/Vibify/Vibify.Identity) | Users, authentication (JWT and refresh tokens), email confirmation and password reset |
| [Vibify.Posts](https://github.com/Vibify/Vibify.Posts) | Posts, comments and likes |
| [Vibify.Chats](https://github.com/Vibify/Vibify.Chats) | Chats and real-time messaging (SignalR) |
| [Vibify.Follows](https://github.com/Vibify/Vibify.Follows) | Follower relationships and real-time follow notifications (SignalR) |
| [Vibify.Gateway](https://github.com/Vibify/Vibify.Gateway) | The nginx gateway in front of all Vibify services |

## License

This project is licensed under the [MIT License](LICENSE).
