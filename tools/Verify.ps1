#requires -Version 7.4
[CmdletBinding()]
param([string]$Profile,[string]$Dependencies,[switch]$Full,[string]$ScratchParent = [IO.Path]::GetTempPath())
. (Join-Path $PSScriptRoot 'ProfileIO.ps1')
$parent = (Resolve-ProfileLocation $ScratchParent).TrimEnd('\')
$stage = Join-Path $parent ('desk-check-' + [Guid]::NewGuid().ToString('N'))
$app = Join-Path $stage 'app'
$build = Join-Path $PSScriptRoot 'Build.ps1'
$checks = @()
$rows = [Collections.Generic.List[object]]::new()
$exitCode = 0
[void][IO.Directory]::CreateDirectory($app)
try {
    if ($Profile) {
        $profilePath = Resolve-ProfileLocation $Profile
        $inventory = Resolve-ProfileLocation (Join-Path $profilePath 'profile.inventory.json')
        $items = [Text.Encoding]::UTF8.GetString((Read-ProfileBytes $inventory 65536)) | ConvertFrom-Json -NoEnumerate
        foreach ($file in $items) {
            Assert-ProfileMember $file ($file.EndsWith('.local',[StringComparison]::Ordinal))
            $sourcePath = Resolve-ProfileLocation (Join-Path $profilePath $file)
            $targetPath = Join-Path $stage $file
            [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($targetPath))
            [IO.File]::Copy($sourcePath,$targetPath,$false)
        }
        & $build -Profile $stage -Dependencies $Dependencies -WithTests | Out-Null
        $checks = @('journals','load')
        if ($Full) { $checks += 'cases','world','life','timeline','atlas','memory','stability','relationships','delivery','replay','room','flow','voice','levels','chapters','tables' }
    } else {
        & $build -OutputDirectory $app -Dependencies $Dependencies -WithTests | Out-Null
        $checks = @('community')
    }
    Push-Location -LiteralPath $app
    try {
        foreach ($check in $checks) {
            $watch = [Diagnostics.Stopwatch]::StartNew()
            $result = @(& (Join-Path $app 'OfflineChecks.exe') $check 2>&1)
            $exitCode=$LASTEXITCODE
            if ($exitCode -ne 0) { throw "Offline test '$check' failed with code $exitCode. Raw private output is suppressed." }
            $summary = ''
            if ($check -eq 'chapters') {
                if ($result -match '^FIXTURE ') { throw 'Reference fixture and source disagree.' }
                $cases = @($result | Where-Object { $_ -like "Q`t*" } | ForEach-Object { ,$_.Split([char]9) } |
                    Where-Object { $_.Length -eq 8 -and $_[2] -match '^[A-Z]\d+$' })
                if ($cases.Count -lt 1) { throw 'No chapter probes found.' }
                $hits = @($cases | Where-Object { $_[7] -eq '1' }).Count
                $summary = "$hits/$($cases.Count) with expected reference and passage"
                if ($hits -ne $cases.Count) { throw "Retrieval regression. $summary" }
            } elseif ($check -eq 'tables') {
                $cases = @($result | ForEach-Object { ,$_.Split([char]9) } | Where-Object { $_.Length -eq 6 -and $_[3] -match '^\d+$' })
                if ($cases.Count -lt 1) { throw 'No table probes found.' }
                $hits = @($cases | Where-Object { $_[3] -eq '1' }).Count
                $summary = "$hits/$($cases.Count) ranked first"
            } elseif ($result.Count -gt 0) {
                $counts = [regex]::Matches([string]$result[-1],'(?<![.0-9])\d+(?![.0-9])')
                if ($counts.Count -gt 0) { $summary = ($counts.Value -join '/') }
            }
            $rows.Add([pscustomobject]@{Suite=$check; Passed=$true; Seconds=[Math]::Round($watch.Elapsed.TotalSeconds,2); Summary=$summary})
        }
    } finally { Pop-Location }
} finally {
    # Delete only our fresh test copy. Do not follow reparse points.
    $folder = [IO.Path]::GetFullPath($stage)
    if ([IO.Directory]::Exists($folder) -and [IO.Path]::GetDirectoryName($folder) -eq $parent -and
        [IO.Path]::GetFileName($folder) -match '^desk-check-[0-9a-f]{32}$' -and
        ([IO.File]::GetAttributes($folder) -band [IO.FileAttributes]::ReparsePoint) -eq 0) {
        $links = @(Get-ChildItem -LiteralPath $folder -Recurse -Force -Attributes ReparsePoint)
        if ($links.Count -eq 0) { Remove-Item -LiteralPath $folder -Recurse -Force }
        else { Write-Warning 'Test cleanup skipped due to an unexpected link.' }
    }
}
$rows
