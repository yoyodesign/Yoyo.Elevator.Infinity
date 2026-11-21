# Elevator Forever

The starting point for Yoyo's Umbraco website builds. This repo produces:

- **Yoyo.Elevator.Core**: a NuGet package with the code, views and backoffice extensions shared by every Elevator site. Sites take bug fixes by updating the package version.
- **Yoyo.Elevator.Templates**: the `dotnet new elevator` template, a ready-to-go Umbraco site that references Yoyo.Elevator.Core.

Built on **Umbraco 17 (LTS)** and **.NET 10**.

## Repo layout

| Path | What it is |
|---|---|
| `src/Yoyo.Elevator.Core/` | The Core package (Razor Class Library) |
| `tests/Yoyo.Elevator.Core.Tests/` | Unit tests for Core (xUnit + Shouldly) |
| `template/Yoyo.Elevator.Templates.csproj` | Packs `template/content/` as the template package |
| `template/content/` | Exactly what `dotnet new elevator` produces, runnable in this repo |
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

After that, a plain `dotnet restore`/`dotnet build` works. Visual Studio handles the sign-in itself.

When the sign-in expires, run any command again with `--interactive`. An expired sign-in doesn't always look like one:

- `dotnet restore` fails with `401 (Unauthorized)`.
- `dotnet new install` and `dotnet new update` say the package "does not exist" or is "not available in configured NuGet feeds".

### Build and test

```powershell
dotnet build
dotnet test
```

### Commit messages

Use [Conventional Commits](https://www.conventionalcommits.org): `type(scope): summary`, written in lower case and the imperative ("add", not "added"), with no full stop. Nothing enforces this, so keep to it by habit and in reviews.

- **Types:** `feat` (new feature), `fix` (bug fix), `docs`, `style` (formatting only), `refactor`, `test`, `build`, `ci`, `chore`.
- **Scopes:** `core` for Yoyo.Elevator.Core, `template` for the template. Leave the scope out for repo-wide changes.
- **Breaking changes:** add `!` after the type or scope, e.g. `feat(core)!: rename StringExtensions`, and explain the change in the body. These mean a new major version of that package.

```text
feat(core): add IsEmpty and IsNotEmpty string extensions
fix(template): exclude Umbraco logs from the template package
docs: explain how to publish the template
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

## The Elevator template

### Creating a new site

`dotnet new install` only knows your machine's package sources, not this repo's `nuget.config`. Add the feed to your machine once, after signing in as described above:

```powershell
dotnet nuget add source https://pkgs.dev.azure.com/yoyodesignltd/Elevator/_packaging/elevator/nuget/v3/index.json -n yoyo-elevator
```

Then, from any folder:

```powershell
dotnet new install Yoyo.Elevator.Templates   # once per machine
dotnet new elevator -n Acme                  # creates ./Acme
```

To check which sources your machine uses, run `dotnet nuget list source` from outside any repo. To update the template later, pass `--interactive`. Without it, `dotnet new update` doesn't sign in to the feed and reports the template as "not available in configured NuGet feeds":

```powershell
dotnet new update --check-only --interactive   # list available updates
dotnet new update --interactive                # apply them
```

`dotnet new update` updates **every** installed template package. That includes `Umbraco.Templates`, which may move `dotnet new umbraco` to a newer, non-LTS Umbraco version. To update only Elevator, run `dotnet new install Yoyo.Elevator.Templates --interactive`.

It then offers to run `git init -b main` in the new folder. `dotnet new` asks before running any command, so answer `Y`. Alternatively, pass `--allow-scripts yes` to skip the question, or `--no-git` to skip git entirely. If git isn't installed, the site is still created, with a note to run `git init` yourself.

> In scripts and CI, always pass `--allow-scripts yes` or `--allow-scripts no`. Without one of them, `dotnet new` waits for an answer and never finishes.

This creates `Acme.slnx` with two projects:

- `src/Acme.Web`: the Umbraco host. It's kept as close to `dotnet new umbraco` as possible, so Umbraco upgrades stay simple.
- `src/Acme.Core`: the site's own C# and ModelsBuilder models. It references Yoyo.Elevator.Core.

Each new site gets its own Umbraco `Global:Id`, image-signing key (`Imaging:HMACSecretKey`), Umbraco Deploy secret and workspace IDs, local ports and development admin password. The password is in `src/Acme.Web/appsettings.Development.json`; the admin email is `development@yoyodesign.com`. The first `dotnet run` installs Umbraco into a local SQLite database and imports the site's schema (see below).

### Umbraco Deploy: git is the source of truth for schema

Elevator sites use [Umbraco Deploy On-Premises](https://docs.umbraco.com/umbraco-deploy/) with one rule: **schema (document types, data types, templates, dictionary items, member groups and so on) only comes from git, and is only ever created on a developer's machine.** Content and media move between environments in the backoffice.

| Environment | Deploy workspace | Schema |
|---|---|---|
| Developer machine | `Local` | Created and edited in the backoffice. Each save writes a `.uda` file to `src/Acme.Web/umbraco/Deploy/Revision/`. **Commit these files.** |
| Internal testing | `QA` | Read-only: imported from git at every startup |
| Client testing | `UAT` | Read-only: imported from git at every startup |
| Production | `Live` | Read-only: imported from git at every startup |

**Day to day:**

- **Changing schema:** make the change in your local backoffice, then commit the new or changed `.uda` files with the related code and views.
- **Picking up other people's schema:** after `git pull`, restart your site. It imports the `.uda` files on startup.
- **Releasing to a server:** deploy the build (`dotnet publish` includes `umbraco/Deploy/Revision`) and let the site restart. It imports the schema on startup.

**How it's configured** (`src/Acme.Web/appsettings.json`, with overrides in `appsettings.Development.json`):

| Setting | Value | Why |
|---|---|---|
| `Deploy:Settings:DiskMode` | `ReadOnly` (Local: `ReadWrite`) | Servers never write `.uda` files, and Deploy **rejects imports that contain schema**. Read-only is the default, so a server that someone forgets to configure is still safe |
| `Deploy:Settings:StartupOperations` | `DeploySchema` | Imports the `.uda` files at every startup, everywhere. No `deploy` marker file is needed |
| `Deploy:Settings:Edition` | `Default` | Schema travels as files, content travels through the backoffice. `BackOfficeOnly` would let schema be transferred from the backoffice |
| `Deploy:Settings:TransferDictionaryAsContent` / `TransferMemberGroupsAsContent` | `false` | Dictionary items and member groups are schema, so they come from git too |
| `Deploy:Settings:AllowIgnoreDependenciesOperations` | `None` | Users can't skip Deploy's dependency checks on transfers |
| `Deploy:ImportOnStartup:Enabled` | `false` | Closes the "drop a ZIP on the server" import route |

> **Never enable `CleanSchema`** (as a `StartupOperations` or `PostDeploySchemaOperation` value). It deletes every schema item that has no `.uda` file, including Umbraco's built-in types, and deleting a document type also deletes all its content.

Admins can still edit schema in a server's backoffice; that's accepted. Those edits are never written to git, and the next deployment, or any restart, reverts changes to schema that exists in git. New items created on a server stay there until someone removes them.

**Setting up a server.** In the server's own settings (an untracked `appsettings.Production.json`, or environment variables such as `Umbraco__Deploy__Project__CurrentWorkspaceName`), set:

- `Umbraco:Deploy:Project:CurrentWorkspaceName`: `QA` or `UAT`. Live needs nothing, because `Live` is the default.
- `Umbraco:Licenses:Products:Umbraco.Deploy.OnPrem`: the site's Deploy licence key. Localhost needs no licence. Without a key, servers log licence warnings.
- `Umbraco:CMS:WebRouting:UmbracoApplicationUrl`: the site's public URL. Umbraco 17.4 and later need it to validate licences.

Also replace the placeholder workspace URLs (`https://uat.example.com` and `https://www.example.com`) in `appsettings.json` with the site's real URLs. Each environment must be reachable from the others over HTTPS for content transfers. All environments of a site share the same `Deploy:Settings:ApiSecret`, which the template generates.

### Working on the template

`template/content/` is a working site that uses the placeholder name `ElevatorSite`, which `dotnet new` replaces with the client name. Run it from the repo solution like any site. In this repo, `ElevatorSite.Core` builds against the Core **source** in `src/`, so Core changes show up straight away. The `<!--#if (false) -->` block in its `.csproj` does that swap, and `dotnet new` removes the block, so client sites use the published package.

- The Umbraco version for new sites is in `template/content/Directory.Packages.props`. So is the Yoyo.Elevator.Core version. **Update the Core version there after publishing a new Core**, then publish the template.
- Values regenerated for each site (GUIDs, secrets, ports, password) are listed in `template/content/.template.config/template.json`. Secrets that must be Base64, the Deploy `ApiSecret` and `Imaging:HMACSecretKey`, are four generated GUIDs joined together: 128 hex characters, which is valid Base64. The placeholder values in `content/` are hex for the same reason. Keep `HMACSecretKey` in `appsettings.json`: without it, Umbraco writes one on first boot and re-saves the whole file, which re-indents it and escapes characters in the other secrets.
- Add projects to `ElevatorSite.slnx` by hand. `dotnet sln add` also adds the repo's Core project because of the swap block, and client sites don't have that project.

To try your changes:

```powershell
dotnet pack template -c Release
dotnet new uninstall Yoyo.Elevator.Templates
dotnet new install artifacts/package/release/Yoyo.Elevator.Templates.<version>.nupkg
dotnet new elevator -n Acme -o C:\Temp\Acme
```

Uninstall first rather than using `--force`. Reinstalling the same version with `--force` registers a second copy, and `dotnet new elevator` then fails with "Sequence contains more than one matching element".

Publish the template the same way as Core: bump `<Version>` in `template/Yoyo.Elevator.Templates.csproj`, then `dotnet nuget push` the `.nupkg`.

## Package feed

`https://pkgs.dev.azure.com/yoyodesignltd/Elevator/_packaging/elevator/nuget/v3/index.json`

In Azure DevOps: organisation **yoyodesignltd**, project **Elevator**, then **Artifacts**, then the **elevator** feed. The feed also proxies nuget.org (an upstream source), and keeps a copy of every public package we've used.
