#!/usr/bin/env bash
set -euo pipefail

export PATH="${HOME}/.dotnet/tools:${PATH}"

REPORT="inspect_report.txt"

jb inspectcode UmlAiGen.sln \
  --format=Text \
  --output="${REPORT}" \
  --severity=HINT \
  --build

issues="$(grep -cE '^\s+\S+[/\\].*:[0-9]+ ' "${REPORT}" || true)"
if [[ "${issues}" -gt 0 ]]; then
  cat "${REPORT}"
  echo "Error: ${issues} InspectCode problem(s) (severity >= HINT)." >&2
  exit 1
fi

echo "InspectCode clean."
