#!/usr/bin/env bash
# Package UltrawideResolutions for Thunderstore.
# Run from the dist/ directory.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
ROOT_DIR="$(dirname "$SCRIPT_DIR")"
VERSION=$(python3 -c "import json; print(json.load(open('$SCRIPT_DIR/manifest.json'))['version_number'])")
OUT="$ROOT_DIR/UltrawideResolutions-${VERSION}.zip"

# Generate icon if missing
if [ ! -f "$SCRIPT_DIR/icon.png" ]; then
    echo "Generating icon..."
    python3 "$SCRIPT_DIR/gen_icon.py"
    mv icon.png "$SCRIPT_DIR/icon.png"
fi

# Verify DLL exists
if [ ! -f "$ROOT_DIR/UltrawideResolutions.dll" ]; then
    echo "ERROR: UltrawideResolutions.dll not found. Run build.sh first." >&2
    exit 1
fi

# Assemble package in a temp directory
STAGING=$(mktemp -d)
trap 'rm -rf "$STAGING"' EXIT

cp "$SCRIPT_DIR/manifest.json" "$STAGING/"
cp "$SCRIPT_DIR/README.md"     "$STAGING/"
cp "$SCRIPT_DIR/icon.png"      "$STAGING/"

mkdir -p "$STAGING/plugins"
cp "$ROOT_DIR/UltrawideResolutions.dll" "$STAGING/plugins/"

# Create zip with files at root
rm -f "$OUT"
(cd "$STAGING" && zip -r "$OUT" .)

echo ""
echo "Package created: $OUT"
echo "Contents:"
unzip -l "$OUT"
