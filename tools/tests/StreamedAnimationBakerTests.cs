using AssetStudio;

var checks = 0;
void Check(bool condition, string label)
{
    if (!condition) throw new Exception(label);
    checks++;
}

StreamedClip Fixture()
{
    using var memory = new MemoryStream();
    using var writer = new BinaryWriter(memory);
    writer.Write(float.MinValue); writer.Write(0);
    writer.Write(0f); writer.Write(2);
    // Smoothstep with zero endpoint velocities: -2t^3 + 3t^2, in source seconds.
    writer.Write(0); foreach (var x in new[] { -2f, 3f, 0f, 0f }) writer.Write(x);
    // Sprite selector must stay hidden until the exact next key; no linear fade.
    writer.Write(1); foreach (var x in new[] { 0f, 0f, 0f, 0.001f }) writer.Write(x);
    writer.Write(1f); writer.Write(2);
    for (var index = 0; index < 2; index++)
    {
        writer.Write(index); foreach (var x in new[] { 0f, 0f, 0f, 1f }) writer.Write(x);
    }
    writer.Write(float.MaxValue); writer.Write(0); writer.Flush();
    var bytes = memory.ToArray();
    var data = new uint[bytes.Length / 4]; Buffer.BlockCopy(bytes, 0, data, 0, bytes.Length);
    return new StreamedClip { curveCount = 2, data = data };
}

var stream = Fixture();
var original = stream.data;
var snapshot = original.ToArray();
Check(StreamedAnimationBaker.BakeStream(stream, 1, 30) == 31, "inclusive source samples");
Check(original.SequenceEqual(snapshot), "source buffer unchanged");
var frames = stream.ReadData().Skip(1).SkipLast(1).ToArray();
Check(frames.Length == 31, "readable by the real AssetStudio decoder");
for (var frame = 0; frame <= 30; frame++)
{
    var t = frame / 30f;
    Check(Math.Abs(frames[frame].keyList[0].value - (3 * t * t - 2 * t * t * t)) < 0.000001f,
        $"cubic source motion frame {frame}");
    Check(frames[frame].keyList[1].value == (frame == 30 ? 1f : 0.001f), $"held selector frame {frame}");
}
var baked = stream.data.ToArray();
StreamedAnimationBaker.BakeStream(stream, 1, 30);
Check(stream.data.SequenceEqual(baked), "baking is idempotent at source samples");
foreach (var (stop, fps) in new[] { (1f, 0f), (float.NaN, 30f), (1.01f, 30f) })
{
    var bad = Fixture(); var bytes = bad.data.ToArray(); var failed = false;
    try { StreamedAnimationBaker.BakeStream(bad, stop, fps); }
    catch (InvalidDataException) { failed = true; }
    Check(failed && bytes.SequenceEqual(bad.data), "invalid timing fails before writing");
}
var incomplete = Fixture(); incomplete.curveCount = 3;
var unchanged = incomplete.data.ToArray(); var rejected = false;
try { StreamedAnimationBaker.BakeStream(incomplete, 1, 30); }
catch (InvalidDataException) { rejected = true; }
Check(rejected && unchanged.SequenceEqual(incomplete.data), "missing channels fail before writing");
Console.WriteLine($"PASS {checks} animation sampling checks");
