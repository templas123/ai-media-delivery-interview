param(
    [string]$Name = "large-sample",
    [int]$SizeMb = 256
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $root "sample-data/origin"
$path = Join-Path $dir "$Name.bin"

New-Item -ItemType Directory -Force $dir | Out-Null
$buffer = New-Object byte[] (1MB)
(New-Object System.Random 42).NextBytes($buffer)

$stream = [System.IO.File]::Create($path)
try {
    for ($i = 0; $i -lt $SizeMb; $i++) { $stream.Write($buffer, 0, $buffer.Length) }
} finally {
    $stream.Dispose()
}
Write-Host "Created $path ($SizeMb MB). The file is ignored by Git."
