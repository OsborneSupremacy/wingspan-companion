#!/usr/bin/env bash
# Publishes the API and zips it where infra/locals.tf expects it.
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")/../api/src/WingspanCompanion.Api"
rm -rf bin/publish bin/WingspanCompanion.Api.zip
dotnet publish -c Release -r linux-arm64 --self-contained false -o bin/publish
cd bin/publish
zip -qr ../WingspanCompanion.Api.zip .
