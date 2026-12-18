#requires -Version 7.4
[CmdletBinding()]
param(
    [string]$Profile,
    [string]$Dependencies,
    [string]$OutputDirectory,
    [switch]$WithTests,
    [ValidateSet('','Live34','Live531','Sim54','TableProbe','ArchiveProbe','VoiceCheck541','RoomBench','Cases','LifeTests','WorldTests','Tests42','Tests43','Tests50','Tests52','Tests53','Tests54','Playback')]
    [string]$ConsoleTarget = ''
)
. (Join-Path $PSScriptRoot 'ProfileIO.ps1')
. (Join-Path $PSScriptRoot 'Bindings.ps1')
$base = Split-Path $PSScriptRoot -Parent
$src = Join-Path $base 'src'
$tests = Join-Path $base 'tests'
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fx 'csc.exe'
$metadata = Join-Path $env:WINDIR 'System32\WinMetadata'
$speech = Join-Path $env:WINDIR 'Microsoft.NET\assembly\GAC_MSIL\System.Speech\v4.0_4.0.0.0__31bf3856ad364e35\System.Speech.dll'
if (-not [Environment]::Is64BitProcess -or -not (Test-Path -LiteralPath $csc -PathType Leaf)) {
    throw 'Run 64-bit PowerShell 7.4+ on Windows with the .NET Framework compiler installed.'
}
$main = @(Get-ChildItem -LiteralPath $src -File -Filter '*.cs' | Where-Object Name -ne 'Interop.cs' | Sort-Object Name | ForEach-Object FullName)
$checks = @(Get-ChildItem -LiteralPath $tests -File -Filter '*.cs' | Sort-Object Name | ForEach-Object FullName)
$testSources = @($checks | Where-Object { $Dependencies -or [IO.Path]::GetFileName($_) -ne 'Live34.cs' })
$binding = ''
$defs = [Collections.Generic.List[string]]::new()
if ($Profile) {
    $Profile = Resolve-ProfileLocation $Profile
    if ($OutputDirectory) { throw 'A restored profile always builds into its own app directory.' }
    $binding = Join-Path $Profile 'profile\bindings.json'
    $OutputDirectory = Join-Path $Profile 'app'
    if (-not (Test-Path -LiteralPath $OutputDirectory -PathType Container)) { throw 'Restore the local data first.' }
    $defs.Add('DESK_PROFILE')
} elseif (-not $OutputDirectory) {
    $OutputDirectory = Join-Path $env:LOCALAPPDATA 'GroupChatDesk\Community'
}
$target = Resolve-ProfileLocation $OutputDirectory
[void][IO.Directory]::CreateDirectory($target)
$optional = @{}
if ($Dependencies) {
    $deps = Resolve-ProfileLocation $Dependencies
    $expected = [ordered]@{
        'NAudio.dll' = 'BC4BACC3B8B28D898F1671B79F216CCA439F95EB60CD32D3E3ECAFBECAC42780'
        'LICENSE.naudio' = '303E01786B271EB464B3F43D18A375F2F17D37BC708A37C2FDF45B289FB5BFAA'
        'yamnet.onnx' = 'D3835FFBBD4A1BB3E777F0CA217B5007907F5171DD5D17C4236B95B2AF8F908E'
        'LICENSE.yamnet' = 'CFC7749B96F63BD31C3C42B5C471BF756814053E847C10F3EB003417BC523D30'
    }
    foreach ($name in $expected.Keys) {
        $p = Resolve-ProfileLocation (Join-Path $deps $name)
        if ($name -match 'yamnet' -and -not [IO.File]::Exists((Join-Path $deps 'yamnet.onnx'))) { continue }
        if (-not [IO.File]::Exists($p) -or (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash -cne $expected[$name]) {
            throw "Dependency verification failed for $name"
        }
        $optional[$name] = $p
    }
    $defs.Add('DESK_AUDIO')
}
$flags = @('/nologo','/platform:x64','/codepage:65001','/optimize+')
$refs = @('System.Web.Extensions.dll','System.Drawing.dll','System.Windows.Forms.dll','System.Security.dll','System.Net.Http.dll',$speech)
foreach ($name in 'System.Runtime','System.Runtime.WindowsRuntime','System.Runtime.InteropServices.WindowsRuntime') {
    $refs += Join-Path $fx ($name+'.dll')
}
foreach ($name in 'Foundation','Media','Graphics','Globalization','Storage','AI') {
    $refs += Join-Path $metadata ('Windows.'+$name+'.winmd')
}
if ($Dependencies) { $refs += $optional['NAudio.dll'] }
$stage = Join-Path $target ('build-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($stage)
$bindingFile = Join-Path $stage 'LocalData.cs'
function Invoke-DeskCompile([string]$Kind,[string]$Entry,[string]$File,[string[]]$Sources) {
    $argsForCompiler = $flags + @("/target:$Kind","/main:$Entry","/out:$File",'/r:NativeUI.dll')
    if ($defs.Count -gt 0) { $argsForCompiler += '/define:' + ($defs -join ';') }
    $argsForCompiler += @($refs | ForEach-Object { '/r:' + $_ })
    $argsForCompiler += $bindingFile
    $argsForCompiler += $Sources
    & $csc @argsForCompiler
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed for $Entry" }
}
Push-Location -LiteralPath $stage
try {
    New-LocalBindings -SourcePaths ($main + $checks) -Config $binding -Output $bindingFile
    & $csc @flags '/out:Interop.exe' (Join-Path $src 'Interop.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Cannot compile the UI Automation type importer.' }
    & (Join-Path $stage 'Interop.exe') | Out-Null
    if ($LASTEXITCODE -ne 0 -or -not [IO.File]::Exists((Join-Path $stage 'NativeUI.dll'))) { throw 'UI Automation import failed.' }
    $files = @('NativeUI.dll')
    if ($ConsoleTarget) {
        if ($ConsoleTarget -eq 'Live34') { $defs.Add('FIXTURE34') }
        Invoke-DeskCompile 'exe' $ConsoleTarget "$ConsoleTarget.exe" ($main + $testSources)
        $files += "$ConsoleTarget.exe"
    } else {
        Invoke-DeskCompile 'winexe' 'Desk' 'GroupChatDesk.exe' $main
        $files += 'GroupChatDesk.exe'
        if ($WithTests) {
            $defs.Add('DESK_OFFLINE')
            Invoke-DeskCompile 'exe' 'OfflineChecks' 'OfflineChecks.exe' ($main + $testSources)
            $files += 'OfflineChecks.exe'
        }
    }
    foreach ($name in ($files + @($optional.Keys))) {
        $destination = Resolve-ProfileLocation (Join-Path $target $name)
        $sourceFile = if ($optional.ContainsKey($name)) { $optional[$name] } else { Join-Path $stage $name }
        if ($sourceFile -ne $destination) { [IO.File]::Copy($sourceFile,$destination,$true) }
    }
    [pscustomobject]@{
        Build=$(if ($Profile) { 'Local' } else { 'Community' })
        Audio=[bool]$Dependencies
        Output=$target
        Targets=$files -join ', '
    }
} finally {
    Pop-Location
    if ([IO.Path]::GetDirectoryName($stage) -eq $target -and [IO.Path]::GetFileName($stage) -match '^build-[a-f0-9]{32}$') {
        foreach ($name in @('LocalData.cs','Interop.exe','NativeUI.dll','GroupChatDesk.exe','OfflineChecks.exe',"$ConsoleTarget.exe")) {
            $part = Join-Path $stage $name
            if ([IO.File]::Exists($part)) { [IO.File]::Delete($part) }
        }
        if (-not [IO.Directory]::EnumerateFileSystemEntries($stage).GetEnumerator().MoveNext()) { [IO.Directory]::Delete($stage) }
    }
}
