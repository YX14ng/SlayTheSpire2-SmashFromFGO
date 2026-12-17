# Portable adapter; outputs go to staging. See docs/TOOLCHAIN-LINUX.md.
param(
    [ValidateSet("list", "listdeep", "probe", "check", "render", "measure", "save", "debug")]
    [string]$Mode = "render",
    [string]$Only = "", [string]$MegaDot = "", [string]$Output = "",
    [string]$ExtractedDir = "", [string]$BundlesDir = "", [string]$CropFile = "",
    [string]$DebugClips = "", [int]$DebugFrom = 0, [int]$DebugTo = -1,
    [int]$DebugStep = 5, [int]$Timeout = 600, [switch]$ForceRetarget
)
$PSBoundParameters["Mode"] = $Mode
& (Join-Path $PSScriptRoot "render_cli.ps1") -Preset "artoria" @PSBoundParameters
exit $LASTEXITCODE
