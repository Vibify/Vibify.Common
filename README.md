<a href="https://github.com/Vibify"><img src="https://raw.githubusercontent.com/Vibify/.github/master/assets/logo.svg" alt="Vibify" width="88" align="right"></a>

# Vibify.Common

[![CI](https://github.com/Vibify/Vibify.Common/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/Vibify/Vibify.Common/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)

Shared building blocks and test helpers, published as NuGet packages. Part of [Vibify](https://github.com/Vibify), a microservices-based social media platform.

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

## Releasing

Push a `server-v<version>` tag, for example `server-v1.1.0`. CI then publishes all ten packages with that version.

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
| [Vibify.Infrastructure](https://github.com/Vibify/Vibify.Infrastructure) | Docker Compose stacks that run the Vibify platform |

## License

This project is licensed under the [MIT License](LICENSE).
