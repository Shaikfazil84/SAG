<#
.SYNOPSIS
    Force-installs the vendored INSITE assemblies (3rdParty) into the GAC.

.DESCRIPTION
    The INSITE assemblies (GenericBHAModel, etc.) are strong-named and already live in the GAC on
    INSITE hosts. For strong-named assemblies the .NET Framework loader searches the GAC BEFORE the
    application folder, so a Copy-Local DLL in bin\ is ignored whenever a matching identity exists in
    the GAC. Several machines carry an OLDER build still stamped version 9.2.0.0 (same identity) that
    is missing newer methods such as ComplexModel.CutWellboreToCutoffDepth(), which throws
    System.MissingMethodException at runtime.

    Because the version is identical, a plain copy will NOT overwrite the GAC entry. This script uses
    gacutil /if (force install) so the 3rdParty build becomes the single source of truth in the GAC.

    Run elevated (Administrator) on each affected machine.

.NOTES
    gacutil.exe ships with the Windows SDK / Visual Studio. If it is not on PATH the script falls back
    to the managed Publish.GacInstall API (which also requires elevation).
#>
[CmdletBinding()]
param(
    [string]$ThirdPartyDir = (Join-Path $PSScriptRoot '..\3rdParty')
)

$ErrorActionPreference = 'Stop'

$assemblies = @(
    'ClassAdi.Net.dll',
    'GenericBHAModel.dll',
    'Sperry.Geometry.dll',
    'ToolID.dll',
    'DrillingUtilities.dll',
    'NetInsiteBase.dll',
    'NetInsiteWrapper.dll',
    'SperryUtils.dll'
)

# Elevation check: GAC writes require Administrator.
$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
          ).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    throw 'This script must be run as Administrator (GAC installation requires elevation).'
}

$ThirdPartyDir = (Resolve-Path $ThirdPartyDir).Path
Write-Host "Source (3rdParty): $ThirdPartyDir"

# Locate gacutil.exe (newest first); may be absent on machines without the SDK.
$gacutil = Get-ChildItem -Path 'C:\Program Files (x86)\Microsoft SDKs\Windows' -Recurse -Filter 'gacutil.exe' -ErrorAction SilentlyContinue |
    Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName

if (-not $gacutil) {
    Write-Warning 'gacutil.exe not found; falling back to Publish.GacInstall.'
    Add-Type -AssemblyName System.EnterpriseServices
    $publish = New-Object System.EnterpriseServices.Internal.Publish
}

foreach ($name in $assemblies) {
    $path = Join-Path $ThirdPartyDir $name
    if (-not (Test-Path $path)) { throw "Missing assembly: $path" }

    Write-Host "Installing $name ..." -NoNewline
    if ($gacutil) {
        & $gacutil /nologo /if $path
        if ($LASTEXITCODE -ne 0) { throw "gacutil failed for $name (exit $LASTEXITCODE)." }
    }
    else {
        # GacInstall overwrites a same-version entry.
        $publish.GacInstall($path)
    }
    Write-Host ' done.'
}

Write-Host 'All INSITE assemblies force-installed into the GAC from 3rdParty.'
