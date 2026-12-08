param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$source = Join-Path $root "components/media-runtime"
$build = Join-Path $root "runtime-build"
$target = Join-Path $root "runtime/win-x64"

if (Test-Path $build) { Remove-Item -Recurse -Force $build }

$generator = if (Get-Command ninja -ErrorAction SilentlyContinue) { @("-G", "Ninja") } else { @() }
cmake -S $source -B $build "-DCMAKE_BUILD_TYPE=$Configuration" @generator
if ($LASTEXITCODE -ne 0) { throw "cmake configure failed" }

cmake --build $build --config $Configuration
if ($LASTEXITCODE -ne 0) { throw "cmake build failed" }

$dll = Get-ChildItem -Path $build -Recurse -Filter "media_runtime.dll" | Select-Object -First 1
if (-not $dll) { throw "media_runtime.dll was not produced" }

New-Item -ItemType Directory -Force $target | Out-Null
$artifact = Join-Path $target "media_runtime.dll"
Copy-Item $dll.FullName $artifact -Force

$cache = Get-Content (Join-Path $build "CMakeCache.txt")
$compilerPath = ($cache | Where-Object { $_ -like "CMAKE_CXX_COMPILER:*" }) -replace '^[^=]*=', ''
$detect = Get-ChildItem -Path $build -Recurse -Filter "CMakeCXXCompiler.cmake" | Select-Object -First 1 | Get-Content
$compilerId = ($detect | Where-Object { $_ -like "set(CMAKE_CXX_COMPILER_ID *" }) -replace '.*"(.*)".*', '$1'
$compilerVersion = ($detect | Where-Object { $_ -like "set(CMAKE_CXX_COMPILER_VERSION *" }) -replace '.*"(.*)".*', '$1'
$commit = (git -C $root rev-parse --short HEAD 2>$null)

$infoPath = Join-Path $root "runtime/BUILD_INFO.json"
$info = if (Test-Path $infoPath) { Get-Content $infoPath -Raw | ConvertFrom-Json -AsHashtable } else { @{} }
$info["win-x64"] = [ordered]@{
    artifact        = "win-x64/media_runtime.dll"
    abiVersion      = 1
    artifactVersion = "1.0.0"
    sourceCommit    = $commit
    compiler        = "$compilerId via $(Split-Path -Leaf $compilerPath)"
    compilerVersion = "$compilerVersion"
    buildType       = $Configuration
    sourceDirectory = "components/media-runtime"
    sha256          = (Get-FileHash $artifact -Algorithm SHA256).Hash.ToLower()
}
$info | ConvertTo-Json -Depth 5 | Set-Content $infoPath -Encoding utf8
Write-Host "Built $artifact"

