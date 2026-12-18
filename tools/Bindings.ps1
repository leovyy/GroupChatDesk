#requires -Version 7.4
# Only ordinal identifiers from trusted source can become field names. Profile
# values are emitted as escaped literals, never interpolated into executable code.
function New-LocalBindings([string[]]$SourcePaths, [string]$Config, [string]$Output) {
    . (Join-Path $PSScriptRoot 'PublicLabels.ps1')
    $tokens = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($source in $SourcePaths) {
        $text = [IO.File]::ReadAllText($source)
        foreach ($hit in [regex]::Matches($text, '\bLocalData\.([SNR]_[A-Za-z0-9_]+)\b')) {
            [void]$tokens.Add($hit.Groups[1].Value)
        }
    }
    [string[]]$ids = @($tokens)
    [Array]::Sort($ids,[StringComparer]::Ordinal)
    if ((Get-ProfileHash ([Text.Encoding]::UTF8.GetBytes(($ids -join "`n")))) -cne $bindingSet) {
        throw 'The source and binding contract do not match.'
    }
    if ($Config) {
        $configFile = Resolve-ProfileLocation $Config
        try {
            $decoded = [Text.UTF8Encoding]::new($false,$true).GetString((Read-ProfileBytes $configFile 16777216))
            $profile = $decoded | ConvertFrom-Json -AsHashtable -Depth 6
            if ($profile.schema -ne 1 -or $profile.values.Count -ne $tokens.Count) { throw 'Mismatched field set.' }
        } catch { throw 'Incorrect or incomplete data profile.' }
    }
    $result = [Text.StringBuilder]::new()
    [void]$result.AppendLine('internal static class LocalData {')
    $options = [Text.Json.JsonSerializerOptions]::new()
    foreach ($name in $ids) {
        if ($Config) {
            if (-not $profile.values.Contains($name)) { throw 'A required profile field is missing.' }
            $value = $profile.values[$name]
        } elseif ($labels.ContainsKey($name)) {
            $value = $labels[$name]
        } elseif ($name.StartsWith('S_')) {
            $value = '__unbound_' + $name
        } else { $value = 0 }
        if ($name.StartsWith('S_')) {
            if ($value -isnot [string]) { throw 'Unexpected text field type.' }
            $literal = [Text.Json.JsonSerializer]::Serialize($value,[string],$options)
            [void]$result.AppendLine("    internal const string $name = $literal;")
        } else {
            if (($value -isnot [int] -and $value -isnot [long]) -or $value -lt 0 -or $value -gt 2147483647) {
                throw 'Invalid numeric parameter.'
            }
            $type = if ($name.StartsWith('N_')) { 'int' } else { 'double' }
            [void]$result.AppendLine("    internal const $type $name = $value;")
        }
    }
    [void]$result.AppendLine('}')
    Write-NewProfileFile $Output ([Text.Encoding]::UTF8.GetBytes($result.ToString()))
}
