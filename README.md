# Elevator Forever

The starting point for Yoyo's Umbraco website builds. This repo produces:

- **Yoyo.Elevator.Core**: a NuGet package with the code, views and backoffice extensions shared by every Elevator site. Sites take bug fixes by updating the package version.
- **An Elevator project template** (`dotnet new elevator`), planned: a ready-to-go Umbraco site that references Yoyo.Elevator.Core.

Built on **Umbraco 17 (LTS)** and **.NET 10**.

## Repo layout

| Path | What it is |
|---|---|
| `src/Yoyo.Elevator.Core/` | The Core package (Razor Class Library) |
| `tests/Yoyo.Elevator.Core.Tests/` | Unit tests for Core (xUnit + Shouldly) |
| `artifacts/` | Build output: binaries and `.nupkg` files (git-ignored) |
| `Directory.Build.props` | Build settings shared by every project |
| `Directory.Packages.props` | NuGet package versions for every project |
| `nuget.config` | Package source: Yoyo's Azure Artifacts feed |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Access to the **yoyodesignltd** Azure DevOps organisation. Ask an existing member to add you.

### Sign in to the package feed (once per machine)

All packages, including those from nuget.org, come through Yoyo's Azure Artifacts feed, which needs a sign-in. In PowerShell:

```powershell
# Install Microsoft's sign-in helper for Azure Artifacts feeds
iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) }"

# From the repo root: sign in through the browser, then restore
dotnet restore --interactive
```

After that, a plain `dotnet restore`/`dotnet build` works. If a restore later fails with `401 (Unauthorized)`, your sign-in has expired: run `dotnet restore --interactive` again. Visual Studio handles the sign-in itself.

### Build and test

```powershell
dotnet build
dotnet test
```

## Yoyo.Elevator.Core

### Umbraco version support

Core is built against the **lowest** Umbraco version it supports, set in `Directory.Packages.props`: currently `[17.8.0, 18.0.0)`. That range becomes the package's dependency, so sites can take Umbraco patches and minor versions without waiting for an Elevator release. Raise the minimum only when Core needs an API from a newer Umbraco.

### Publishing a new version

Publishing is manual for now; it will move to Bitbucket Pipelines.

1. Bump `<Version>` in `src/Yoyo.Elevator.Core/Yoyo.Elevator.Core.csproj`, following [SemVer](https://semver.org): patch for fixes, minor for new features, major for breaking changes.
2. Pack and push:

   ```powershell
   dotnet pack src/Yoyo.Elevator.Core -c Release
   dotnet nuget push artifacts/package/release/Yoyo.Elevator.Core.<version>.nupkg --source yoyo-elevator --api-key az
   ```

   (`--api-key az` is a required placeholder; the sign-in is what authorises the push.)

Published versions are **permanent**. The feed never accepts the same version number twice, even after a delete, so a mistake means publishing the next version.

## Package feed

`https://pkgs.dev.azure.com/yoyodesignltd/Elevator/_packaging/elevator/nuget/v3/index.json`

In Azure DevOps: organisation **yoyodesignltd**, project **Elevator**, then **Artifacts**, then the **elevator** feed. The feed also proxies nuget.org (an upstream source), and keeps a copy of every public package we've used.
