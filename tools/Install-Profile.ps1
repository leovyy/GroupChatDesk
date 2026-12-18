#requires -Version 7.4
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Bundle,
    [Parameter(Mandatory)][string]$KeyFile,
    [Parameter(Mandatory)][string]$Destination,
    [string]$DependencyArchive,
    [switch]$Full
)
. (Join-Path $PSScriptRoot 'ProfileIO.ps1')
$dest = Resolve-ProfileLocation $Destination
$parent = [IO.Path]::GetDirectoryName($dest)
if (-not [IO.Directory]::Exists($parent) -or (Test-Path -LiteralPath $dest)) {
    throw 'Choose a new directory inside an existing local directory outside Git.'
}
$deps = ''
$stage = Join-Path $parent ('desk-install-' + [Guid]::NewGuid().ToString('N'))
try {
    Import-ProfileTransfer -Bundle $Bundle -KeyFile $KeyFile -Destination $stage | Out-Null
    if ($DependencyArchive) {
        $deps = Join-Path $stage 'dependencies'
        [void][IO.Directory]::CreateDirectory($deps)
        $zip = [IO.Compression.ZipFile]::OpenRead((Resolve-ProfileLocation $DependencyArchive))
        try {
            $expected = @('NAudio.dll','yamnet.onnx','LICENSE.naudio','LICENSE.yamnet')
            if ($zip.Entries.Count -ne $expected.Count) { throw 'Unexpected dependency count.' }
            foreach ($entry in $zip.Entries) {
                if ($entry.FullName -cnotin $expected -or $entry.Length -gt 33554432) {
                    throw 'Unsupported dependency archive.'
                }
                $file = Join-Path $deps $entry.FullName
                [IO.Compression.ZipFileExtensions]::ExtractToFile($entry,$file,$false)
            }
        } finally { $zip.Dispose() }
    }
    # Compile once for use and again in a scratch directory for compatibility checks.
    # Never start a listener or a model call during installation.
    & (Join-Path $PSScriptRoot 'Build.ps1') -Profile $stage -Dependencies $deps | Out-Null
    $verified = @(& (Join-Path $PSScriptRoot 'Verify.ps1') -Profile $stage -Dependencies $deps -Full:$Full -ScratchParent $parent)
    if ($verified.Count -lt 2 -or @($verified | Where-Object { $_.Passed -ne $true }).Count -gt 0) {
        throw 'The restored profile did not pass verification.'
    }
    [IO.Directory]::Move($stage,$dest)
    $verified
    Write-Host ('Installed. Start manually from ' + (Join-Path $dest 'app\GroupChatDesk.exe'))
} finally {
    $folder = [IO.Path]::GetFullPath($stage)
    if ([IO.Directory]::Exists($folder) -and [IO.Path]::GetDirectoryName($folder) -eq $parent -and
        [IO.Path]::GetFileName($folder) -match '^desk-install-[0-9a-f]{32}$' -and
        ([IO.File]::GetAttributes($folder) -band [IO.FileAttributes]::ReparsePoint) -eq 0 -and
        @(Get-ChildItem -LiteralPath $folder -Recurse -Force -Attributes ReparsePoint).Count -eq 0) {
        Remove-Item -LiteralPath $folder -Recurse -Force
    }
}
