namespace Mimo.Core.Avatar;

public enum EyeShape { Pill, HappyArc, RestArc, Chevron, Cross, Heart, Star, Round, Dots, HalfLid, Narrow, Segments, Droop }
public enum MouthShape { Smile, Flat, Wave, Oval, OpenSmile, Slant, Smirk, Tongue }
public sealed record EyePose(EyeShape Shape, double Width = 14, double Height = 28, double OffsetY = 0, double GazeX = 0, double GazeY = 0);
public sealed record MouthPose(MouthShape Shape = MouthShape.Smile, double Width = 24, double Height = 8, double OffsetX = 0);
public sealed record AvatarPose(EyePose Left, EyePose Right, MouthPose Mouth,
    double LeftBrow = 0, double RightBrow = 0, double Cheek = .55, bool Checkmark = false);
public enum AvatarActivity { Idle, Attentive, Thinking, Processing, StreamingText, Speaking, Success, Error, Disconnected, Focused, Sleeping }
