param(
    [Parameter(Mandatory=$true)][string]$UpstreamZip,
    [Parameter(Mandatory=$true)][string]$TestedFolder,
    [Parameter(Mandatory=$true)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot 'Setup.cs'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$zip = (Resolve-Path -LiteralPath $UpstreamZip).Path
$tested = (Resolve-Path -LiteralPath $TestedFolder).Path
$out = New-Item -ItemType Directory -Force -Path $OutputDirectory
$common = @('/nologo','/optimize+','/platform:x64','/r:System.IO.Compression.dll','/r:System.Windows.Forms.dll')
Push-Location -LiteralPath $out.FullName
try {
    & $csc @common /define:PACKAGE /out:MakeDelta.exe $source
    if ($LASTEXITCODE) { throw 'Failed to build package tool' }
    .\MakeDelta.exe $zip $tested
    if ($LASTEXITCODE) { throw 'Failed to produce updates' }
    Copy-Item -LiteralPath "$PSScriptRoot\START-RU.txt" -Destination . -Force
    & $csc @common /target:winexe /out:Frostpunk-Multiplayer-Steam-Setup.exe /resource:FrostMenuMod.dll.delta /resource:FrostpunkMultiplayerLauncher.exe.delta /resource:SHA256SUMS.txt /resource:START-RU.txt $source
    if ($LASTEXITCODE) { throw 'Failed to build setup' }
} finally { Pop-Location }
