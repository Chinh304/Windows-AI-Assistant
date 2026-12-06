using System.Collections.ObjectModel;
using Mimo.Core.Avatar;

namespace Mimo.Application.Avatar;

public static class AvatarPoses
{
    private static EyePose E(EyeShape shape = EyeShape.Pill, double w = 14, double h = 28, double y = 0, double gx = 0, double gy = 0) => new(shape, w, h, y, gx, gy);
    private static MouthPose M(MouthShape shape = MouthShape.Smile, double w = 24, double h = 8, double x = 0) => new(shape, w, h, x);
    public static IReadOnlyDictionary<string, AvatarPose> All { get; } =
        new ReadOnlyDictionary<string, AvatarPose>(new Dictionary<string, AvatarPose>
        {
            ["neutral"] = new(E(), E(), M(MouthShape.Flat, 16, 0)),
            ["smile"] = new(E(), E(), M(w: 26, h: 9)),
            ["happy"] = new(E(EyeShape.HappyArc, 24, 12), E(EyeShape.HappyArc, 24, 12), M(w: 24, h: 9)),
            ["laugh"] = new(E(EyeShape.Chevron, 24, 24), E(EyeShape.Chevron, 24, 24), M(MouthShape.OpenSmile, 30, 23)),
            ["wink"] = new(E(), E(EyeShape.HappyArc, 22, 12), M(w: 28, h: 10)),
            ["curious"] = new(E(EyeShape.Round, 28, 30, 0, 5, -5), E(EyeShape.Round, 28, 30, 0, 5, -5), M(MouthShape.Slant, 14, 5)),
            ["surprised"] = new(E(EyeShape.Round, 30, 34, 0, 0, -3), E(EyeShape.Round, 30, 34, 0, 0, -3), M(MouthShape.Oval, 14, 20)),
            ["confused"] = new(E(y: -5), E(h: 20, y: 5), M(MouthShape.Wave, 26, 5), RightBrow: -8),
            ["sad"] = new(E(EyeShape.Droop, 24, 14), E(EyeShape.Droop, 24, 14), M(h: -10)),
            ["empathetic"] = new(E(EyeShape.HappyArc, 22, 10, 3), E(EyeShape.HappyArc, 22, 10, 3), M(w: 18, h: 6), -7, 7),
            ["worried"] = new(E(w: 13, h: 26), E(w: 13, h: 26), M(MouthShape.Slant, 18, 6), -10, 10),
            ["embarrassed"] = new(E(EyeShape.HalfLid, 24, 14, 4), E(EyeShape.HalfLid, 24, 14, 4), M(w: 22, h: 6), Cheek: 1),
            ["proud"] = new(E(EyeShape.HalfLid, 24, 12), E(EyeShape.HalfLid, 24, 12), M(MouthShape.Smirk, 24, 9), 7, -7),
            ["excited"] = new(E(EyeShape.Star, 28, 36), E(EyeShape.Star, 28, 36), M(MouthShape.OpenSmile, 28, 20)),
            ["affectionate"] = new(E(EyeShape.Heart, 28, 25), E(EyeShape.Heart, 28, 25), M(w: 20, h: 7), Cheek: .8),
            ["grateful"] = new(E(EyeShape.RestArc, 24, 8, 4), E(EyeShape.RestArc, 24, 8, 4), M(w: 20, h: 6), 4, -4),
            ["attentive"] = new(E(w: 16, h: 35, y: -3), E(w: 16, h: 35, y: -3), M(MouthShape.Flat, 14, 0)),
            ["thinking"] = new(E(EyeShape.Round, 24, 24, -3, -5, -6), E(EyeShape.Round, 24, 24, -3, -5, -6), M(MouthShape.Slant, 14, 7), RightBrow: -9),
            ["processing"] = new(E(EyeShape.Dots, 30, 6, 3), E(EyeShape.Dots, 30, 6, 3), M(MouthShape.Flat, 20, 0)),
            ["speaking"] = new(E(h: 29), E(h: 29), M(MouthShape.Oval, 10, 20)),
            ["explaining"] = new(E(w: 12), E(w: 12, h: 26), M(MouthShape.OpenSmile, 22, 12), RightBrow: -6),
            ["success"] = new(E(EyeShape.HappyArc, 24, 11), E(EyeShape.HappyArc, 24, 11), M(h: 7), Checkmark: true),
            ["error"] = new(E(EyeShape.Cross, 24, 24), E(EyeShape.Cross, 24, 24), M(h: -9)),
            ["disconnected"] = new(E(EyeShape.Segments, 14, 30), E(EyeShape.Segments, 14, 30), M(MouthShape.Flat, 16, 0), Cheek: .3),
            ["sleepy"] = new(E(EyeShape.HalfLid, 26, 12, 5), E(EyeShape.HalfLid, 26, 12, 5), M(MouthShape.Flat, 13, 0)),
            ["asleep"] = new(E(EyeShape.RestArc, 24, 6, 8), E(EyeShape.RestArc, 24, 6, 8), M(w: 12, h: 3), Cheek: .35),
            ["waking"] = new(E(EyeShape.HalfLid, 22, 15, 3), E(EyeShape.RestArc, 22, 6, 4), M(MouthShape.Smirk, 18, 7)),
            ["yawning"] = new(E(EyeShape.RestArc, 24, 8, 1), E(EyeShape.RestArc, 24, 8, 1), M(MouthShape.Oval, 20, 32)),
            ["focused"] = new(E(EyeShape.Narrow, 24, 6, 3), E(EyeShape.Narrow, 24, 6, 3), M(MouthShape.Flat, 10, 0), 2, -2),
            ["determined"] = new(E(w: 13, h: 24), E(w: 13, h: 24), M(w: 19, h: 5), 10, -10),
            ["bored"] = new(E(EyeShape.HalfLid, 26, 10, 5), E(EyeShape.HalfLid, 26, 10, 5), M(MouthShape.Flat, 16, 0, 4)),
            ["playful"] = new(E(EyeShape.HappyArc, 22, 12), E(), M(MouthShape.Tongue, 22, 12))
        });

    public static string Resolve(string? mood, AvatarActivity activity) => activity switch
    {
        AvatarActivity.Attentive => "attentive",
        AvatarActivity.Thinking => "thinking",
        AvatarActivity.Processing => "processing",
        AvatarActivity.StreamingText => "explaining",
        AvatarActivity.Speaking => "speaking",
        AvatarActivity.Success => "success",
        AvatarActivity.Error => "error",
        AvatarActivity.Disconnected => "disconnected",
        AvatarActivity.Focused => "focused",
        AvatarActivity.Sleeping => "asleep",
        _ => mood is not null && All.ContainsKey(mood) ? mood : "neutral"
    };
}
