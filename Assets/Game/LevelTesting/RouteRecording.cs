using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// Input for one stretch of a level and what must happen on the way, as readable text:
//
//   level golden-river
//   from finale                  the segment whose entrance the run starts at
//   to finale                    the segment whose exit, or the finish, ends it
//   expect checkpoint 2 at 1     what is reached, in order, after this many steps
//   expect finish at 5400
//   0 move 1                     input before this step: move, jump or release
//   95 jump
//
// Empty lines and lines that start with # are ignored.
public sealed class RouteRecording
{
    public const string Move = "move", Jump = "jump", Release = "release";

    public string Level, From, To;
    public readonly List<RouteEvent> Expected = new List<RouteEvent>();
    public readonly List<RouteInput> Inputs = new List<RouteInput>();

    public static RouteRecording Parse(string text)
    {
        var result = new RouteRecording();
        var lines = text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            if (!result.Read(line.Split(' '))) throw new FormatException("Line " + (i + 1) + " is not valid: " + line);
        }
        if (result.Level == null || result.From == null || result.To == null || result.Expected.Count == 0)
            throw new FormatException("A recording needs level, from, to and at least one expect line.");
        return result;
    }

    bool Read(string[] words)
    {
        if (words.Length == 2 && words[0] == "level") { Level = words[1]; return true; }
        if (words.Length > 1 && words[0] == "from") { From = Join(words, 1, words.Length); return true; }
        if (words.Length > 1 && words[0] == "to") { To = Join(words, 1, words.Length); return true; }
        if (words[0] == "expect")
        {
            int at = words.Length - 2;
            if (at < 2 || words[at] != "at" || !Step(words[at + 1], out int reached)) return false;
            if (Expected.Count > 0 && reached < Expected[Expected.Count - 1].Step) return false;
            Expected.Add(new RouteEvent(Join(words, 1, at), reached));
            return true;
        }
        if (words.Length < 2 || !Step(words[0], out int step)) return false;
        if (Inputs.Count > 0 && step < Inputs[Inputs.Count - 1].Step) return false;
        float axis = 0;
        bool move = words[1] == Move && words.Length == 3
            && float.TryParse(words[2], NumberStyles.Float, CultureInfo.InvariantCulture, out axis) && axis >= -1 && axis <= 1;
        if (!move && !(words.Length == 2 && (words[1] == Jump || words[1] == Release))) return false;
        Inputs.Add(new RouteInput(step, words[1], axis));
        return true;
    }

    static string Join(string[] words, int from, int to) => string.Join(" ", words, from, to - from);
    static bool Step(string text, out int step) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out step);

    public override string ToString()
    {
        var text = new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" };
        text.WriteLine("level " + Level);
        text.WriteLine("from " + From);
        text.WriteLine("to " + To);
        foreach (var expected in Expected) text.WriteLine("expect " + expected.Name + " at " + expected.Step);
        foreach (var input in Inputs)
            text.WriteLine(input.Step + " " + input.Action + (input.Action == Move ? " " + input.Axis.ToString(CultureInfo.InvariantCulture) : ""));
        return text.ToString();
    }
}

// Something the run reaches, after this many steps from its start.
public readonly struct RouteEvent
{
    public string Name { get; }
    public int Step { get; }
    public RouteEvent(string name, int step) { Name = name; Step = step; }
}

// Input given before a step. It holds until changed, as in IMikaSession.
public readonly struct RouteInput
{
    public int Step { get; }
    public string Action { get; }
    public float Axis { get; }
    public RouteInput(int step, string action, float axis = 0) { Step = step; Action = action; Axis = axis; }
}
