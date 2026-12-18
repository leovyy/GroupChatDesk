#requires -Version 7.4
[CmdletBinding()]
param([string]$ScratchParent = [IO.Path]::GetTempPath())
. (Join-Path $PSScriptRoot 'ProfileIO.ps1')
$parent = (Resolve-ProfileLocation $ScratchParent).TrimEnd('\')
$stage = Join-Path $parent ('desk-io-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory((Join-Path $stage 'separate'))
$checks = [Collections.Generic.List[string]]::new()
function Assert-Rejected([string]$Name,[scriptblock]$Action) {
    $didFail = $false
    try { & $Action | Out-Null } catch { $didFail = $true }
    if (-not $didFail) { throw "Unexpectedly accepted $Name" }
    $checks.Add($Name)
}
try {
    $archive = Join-Path $stage 'profile.gdp'
    $keyFile = Join-Path $stage 'separate\restore.key'
    $wrong = Join-Path $stage 'separate\wrong.key'
    $altered = Join-Path $stage 'altered.gdp'
    $folder = Join-Path $stage 'out'
    $message = Join-Path $stage 'synthetic.txt'
    $journal = Join-Path $stage 'demo.local'
    Write-NewProfileFile $message ([Text.Encoding]::UTF8.GetBytes([Guid]::NewGuid().ToString('N')))
    $ms = [IO.MemoryStream]::new()
    try {
        $s = [IO.Compression.GzipStream]::new($ms,[IO.Compression.CompressionLevel]::Optimal,$true)
        try {
            $z = [Text.Encoding]::UTF8.GetBytes('{"version":1,"notes":[],"signals":[],"life":[],"chapters53":[]}')
            $s.Write($z,0,$z.Length)
        } finally { $s.Dispose() }
        $bytes = [Security.Cryptography.ProtectedData]::Protect($ms.ToArray(),$null,[Security.Cryptography.DataProtectionScope]::CurrentUser)
        Write-NewProfileFile $journal $bytes
    } finally { $ms.Dispose() }
    $sources = [ordered]@{'app/example.txt'=$message; 'app/example.local'=$journal}
    Assert-Rejected 'same folder' { Export-ProfileTransfer $sources $archive (Join-Path $stage 'restore.key') }
    Export-ProfileTransfer $sources $archive $keyFile | Out-Null
    Assert-Rejected 'key overwrite' { Export-ProfileTransfer $sources $altered $keyFile }
    Write-NewProfileFile $wrong ([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
    Assert-Rejected 'wrong key' { Import-ProfileTransfer $archive $wrong $folder }
    [byte[]]$data = Read-ProfileBytes $archive
    $data[-1] = $data[-1] -bxor 1
    Write-NewProfileFile $altered $data
    Assert-Rejected 'changed archive' { Import-ProfileTransfer $altered $keyFile $folder }
    if ([IO.Directory]::Exists($folder)) { throw 'Failed verification wrote files.' }
    Assert-Rejected 'truncation' { Import-ProfileTransfer $wrong $keyFile $folder }
    Import-ProfileTransfer $archive $keyFile -CheckOnly | Out-Null
    if ([IO.Directory]::Exists($folder)) { throw 'Verification created output.' }
    Import-ProfileTransfer $archive $keyFile $folder | Out-Null
    $checks.Add('round trip')
    Assert-Rejected 'destination overwrite' { Import-ProfileTransfer $archive $keyFile $folder }
    $original = Get-ProfileHash (Read-ProfileBytes $message)
    if ((Get-ProfileHash (Read-ProfileBytes (Join-Path $folder 'app/example.txt'))) -cne $original) { throw 'Restore mismatch.' }
    if ((Get-ProfileHash (Read-ProfileBytes (Join-Path $folder 'app/example.local'))) -ceq (Get-ProfileHash $bytes)) {
        throw 'Journal was not reprotected.'
    }
    $checks.Add('journal rebind')
    foreach ($bad in '../a.json','app/../a.md','app/c:/ext.txt','app/s/a.exe','app//b.txt','app/CON.txt','app/.hidden.txt','app/name:/alt.txt','app/secret.json','app/sample.local') {
        Assert-Rejected 'unsafe member' { Assert-ProfileMember $bad $false }
    }
    [void][IO.Directory]::CreateDirectory((Join-Path $stage 'repo\.git'))
    Assert-Rejected 'Git folder' { Resolve-ProfileLocation (Join-Path $stage 'repo\archive.gdp') }
    $copy = Join-Path $stage 'copy.gdp'
    $newKey = Join-Path $stage 'separate\copy.key'
    & (Join-Path $PSScriptRoot 'Backup-Profile.ps1') -Profile $folder -Bundle $copy -KeyFile $newKey | Out-Null
    Import-ProfileTransfer $copy $newKey -CheckOnly | Out-Null
    $checks.Add('independent backup')
    Assert-Rejected 'old key on new archive' { Import-ProfileTransfer $copy $keyFile -CheckOnly }
    Write-Output ("PASS {0} transfer checks" -f $checks.Count)
} finally {
    $folderPath = [IO.Path]::GetFullPath($stage)
    if ([IO.Directory]::Exists($folderPath) -and [IO.Path]::GetDirectoryName($folderPath) -eq $parent -and
        [IO.Path]::GetFileName($folderPath) -match '^desk-io-[0-9a-f]{32}$' -and
        ([IO.File]::GetAttributes($folderPath) -band [IO.FileAttributes]::ReparsePoint) -eq 0 -and
        @(Get-ChildItem -LiteralPath $folderPath -Recurse -Force -Attributes ReparsePoint).Count -eq 0) {
        Remove-Item -LiteralPath $folderPath -Recurse -Force
    }
}
