#!/usr/bin/env bash
# Builds the plugin for every platform (client and server) into MedkitsAssorted/<Platform>/<Client|Server>/.
# Needs the .NET 8 SDK (or newer). Usage: scripts/build-plugin.sh [Debug|Release]
set -euo pipefail

REPO_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CONFIGURATION="${1:-Release}"

for platform in Linux Windows Mac; do
  for target in Client Server; do
    dotnet build "$REPO_DIR/plugin/${target}Project/${platform}${target}.csproj" -c "$CONFIGURATION" --nologo -v minimal
  done
done
