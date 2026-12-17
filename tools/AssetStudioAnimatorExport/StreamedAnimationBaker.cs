using AssetStudio;

/// <summary>
/// Samples Unity's streamed cubic coefficients before AssetStudio discards their tangents.
/// FBX auto tangents cannot reconstruct independent wrist/shoulder curves from sparse values.
/// Changes only the loaded clip in memory; the source bundle remains untouched.
/// </summary>
internal static class StreamedAnimationBaker
{
    public static int Bake(AnimationClip clip)
    {
        if (clip.m_Legacy)
            throw new NotSupportedException($"Cannot bake legacy clip {clip.m_Name}.");
        var data = clip.m_MuscleClip.m_Clip.data;
        if (data.m_DenseClip.m_CurveCount != 0)
            throw new NotSupportedException($"Mixed/dense clip {clip.m_Name} needs separate validation.");
        return BakeStream(data.m_StreamedClip, clip.m_MuscleClip.m_StopTime, clip.m_SampleRate);
    }

    internal static int BakeStream(StreamedClip stream, float stopTime, float fps)
    {
        if (!float.IsFinite(fps) || fps <= 0 || fps > 120 ||
            !float.IsFinite(stopTime) || stopTime < 0 || stopTime > 120)
            throw new InvalidDataException("Invalid animation sample rate or duration.");
        if (stream.curveCount == 0) return 0;
        var lastFrame = (int)Math.Round(stopTime * fps);
        if (Math.Abs(lastFrame / fps - stopTime) > 0.00001f)
            throw new InvalidDataException("The clip must end on a source frame boundary.");

        // The first and last frames are initialization/end sentinels, not curve intervals.
        var frames = stream.ReadData();
        var channels = frames.Skip(1).SkipLast(1)
            .SelectMany(frame => frame.keyList.Select(key => (frame.time, key)))
            .GroupBy(row => row.key.index)
            .ToDictionary(group => group.Key, group => group.OrderBy(row => row.time).ToArray());
        if (channels.Count != stream.curveCount ||
            channels.Keys.Any(index => index < 0 || index >= stream.curveCount) ||
            channels.Values.Any(rows => Math.Abs(rows[0].time) > 0.000001f ||
                rows.Any(row => !float.IsFinite(row.time) || row.key.coeff.Length != 4 ||
                    row.key.coeff.Any(value => !float.IsFinite(value)))))
            throw new InvalidDataException("Incomplete or invalid streamed animation channels.");

        float Evaluate(int index, float time)
        {
            var rows = channels[index];
            var at = Array.FindLastIndex(rows, row => row.time <= time + 0.000001f);
            var row = rows[Math.Max(0, at)];
            if (at == rows.Length - 1 || Math.Abs(time - row.time) < 0.000001f)
                return row.key.value;
            var dt = time - row.time;
            var c = row.key.coeff;
            // Coefficients are relative to the preceding key, in seconds. Zero slopes
            // represent held/stepped values, including the hidden sprite selectors.
            return ((c[0] * dt + c[1]) * dt + c[2]) * dt + c[3];
        }

        using var memory = new MemoryStream();
        using var writer = new BinaryWriter(memory);
        writer.Write(float.NegativeInfinity);
        writer.Write(0);
        for (var frame = 0; frame <= lastFrame; frame++)
        {
            var time = frame / fps;
            writer.Write(time);
            writer.Write(checked((int)stream.curveCount));
            for (var index = 0; index < stream.curveCount; index++)
            {
                var value = Evaluate(index, time);
                if (!float.IsFinite(value))
                    throw new InvalidDataException($"Non-finite curve {index} at {time} seconds.");
                writer.Write(index);
                writer.Write(0f);
                writer.Write(0f);
                writer.Write(0f);
                writer.Write(value);
            }
        }
        writer.Write(float.PositiveInfinity);
        writer.Write(0);
        writer.Flush();
        var bytes = memory.ToArray();
        var baked = new uint[bytes.Length / sizeof(uint)];
        Buffer.BlockCopy(bytes, 0, baked, 0, bytes.Length);
        stream.data = baked;
        return lastFrame + 1;
    }
}
