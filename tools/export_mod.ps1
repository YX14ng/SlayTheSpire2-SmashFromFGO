param(
    [Parameter(Mandatory)][string]$GodotPath,
    [Parameter(Mandatory)][string]$ProjectDirectory,
    [Parameter(Mandatory)][string]$AssemblyPath,
    [Parameter(Mandatory)][string]$Destination
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'package_fingerprint.ps1')
$ProjectDirectory = (Get-Item -LiteralPath $ProjectDirectory).FullName
$mod = [IO.Path]::GetFileNameWithoutExtension($AssemblyPath)
$destinationPath = [IO.Path]::GetFullPath($Destination)
$work = Join-Path $destinationPath ('.export-' + [guid]::NewGuid().ToString('N'))
$null = [IO.Directory]::CreateDirectory($work)
try {
    $pack = Join-Path $work "$mod.pck"
    [IO.File]::Copy($AssemblyPath, (Join-Path $work 'dll.tmp'))
    [IO.File]::Copy([IO.Path]::ChangeExtension($AssemblyPath, '.pdb'), (Join-Path $work 'pdb.tmp'))
    [IO.File]::Copy((Join-Path $ProjectDirectory "$mod.json"), (Join-Path $work 'json.tmp'))

    # One editor at a time can import resources and write the export stamp in this project.
    $projectKey = if ($IsWindows) { $ProjectDirectory.ToUpperInvariant() } else { $ProjectDirectory }
    $projectHash = [Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($projectKey))
    $editor = [Threading.Mutex]::new($false, ('FgoEditor-' + [Convert]::ToHexString($projectHash)))
    $stamp = Join-Path $ProjectDirectory "$mod.package.json"
    try {
        try { $null = $editor.WaitOne() } catch [Threading.AbandonedMutexException] { }
        try {
            $assembly = Join-Path $work 'dll.tmp'
            $fingerprint = Get-PackageFingerprint $ProjectDirectory $mod $assembly
            $originalStamp = if ([IO.File]::Exists($stamp)) { ,([IO.File]::ReadAllBytes($stamp)) }
            try {
                [IO.File]::WriteAllText($stamp, $fingerprint)
                & $GodotPath --headless --path $ProjectDirectory --export-pack BasicExport $pack
                if ($LASTEXITCODE -ne 0) { throw "Godot no pudo exportar $mod (salida $LASTEXITCODE)" }
                & (Join-Path $PSScriptRoot 'audit_pck_packages.ps1') -CandidatePath $pack -ProjectDirectory $ProjectDirectory -Mods $mod -AssemblyPath $assembly -ManifestPath (Join-Path $work 'json.tmp') -CheckImportCache
            } finally {
                if ($null -eq $originalStamp) { [IO.File]::Delete($stamp) }
                else { [IO.File]::WriteAllBytes($stamp, $originalStamp) }
            }
        } finally { $editor.ReleaseMutex() }
    } finally { $editor.Dispose() }
    [IO.File]::Move($pack, (Join-Path $work 'pck.tmp'))

    # Serialize promotion for concurrent publishers targeting the same package.
    $lockPath = if ($IsWindows) { $destinationPath.ToUpperInvariant() } else { $destinationPath }
    $lockHash = [Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($lockPath))
    $mutex = [Threading.Mutex]::new($false, ('FgoPublish-' + [Convert]::ToHexString($lockHash)))
    $installed = [Collections.Generic.Stack[string]]::new()
    try {
        try { $null = $mutex.WaitOne() } catch [Threading.AbandonedMutexException] { }
        try {
            foreach ($ext in 'dll', 'pdb', 'pck', 'json') {
                $target = Join-Path $destinationPath "$mod.$ext"
                $source = Join-Path $work "$ext.tmp"
                if ([IO.File]::Exists($target)) {
                    [IO.File]::Replace($source, $target, (Join-Path $work "$ext.bak"))
                } else {
                    [IO.File]::Move($source, $target)
                }
                $installed.Push($ext)
            }
        } catch {
            while ($installed.Count) {
                $ext = $installed.Pop()
                $target = Join-Path $destinationPath "$mod.$ext"
                $backup = Join-Path $work "$ext.bak"
                if ([IO.File]::Exists($backup)) { [IO.File]::Move($backup, $target, $true) }
                else { [IO.File]::Delete($target) }
            }
            throw
        } finally { $mutex.ReleaseMutex() }
    } finally { $mutex.Dispose() }
} finally {
    [IO.Directory]::Delete($work, $true)
}
