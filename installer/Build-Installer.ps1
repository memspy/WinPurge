$root = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $root "publish"
$issFile = Join-Path $PSScriptRoot "WinPurge.iss"

dotnet publish (Join-Path $root "src\WinPurge.App") -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o $publishDir

$iscc = Get-Command ISCC.exe -ErrorAction SilentlyContinue
if (-not $iscc) {
    $iscc = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
}

& $iscc $issFile
