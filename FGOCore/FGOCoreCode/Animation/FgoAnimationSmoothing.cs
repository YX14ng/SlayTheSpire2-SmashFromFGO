using System;
using FGOCore.FGOCoreCode.Visuals;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace FGOCore.FGOCoreCode.Animation;

/// <summary>
/// Suaviza la presentacion de los sprites FGO sin cambiar la velocidad ni la duracion de las
/// animaciones que gobiernan el combate. Mantiene una copia muy tenue del fotograma anterior y
/// aplica una interpolacion subpixel al movimiento de reposo/accion; asi se reduce el parpadeo
/// propio de una secuencia raster sin retrasar comandos, VFX o cambios de forma.
/// </summary>
internal static class FgoAnimationSmoothing
{
    // Kill-switch de sesión: en el build NATIVO Linux del juego, toda llamada engine→script sobre
    // un Node C# instanciado con `new` desde un assembly de mod (sin node factory registrada, a
    // diferencia de las clases del juego que BaseLib registra) tira "ArgumentException: Undefined
    // resource string ID:0x80070057" — no solo set_name: también el AddChild inicial y el teardown
    // de sala (RemoveChildSafely), donde el spam coincide con crashes reportados en transiciones
    // (gist de ArgoDevilian 2026-08-09, 96 errores, todos FgoSpriteMotion). Si el _Ready del primer
    // nodo no llegó a correr, el bridge está roto acá: se retira ese nodo y no se vuelve a intentar.
    private static bool _bridgeBroken;

    // El canario SOLO es concluyente con el sprite ya en árbol (ahí _Ready corre sincrónicamente
    // dentro del AddChild). Eso pasa únicamente en el postfix de NCreatureVisuals._Ready; los
    // call-sites de hoguera y tienda (SceneFactoryHardening) trabajan sobre un nodo huérfano que el
    // juego mete al árbol recién después, con _Ready diferido. Ahí no agregamos nada hasta que el
    // combate haya confirmado el bridge: en Linux nativo el propio AddChild ya spamea la
    // ArgumentException y ensucia el teardown de sala, y continuar un save adentro de una tienda
    // entra a ese call-site sin ningún combate previo en la sesión.
    private static bool _bridgeVerified;

    private static readonly string[] ResourcePrefixes =
    [
        "res://MashShielder/",
        "res://MorganBerserker/",
        "res://ArtoriaCaster/",
        "res://MordredSaber/",
        "res://GilgameshArcher/",
        "res://OkitaSaber/",
        "res://OberonPretender/",
        "res://SiegfriedSaber/",
        "res://TiamatBeast/",
        "res://KagetoraLancer/",
        "res://ShutenDouji/",
        "res://AstolfoRider/",
        "res://UOlgaMarieBeast/",
    ];

    internal static T Prepare<T>(T root) where T : Node
    {
        if (_bridgeBroken) return root;
        var profile = FgoVisualQuality.GetAnimationProfile();
        if (!profile.Enabled) return root;
        if (root.FindChild("Sprite", recursive: true, owned: false) is not AnimatedSprite2D sprite
            || sprite.SpriteFrames is not { } frames
            || !IsFgoResource(frames.ResourcePath)
            || HasMotionController(sprite))
        {
            return root;
        }

        // NUNCA setear Name acá: set_name sobre un nodo con script C# propaga
        // NOTIFICATION_PATH_RENAMED al bridge nativo→managed, que en el runtime Linux recortado
        // del juego (MegaDot 4.5.1.m.12) tira "ArgumentException: Undefined resource string
        // ID:0x80070057" en cada spawn de criatura (~100 por sesión en reportes de jugadores).
        // add_child sin nombre asigna el auto-nombre por vía interna, sin callp al script.
        // Sin sprite en árbol el canario no puede correr; si el bridge todavía no está confirmado,
        // no tocamos el nodo (ver _bridgeVerified).
        var spriteInTree = sprite.IsInsideTree();
        if (!spriteInTree && !_bridgeVerified) return root;

        var motion = new FgoSpriteMotion { Profile = profile };
        sprite.AddChild(motion);
        if (!spriteInTree) return root;
        if (motion.ReadyRan)
        {
            _bridgeVerified = true;
            return root;
        }

        // El RemoveChild+QueueFree del canario todavía genera un par de errores de bridge, pero es
        // el último intento de la sesión.
        _bridgeBroken = true;
        sprite.RemoveChild(motion);
        motion.QueueFree();
        MainFile.Logger.Warn(
            "FgoAnimationSmoothing: el bridge engine→script no puede invocar nodos C# del mod "
            + "en esta instalación (build nativo Linux); suavizado de animación desactivado "
            + "para la sesión. Es solo cosmético, el combate no se ve afectado.");

        return root;
    }

    private static bool HasMotionController(AnimatedSprite2D sprite)
    {
        foreach (var child in sprite.GetChildren())
        {
            if (child is FgoSpriteMotion) return true;
        }

        return false;
    }

    private static bool IsFgoResource(string path)
    {
        foreach (var prefix in ResourcePrefixes)
        {
            if (path.StartsWith(prefix, StringComparison.Ordinal)) return true;
        }

        return false;
    }
}

/// <summary>
/// Capa puramente visual. Trabaja sobre <see cref="AnimatedSprite2D.Offset"/>, que FormVisuals no
/// modifica, por lo que los pivotes X/Y y la escala de cada forma siguen siendo la fuente de verdad.
/// </summary>
internal partial class FgoSpriteMotion : Node2D
{
    private static readonly StringName IdleAnimation = "idle";
    private static readonly StringName AttackAnimation = "attack";
    private static readonly StringName CastAnimation = "cast";
    private static readonly StringName HurtAnimation = "hurt";
    private static readonly StringName DieAnimation = "die";

    internal FgoAnimationProfile Profile { get; init; }

    // Se setea al FINAL de _Ready: si el bridge nativo→managed está roto (o _Ready tira a mitad
    // de camino), queda en false y Prepare desactiva el suavizado para toda la sesión.
    internal bool ReadyRan { get; private set; }

    private AnimatedSprite2D _sprite = null!;
    private StringName _animation = null!;
    private Sprite2D _previousFrame = null!;
    private Texture2D? _lastTexture;
    private Vector2 _baseOffset;
    private Vector2 _motionOffset;
    private Vector2 _lastVisualOffset;
    private float _idleTime;
    private float _blendAlpha;
    private float _blendDecayPerSecond;

    public override void _Ready()
    {
        _sprite = GetParent<AnimatedSprite2D>();
        _baseOffset = _sprite.Offset;
        _lastVisualOffset = _baseOffset;
        _animation = _sprite.Animation;
        _lastTexture = CurrentTexture(_sprite.SpriteFrames, _animation);

        // Sin Name: mismo criterio que el nodo controlador — set_name managed dispara el bridge
        // roto del runtime Linux. Nadie busca este nodo por nombre (sólo el campo _previousFrame).
        _previousFrame = new Sprite2D
        {
            Centered = _sprite.Centered,
            FlipH = _sprite.FlipH,
            FlipV = _sprite.FlipV,
            Offset = _baseOffset,
            ZIndex = -1,
            Visible = false,
        };
        AddChild(_previousFrame);

        _sprite.AnimationChanged += OnAnimationChanged;
        _sprite.FrameChanged += OnFrameChanged;
        _sprite.AnimationFinished += OnAnimationFinished;
        ReadyRan = true;
    }

    public override void _Process(double delta)
    {
        // _sprite queda null si _Ready no llegó a correr (bridge roto en algunas instalaciones).
        if (_sprite?.SpriteFrames is not { } frames || _previousFrame is null) return;

        var seconds = (float)delta;
        var target = TargetMotionOffset(seconds, frames, _animation);
        var response = 1f - Mathf.Exp(-Profile.OffsetResponse * seconds);
        _motionOffset = _motionOffset.Lerp(target, response);
        _lastVisualOffset = _baseOffset + _motionOffset;
        _sprite.Offset = _lastVisualOffset;

        if (_blendAlpha <= 0f || !_previousFrame.Visible) return;
        _blendAlpha = Mathf.MoveToward(_blendAlpha, 0f, seconds * _blendDecayPerSecond);
        _previousFrame.SelfModulate = new Color(1f, 1f, 1f, _blendAlpha);
        if (_blendAlpha <= 0f) _previousFrame.Visible = false;
    }

    private Vector2 TargetMotionOffset(float delta, SpriteFrames frames, StringName animation)
    {
        if (animation == IdleAnimation)
        {
            _idleTime = (_idleTime + delta) % Profile.IdleCycleSeconds;
            var phase = _idleTime / Profile.IdleCycleSeconds * Mathf.Tau;
            // Siempre hacia arriba: los pies nunca atraviesan el plano de suelo.
            return new Vector2(Mathf.Sin(phase * 0.5f) * 0.25f, -(1f + Mathf.Sin(phase)) * 0.75f)
                * Profile.MotionScale;
        }

        var progress = AnimationProgress(frames, animation);
        var ease = Mathf.Sin(progress * Mathf.Pi);
        if (animation == AttackAnimation) return new Vector2(ease * 3.0f, -ease * 0.5f) * Profile.MotionScale;
        if (animation == CastAnimation) return new Vector2(0f, -ease * 2.2f) * Profile.MotionScale;
        if (animation == HurtAnimation) return new Vector2(-ease * 2.0f, 0f) * Profile.MotionScale;
        return Vector2.Zero;
    }

    private float AnimationProgress(SpriteFrames frames, StringName animation)
    {
        var frameCount = frames.GetFrameCount(animation);
        return frameCount <= 1 ? 1f : Mathf.Clamp((float)_sprite.Frame / (frameCount - 1), 0f, 1f);
    }

    private void OnAnimationChanged()
    {
        ShowPreviousFrame(Profile.ActionBlendAlpha);
        _animation = _sprite.Animation;
        _lastTexture = CurrentTexture(_sprite.SpriteFrames, _animation);
        if (_animation == IdleAnimation) _idleTime = 0f;
    }

    private void OnFrameChanged()
    {
        var current = CurrentTexture(_sprite.SpriteFrames, _animation);
        if (_lastTexture is not null && current != _lastTexture)
        {
            ShowPreviousFrame(_animation == IdleAnimation ? Profile.IdleBlendAlpha : Profile.ActionBlendAlpha);
        }
        _lastTexture = current;
    }

    private void OnAnimationFinished()
    {
        if (_animation != DieAnimation && _sprite.SpriteFrames?.HasAnimation(IdleAnimation) == true)
        {
            _sprite.Play(IdleAnimation);
        }
    }

    private void ShowPreviousFrame(float alpha)
    {
        if (_lastTexture is null) return;
        _previousFrame.Texture = _lastTexture;
        _previousFrame.Centered = _sprite.Centered;
        _previousFrame.FlipH = _sprite.FlipH;
        _previousFrame.FlipV = _sprite.FlipV;
        _previousFrame.Offset = _lastVisualOffset;
        _blendAlpha = alpha;
        _blendDecayPerSecond = alpha / Profile.BlendFadeSeconds;
        _previousFrame.SelfModulate = new Color(1f, 1f, 1f, alpha);
        _previousFrame.Visible = true;
    }

    private Texture2D? CurrentTexture(SpriteFrames? frames, StringName animation)
    {
        if (frames is null || !frames.HasAnimation(animation)) return null;
        var count = frames.GetFrameCount(animation);
        return count == 0 ? null : frames.GetFrameTexture(animation, Math.Clamp(_sprite.Frame, 0, count - 1));
    }
}

[HarmonyPatch(typeof(NCreatureVisuals), nameof(NCreatureVisuals._Ready))]
internal static class CreatureAnimationSmoothingPatch
{
    private static void Postfix(NCreatureVisuals __instance)
        => FgoAnimationSmoothing.Prepare(__instance);
}
