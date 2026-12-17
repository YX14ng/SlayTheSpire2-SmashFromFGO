# Portable probe. Frames and logs go to an isolated staging output.
param(
    [Parameter(Mandatory)][string]$ModelId,
    [string[]]$Clips = @("attack_a", "attack_b", "attack_q", "attack_ex", "spell", "damage_01"),
    [int]$From = 0, [int]$To = -1, [int]$Step = 5,
    [ValidateSet("debug", "list", "render")][string]$Mode = "debug",
    [switch]$SkipMeasure, [switch]$ForceRetarget, [string]$Output = "",
    [string]$MegaDot = "", [string]$ExtractedDir = "", [string]$BundlesDir = "",
    [string]$CropFile = "", [int]$Timeout = 600
)
if ($SkipMeasure -and ($Mode -ne "render" -or -not $CropFile)) {
    Write-Error "SkipMeasure requires Mode render and an explicit CropFile."
    exit 2
}
$pass = if ($SkipMeasure) { "save" } else { $Mode }
& (Join-Path $PSScriptRoot "render_cli.ps1") -Model $ModelId -Mode $pass `
    -DebugClips ($Clips -join ',') -DebugFrom $From -DebugTo $To -DebugStep $Step `
    -ForceRetarget:$ForceRetarget -Output $Output -MegaDot $MegaDot `
    -ExtractedDir $ExtractedDir -BundlesDir $BundlesDir -CropFile $CropFile -Timeout $Timeout
exit $LASTEXITCODE
