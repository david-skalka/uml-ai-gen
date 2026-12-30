#!/usr/bin/env bash
set -euo pipefail

jb inspectcode --format=Text --output=inspect_report.txt UmlAiGen.sln
