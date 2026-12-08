# Sample data

- `origin/{id}.bin` - origin storage. `origin/demo.bin` is a tiny committed fixture, served at `/media/demo`.
- `edges/{edge-name}/{id}.bin` - content held by an edge node. `edges/edge-eu-1/edge-demo.bin` is served at `/media/edge-demo`.

IDs may contain ASCII letters, digits, hyphens and underscores. To create larger local files, see `scripts/create-test-media.ps1` or `scripts/create-test-media.sh` (generated files are ignored by Git).
