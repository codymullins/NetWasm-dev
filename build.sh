#!/usr/bin/env bash
set -euo pipefail

export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1

if ! command -v dotnet >/dev/null 2>&1 || ! dotnet --version >/dev/null 2>&1; then
  export PATH="$HOME/.dotnet:$PATH"
fi

if ! dotnet --version >/dev/null 2>&1; then
  install_script="$(mktemp)"
  trap 'rm -f "$install_script"' EXIT
  curl -fsSL --retry 3 https://dot.net/v1/dotnet-install.sh --output "$install_script"
  bash "$install_script" --jsonfile ./global.json
fi

dotnet publish ./src/NetWasmDev/NetWasmDev.csproj --configuration Release
