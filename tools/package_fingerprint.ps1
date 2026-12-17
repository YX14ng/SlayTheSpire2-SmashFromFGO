# Godot converts scripts, scenes and textures before packing them. Embed the
# identity of the export inputs so a later audit can verify those conversions.
function Get-PackageFingerprint([string]$Project, [string]$Mod, [string]$Assembly) {
    $files = [Collections.Generic.List[string]]::new()
    $assets = Join-Path $Project $Mod
    foreach ($file in [IO.Directory]::EnumerateFiles($assets, '*', [IO.SearchOption]::AllDirectories)) {
        $files.Add([IO.Path]::GetRelativePath($Project, $file).Replace('\', '/'))
    }
    $files.Add('project.godot')
    $files.Add('export_presets.cfg')
    $files.Sort([StringComparer]::Ordinal)
    $hash = [Security.Cryptography.IncrementalHash]::CreateHash([Security.Cryptography.HashAlgorithmName]::SHA256)
    try {
        foreach ($name in $files) {
            $stream = [IO.File]::OpenRead((Join-Path $Project $name))
            try { $digest = [Security.Cryptography.SHA256]::HashData($stream) }
            finally { $stream.Dispose() }
            $hash.AppendData([Text.Encoding]::UTF8.GetBytes($name + [char]0))
            $hash.AppendData($digest)
        }
        [ordered]@{
            sources = [Convert]::ToHexString($hash.GetHashAndReset())
            assembly = (Get-FileHash -LiteralPath $Assembly -Algorithm SHA256).Hash
        } | ConvertTo-Json -Compress
    } finally { $hash.Dispose() }
}
