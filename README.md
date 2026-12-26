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
| `nuget.config` | Package source: nuget.org |
| `LICENSE.txt` | Yoyo's proprietary licence, packed into both packages |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org) (current LTS or newer), for Core's backoffice extensions. `dotnet build` runs npm for you.
### Build and test

```powershell
dotnet build
dotnet test
```

### Commit messages

Use [Conventional Commits](https://www.conventionalcommits.org): `type(scope): summary`, written in lower case and the imperative ("add", not "added"), with no full stop. Nothing enforces this, so keep to it by habit and in reviews.

- **Types:** `feat` (new feature), `fix` (bug fix), `docs`, `style` (formatting only), `refactor`, `test`, `build`, `ci`, `chore`.
- **Scopes:** `core` for Yoyo.Elevator.Core, `template` for the template. Leave the scope out for repo-wide changes.
- **Breaking changes:** add `!` after the type or scope, e.g. `feat(core)!: rename StringExtensions`, and explain the change in the body, and in the release notes (see [Versions](#versions)).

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

Core holds as much of Elevator's site logic as it can, such as the error pages in `Errors/`, page metadata, the sitemap and robots.txt in `Seo/`, the footer's social icons in `Social/` (their sprite is `Client/public/social.svg`), editors' scripts in `Scripts/`, site search in `Search/` (which needs Umbraco Search, with a provider the site adds), the language picker's links in `Languages/`, security headers and the Content Security Policy in `Security/`, long browser caching of versioned files in `Caching/`, and data protection keys through its Umbraco.Community.DataProtection reference, so fixes reach every site with a package update. Which home page and settings a page belongs to is `SiteResolver`'s to say, in `Sites/`: ask it (or in a view, `GetHomePage()`, `GetSettings<T>()` or `GetSiteName()`) rather than using `Root()`, so a site built another way only has to override one class. Best practice lives in Core, but a site must always be able to change it: give every feature options, and make its services and views replaceable. Views a feature needs, such as `Views/Shared/_Metadata.cshtml`, ship in the package too, and a site overrides one with its own file at the same path. Each feature has its own composer, which Umbraco runs automatically, so sites don't register anything.

The schema stays in each site (Umbraco Deploy owns it), and Core can't see a site's ModelsBuilder models. So a feature reads content through a small interface of its own, such as `IErrorSettings`. The site gives its models those interfaces in `Models/ElevatorContracts.cs`, one line each, e.g. `public partial class Settings : IErrorSettings;`. Keep these interfaces small, and name their members exactly as the template's properties, since the template's models must match them. Changing one is a breaking change for every site.

### Versions

Core and the template are always released together, with one version: `<Version>` in the root `Directory.Build.props`. The template names the same Core version in `template/content/Directory.Packages.props`, so a site starts on the Core it was built and tested with.

The major version is the Umbraco major version they're for: 17 for Umbraco 17, as Umbraco's own packages do. Until Elevator is ready for 17.0.0, they're released as previews, `17.0.0-preview.1`, `17.0.0-preview.2` and so on. Previews can break anything.

From 17.0.0: a patch for fixes and a minor version for new features. A breaking change can't take a new major version, since that's Umbraco's, so it goes in a minor version and the release notes say what to change. Elevator for Umbraco 18 starts again at 18.0.0.

### Publishing a new version

GitHub Actions publishes from a **tag** (`.github/workflows/release.yml`). It also builds, tests and packs every pull request and every push to `main` (`.github/workflows/ci.yml`).

#### With Claude Code

The repo has a `/release` skill for [Claude Code](https://claude.com/claude-code) (`.claude/skills/release/SKILL.md`) that runs the steps below for you. From `main`, with a clean working tree, type:

```text
/release 17.0.0-preview.5
```

Leave out the version and Claude proposes one from the commits since the last tag (see [Versions](#versions)) and asks you to confirm it. The skill:

1. Checks that you're on an up-to-date `main` with no uncommitted changes, and that there are commits since the last tag.
2. Checks the starter content in `template/content` for email addresses other than `development@yoyodesign.com`, since the packages are public.
3. Bumps the version in `Directory.Build.props`, `template/content/Directory.Packages.props` and, for a preview, the install example in this README, then builds and tests in Release.
4. Shows the diff and draft release notes, and asks before committing `build: release <version>`.
5. Asks you to approve publishing by name, then tags the commit and pushes `main` and the tag together.
6. Links you to the Release workflow run. Paste the release notes into the GitHub release when it finishes.

Claude only runs the skill when you type `/release`: it never starts a release by itself. If anything fails, it stops and reports rather than fixing code. The skill follows this section, so update both together.

#### Step by step

1. Bump `<Version>` in `Directory.Build.props` and the Yoyo.Elevator.Core version in `template/content/Directory.Packages.props` to the same version (see [Versions](#versions)). Commit it and merge it to `main`.
2. Tag that commit and push the tag:

   ```powershell
   git tag v<version>
   git push origin v<version>
   ```

   The Release workflow checks that the tag's version is in both files, that its major version is Core's Umbraco major and that the commit is on `main`. It builds and runs the tests, packs both packages, makes a site from the new template with the new Core and builds it, then pushes both packages to [nuget.org](https://www.nuget.org). Last, it creates the GitHub release for the tag with generated notes, as a prerelease for a preview. Add the release notes there.

**Setting up publishing (once per repository):** nuget.org's [Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) lets the Release workflow publish without an API key. An admin of Yoyo's nuget.org organisation adds a policy under **Trusted Publishing**, for this repository's owner and name, the workflow file `release.yml` and the environment `nuget`. In GitHub, the repository has an environment `nuget` (**Settings > Environments**) with a secret `NUGET_USER`: the nuget.org profile name of the user who made the policy. Limit the environment to `v*` tags under **Deployment branches and tags**, so nothing else can publish.

To publish by hand instead, with an API key of your own:

```powershell
dotnet pack src/Yoyo.Elevator.Core -c Release
dotnet pack template -c Release
dotnet nuget push artifacts/package/release/Yoyo.Elevator.Core.<version>.nupkg --source https://api.nuget.org/v3/index.json --api-key <key>
dotnet nuget push artifacts/package/release/Yoyo.Elevator.Templates.<version>.nupkg --source https://api.nuget.org/v3/index.json --api-key <key>
```

If a push fails partway, rerun the Release workflow: it skips a package nuget.org already has, then creates the release.

Published versions are **permanent**. nuget.org never deletes a version: a mistake can only be **unlisted** (hidden from search, but still installable by its exact version), and fixed by publishing the next version.

**A new version takes a while to become installable.** nuget.org checks every package before listing it, which usually takes a few minutes and sometimes up to an hour. Until it's done, `dotnet restore` and `dotnet new install` report that the version doesn't exist. The package's page on nuget.org says when it's ready.

Both packages are under the proprietary licence in `LICENSE.txt`, and each shows its project's `PACKAGE.md` as its readme on nuget.org. They're public, but the source code isn't.

## The Elevator template

### Creating a new site

From any folder:

```powershell
dotnet new install Yoyo.Elevator.Templates   # once per machine
dotnet new elevator -n Acme                  # creates ./Acme
```

While Elevator is in preview, name the version to install, such as `dotnet new install Yoyo.Elevator.Templates@17.0.0-preview.5`: NuGet only picks a preview when it's asked for one. Likewise, updating Yoyo.Elevator.Core in a site means including prereleases.

To update the template later:

```powershell
dotnet new update --check-only   # list available updates
dotnet new update                # apply them
```

`dotnet new update` updates **every** installed template package. That includes `Umbraco.Templates`, which may move `dotnet new umbraco` to a newer, non-LTS Umbraco version. To update only Elevator, run `dotnet new install Yoyo.Elevator.Templates`.

This creates `Acme.slnx` with three projects:

- `src/Acme.Web`: the Umbraco host. It's kept as close to `dotnet new umbraco` as possible, so Umbraco upgrades stay simple.
- `src/Acme.Core`: the site's own C# and ModelsBuilder models. It references Yoyo.Elevator.Core.
- `src/Acme.UI`: the front end (TypeScript and Tailwind CSS, built with Vite).

The name (`-n`, or the folder's name when there's no `-n`) becomes the projects' names and the C# namespace, so give one, such as `dotnet new elevator -n BlueVentures.Website -o blueventures-website`. A name with hyphens or spaces is turned into one: `blueventures-website` makes `Blueventures.Website`, which can't know about the capital V. The npm package names and the QA workspace's Deploy URL (`blueventures-website.yoyoqa.site`) use the name in lowercase with hyphens.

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

The template is published with Core (see [Publishing a new version](#publishing-a-new-version)). Wait until nuget.org lists it as installable before installing it. Note that `dotnet new install` uninstalls the old version **before** looking for the new one, so trying too early leaves you with no Elevator template until a retry succeeds.
