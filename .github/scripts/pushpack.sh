#!/bin/bash
set -euo pipefail

PUBLISH_FOLDER=$1
NUGET_APIKEY=$2

shopt -s nullglob
files=("$PUBLISH_FOLDER"/*.nupkg)

if [ ${#files[@]} -eq 0 ]; then
    echo "No nupkg files found in '$PUBLISH_FOLDER', nothing to publish." >&2
    exit 1
fi

echo "Publishing ${#files[@]} packages from '$PUBLISH_FOLDER'."
for file in "${files[@]}"
do
    echo ">>> $file"
    dotnet nuget push "$file" -k "$NUGET_APIKEY" -s https://api.nuget.org/v3/index.json --skip-duplicate
done

echo "All packages have been pushed."
