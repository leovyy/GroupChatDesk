#requires -Version 7.4
# Authenticated transport for an explicit list of local data files.
# No archive member supplies a script, build action, or output base path.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if (-not $IsWindows) { throw 'Windows is required for the user-scoped journal store.' }

function Resolve-ProfileLocation([string]$Path) {
    if ([string]::IsNullOrWhiteSpace($Path)) { throw 'A local path is required.' }
    $full = [IO.Path]::GetFullPath($Path, (Get-Location).ProviderPath)
    if ($full -notmatch '^[a-zA-Z]:\\' -or $full.Substring(2).Contains(':')) { throw 'Use a local Windows drive.' }
    $item = $full
    while ($item) {
        if (Test-Path -LiteralPath $item) {
            if (([IO.File]::GetAttributes($item) -band [IO.FileAttributes]::ReparsePoint) -ne 0) {
                throw 'Choose a location without links or junctions.'
            }
        }
        if (Test-Path -LiteralPath ([IO.Path]::Combine($item, '.git'))) { throw 'Keep private files outside Git.' }
        $item = [IO.Path]::GetDirectoryName($item)
    }
    return $full
}

function Assert-ProfileMember([string]$Name, [bool]$Journal) {
    if ($Name.Length -gt 200 -or $Name -cnotmatch '^(app|profile)/[\p{L}\p{N}_ .\-/]+$') { throw 'Invalid profile path.' }
    foreach ($part in $Name.Split('/')) {
        if (-not $part -or $part.StartsWith('.') -or $part -ne $part.Trim() -or $part.EndsWith('.') -or
            $part -match '^(CON|PRN|AUX|NUL|COM[0-9]|LPT[0-9])(\.|$)') { throw 'Unsafe profile path segment.' }
    }
    if ($Journal) {
        if ($Name -cnotmatch '^app/.+\.local$') { throw 'Expected a user-scoped journal.' }
    } elseif ($Name -cnotmatch '\.(md|json|jsonl|txt|tsv|zip|html)$') { throw 'Unexpected profile data type.' }
    if ($Name -match '(?:^|/)(token|api[-_ ]?key|secret|credential|password|cookie|session)[_. -]') {
        throw 'Credentials are not profile data.'
    }
}

function Read-ProfileBytes([string]$File, [int]$Max = 33554432) {
    if (-not [IO.File]::Exists($File) -or ([IO.FileInfo]::new($File)).Length -gt $Max) {
        throw 'A required file is missing or exceeds the transfer limit.'
    }
    return ,([IO.File]::ReadAllBytes($File))
}

function Get-ProfileHash([byte[]]$Bytes) {
    return [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($Bytes))
}

function Write-NewProfileFile([string]$Path, [byte[]]$Bytes) {
    $stream = [IO.File]::Open($Path, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write, [IO.FileShare]::None)
    try { $stream.Write($Bytes, 0, $Bytes.Length); $stream.Flush($true) } finally { $stream.Dispose() }
}

function Assert-ProfileJournal([byte[]]$Bytes) {
    $inputStream = [IO.MemoryStream]::new($Bytes, $false)
    $gzip = [IO.Compression.GZipStream]::new($inputStream, [IO.Compression.CompressionMode]::Decompress)
    $plain = [IO.MemoryStream]::new()
    try {
        $chunk = [byte[]]::new(8192)
        while (($count = $gzip.Read($chunk, 0, $chunk.Length)) -gt 0) {
            if ($plain.Length + $count -gt 67108864) { throw 'Journal too large.' }
            $plain.Write($chunk, 0, $count)
        }
        $record = [Text.UTF8Encoding]::new($false,$true).GetString($plain.ToArray()) | ConvertFrom-Json -AsHashtable -Depth 30
        if ($record.version -ne 1 -or $null -eq $record.notes) { throw 'Unexpected journal format.' }
        foreach ($list in 'notes','signals') {
            if ($record.Contains($list)) {
                foreach ($note in $record[$list]) {
                    if ($null -eq $note.person -or $null -eq $note.group -or $null -eq $note.field -or $null -eq $note.value) {
                        throw 'Incomplete journal entry.'
                    }
                }
            }
        }
    } catch { throw 'Invalid or unsupported journal. No raw journal text was exported.' }
    finally { $plain.Dispose(); $gzip.Dispose(); $inputStream.Dispose() }
}

function Export-ProfileTransfer([System.Collections.IDictionary]$Sources, [string]$Bundle, [string]$KeyFile) {
    $archivePath = Resolve-ProfileLocation $Bundle
    $unlockPath = Resolve-ProfileLocation $KeyFile
    if ([IO.Path]::GetDirectoryName($archivePath) -eq [IO.Path]::GetDirectoryName($unlockPath)) { throw 'Store the key separately.' }
    foreach ($target in $archivePath,$unlockPath) {
        if (Test-Path -LiteralPath $target) { throw 'Choose unused filenames for both outputs.' }
        if (-not [IO.Directory]::Exists([IO.Path]::GetDirectoryName($target))) { throw 'Create the output folders first.' }
    }
    if ($Sources.Count -lt 1 -or $Sources.Count -gt 192) { throw 'Invalid file count.' }
    $members = [Collections.Generic.List[object]]::new()
    $total = 0
    foreach ($name in $Sources.Keys) {
        $journal = $name.EndsWith('.local', [StringComparison]::Ordinal)
        Assert-ProfileMember $name $journal
        $path = Resolve-ProfileLocation $Sources[$name]
        [byte[]]$bytes = Read-ProfileBytes $path
        if ($journal) {
            $bytes = [Security.Cryptography.ProtectedData]::Unprotect($bytes,$null,[Security.Cryptography.DataProtectionScope]::CurrentUser)
            Assert-ProfileJournal $bytes
        }
        $total += $bytes.Length
        if ($total -gt 67108864) { throw 'Profile exceeds 64 MiB.' }
        $members.Add([ordered]@{path=$name; journal=$journal; size=$bytes.Length; sha256=(Get-ProfileHash $bytes); data=[Convert]::ToBase64String($bytes)})
    }
    $payload = [ordered]@{format=1; members=$members} | ConvertTo-Json -Depth 6 -Compress
    [byte[]]$plain = [Text.Encoding]::UTF8.GetBytes($payload)
    [byte[]]$key = [Security.Cryptography.RandomNumberGenerator]::GetBytes(32)
    [byte[]]$nonce = [Security.Cryptography.RandomNumberGenerator]::GetBytes(12)
    [byte[]]$header = [Text.Encoding]::ASCII.GetBytes('GCDPROFILE01')
    [byte[]]$tag = [byte[]]::new(16)
    [byte[]]$cipher = [byte[]]::new($plain.Length)
    $aes = [Security.Cryptography.AesGcm]::new($key,16)
    $buffer = [IO.MemoryStream]::new()
    try {
        $aes.Encrypt($nonce,$plain,$cipher,$tag,$header)
        foreach ($part in $header,$nonce,$tag,$cipher) { $buffer.Write($part,0,$part.Length) }
        Write-NewProfileFile $unlockPath $key
        Write-NewProfileFile $archivePath $buffer.ToArray()
    } finally { $aes.Dispose(); $buffer.Dispose(); [Array]::Clear($key); [Array]::Clear($plain) }
    [pscustomobject]@{ Files=$members.Count; Journals=@($members | Where-Object journal).Count; Bytes=$total; Status='Sealed' }
}

function Import-ProfileTransfer([string]$Bundle, [string]$KeyFile, [string]$Destination, [switch]$CheckOnly) {
    $file = Resolve-ProfileLocation $Bundle
    $keyPath = Resolve-ProfileLocation $KeyFile
    [byte[]]$contents = Read-ProfileBytes $file 94371840
    [byte[]]$header = [Text.Encoding]::ASCII.GetBytes('GCDPROFILE01')
    if ($contents.Length -le 40 -or [Text.Encoding]::ASCII.GetString($contents,0,12) -cne 'GCDPROFILE01') { throw 'Unrecognized transfer file.' }
    [byte[]]$key = Read-ProfileBytes $keyPath 32
    if ($key.Length -ne 32) { throw 'Invalid recovery key length.' }
    [byte[]]$nonce = $contents[12..23]
    [byte[]]$tag = $contents[24..39]
    [byte[]]$cipher = [byte[]]::new($contents.Length - 40)
    [Buffer]::BlockCopy($contents,40,$cipher,0,$cipher.Length)
    [byte[]]$plain = [byte[]]::new($cipher.Length)
    $aes = [Security.Cryptography.AesGcm]::new($key,16)
    try {
        $aes.Decrypt($nonce,$cipher,$tag,$plain,$header)
        $payload = [Text.UTF8Encoding]::new($false,$true).GetString($plain) | ConvertFrom-Json -AsHashtable -Depth 8
    } catch { throw 'Recovery failed. Check the key and transfer file integrity.' }
    finally { $aes.Dispose(); [Array]::Clear($key); [Array]::Clear($plain) }
    if ($payload.format -ne 1 -or $payload.members.Count -lt 1 -or $payload.members.Count -gt 192) { throw 'Invalid transfer manifest.' }
    $ready = @{}
    $index = [Collections.Generic.List[string]]::new()
    $total = 0
    $journals = 0
    foreach ($member in $payload.members) {
        $name = [string]$member.path
        if ($member.journal -isnot [bool]) { throw 'Invalid entry.' }
        Assert-ProfileMember $name $member.journal
        if ($ready.ContainsKey($name)) { throw 'Duplicate entry.' }
        [byte[]]$value = [Convert]::FromBase64String($member.data)
        $total += $value.Length
        if ($total -gt 67108864 -or $value.Length -gt 33554432 -or $value.Length -ne $member.size -or
            (Get-ProfileHash $value) -cne $member.sha256) { throw 'Member integrity check failed.' }
        if ($member.journal) {
            Assert-ProfileJournal $value
            $sealed = [Security.Cryptography.ProtectedData]::Protect($value,$null,[Security.Cryptography.DataProtectionScope]::CurrentUser)
            $again = [Security.Cryptography.ProtectedData]::Unprotect($sealed,$null,[Security.Cryptography.DataProtectionScope]::CurrentUser)
            if ((Get-ProfileHash $again) -cne $member.sha256) { throw 'Journal could not be rebound.' }
            $value = $sealed
            $journals++
        }
        $ready[$name] = $value
        $index.Add($name)
    }
    if (-not $CheckOnly) {
        $target = Resolve-ProfileLocation $Destination
        if (Test-Path -LiteralPath $target) { throw 'Destination already exists. Restore into a new folder.' }
        $parent = [IO.Path]::GetDirectoryName($target)
        if (-not [IO.Directory]::Exists($parent)) { throw 'Create the parent folder first.' }
        $temp = [IO.Path]::Combine($parent, 'gcd-restore-' + [Guid]::NewGuid().ToString('N'))
        [void][IO.Directory]::CreateDirectory($temp)
        $prefix = $temp + '\'
        $ready['profile.inventory.json'] = [Text.Encoding]::UTF8.GetBytes((ConvertTo-Json -InputObject $index -Compress))
        try {
            foreach ($name in $ready.Keys) {
                $path = [IO.Path]::GetFullPath([IO.Path]::Combine($temp,$name))
                if (-not $path.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase)) { throw 'Path escaped the temporary folder.' }
                [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
                Write-NewProfileFile $path $ready[$name]
                if ((Get-ProfileHash (Read-ProfileBytes $path 34603008)) -cne (Get-ProfileHash $ready[$name])) { throw 'Write verification failed.' }
            }
            [IO.Directory]::Move($temp,$target)
        } catch {
            if ([IO.Directory]::Exists($temp) -and [IO.Path]::GetDirectoryName($temp) -eq $parent -and
                [IO.Path]::GetFileName($temp) -match '^gcd-restore-[a-f0-9]{32}$') {
                foreach ($name in $ready.Keys) {
                    $path = [IO.Path]::GetFullPath([IO.Path]::Combine($temp,$name))
                    if ($path.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase) -and [IO.File]::Exists($path)) {
                        [IO.File]::Delete($path)
                    }
                }
            }
            throw
        }
    }
    [pscustomobject]@{Files=$index.Count; Journals=$journals; Bytes=$total; Status=$(if ($CheckOnly) {'Verified'} else {'Restored'})}
}
