# Shared audit on Windows/Linux: one source of truth for art exceptions and fallbacks.
param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent),
    [string]$Python = ''
)
$ErrorActionPreference = 'Stop'
if (-not $Python) {
    $candidate = Get-Command python3, python -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if (-not $candidate) { throw 'Python 3 y Pillow son necesarios. Ver tools/py/README.md.' }
    $Python = $candidate.Source
}
& $Python (Join-Path $PSScriptRoot 'py/audit_card_identity.py') --root $Root
exit $LASTEXITCODE
