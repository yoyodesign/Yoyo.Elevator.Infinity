#!/usr/bin/env bash
# Prepares a Bitbucket Pipelines step: Node.js, which the Core build runs (npm).
set -euo pipefail

curl -fsSL https://deb.nodesource.com/setup_22.x | bash -
apt-get install -y nodejs
