# Contributing to Vibify.Common

## Workflow

1. Branch off `development` using the `feature/<short-description>` naming convention.
2. Make your changes, keeping each commit focused.
3. Make sure the checks below pass locally.
4. Open a pull request against `development` and fill in the template.

CI must pass (the **All Checks Passed** check) before a pull request is merged.

To release, open a pull request from `development` to `master`. Once it is merged, push a `server-v<version>` tag from `master`.

## Local Checks

```bash
cd server
dotnet tool restore
dotnet build Vibify.Common.sln --configuration Release
dotnet format Vibify.Common.sln --verify-no-changes
```

The build treats warnings as errors and enforces code style, so a clean build is required.

## Conventions

- **Architecture:** dependencies point inwards (Presentation → Infrastructure → Application → Domain → Events).
- **Feature folders:** code is grouped by feature (`Features/<Feature>/...`), not by technical type.
- **Packages:** versions are managed centrally in [Directory.Packages.props](../server/Directory.Packages.props). Don't add `Version` attributes to `PackageReference` items.
