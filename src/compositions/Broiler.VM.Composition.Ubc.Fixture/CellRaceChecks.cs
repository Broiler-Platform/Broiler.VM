// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Emitter.X86;
using Broiler.VM.Ubc;
using System.Diagnostics;

namespace Broiler.VM.Composition.Ubc.Fixture;

/// <summary>
/// What native code may do to a value the collector looks at: write its number and its tag, and never its reference.
/// </summary>
/// <remarks>
/// A few instructions, written here byte by byte, go over a pinned array of values whose references are live, while other
/// threads allocate and collect without pause. <b>The first half is a check</b>: the numbers and tags are written, and every
/// object is there afterwards. <b>The second half is a demonstration</b>: the same loop also clears each reference, which is
/// what a native form would like to do for a value that becomes a number. It is run in processes of its own, by
/// <c>--clear-references</c>, because it ends some of them. How many is chance, so it is reported and not checked.
/// </remarks>
internal static class CellRaceChecks
{
    private const int Cells = 4096;

    private struct Cell
    {
        internal double Number;

        internal object? Reference;

        internal byte Tag;
    }

    private sealed class Token(int number)
    {
        internal int Number { get; } = number;
    }

    /// <summary>The loop over the cells, in the convention of this process.</summary>
    private static byte[] Code(bool clears) =>
        System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture == System.Runtime.InteropServices.Architecture.Arm64
            ? System.Runtime.InteropServices.MemoryMarshal.AsBytes(ArmCode(clears).AsSpan()).ToArray()
            : X64Code(clears);

    /// <summary>The same loop for an arm64 process, a word an instruction.</summary>
    private static uint[] ArmCode(bool clears) =>
    [
        0xF9400C02,                                                     // ldr x2, [x0, #24]    how often
        0xF9400403,                                                     // ldr x3, [x0, #8]     the first cell
        0xF9400804,                                                     // ldr x4, [x0, #16]    how many
        0xF9000462,                                                     // str x2, [x3, #8]     the number
        0x52800085,                                                     // mov w5, #4
        0x39004065,                                                     // strb w5, [x3, #16]   the tag
        .. clears ? new uint[] { 0xF900007F } : [],                     // str xzr, [x3]        the reference, in the second half alone
        0xD503203F, 0xD503203F, 0xD503203F, 0xD503203F,                 // yield, four times, so that a pass meets a collection
        0x91006063,                                                     // add x3, x3, #24
        0xF1000484,                                                     // subs x4, x4, #1
        clears ? 0x54FFFEC1u : 0x54FFFEE1u,                              // b.ne the number
        0xF1000442,                                                     // subs x2, x2, #1
        clears ? 0x54FFFE41u : 0x54FFFE61u,                              // b.ne the first cell
        0xD65F03C0,                                                     // ret
    ];

    private static byte[] X64Code(bool clears) =>
    [
        .. OperatingSystem.IsWindows() ? new byte[] { 0x48, 0x89, 0xC8 } : [0x48, 0x89, 0xF8], // mov rax, rcx | rdi
        0x4C, 0x8B, 0x40, 0x18,                                         // mov r8, [rax+24]     how often
        0x4C, 0x8B, 0x48, 0x08,                                         // mov r9, [rax+8]      the first cell
        0x4C, 0x8B, 0x50, 0x10,                                         // mov r10, [rax+16]    how many
        0x4D, 0x89, 0x41, 0x08,                                         // mov [r9+8], r8       the number
        0x41, 0xC6, 0x41, 0x10, 0x04,                                   // mov byte [r9+16], 4  the tag
        .. clears ? new byte[] { 0x49, 0xC7, 0x01, 0, 0, 0, 0 } : [],   // mov qword [r9], 0    the reference, in the second half alone
        0xF3, 0x90, 0xF3, 0x90, 0xF3, 0x90, 0xF3, 0x90,                 // pause, four times, so that a pass meets a collection
        0x49, 0x83, 0xC1, 0x18,                                         // add r9, 24
        0x49, 0xFF, 0xCA,                                               // dec r10
        0x75, clears ? (byte)0xDF : (byte)0xE6,                         // jnz the number
        0x49, 0xFF, 0xC8,                                               // dec r8
        0x75, clears ? (byte)0xD2 : (byte)0xD9,                         // jnz the first cell
        0xC3,                                                           // ret
    ];

    /// <summary>Runs the loop beside a busy collector for about <paramref name="milliseconds"/>, and answers how many cells lost their object.</summary>
    private static (int Lost, int Collections, long Rounds) Race(bool clears, int milliseconds)
    {
        var cells = GC.AllocateArray<Cell>(Cells, pinned: true);
        using var page = NativeChecks.Map(Code(clears)) ?? throw new InvalidOperationException("no executable memory");
        var runner = UbcNativeForms.Code(NativeChecks.Host, NativeChecks.Map).Runner;
        var context = GC.AllocateArray<long>(8, pinned: true);
        context[UbcCellContext.Entry] = page.Address;
        context[1] = System.Runtime.InteropServices.Marshal.UnsafeAddrOfPinnedArrayElement(cells, 0);
        context[2] = Cells;
        // Once, in both halves, and then the cells are filled again: a reference is there to be cleared once.
        context[3] = 1;
        using var over = new ManualResetEventSlim();
        var began = GC.CollectionCount(0);
        var busy = Enumerable.Range(0, 2).Select(which => new Thread(() =>
        {
            var kept = new object[512];

            for (var turn = 0; !over.IsSet; turn++)
            {
                for (var index = 0; index < 4096; index++)
                {
                    kept[(index * 7) & 511] = new byte[(index & 63) + 16];
                }

                GC.Collect(turn % 5 == 0 ? 2 : which, GCCollectionMode.Forced, blocking: true, compacting: true);
            }
        })).ToArray();

        foreach (var thread in busy)
        {
            thread.Start();
        }

        var clock = Stopwatch.StartNew();
        var lost = 0;
        var rounds = 0L;

        while (clock.ElapsedMilliseconds < milliseconds)
        {
            // Young objects, which nothing but the cells holds and the collector has to move.
            for (var index = 0; index < cells.Length; index++)
            {
                cells[index].Reference = new Token(index);
                cells[index].Tag = 6;
            }

            runner.RunCells(context, 0);
            rounds += context[3];

            for (var index = 0; index < cells.Length; index++)
            {
                ref var cell = ref cells[index];
                lost += cell.Tag == 4 && BitConverter.DoubleToInt64Bits(cell.Number) == 1 &&
                    (clears ? cell.Reference is null : cell.Reference is Token token && token.Number == index) ? 0 : 1;
            }
        }

        over.Set();

        foreach (var thread in busy)
        {
            thread.Join();
        }

        return (lost, GC.CollectionCount(0) - began, rounds);
    }

    internal static (string, bool, string) NumbersBesideReferences()
    {
        var (lost, collections, rounds) = Race(clears: false, milliseconds: 1500);
        return ("native-writes-beside-references", lost == 0 && collections > 50 && rounds > 100,
            $"{rounds} times over {Cells} values while {collections} collections ran: {lost} lost an object, a number or a tag");
    }

    /// <summary>The second half's process: it ends well, or it does not end well.</summary>
    internal static int ClearReferences()
    {
        var (lost, collections, _) = Race(clears: true, milliseconds: 3000);
        Console.WriteLine($"cleared references while {collections} collections ran, and this process is still here; {lost} cells were not as written");
        return 0;
    }
}
