namespace Mimo.Core.Desktop;

public readonly record struct HotkeyGesture(uint Modifiers, uint VirtualKey)
{
    public static bool TryParse(string? value, out HotkeyGesture gesture)
    {
        gesture = default;
        if (string.IsNullOrWhiteSpace(value)) return false;
        var parts = value.Split('+', StringSplitOptions.TrimEntries);
        uint modifiers = 0;
        uint key = 0;
        foreach (var part in parts)
        {
            var modifier = part.ToUpperInvariant() switch { "CTRL" or "CONTROL" => 2u, "ALT" => 1u, "SHIFT" => 4u, _ => 0u };
            if (modifier != 0)
            {
                if ((modifiers & modifier) != 0) return false;
                modifiers |= modifier;
            }
            else
            {
                if (key != 0 || part.Length != 1 || char.ToUpperInvariant(part[0]) is < 'A' or > 'Z') return false;
                key = char.ToUpperInvariant(part[0]);
            }
        }
        if (key == 0 || modifiers == 0) return false;
        gesture = new HotkeyGesture(modifiers, key);
        return true;
    }

    public override string ToString()
    {
        var modifiers = new List<string>();
        if ((Modifiers & 2) != 0) modifiers.Add("Ctrl");
        if ((Modifiers & 1) != 0) modifiers.Add("Alt");
        if ((Modifiers & 4) != 0) modifiers.Add("Shift");
        modifiers.Add(((char)VirtualKey).ToString());
        return string.Join("+", modifiers);
    }
}
