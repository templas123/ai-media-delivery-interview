#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
source_dir="$root/components/media-runtime"
build_dir="$root/runtime-build"
target_dir="$root/runtime/linux-x64"
configuration="${1:-Release}"

rm -rf "$build_dir"
cmake -S "$source_dir" -B "$build_dir" -DCMAKE_BUILD_TYPE="$configuration"
cmake --build "$build_dir" --config "$configuration"

mkdir -p "$target_dir"
cp "$build_dir/libmedia_runtime.so" "$target_dir/libmedia_runtime.so"

compiler_path="$(grep '^CMAKE_CXX_COMPILER:' "$build_dir/CMakeCache.txt" | cut -d= -f2)"
detect="$(find "$build_dir" -name CMakeCXXCompiler.cmake | head -n 1)"
compiler_id="$(grep 'CMAKE_CXX_COMPILER_ID "' "$detect" | head -n 1 | cut -d\" -f2)"
compiler_version="$(grep 'CMAKE_CXX_COMPILER_VERSION "' "$detect" | head -n 1 | cut -d\" -f2)"
commit="$(git -C "$root" rev-parse --short HEAD 2>/dev/null || echo unknown)"
sha="$(sha256sum "$target_dir/libmedia_runtime.so" | cut -d' ' -f1)"

python3 - "$root/runtime/BUILD_INFO.json" "$compiler_id via $(basename "$compiler_path")" "$compiler_version" "$configuration" "$commit" "$sha" <<'PY'
import json, os, sys
path, compiler, version, build_type, commit, sha = sys.argv[1:]
info = json.load(open(path)) if os.path.exists(path) else {}
info["linux-x64"] = {
    "artifact": "linux-x64/libmedia_runtime.so",
    "abiVersion": 1,
    "artifactVersion": "1.0.0",
    "sourceCommit": commit,
    "compiler": compiler,
    "compilerVersion": version,
    "buildType": build_type,
    "sourceDirectory": "components/media-runtime",
    "sha256": sha,
}
json.dump(info, open(path, "w"), indent=2)
PY
echo "Built $target_dir/libmedia_runtime.so"
