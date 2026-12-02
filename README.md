# Elevator Forever

The starting point for Yoyo's Umbraco website builds. This repo produces:

- **Yoyo.Elevator.Core**: a NuGet package with the code, views and backoffice extensions shared by every Elevator site. Sites take bug fixes by updating the package version.
- **Yoyo.Elevator.Templates**: the `dotnet new elevator` template, a ready-to-go Umbraco site that references Yoyo.Elevator.Core.

Built on **Umbraco 17 (LTS)** and **.NET 10**.

## Repo layout

| Path | What it is |
|---|---|
| `src/Yoyo.Elevator.Core/` | The Core package (Razor Class Library) |
| `src/Yoyo.Elevator.Core/Client/` | Core's backoffice extensions (TypeScript, Lit, Vite) |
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
- [Node.js](https://nodejs.org) (current LTS or newer), for Core's backoffice extensions. `dotnet build` runs npm for you.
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

### Backoffice extensions

Core's backoffice extensions (property editor UIs and so on) are TypeScript in `src/Yoyo.Elevator.Core/Client/`, built with Vite into `src/Yoyo.Elevator.Core/wwwroot/`. Sites serve that folder at `/App_Plugins/Yoyo.Elevator/`. `wwwroot/` is build output: it's git-ignored and emptied on every build, so never edit it.

- `dotnet build` and `dotnet pack` run `npm ci` and `npm run build` when the client source has changed, so the package always contains the built files. Sites using the package don't need Node.
- Every extension is registered from TypeScript: add a feature's manifests to `Client/src/manifests.ts`. The build generates `umbraco-package.json` with a single `bundle` extension, stamped with the Core version. Umbraco uses that version to bust the browser cache, so a new release reaches editors' browsers.
- While working on an extension, run `npm run watch` in `Client/` alongside the dev site, then reload the backoffice.
- `@umbraco-cms/backoffice` in `Client/package.json` is only used for types. Keep it on the same minimum Umbraco version as `Directory.Packages.props`.
- `@umbraco-forms/backoffice` is also only used for types: the component block label looks up form names with Forms' own module, which it imports when it needs it, so sites without Forms still work. Keep it on the Umbraco Forms version in `template/content/Directory.Packages.props`.

### Site features and contracts

Core holds as much of Elevator's site logic as it can, such as the error pages in `Errors/`, page metadata, the sitemap and robots.txt in `Seo/`, the footer's social icons in `Social/` (their sprite is `Client/public/social.svg`), editors' scripts in `Scripts/`, and site search in `Search/` (which needs Umbraco Search, with a provider the site adds), so fixes reach every site with a package update. Best practice lives in Core, but a site must always be able to change it: give every feature options, and make its services and views replaceable. Views a feature needs, such as `Views/Shared/_Metadata.cshtml`, ship in the package too, and a site overrides one with its own file at the same path. Each feature has its own composer, which Umbraco runs automatically, so sites don't register anything.

The schema stays in each site (Umbraco Deploy owns it), and Core can't see a site's ModelsBuilder models. So a feature reads content through a small interface of its own, such as `IErrorSettings`. The site gives its models those interfaces in `Models/ElevatorContracts.cs`, one line each, e.g. `public partial class Settings : IErrorSettings;`. Keep these interfaces small, and name their members exactly as the template's properties, since the template's models must match them. Changing one is a breaking change for every site.

### Publishing a new version

Bitbucket Pipelines publishes from a **tag**. It also builds and tests every pull request and every push to `main` (`bitbucket-pipelines.yml`).

1. Bump `<Version>` in `src/Yoyo.Elevator.Core/Yoyo.Elevator.Core.csproj`, following [SemVer](https://semver.org): patch for fixes, minor for new features, major for breaking changes. Commit it and merge it to `main`.
2. Tag that commit and push the tag:

   ```powershell
   git tag core-v<version>
   git push origin core-v<version>
   ```

   The pipeline builds, runs the tests, checks that the tag's version is the csproj's `<Version>`, then packs and pushes the package to the feed. The template is the same with `template-v<version>` and the version in `template/Yoyo.Elevator.Templates.csproj`.

Publish Core first, then update the Core version in `template/content/Directory.Packages.props`, then publish the template. Before it pushes, the template's pipeline makes a site from the new package and builds it, so it fails if the Core version the template names isn't installable yet: wait a few minutes after publishing Core (see below).

**Setting up Pipelines (once per repository):** in Bitbucket, turn on **Repository settings > Pipelines > Settings**, then add a **secured** repository variable `AZURE_ARTIFACTS_PAT` (**Repository settings > Repository variables**): an Azure DevOps personal access token with **Packaging > Read & write** for the `yoyodesignltd` organisation (create it at https://aex.dev.azure.com/me, under **User settings > Personal access tokens**). A token expires, at most a year after it is made, and then every pipeline fails to restore with a 401: make a new one and replace the variable.

To publish by hand instead, pack and push from your machine, signed in to the feed as described above:

```powershell
dotnet pack src/Yoyo.Elevator.Core -c Release
dotnet nuget push artifacts/package/release/Yoyo.Elevator.Core.<version>.nupkg --source yoyo-elevator --api-key az
```

(`--api-key az` is a required placeholder; the sign-in is what authorises the push.)

Published versions are **permanent**. The feed never accepts the same version number twice, even after a delete, so a mistake means publishing the next version.

**A new version takes a few minutes to become installable.** Straight after a push, the feed's search may already list it while `dotnet restore` and `dotnet new install` still report that it doesn't exist. Wait a few minutes and try again.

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

This creates `Acme.slnx` with three projects:

- `src/Acme.Web`: the Umbraco host. It's kept as close to `dotnet new umbraco` as possible, so Umbraco upgrades stay simple.
- `src/Acme.Core`: the site's own C# and ModelsBuilder models. It references Yoyo.Elevator.Core.
- `src/Acme.UI`: the front end (TypeScript and Tailwind CSS, built with Vite).

Run `git init -b main` in the new folder to start its repository.

Each new site gets its own Umbraco `Global:Id`, image-signing key (`Imaging:HMACSecretKey`), Umbraco Deploy secret and workspace IDs, local ports and development admin password. The password is in `src/Acme.Web/appsettings.Development.json`; the admin email is `development@yoyodesign.com`. The first `dotnet run` installs Umbraco into a local SQLite database and imports the site's schema (see below).

### Umbraco Deploy: git is the source of truth for schema

Elevator sites use Umbraco Deploy On-Premises with one rule: **schema only comes from git, and is only ever created on a developer's machine.** QA, UAT and Live are read-only and import the schema from git at every startup. Content and media move between environments in the backoffice.

Every generated site has a `README.md` covering the day-to-day workflow, each Deploy setting and why it's set, and how to set up a server. Its source is [template/content/README.md](template/content/README.md), and it's the one place this is documented, so update it there.

### Working on the template

`template/content/` is a working site that uses the placeholder name `ElevatorSite`, which `dotnet new` replaces with the client name. Run it from the repo solution like any site, or with the repo root's `package.json` scripts, which match the site's own: `npm run web`, `web:watch`, `ui`, `ui:watch`, `build`, `test`, and `reset`, which deletes the dev site's database so its next run starts again with the starter content (stop the site first). In this repo, `ElevatorSite.Core` builds against the Core **source** in `src/`, so Core changes show up straight away. The `<!--#if (false) -->` block in its `.csproj` does that swap, and `dotnet new` removes the block, so client sites use the published package.

- The Umbraco version for new sites is in `template/content/Directory.Packages.props`. So is the Yoyo.Elevator.Core version. **Update the Core version there after publishing a new Core**, then publish the template.
- Values regenerated for each site (GUIDs, secrets, ports, password) are listed in `template/content/.template.config/template.json`. Secrets that must be Base64, the Deploy `ApiSecret` and `Imaging:HMACSecretKey`, are four generated GUIDs joined together: 128 hex characters, which is valid Base64. The placeholder values in `content/` are hex for the same reason. Keep `HMACSecretKey` in `appsettings.json`: without it, Umbraco writes one on first boot and re-saves the whole file, which re-indents it and escapes characters in the other secrets.
- Add projects to `ElevatorSite.slnx` by hand. `dotnet sln add` also adds the repo's Core project because of the swap block, and client sites don't have that project.
- New sites start with the content in `template/content/src/ElevatorSite.Web/umbraco/Deploy/starter-content.zip`, imported on their first run (see "Starter content" in the [site README](template/content/README.md#starter-content)). Keep it in step with the schema. Your dev site already has a database, so it won't import the ZIP by itself: import it from the Deploy overview's **Import** tab (content only), make your changes, then export and replace the ZIP as that README describes.
- The site's front end, `src/ElevatorSite.UI` (Vite, Tailwind, TypeScript), is described in the [site README](template/content/README.md#front-end). Its `node_modules` and build output are left out of the template package.

To try your changes:

```powershell
dotnet pack template -c Release
dotnet new uninstall Yoyo.Elevator.Templates
dotnet new install artifacts/package/release/Yoyo.Elevator.Templates.<version>.nupkg
dotnet new elevator -n Acme -o C:\Temp\Acme
```

Uninstall first rather than using `--force`. Reinstalling the same version with `--force` registers a second copy, and `dotnet new elevator` then fails with "Sequence contains more than one matching element".

Publish the template the same way as Core: bump `<Version>` in `template/Yoyo.Elevator.Templates.csproj`, then push a `template-v<version>` tag (or `dotnet nuget push` the `.nupkg` by hand). Allow a few minutes before installing it from the feed. Note that `dotnet new install` uninstalls the old version **before** looking for the new one, so trying too early leaves you with no Elevator template until a retry succeeds.

## Package feed

`https://pkgs.dev.azure.com/yoyodesignltd/Elevator/_packaging/elevator/nuget/v3/index.json`

In Azure DevOps: organisation **yoyodesignltd**, project **Elevator**, then **Artifacts**, then the **elevator** feed. The feed also proxies nuget.org (an upstream source), and keeps a copy of every public package we've used.
