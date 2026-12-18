#requires -Version 7.4
[CmdletBinding(DefaultParameterSetName='Restore')]
param(
    [Parameter(Mandatory)][string]$Bundle,
    [Parameter(Mandatory)][string]$KeyFile,
    [Parameter(Mandatory,ParameterSetName='Restore')][string]$Destination,
    [Parameter(Mandatory,ParameterSetName='Check')][switch]$CheckOnly
)
. (Join-Path $PSScriptRoot 'ProfileIO.ps1')
Import-ProfileTransfer -Bundle $Bundle -KeyFile $KeyFile -Destination $Destination -CheckOnly:$CheckOnly
