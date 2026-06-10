#!/usr/bin/env pwsh
# ─────────────────────────────────────────────────────────────────────────────
# check-keys.ps1 — compare translation keys between .lang files.
#
# Every .lang file must expose exactly the same set of "Section/Key" entries as
# the reference file (en.lang by default). The script reports, for each other
# language, the keys that are MISSING (present in the reference, absent here) and
# the keys that are EXTRA (present here, absent from the reference). The
# [Language] header is ignored because its keys are metadata, not translations.
#
# Usage:
#   pwsh scripts/check-keys.ps1                       # locale/ , reference en
#   pwsh scripts/check-keys.ps1 -LocaleDir locale -RefCode fr   # fr.lang as reference
#
# Exit code: 0 if every file matches the reference, 1 on any mismatch,
#            2 if the reference file is missing.
# ─────────────────────────────────────────────────────────────────────────────
[CmdletBinding()]
param(
    [string]$LocaleDir = (Join-Path $PSScriptRoot '..' 'locale'),
    [string]$RefCode = 'en'
)

$ErrorActionPreference = 'Stop'

# Extract a set of "Section/Key" entries from a .lang file. Skips comments (;),
# blank lines and section headers; ignores the [Language] metadata section.
function Get-LangKeys {
    param([string]$Path)

    $keys = [System.Collections.Generic.SortedSet[string]]::new([System.StringComparer]::Ordinal)
    $section = ''

    foreach ($raw in Get-Content -LiteralPath $Path -Encoding UTF8) {
        $line = $raw.Trim()
        if ($line.Length -eq 0) { continue }
        if ($line[0] -eq ';') { continue }

        if ($line[0] -eq '[' -and $line.EndsWith(']')) {
            $section = $line.Substring(1, $line.Length - 2).Trim()
            continue
        }

        $eq = $line.IndexOf('=')
        if ($eq -lt 0) { continue }

        $key = $line.Substring(0, $eq).Trim()
        if ($section -ne 'Language' -and $key.Length -gt 0) {
            [void]$keys.Add("$section/$key")
        }
    }

    return , $keys
}

$refFile = Join-Path $LocaleDir "$RefCode.lang"
if (-not (Test-Path -LiteralPath $refFile)) {
    Write-Error "reference file not found: $refFile"
    exit 2
}

$refKeys = Get-LangKeys -Path $refFile
Write-Host "Reference: $RefCode.lang ($($refKeys.Count) keys)"
Write-Host ''

$status = 0
$files = Get-ChildItem -LiteralPath $LocaleDir -Filter '*.lang' | Sort-Object Name

foreach ($file in $files) {
    $code = [System.IO.Path]::GetFileNameWithoutExtension($file.Name)
    if ($code -eq $RefCode) { continue }

    $other = Get-LangKeys -Path $file.FullName
    $missing = @($refKeys | Where-Object { -not $other.Contains($_) })
    $extra = @($other | Where-Object { -not $refKeys.Contains($_) })

    if ($missing.Count -eq 0 -and $extra.Count -eq 0) {
        Write-Host "OK   $code.lang - keys match $RefCode.lang"
    }
    else {
        $status = 1
        Write-Host "FAIL $code.lang"
        if ($missing.Count -gt 0) {
            Write-Host "  Missing (in $RefCode, not in ${code}):"
            $missing | ForEach-Object { Write-Host "    - $_" }
        }
        if ($extra.Count -gt 0) {
            Write-Host "  Extra (in $code, not in $RefCode):"
            $extra | ForEach-Object { Write-Host "    + $_" }
        }
    }
}

Write-Host ''
if ($status -eq 0) {
    Write-Host 'All language files are in sync.'
}
else {
    Write-Host 'Some language files are out of sync (see above).'
}
exit $status
