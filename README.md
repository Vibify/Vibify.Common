# <img src="https://raw.githubusercontent.com/Vibify/.github/master/assets/logo.svg" alt="" width="40" align="top"> Vibify.Common

[![CI](https://github.com/Vibify/Vibify.Common/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/Vibify/Vibify.Common/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)

Shared building blocks and test helpers, published as NuGet packages, and the Docker Compose stacks that run the platform. Part of [Vibify](https://github.com/Vibify), a microservices-based social media platform.

## Structure

```text
server/           the shared .NET libraries
infrastructure/   Docker Compose stacks, configuration and secrets for running Vibify
```

To run the whole platform, follow [infrastructure/README.md](infrastructure/README.md).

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

## Shared CI

The service repositories list their own CI jobs, and each job runs one of these actions from `.github/actions/`:

| Action | What it does |
|---|---|
| `check-dotnet` | Checks the formatting and looks for vulnerable packages |
| `discover-tests` | Lists the test projects as a job matrix |
| `test-dotnet` | Builds and runs one test project |
| `report-coverage` | Combines the coverage of all test jobs |
| `start-compose` | Starts the service with Docker Compose and checks it |
| `build-image` | Builds the Docker image, and pushes it from `master` and version tags |
| `publish-packages` | Publishes the events package |
| `setup-dotnet` | Installs .NET, the package cache and the local tools. The other actions and the CI of this repository use it |

The workflow that uses them sets `VIBIFY_PACKAGES_TOKEN`, so that packages can be restored. The actions load `setup-dotnet` from a `ci-v*` tag too. When it changes, release it first, then raise the tag in the other actions and release again.

The contributing guide, security policy and issue forms are shared from [Vibify/.github](https://github.com/Vibify/.github).

## Releasing

Each part is released separately:

| Tag | Releases |
|---|---|
| `server-v<version>` | All ten NuGet packages with that version |
| `infrastructure-v<version>` | A fixed version of the Compose stacks, which the service repositories include |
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
