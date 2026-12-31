using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Metabolism.Core.Common;

namespace Afov.Metabolism.Core.Effects;

public sealed class BodyAnimation
{
    private const char PathSeparator = '/';

    public IReadOnlyList<string> Clips { get; }
    public bool LoopLastClip { get; }
    public bool CanMove { get; }
    public float IntervalSeconds { get; }


    public BodyAnimation(
        IEnumerable<string> clips, 
        bool loopLastClip,
        bool canMove,
        float intervalSeconds)
    {
        Clips = [.. Guard.NotNull(clips, nameof(clips)).Select(EnsureClipPath)];
        LoopLastClip = loopLastClip;
        CanMove = canMove;
        IntervalSeconds = Guard.NotNegative(intervalSeconds, nameof(intervalSeconds));

        if (Clips.Count == 0)
            throw new ArgumentException("An animation needs at least one clip", nameof(clips));

        if (!LoopLastClip && IntervalSeconds == 0f)
            throw new ArgumentException($"Animation '{Clips[0]}' needs an interval or a looped last clip", nameof(intervalSeconds));
    }

    private static string EnsureClipPath(string clip)
    {
        string[] parts = Guard.NotBlank(clip, nameof(clip)).Split(PathSeparator);

        return parts.Length == 2 && parts.All(part => part.Length > 0)
            ? clip
            : throw new ArgumentException($"Animation clip '{clip}' must look like 'dictionary/clip'", nameof(clip));
    }
}
