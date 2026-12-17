param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent),
    [ValidateSet('all', 'main', 'beta')]
    [string]$Branch = 'all'
)

$ErrorActionPreference = 'Stop'
$Root = [IO.Path]::GetFullPath($Root)
$failures = New-Object 'System.Collections.Generic.List[string]'
$checks = 0

function Add-Failure([string]$Message) {
    $script:failures.Add($Message)
}

function Read-Utf8([string]$Path) {
    [IO.File]::ReadAllText($Path, [Text.Encoding]::UTF8)
}

function Assert-Token([string]$Text, [string]$Token, [string]$Context) {
    $script:checks++
    if (-not $Text.Contains($Token)) {
        Add-Failure "${Context}: falta el contrato '$Token'"
    }
}

function Get-SourceFiles([string]$Folder) {
    Get-ChildItem -LiteralPath $Folder -Recurse -Filter '*.cs' -File |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' }
}

function Convert-ToSlug([string]$Name) {
    # Coincide con StringHelper.Slugify para los nombres PascalCase de estos modelos.
    ([regex]::Replace($Name.Trim(), '([a-z0-9])([A-Z])', '$1_$2')).ToUpperInvariant()
}

$characters = @(
    @{ Folder = 'MashShielder'; Assembly = 'MashShielder'; Pool = 'MashShielderCardPool' },
    @{ Folder = 'MorganBerserker'; Assembly = 'MorganBerserker'; Pool = 'MorganCardPool' },
    @{ Folder = 'ArtoriaCaster'; Assembly = 'ArtoriaCaster'; Pool = 'ArtoriaCardPool' },
    @{ Folder = 'MordredSaber'; Assembly = 'MordredSaber'; Pool = 'MordredCardPool' },
    @{ Folder = 'GilgameshArcher'; Assembly = 'GilgameshArcher'; Pool = 'GilgameshCardPool' },
    @{ Folder = 'OkitaSaber'; Assembly = 'OkitaSaber'; Pool = 'OkitaCardPool' },
    @{ Folder = 'OberonPretender'; Assembly = 'OberonPretender'; Pool = 'OberonCardPool' },
    @{ Folder = 'SiegfriedSaber'; Assembly = 'SiegfriedSaber'; Pool = 'SiegfriedCardPool' },
    @{ Folder = 'Tiamat'; Assembly = 'TiamatBeast'; Pool = 'TiamatCardPool' },
    @{ Folder = 'KagetoraLancer'; Assembly = 'KagetoraLancer'; Pool = 'KagetoraCardPool' },
    @{ Folder = 'ShutenDouji'; Assembly = 'ShutenDouji'; Pool = 'ShutenCardPool' },
    @{ Folder = 'AstolfoRider'; Assembly = 'AstolfoRider'; Pool = 'AstolfoCardPool' },
    @{ Folder = 'UOlgaMarieBeast'; Assembly = 'UOlgaMarieBeast'; Pool = 'OlgaCardPool' }
)

$requiredCharacterTokens = @(
    'CardTag.Strike',
    'CardTag.Defend',
    'CardRarity.Common',
    'CardRarity.Uncommon',
    'CardRarity.Rare',
    'CardType.Attack',
    'CardType.Skill',
    'CardType.Power',
    'ITranscendenceCard',
    'GetTranscendenceTransformedCard',
    'GetUpgradeReplacement',
    'RegisterCharacterMod<',
    'CreateCustomVisuals',
    'NodeFactory<NCreatureVisuals>.CreateFromScene',
    'IModColorfulPhilosophersCardPool'
)

$colorfulKeys = New-Object 'System.Collections.Generic.List[string]'
foreach ($character in $characters) {
    $folder = Join-Path $Root $character.Folder
    $project = Join-Path $folder "$($character.Assembly).csproj"
    $manifest = Join-Path $folder "$($character.Assembly).json"
    $script:checks += 2
    if (-not (Test-Path -LiteralPath $project -PathType Leaf)) {
        Add-Failure "$($character.Assembly): falta el proyecto $project"
        continue
    }
    if (-not (Test-Path -LiteralPath $manifest -PathType Leaf)) {
        Add-Failure "$($character.Assembly): falta el manifest $manifest"
        continue
    }

    try {
        $manifestJson = Read-Utf8 $manifest | ConvertFrom-Json
        $dependencyIds = @($manifestJson.dependencies | ForEach-Object { $_.id })
        foreach ($dependency in @('STS2-RitsuLib', 'FGOCore')) {
            $script:checks++
            if ($dependencyIds -notcontains $dependency) {
                Add-Failure "$($character.Assembly): el manifest no declara $dependency"
            }
        }
    } catch {
        Add-Failure "$($character.Assembly): manifest JSON invalido: $($_.Exception.Message)"
    }

    $sourceFiles = @(Get-SourceFiles $folder)
    $source = ($sourceFiles | ForEach-Object { Read-Utf8 $_.FullName }) -join "`n"
    foreach ($token in $requiredCharacterTokens) {
        Assert-Token $source $token $character.Assembly
    }

    $poolMatches = @($sourceFiles | Where-Object {
        (Read-Utf8 $_.FullName) -match "class\s+$([regex]::Escape($character.Pool))\b"
    })
    $script:checks++
    if ($poolMatches.Count -ne 1) {
        Add-Failure "$($character.Assembly): se esperaban 1 definicion de $($character.Pool), hay $($poolMatches.Count)"
    }

    $poolEntry = "$($character.Assembly.ToUpperInvariant())-$(Convert-ToSlug $character.Pool)"
    $energyColorName = '{0}{1}{2}' -f 'CARD_POOL', [char]0x2234, $poolEntry
    $colorfulKeys.Add("COLORFUL_PHILOSOPHERS.pages.INITIAL.options.$energyColorName.title")
    $colorfulKeys.Add("COLORFUL_PHILOSOPHERS.pages.INITIAL.options.$energyColorName.description")

    # Command names are proper terms in every language. Compare actual titles to English so
    # names such as "Buster Command" retain their localized qualifier, but never lose Buster.
    $locRoot = Join-Path $folder "$($character.Assembly)/localization"
    $englishCards = Read-Utf8 (Join-Path $locRoot 'eng/cards.json') | ConvertFrom-Json -AsHashtable
    $dupeIds = @([regex]::Matches($source, '"([A-Z][A-Z0-9_]*_DUPE)"') |
        ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)
    foreach ($language in @('eng', 'esp', 'zhs', 'kor', 'rus')) {
        $cardsPath = Join-Path $locRoot "$language/cards.json"
        $cards = Read-Utf8 $cardsPath | ConvertFrom-Json -AsHashtable
        foreach ($key in $englishCards.Keys | Where-Object { $_.EndsWith('.title') }) {
            foreach ($term in [regex]::Matches($englishCards[$key], '\b(Buster|Arts|Quick)\b')) {
                $script:checks++
                if (-not $cards.ContainsKey($key) -or -not $cards[$key].Contains($term.Value)) {
                    Add-Failure "${cardsPath}: '$key' debe conservar '$($term.Value)'"
                }
            }
        }

        # BaseLib parses attack controls as enum values. The game resolves a .next
        # label for each speaker line that has another line in the same conversation.
        $ancientsPath = Join-Path $locRoot "$language/ancients.json"
        $ancients = Read-Utf8 $ancientsPath | ConvertFrom-Json -AsHashtable
        foreach ($key in $ancients.Keys | Where-Object { $_.StartsWith('THE_ARCHITECT.talk.') }) {
            if ($key -match '\.(?:\d+)-(?:startattack|endattack|attack)$') {
                $script:checks++
                if ($ancients[$key] -notin @('None', 'Player', 'Architect', 'Both')) {
                    Add-Failure "${ancientsPath}: '$key' debe identificar quién ataca"
                }
            }
            if ($key -match '^(?<dialogue>.+\.\d+-)(?<line>\d+)(?<repeat>r?)\.(ancient|char)$') {
                $prefix = $Matches.dialogue
                $line = [int]$Matches.line
                $repeat = $Matches.repeat
                $next = "$prefix$($line + 1)$repeat"
                if ($ancients.ContainsKey("$next.ancient") -or $ancients.ContainsKey("$next.char")) {
                    $button = "$prefix$line$repeat.next"
                    $script:checks++
                    if ([string]::IsNullOrWhiteSpace($ancients[$button])) {
                        Add-Failure "${ancientsPath}: falta el botón '$button'"
                    }
                }
            }
        }

        # CardRewardAlternative derives OPTION_<id>.name at runtime. Ordinary key parity misses
        # a key absent from ALL languages, as happened with UOLGA_DUPE.
        $rewardTexts = @{}
        foreach ($rewardPath in @(
            (Join-Path $Root "FGOCore/FGOCore/localization/$language/card_reward_ui.json"),
            (Join-Path $locRoot "$language/card_reward_ui.json")
        )) {
            if (Test-Path -LiteralPath $rewardPath) {
                $table = Read-Utf8 $rewardPath | ConvertFrom-Json -AsHashtable
                foreach ($key in $table.Keys) { $rewardTexts[$key] = $table[$key] }
            }
        }
        foreach ($optionId in $dupeIds) {
            $key = "OPTION_$optionId.name"
            $script:checks++
            if (-not $rewardTexts.ContainsKey($key) -or [string]::IsNullOrWhiteSpace($rewardTexts[$key])) {
                Add-Failure "$($character.Assembly)/${language}: falta card_reward_ui.$key"
            }
        }
    }
}

$coreRoot = Join-Path $Root 'FGOCore'
$coreSource = (@(Get-SourceFiles $coreRoot) | ForEach-Object { Read-Utf8 $_.FullName }) -join "`n"
$coreContracts = @(
    'RegisterTouchOfOrobasRefinementMapping',
    'RegisterArchaicToothTranscendenceMapping',
    'PreparedOrobasUpgradeCompatibility',
    'FgoRelicReplacementStateCompatibility',
    'SeaGlassCompatibility',
    'RunHistorySfxCompatibility',
    'FgoRitsuIntegration',
    'FgoSecondaryResources',
    'FGO_CORE_SECONDARY_RESOURCE_NP_CHARGE',
    'FGO_CORE_SECONDARY_RESOURCE_CRIT_STARS',
    'CreatureCmdCompatibility',
    'IFgoDamageHooks',
    'ReleaseCombatFrames(NCombatRoom exitingRoom)',
    'Cache.Clear()',
    'HarmonyPatch(typeof(NCombatRoom), nameof(NCombatRoom._ExitTree))'
)
foreach ($token in $coreContracts) {
    Assert-Token $coreSource $token 'FGOCore'
}

$formVisuals = Read-Utf8 (Join-Path $coreRoot 'FGOCoreCode/Forms/FormVisuals.cs')
Assert-Token $formVisuals 'ResourceLoader.LoadThreadedRequest(' 'FGOCore/FormVisuals'
$script:checks++
if ($formVisuals -match '\b(?:ResourceLoader|GD)\.Load\s*(?:<[^>]+>)?\s*\(') {
    Add-Failure 'FGOCore: FormVisuals intenta cargar frames sincrónicamente'
}

$script:checks++
if ($formVisuals.Contains('includeAlternates') -or $formVisuals.Contains('ResolveGroup(')) {
    Add-Failure 'FGOCore: FormVisuals volvió a incluir precarga de formas alternativas'
}

$lindenLeafPath = Join-Path $Root 'SiegfriedSaber\SiegfriedSaberCode\Relics\LindenLeaf.cs'
$lindenLeafSource = Read-Utf8 $lindenLeafPath
foreach ($token in @(
    '[SavedProperty]',
    'public int StartingScales',
    'StartingScales < MaximumStartingScales',
    'result.UnblockedDamage >= 1',
    'LindenLeafReplacementStatePatch'
)) {
    Assert-Token $lindenLeafSource $token 'Siegfried/LindenLeaf'
}

# Colorful Philosophers creates localization keys from EnergyColorName. The keys live in FGOCore
# so every FGO pool receives all five languages without duplicating them in twelve PCKs.
foreach ($language in @('eng', 'esp', 'zhs', 'kor', 'rus')) {
    $commandCardsPath = Join-Path $Root "FGOCore/FGOCore/localization/$language/cards.json"
    $commandCards = Read-Utf8 $commandCardsPath | ConvertFrom-Json -AsHashtable
    foreach ($term in @('Buster', 'Arts', 'Quick')) {
        $key = "FGOCORE-COMMAND_TYPE_$($term.ToUpperInvariant())"
        $script:checks++
        if (-not $commandCards.ContainsKey($key) -or -not $commandCards[$key].Contains($term)) {
            Add-Failure "${commandCardsPath}: '$key' debe conservar '$term'"
        }
    }
    $eventsPath = Join-Path $Root "FGOCore\FGOCore\localization\$language\events.json"
    $script:checks++
    if (-not (Test-Path -LiteralPath $eventsPath -PathType Leaf)) {
        Add-Failure "FGOCore/${language}: falta events.json"
        continue
    }
    try {
        $events = Read-Utf8 $eventsPath | ConvertFrom-Json
        $names = @($events.PSObject.Properties | ForEach-Object { $_.Name })
        foreach ($key in $colorfulKeys) {
            $script:checks++
            if ($names -notcontains $key) {
                Add-Failure "FGOCore/$language/events.json: falta '$key'"
            }
        }
    } catch {
        Add-Failure "FGOCore/$language/events.json: JSON invalido: $($_.Exception.Message)"
    }
}

# These are the vanilla consumers whose closed assumptions have caused crashes, missing choices,
# empty rewards or silent UI for custom characters. If Mega Crit changes one, stop the matrix and
# force a fresh review of the corresponding compatibility layer.
[xml]$compatibility = Get-Content -Raw -LiteralPath (Join-Path $Root 'Sts2Compatibility.props')
$vanillaBranches = @(if ($Branch -eq 'all') { 'main'; 'beta' } else { $Branch })
$vanillaRoots = @($vanillaBranches | ForEach-Object {
    $versionProperty = if ($_ -eq 'main') { 'MainSts2Version' } else { 'BetaSts2Version' }
    $version = [string]$compatibility.Project.PropertyGroup.$versionProperty
    @{ Name = "$($_.ToUpperInvariant()) $version"; Path = (Join-Path $Root ".compat/decompiled-$_-$version") }
})
$vanillaContracts = @(
    @{ File = 'LargeCapsule.cs'; Tokens = @('CardTag.Strike', 'CardTag.Defend', '.First(') },
    @{ File = 'DustyTome.cs'; Tokens = @('CardRarity.Ancient', 'NextItem(items)') },
    @{ File = 'SeaGlass.cs'; Tokens = @('Character.CardPool', 'CardRarity.Common', 'CardRarity.Uncommon', 'CardRarity.Rare') },
    @{ File = 'TouchOfOrobas.cs'; Tokens = @('_upgradedRelic', 'ModelDb.Relic<Circlet>()') },
    @{ File = 'ArchaicTooth.cs'; Tokens = @('TranscendenceUpgrades', 'GetTranscendenceTransformedCard') },
    @{ File = 'YummyCookie.cs'; Tokens = @('ModelDb.AllCharacters', 'characterModel is Defect') },
    @{ File = 'ColorfulPhilosophers.cs'; Tokens = @('CardPoolColorOrder', 'EnergyColorName.ToUpperInvariant()') },
    @{ File = 'NMapPointHistoryEntry.cs'; Tokens = @('GetSmallHitSfx', 'GetBigHitSfx', 'return new List<string>()') }
)
foreach ($runtime in $vanillaRoots) {
    $script:checks++
    if (-not (Test-Path -LiteralPath $runtime.Path -PathType Container)) {
        Add-Failure "$($runtime.Name): falta el decompilado $($runtime.Path)"
        continue
    }
    foreach ($contract in $vanillaContracts) {
        $matches = @(Get-ChildItem -LiteralPath $runtime.Path -Recurse -Filter $contract.File -File)
        $script:checks++
        if ($matches.Count -ne 1) {
            Add-Failure "$($runtime.Name): se esperaba 1 $($contract.File), hay $($matches.Count)"
            continue
        }
        $text = Read-Utf8 $matches[0].FullName
        foreach ($token in $contract.Tokens) {
            Assert-Token $text $token "$($runtime.Name)/$($contract.File)"
        }
    }
}

# A new literal/reflection call bypasses compile-time checking. It must be placed in an audited
# compatibility file and covered by the runtime probe before it is allowed into the matrix.
$reflectionAllowList = @(
    'FGOCore\FGOCoreCode\Compatibility\HpLossCompatibility.cs',
    'FGOCore\FGOCoreCode\Compatibility\CreatureCmdCompatibility.cs',
    # compatibility_probe initializes these cached adapters against every selected runtime.
    'FGOCore\FGOCoreCode\Compatibility\VfxCmdCompatibility.cs',
    'FGOCore\FGOCoreCode\Compatibility\RunRulesCompatibility.cs',
    'FGOCore\FGOCoreCode\Compatibility\OrobasStarterUpgradeCompatibility.cs',
    'FGOCore\FGOCoreCode\SceneFactoryHardening.cs',
    'FGOCore\FGOCoreCode\CardRewardHardening.cs',
    'FGOCore\FGOCoreCode\MerchantCardTypeHardening.cs',
    'FGOCore\FGOCoreCode\Memes\ColorlessNpGating.cs',
    'FGOCore\FGOCoreCode\Memes\InsufficientQp.cs',
    'MashShielder\MashShielderCode\Powers\CoverDamage.cs',
    # compatibility_probe initializes OlgaChoicePreview on each runtime to bind ModifyDamage.
    'UOlgaMarieBeast\UOlgaMarieBeastCode\Cards\Special\ChoiceCards.cs',
    # compatibility_probe binds the full optional ABI when FGO_CARD_UPGRADER_DLL is supplied.
    'UOlgaMarieBeast\UOlgaMarieBeastCode\Compatibility\CardUpgraderCompatibility.cs'
)
$allSourceFiles = @(
    Get-SourceFiles $coreRoot
    foreach ($character in $characters) { Get-SourceFiles (Join-Path $Root $character.Folder) }
)
$reflectionPattern = 'AccessTools\.(Field|Method|Property)|typeof\s*\([^)]*\)\s*\.\s*Get(Field|Method|Property|Constructor)\s*\('
foreach ($file in $allSourceFiles) {
    # Normalizado a '\' para que la allowlist (escrita con backslashes) matchee también en Linux.
    $relative = $file.FullName.Substring($Root.Length).TrimStart('\', '/').Replace('/', '\')
    $lines = [IO.File]::ReadAllLines($file.FullName, [Text.Encoding]::UTF8)
    foreach ($line in $lines) {
        $code = ($line -replace '//.*$', '').Trim()
        if ($code -match $reflectionPattern) {
            $script:checks++
            if ($reflectionAllowList -notcontains $relative) {
                Add-Failure "${relative}: reflexion no inventariada; agregue una comprobacion al compatibility_probe"
            }
        }
        if ($code -match '\bAttackCommand\.FromCard\s*\(' -and
            $relative -ne 'FGOCore\FGOCoreCode\Compatibility\CreatureCmdCompatibility.cs') {
            Add-Failure "${relative}: llamada directa a AttackCommand.FromCard; use CreatureCmdCompatibility"
        }
        if ($code -match '\bResourceLoader\.Load\s*<') {
            Add-Failure "${relative}: carga sincronica de recurso detectada; use la ruta endurecida/asincronica"
        }
    }
}

if ($failures.Count -gt 0) {
    Write-Host "Auditoria de contratos vanilla: $($failures.Count) fallo(s)" -ForegroundColor Red
    foreach ($failure in $failures) { Write-Host "  - $failure" -ForegroundColor Red }
    exit 1
}

Write-Host "Auditoria de contratos vanilla OK: $checks comprobaciones, $($characters.Count) personajes, $($vanillaRoots.Count) runtimes"
