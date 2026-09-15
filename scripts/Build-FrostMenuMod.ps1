[CmdletBinding()]
param(
    [string]$VisualStudioRoot,
    [string]$OutputDirectory,
    [switch]$ModOnly
)

$ErrorActionPreference = 'Stop'
$projectRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$modSource = Join-Path $projectRoot 'src\FrostMenuMod\FrostMenuMod.cpp'
$modResource = Join-Path $projectRoot 'src\FrostMenuMod\FrostMenuMod.rc'
$injectorSource = Join-Path $projectRoot 'src\FrostMenuInjector\FrostMenuInjector.cpp'
$launcherSource = Join-Path $projectRoot 'src\FrostpunkMultiplayerLauncher\FrostpunkMultiplayerLauncher.cpp'
$launcherResource = Join-Path $projectRoot 'src\FrostpunkMultiplayerLauncher\FrostpunkMultiplayerLauncher.rc'
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $projectRoot 'bin'
}
$outputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)

if ([string]::IsNullOrWhiteSpace($VisualStudioRoot)) {
    $vsWhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path -LiteralPath $vsWhere -PathType Leaf) {
        $VisualStudioRoot = & $vsWhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
    }
}

if ([string]::IsNullOrWhiteSpace($VisualStudioRoot)) {
    throw 'Visual Studio with the Desktop development with C++ workload was not found. Pass its installation path with -VisualStudioRoot.'
}

$vcVars = Join-Path $VisualStudioRoot 'VC\Auxiliary\Build\vcvars64.bat'
if (-not (Test-Path -LiteralPath $vcVars -PathType Leaf)) {
    throw "vcvars64.bat not found. Pass the Visual Studio installation path with -VisualStudioRoot."
}

New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null

$quotedVcVars = '"' + $vcVars + '"'
$quotedModSource = '"' + $modSource + '"'
$quotedModResource = '"' + $modResource + '"'
$quotedModResourceOutput = '"' + (Join-Path $outputDirectory 'FrostMenuMod.res') + '"'
$quotedModOutput = '"/Fe:' + (Join-Path $outputDirectory 'FrostMenuMod.dll') + '"'
$quotedModObject = '"/Fo:' + (Join-Path $outputDirectory 'FrostMenuMod.obj') + '"'
$quotedInjectorSource = '"' + $injectorSource + '"'
$quotedInjectorOutput = '"/Fe:' + (Join-Path $outputDirectory 'FrostMenuInjector.exe') + '"'
$quotedInjectorObject = '"/Fo:' + (Join-Path $outputDirectory 'FrostMenuInjector.obj') + '"'
$quotedLauncherSource = '"' + $launcherSource + '"'
$quotedLauncherResource = '"' + $launcherResource + '"'
$quotedLauncherResourceOutput = '"' + (Join-Path $outputDirectory 'FrostpunkMultiplayerLauncher.res') + '"'
$quotedLauncherOutput = '"/Fe:' + (Join-Path $outputDirectory 'FrostpunkMultiplayerLauncher.exe') + '"'
$quotedLauncherObject = '"/Fo:' + (Join-Path $outputDirectory 'FrostpunkMultiplayerLauncher.obj') + '"'
$common = '/nologo /std:c++20 /EHsc /W4 /O2 /MT /utf-8 /GS /guard:cf /sdl'
$linkHardening = '/DYNAMICBASE /NXCOMPAT /HIGHENTROPYVA /guard:cf /CETCOMPAT /INCREMENTAL:NO /OPT:REF /OPT:ICF'
$command = "$quotedVcVars && rc.exe /nologo /c65001 /fo $quotedModResourceOutput $quotedModResource && cl.exe $common /LD $quotedModSource $quotedModResourceOutput $quotedModOutput $quotedModObject user32.lib gdi32.lib comctl32.lib /link $linkHardening"
if (!$ModOnly) {
    $command += " && cl.exe $common $quotedInjectorSource $quotedInjectorOutput $quotedInjectorObject bcrypt.lib /link $linkHardening && rc.exe /nologo /c65001 /fo $quotedLauncherResourceOutput $quotedLauncherResource && cl.exe $common $quotedLauncherSource $quotedLauncherResourceOutput $quotedLauncherOutput $quotedLauncherObject bcrypt.lib shell32.lib user32.lib /link /SUBSYSTEM:WINDOWS $linkHardening"
}

& cmd.exe /d /s /c $command
if ($LASTEXITCODE -ne 0) {
    throw "C++ build failed with exit code $LASTEXITCODE."
}

Write-Host "Built: $(Join-Path $outputDirectory 'FrostMenuMod.dll')"
if (!$ModOnly) {
    Write-Host "Built: $(Join-Path $outputDirectory 'FrostMenuInjector.exe')"
    Write-Host "Built: $(Join-Path $outputDirectory 'FrostpunkMultiplayerLauncher.exe')"
}
