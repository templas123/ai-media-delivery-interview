#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
name="${1:-large-sample}"
size_mb="${2:-256}"
dir="$root/sample-data/origin"

mkdir -p "$dir"
dd if=/dev/zero of="$dir/$name.bin" bs=1M count="$size_mb" status=none
echo "Created $dir/$name.bin ($size_mb MB). The file is ignored by Git."
