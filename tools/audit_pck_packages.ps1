param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent),
    [string]$StagingPath,
    [string[]]$Mods = @(
        'FGOCore', 'MashShielder', 'MorganBerserker', 'ArtoriaCaster', 'MordredSaber',
        'GilgameshArcher', 'OkitaSaber', 'OberonPretender', 'SiegfriedSaber', 'TiamatBeast',
        'KagetoraLancer', 'ShutenDouji', 'AstolfoRider', 'UOlgaMarieBeast'
    ),
    [string]$CandidatePath,
    [string]$ProjectDirectory,
    [string]$AssemblyPath,
    [string]$ManifestPath,
    [switch]$CheckImportCache
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'package_fingerprint.ps1')
if (-not $Mods.Count) { throw 'Seleccion de mods vacia' }
if ($CandidatePath -and (-not $ProjectDirectory -or $Mods.Count -ne 1)) {
    throw 'CandidatePath requiere ProjectDirectory y un solo mod en Mods'
}
if ($ProjectDirectory -and $Mods.Count -ne 1) { throw 'ProjectDirectory requiere un solo mod' }
if (-not $StagingPath) { $StagingPath = Join-Path $Root 'dist' }

function Read-PckIndex([IO.BinaryReader]$Reader) {
    $stream = $Reader.BaseStream
    if ([Text.Encoding]::ASCII.GetString($Reader.ReadBytes(4)) -cne 'GDPC' -or $Reader.ReadUInt32() -ne 3) {
        throw 'Se esperaba un paquete Godot PCK v3'
    }
    $stream.Position = 20
    $flags = $Reader.ReadUInt32()
    if ($flags -notin @(0, 2)) { throw "Flags de paquete no soportados: $flags" }
    $fileBase = $Reader.ReadUInt64()
    $indexStart = $Reader.ReadUInt64()
    if ($fileBase -lt 104 -or $indexStart -lt $fileBase -or $indexStart -gt $stream.Length - 4) {
        throw 'Directorio o base del PCK fuera de rango'
    }

    $stream.Position = $indexStart
    $count = $Reader.ReadUInt32()
    if ($count -eq 0 -or $count -gt ($stream.Length - $stream.Position) / 44) {
        throw "Cantidad de entradas PCK invalida: $count"
    }
    $entries = [Collections.Generic.Dictionary[string,object]]::new([StringComparer]::Ordinal)
    $utf8 = [Text.UTF8Encoding]::new($false, $true)
    for ($i = 0; $i -lt $count; $i++) {
        $length = $Reader.ReadUInt32()
        if (-not $length -or $length -gt [int]::MaxValue -or $length -gt $stream.Length - $stream.Position - 36) {
            throw "Ruta truncada en la entrada $i"
        }
        $path = $utf8.GetString($Reader.ReadBytes([int]$length)).TrimEnd([char]0)
        if (-not $path -or $path -match '(^/|/$|//|\\|:|\x00|(^|/)\.{1,2}(/|$))') { throw "Ruta invalida: $path" }
        if ($entries.ContainsKey($path)) { throw "Ruta duplicada: $path" }
        if ($path -match '\.(dll|cs|csproj)$') { throw "Codigo .NET dentro del PCK: $path" }
        $offset = $Reader.ReadUInt64()
        $size = $Reader.ReadUInt64()
        $digest = [Convert]::ToHexString($Reader.ReadBytes(16))
        $flags = $Reader.ReadUInt32()
        if ($flags -ne 0) { throw "Flags de entrada no soportados en ${path}: $flags" }
        $dataLength = $indexStart - $fileBase
        if ($offset -gt $dataLength -or $size -gt $dataLength - $offset) {
            throw "Contenido fuera del area de datos: $path"
        }
        $entries.Add($path, [pscustomobject]@{
            Path = $path; Position = [int64]($fileBase + $offset); Size = [int64]$size; MD5 = $digest
        })
    }
    if ($stream.Position -ne $stream.Length) { throw 'Datos sobrantes al final del directorio PCK' }
    return $entries
}

function Test-PckDigests([IO.Stream]$Stream, $Entries) {
    $buffer = [byte[]]::new(256KB)
    $md5 = [Security.Cryptography.IncrementalHash]::CreateHash([Security.Cryptography.HashAlgorithmName]::MD5)
    try {
        [long]$previousEnd = 0
        foreach ($entry in ($Entries.Values | Sort-Object Position)) {
            if ($entry.Size -gt 0 -and $entry.Position -lt $previousEnd) { throw "Contenido solapado: $($entry.Path)" }
            $Stream.Position = $entry.Position
            $remaining = $entry.Size
            while ($remaining -gt 0) {
                $read = $Stream.Read($buffer, 0, [int][Math]::Min([long]$buffer.Length, [long]$remaining))
                if (-not $read) { throw "Contenido truncado: $($entry.Path)" }
                $md5.AppendData($buffer, 0, $read)
                $remaining -= $read
            }
            if ([Convert]::ToHexString($md5.GetHashAndReset()) -cne $entry.MD5) {
                throw "MD5 distinto del indice: $($entry.Path)"
            }
            $previousEnd = [Math]::Max([long]$previousEnd, [long]$Stream.Position)
        }
    }
    finally { $md5.Dispose() }
}

function Read-PckBytes([IO.BinaryReader]$Reader, $Entries, [string]$Name) {
    if (-not $Entries.ContainsKey($Name)) { throw "Falta en el PCK: $Name" }
    $entry = $Entries[$Name]
    if ($entry.Size -gt [int]::MaxValue) { throw "Archivo de metadatos demasiado grande: $Name" }
    $Reader.BaseStream.Position = $entry.Position
    return ,$Reader.ReadBytes([int]$entry.Size)
}

function Assert-SourceBytes([IO.BinaryReader]$Reader, $Entries, [string]$Name, [string]$Source) {
    $bytes = Read-PckBytes $Reader $Entries $Name
    $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
    if ($hash -cne (Get-FileHash -LiteralPath $Source -Algorithm SHA256).Hash) {
        throw "$Name difiere de $Source"
    }
}

function Test-ModResources([IO.BinaryReader]$Reader, $Entries, [string]$Project, [string]$Mod) {
    $projectData = Read-PckBytes $Reader $Entries 'project.binary'
    if ($projectData.Length -lt 8 -or [Text.Encoding]::ASCII.GetString($projectData, 0, 4) -cne 'ECFG') {
        throw 'project.binary no contiene la configuracion exportada de Godot'
    }
    Assert-SourceBytes $Reader $Entries "$Mod.json" (Join-Path $Project "$Mod.json")
    $exportCaches = @{}

    foreach ($name in $Entries.Keys) {
        if ($name.StartsWith("$Mod/localization/", [StringComparison]::Ordinal) -and
            -not [IO.File]::Exists((Join-Path $Project $name))) { throw "Localizacion retirada en el PCK: $name" }
        if ($name -cnotmatch '\.(remap|import)$') { continue }
        $mapping = [Text.Encoding]::UTF8.GetString((Read-PckBytes $Reader $Entries $name))
        $targets = [regex]::Matches($mapping, '(?m)^path(?:\.[^=\s]+)?\s*=\s*"res://([^"\r\n]+)"')
        if (-not $targets.Count) { throw "Recurso exportado sin destino: $name" }
        foreach ($match in $targets) {
            $target = $match.Groups[1].Value
            if (-not $Entries.ContainsKey($target) -or -not $Entries[$target].Size) {
                throw "Destino ausente para ${name}: $target"
            }
            if (-not $CheckImportCache) { continue }
            if ($target.StartsWith('.godot/imported/')) {
                $source = $name.Substring(0, $name.Length - '.import'.Length)
                $pathBytes = [Text.Encoding]::UTF8.GetBytes("res://$source")
                $key = [Convert]::ToHexString([Security.Cryptography.MD5]::HashData($pathBytes)).ToLowerInvariant()
                $record = Join-Path $Project ('.godot/imported/' + [IO.Path]::GetFileName($source) + "-$key.md5")
                $sourceMd5 = (Get-FileHash -LiteralPath (Join-Path $Project $source) -Algorithm MD5).Hash
                if ([IO.File]::ReadAllText($record) -notmatch "(?m)^source_md5=`"$sourceMd5`"\s*$") {
                    throw "Godot importo una revision anterior de $source"
                }
            } elseif ($target.StartsWith('.godot/exported/')) {
                $source = $name.Substring(0, $name.Length - '.remap'.Length)
                $directory = [IO.Path]::GetDirectoryName((Join-Path $Project $target))
                if (-not $exportCaches.ContainsKey($directory)) {
                    $records = @{}
                    foreach ($line in [IO.File]::ReadLines((Join-Path $directory 'file_cache'))) {
                        $parts = $line -split '::', 4
                        if ($parts.Count -eq 4) { $records[$parts[0]] = $parts[1] }
                    }
                    $exportCaches[$directory] = $records
                }
                $sourceMd5 = (Get-FileHash -LiteralPath (Join-Path $Project $source) -Algorithm MD5).Hash
                if ($sourceMd5 -ne $exportCaches[$directory]["res://$source"]) {
                    throw "Godot convirtio una revision anterior de $source"
                }
            } else { continue }
            $convertedMd5 = (Get-FileHash -LiteralPath (Join-Path $Project $target) -Algorithm MD5).Hash
            if ($convertedMd5 -cne $Entries[$target].MD5) { throw "La conversion empaquetada difiere de $target" }
        }
    }

    $assetRoot = Join-Path $Project $Mod
    foreach ($file in [IO.Directory]::EnumerateFiles($assetRoot, '*', [IO.SearchOption]::AllDirectories)) {
        $name = [IO.Path]::GetRelativePath($Project, $file).Replace('\', '/')
        # Godot writes editor UIDs and import settings next to the actual resource.
        if ($name -cmatch '\.(uid|import)$') { continue }
        if ($Entries.ContainsKey($name)) {
            # Direct files (videos, JSON, icons) are shipped verbatim. The entry digest
            # has already been checked against its payload, including for large videos.
            if ((Get-FileHash -LiteralPath $file -Algorithm MD5).Hash -cne $Entries[$name].MD5) {
                throw "$name difiere de $file"
            }
        } elseif ($name.StartsWith("$Mod/localization/", [StringComparison]::Ordinal) -or
            -not ($Entries.ContainsKey("$name.remap") -or $Entries.ContainsKey("$name.import"))) {
            throw "Falta recurso fuente en el PCK: $name"
        }
    }

    if ($Mod -eq 'FGOCore') {
        foreach ($language in @('eng', 'esp', 'zhs', 'kor', 'rus')) {
            $name = "FGOCore/localization/$language/events.json"
            $matchesInPack = @($Entries.Keys | Where-Object { $_.EndsWith($name, [StringComparison]::OrdinalIgnoreCase) })
            if ($matchesInPack.Count -ne 1) { throw "Se esperaba exactamente un $name" }
            $events = [Text.Encoding]::UTF8.GetString((Read-PckBytes $Reader $Entries $name)) | ConvertFrom-Json -AsHashtable
            $prefix = 'COLORFUL_PHILOSOPHERS.pages.INITIAL.options.'
            if (-not ($events.Keys | Where-Object { $_.StartsWith($prefix, [StringComparison]::Ordinal) } | Select-Object -First 1)) {
                throw "Faltan opciones de Colorful Philosophers en $name"
            }
        }
    }
}

foreach ($mod in $Mods) {
    $project = $ProjectDirectory
    if (-not $project) {
        $folder = if ($mod -eq 'TiamatBeast') { 'Tiamat' } else { $mod }
        $project = Join-Path $Root $folder
    }
    $project = (Get-Item -LiteralPath $project).FullName
    $pckPath = $CandidatePath
    if (-not $pckPath) {
        $stage = Join-Path $StagingPath $mod
        foreach ($filename in @("$mod.dll", "$mod.json", "$mod.pck")) {
            if (-not [IO.File]::Exists((Join-Path $stage $filename))) { throw "Falta artefacto en ${stage}: $filename" }
        }
        $pckPath = Join-Path $stage "$mod.pck"
    }
    $dll = if ($AssemblyPath) { $AssemblyPath } else { Join-Path (Split-Path $pckPath -Parent) "$mod.dll" }
    $externalManifest = if ($ManifestPath) { $ManifestPath } elseif (-not $CandidatePath) { Join-Path $stage "$mod.json" }

    $stream = [IO.File]::OpenRead((Get-Item -LiteralPath $pckPath).FullName)
    $reader = [IO.BinaryReader]::new($stream)
    try {
        $entries = Read-PckIndex $reader
        Test-PckDigests $stream $entries
        Test-ModResources $reader $entries $project $mod
        $actual = [Text.Encoding]::UTF8.GetString((Read-PckBytes $reader $entries "$mod.package.json"))
        if ($actual -cne (Get-PackageFingerprint $project $mod $dll)) {
            throw "La DLL o los recursos fuente de $mod difieren de los usados al exportar el PCK"
        }
        if ($externalManifest) { Assert-SourceBytes $reader $entries "$mod.json" $externalManifest }
        $manifest = [Text.Encoding]::UTF8.GetString((Read-PckBytes $reader $entries "$mod.json")) | ConvertFrom-Json
        Write-Host "$mod $($manifest.version): OK ($($entries.Count) archivos)"
    }
    finally { $reader.Dispose() }
}
Write-Host "Paquetes PCK: OK ($($Mods.Count) mods)"
