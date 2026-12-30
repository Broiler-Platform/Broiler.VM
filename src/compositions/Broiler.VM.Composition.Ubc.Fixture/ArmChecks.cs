// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Emitter.X86;
using System.Runtime.InteropServices;

namespace Broiler.VM.Composition.Ubc.Fixture;

/// <summary>What each x86-64 instruction the emitter writes comes to as arm64 code, held to a retained list on every machine.</summary>
/// <remarks>
/// <b>The list says what the renderer wrote, and a disassembler nobody here wrote read both sides back into the text beside them</b>, so a row can be judged by whoever knows the two instruction sets. That is a claim about encodings.
/// What the code answers is for the checks that run it, on an arm64 machine.
/// </remarks>
internal static class ArmChecks
{
    // How many words the routine that enters has, before the first instruction of what it calls: the last keeps where to return to.
    private const int Entering = 11;

    /// <summary>The retained list: the x86-64 instructions, their bytes, the arm64 words and what those say.</summary>
    private static IEnumerable<string[]> Rows()
    {
        using var stream = typeof(ArmChecks).Assembly.GetManifestResourceStream("arm64-renderings.txt") ?? throw new InvalidOperationException("the list of renderings is not in this image");
        using var reader = new StreamReader(stream);

        while (reader.ReadLine() is { } line)
        {
            if (line.Length != 0 && line[0] != '#')
            {
                yield return line.Split(" | ");
            }
        }
    }

    internal static (string, bool, string) RenderingsAreAsRetained()
    {
        var wrong = new List<string>();
        var rows = 0;

        foreach (var row in Rows())
        {
            rows++;
            var words = Render(Convert.FromHexString(row[1]), out var refusal);

            if (!string.Equals(words, row[2], StringComparison.Ordinal))
            {
                wrong.Add($"`{row[0]}` came to {(words.Length == 0 ? refusal : words)} and not to {row[2]}");
            }
        }

        // What the reader does not know is refused, and so is a condition nothing has set.
        var unknown = Render([0x0F, 0xA2, 0xC3], out var cpuid);
        var unset = Render([0x0F, 0x84, 0, 0, 0, 0, 0xC3], out var jump);
        var refused = unknown.Length == 0 && unset.Length == 0;
        return ("arm-renderings", wrong.Count == 0 && rows > 100 && refused,
            wrong.Count != 0 ? string.Join("; ", wrong.Take(4)) : $"{rows} forms of instruction came to the words retained for them; `cpuid` was refused: {cpuid}; and a jump on flags nothing had set: {jump}");
    }

    /// <summary>Prints the list anew, for its text to be put beside it.</summary>
    internal static int Write(string path)
    {
        foreach (var line in File.ReadLines(path))
        {
            var row = line.Split('|');
            Console.WriteLine($"{row[0]}|{row[1]}|{Render(Convert.FromHexString(row[1]), out var refusal)}|{refusal}");
        }

        return 0;
    }

    private static string Render(byte[] code, out string refusal) => UbcArmEmitter.TryRender(code, out var arm64, out refusal)
        ? string.Join(' ', MemoryMarshal.Cast<byte, uint>(arm64)[Entering..].ToArray().Select(word => word.ToString("x8", System.Globalization.CultureInfo.InvariantCulture)))
        : string.Empty;
}
