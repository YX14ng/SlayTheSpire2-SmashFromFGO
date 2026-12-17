# Shared adapter for the existing PowerShell entrypoints. Requires PowerShell 7.
param(
    [string]$Preset = "", [string]$Model = "", [string]$Mode = "list", [string]$Only = "",
    [string]$MegaDot = "", [string]$Output = "", [string]$ExtractedDir = "",
    [string]$BundlesDir = "", [string]$CropFile = "", [string]$DebugClips = "",
    [int]$DebugFrom = 0, [int]$DebugTo = -1, [int]$DebugStep = 5,
    [int]$Timeout = 600, [switch]$ForceRetarget
)
$ErrorActionPreference = "Stop"
try {
    $python = Get-Command python3, python -CommandType Application -ErrorAction SilentlyContinue |
        Select-Object -First 1
    if (-not $python) { throw "Python 3 + Pillow are required." }
    $cliArgs = @((Join-Path $PSScriptRoot "render_fgo.py"), "--mode", $Mode.ToLowerInvariant(),
        "--debug-from", "$DebugFrom", "--debug-to", "$DebugTo", "--debug-step", "$DebugStep",
        "--timeout", "$Timeout")
    $options = @{
        "preset" = $Preset; "model" = $Model; "only" = $Only; "megadot" = $MegaDot;
        "output" = $Output; "extracted-dir" = $ExtractedDir; "bundles-dir" = $BundlesDir;
        "crop-file" = $CropFile; "debug-clips" = $DebugClips
    }
    foreach ($key in $options.Keys) {
        if ($options[$key]) { $cliArgs += @("--$key", $options[$key]) }
    }
    if ($ForceRetarget) { $cliArgs += "--force-retarget" }
    & $python.Source @cliArgs
    exit $LASTEXITCODE
}
catch {
    Write-Error $_ -ErrorAction Continue
    exit 1
}
