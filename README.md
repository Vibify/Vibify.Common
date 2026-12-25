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

The other repositories call these from their own workflows:

| File in `.github/` | Used by | What it does |
|---|---|---|
| [workflows/dotnet-service.yml](.github/workflows/dotnet-service.yml) | Identity, Posts, Chats, Follows | Checks, tests, coverage, Docker image and package publishing |
| [workflows/labeler.yml](.github/workflows/labeler.yml) | All repositories | Labels pull requests by changed paths |
| [actions/setup-dotnet](.github/actions/setup-dotnet/action.yml) | `dotnet-service.yml` and the CI of this repository | Installs .NET, the package cache and the local tools |

`dotnet-service.yml` loads `setup-dotnet` from a `ci-v*` tag too. When the action changes, release it first, then raise the tag in the workflow and release again.

The contributing guide, security policy and issue forms are shared from [Vibify/.github](https://github.com/Vibify/.github).

## Releasing

Each part is released separately:

| Tag | Releases |
|---|---|
| `server-v<version>` | All ten NuGet packages with that version |
| `infrastructure-v<version>` | A fixed version of the Compose stacks, which the service repositories include |
| `ci-v<version>` | A fixed version of the shared CI workflows, which the other repositories call |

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
