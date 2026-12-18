#requires -Version 7.4
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Profile,
    [Parameter(Mandatory)][string]$Bundle,
    [Parameter(Mandatory)][string]$KeyFile
)
. (Join-Path $PSScriptRoot 'ProfileIO.ps1')
$base = Resolve-ProfileLocation $Profile
$path = Resolve-ProfileLocation (Join-Path $base 'profile.inventory.json')
$names = [Text.Encoding]::UTF8.GetString((Read-ProfileBytes $path 65536)) | ConvertFrom-Json -NoEnumerate
$entries = [ordered]@{}
foreach ($name in $names) {
    if ($name -isnot [string] -or $entries.Contains($name)) { throw 'Invalid data inventory.' }
    Assert-ProfileMember $name ($name.EndsWith('.local', [StringComparison]::Ordinal))
    $entries.Add($name, (Join-Path $base $name))
}
Export-ProfileTransfer -Sources $entries -Bundle $Bundle -KeyFile $KeyFile
Import-ProfileTransfer -Bundle $Bundle -KeyFile $KeyFile -CheckOnly
