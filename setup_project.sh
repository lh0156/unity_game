#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 ]]; then
  echo "Usage: $0 /absolute/path/to/YourUnityProject"
  exit 1
fi

TARGET_PROJECT="$1"
TARGET_ASSETS="$TARGET_PROJECT/Assets"
TARGET_SCRIPTS="$TARGET_ASSETS/Scripts/PopRush"

if [[ ! -d "$TARGET_ASSETS" ]]; then
  echo "Error: '$TARGET_PROJECT' does not look like a Unity project (missing Assets folder)."
  exit 1
fi

mkdir -p "$TARGET_SCRIPTS"
cp -f "$(dirname "$0")/Assets/Scripts/"*.cs "$TARGET_SCRIPTS/"

echo "Pop Rush scripts copied to:"
echo "  $TARGET_SCRIPTS"
echo
echo "Next:"
echo "1) Open Unity project"
echo "2) Open any scene (empty scene is fine)"
echo "3) Press Play (GameRoot auto-creates)"
