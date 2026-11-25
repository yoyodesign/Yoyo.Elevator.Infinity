#!/usr/bin/env bash
# Prepares a Bitbucket Pipelines step: Node.js, which the Core build runs (npm), and the sign-in to the Azure Artifacts
# feed, using the secured repository variable AZURE_ARTIFACTS_PAT. The sign-in goes in the user-level NuGet config, so
# it also applies to a site generated from the template, which has its own nuget.config.
set -euo pipefail

curl -fsSL https://deb.nodesource.com/setup_22.x | bash -
apt-get install -y nodejs

# The command needs the file to exist.
mkdir -p "$HOME/.nuget/NuGet"
echo '<configuration />' > "$HOME/.nuget/NuGet/NuGet.Config"

dotnet nuget add source "https://pkgs.dev.azure.com/yoyodesignltd/Elevator/_packaging/elevator/nuget/v3/index.json" \
	--name yoyo-elevator --username pipelines --password "$AZURE_ARTIFACTS_PAT" --store-password-in-clear-text \
	--configfile "$HOME/.nuget/NuGet/NuGet.Config"
