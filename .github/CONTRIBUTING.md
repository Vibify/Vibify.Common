# Contributing to Vibify.Infrastructure

## Workflow

1. Branch off `development` using the `feature/<short-description>` naming convention.
2. Make your changes, keeping each commit focused.
3. Make sure the checks below pass locally.
4. Open a pull request against `development` and fill in the template.

CI must pass (the **All Checks Passed** check) before a pull request is merged.

To release, open a pull request from `development` to `master`. Once it is merged, push a `v<version>` tag from `master`.

## Local Checks

```bash
docker compose config --quiet
docker compose --file compose.dev.yaml config --quiet
```
