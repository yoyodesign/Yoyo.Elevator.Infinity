---
name: release
description: Bump the Elevator version and release Yoyo.Elevator.Core and Yoyo.Elevator.Templates to nuget.org by pushing a v<version> tag.
argument-hint: "[version, e.g. 17.0.0-preview.5 or 17.0.1]"
disable-model-invocation: true
---

# Release Elevator

Core and the template share one version and are released together. The README's "Versions" and "Publishing a new
version" sections are the source of truth: read them if anything here seems out of date. Pushing a `v<version>` tag
makes `.github/workflows/release.yml` check, build, test, pack and push both packages to nuget.org, then create the
GitHub release. **Versions on nuget.org are permanent**: a mistake can only be unlisted.

## 1. Check the starting point

- On `main`, working tree clean, and up to date with `origin/main` (`git fetch origin`, then compare). Stop and say
  what's wrong if not.
- Current version: `<Version>` in `Directory.Build.props`. Last tag: `git describe --tags --abbrev=0 --match "v*"`.
- List the commits since the last tag (`git log --oneline <last-tag>..HEAD`). If there are none, say so and stop.

## 2. Choose the version

Use `$ARGUMENTS` if given. Otherwise propose one and ask the user to confirm it:

- Preview (`17.0.0-preview.N`): the next preview number.
- From 17.0.0: a patch for fixes only, a minor version for features or breaking changes (`feat`, `!` or
  `BREAKING CHANGE` in the commits). Never a new major version: the major is the Umbraco major in
  `Directory.Packages.props` (`Umbraco.Cms.Web.Website`).

The version must be valid SemVer, greater than the current one, and its tag must not exist yet.

## 3. Check the starter content for personal details

The packages are public. Search `template/content` for email addresses (`*.uda` files record each item's
Creator/Writer). Anything other than `development@yoyodesign.com` must be fixed before releasing: stop and tell the
user.

## 4. Bump the version

Change only these, to the new version:

- `<Version>` in `Directory.Build.props`.
- The `Yoyo.Elevator.Core` `PackageVersion` in `template/content/Directory.Packages.props`.
- While the version is a preview: the example `Yoyo.Elevator.Templates@<version>` in `README.md`. Leave other
  versions in the README alone.

Then build and test, as the Release workflow will:

```powershell
dotnet build Yoyo.Elevator.slnx -c Release
dotnet test Yoyo.Elevator.slnx -c Release --no-build
```

If either fails, stop and report the output. Don't fix code as part of a release.

## 5. Commit

Show the diff and draft release notes: the commits since the last tag, grouped (features, fixes, breaking changes
with what a site must change), in plain words. Ask before committing. Message:

```
build: release <version>

Co-Authored-By: ...
```

## 6. Tag and push

This publishes. Ask the user to approve it explicitly, naming the version. Then:

```powershell
git tag v<version>
git push --atomic origin main v<version>
```

## 7. Hand over

Tell the user:

- The run is at https://github.com/yoyodesign/Yoyo.Elevator.Infinity/actions/workflows/release.yml.
- When it finishes, paste the release notes into the GitHub release for `v<version>`.
- nuget.org takes a few minutes, up to an hour, to make the version installable. Installing the template before then
  uninstalls the old one first and fails.
- If the run fails before "Push to nuget.org", nothing was published: fix, then delete the tag
  (`git push origin :refs/tags/v<version>` and `git tag -d v<version>`) and release again. If it fails after a push,
  rerun the workflow: it skips packages nuget.org already has.
