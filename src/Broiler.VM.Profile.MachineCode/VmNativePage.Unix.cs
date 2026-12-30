// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   15
// Annotated:        15/15
// Exempt:           1
// Human-reviewed:   0/15
// IP risk:          Low
// Security risk:    Critical
// Criteria:         14/14
// Resource impact:  4/10 max
// Unverified:       15
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.MachineCode;

// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=BDA384
// Broiler-Falsified-If: this half is reached on a system it was not written for
// Broiler-Human:        PENDING
public sealed unsafe partial class VmNativePage
{
    /// <summary>Readable and writable, and NOT executable: what a mapping starts as.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=A3E0E6
    // Broiler-Falsified-If: this value admits an execute
    // Broiler-Human:        PENDING
    private const int ProtReadWrite = 0x1 | 0x2;

    /// <summary>
    /// Readable and executable, and NOT writable: what a mapping becomes and stays.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=4E4A17
    // Broiler-Falsified-If: a protection value naming both write and execute permission appears in any source file this component compiles, or outside the stored witness inputs rule X1's negative controls are made of
    // Broiler-Human:        PENDING
    private const int ProtReadExecute = 0x1 | 0x4;

    /// <summary>A private anonymous mapping, as Linux spells it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=913A18
    // Broiler-Falsified-If: this names a shared or a file-backed mapping
    // Broiler-Human:        PENDING
    private const int MapPrivateAnonymous = 0x02 | 0x20;

    /// <summary>A private anonymous mapping, as macOS and FreeBSD spell it.</summary>
    /// <remarks>
    /// <b>THE ANONYMOUS FLAG IS NOT ONE NUMBER ACROSS THE UNIX FAMILY.</b> Linux spells it
    /// <c>0x20</c>; Darwin and FreeBSD spell it <c>0x1000</c>, and on Darwin <c>0x20</c> is
    /// <c>MAP_RENAME</c>. Passing the Linux value there asked for a file-backed mapping of
    /// descriptor -1, which fails, so every native artifact verified and then refused to instantiate
    /// on macOS as an unsatisfied host assumption - the sentence this host prints for an artifact
    /// emitted for another machine. Private is <c>0x02</c> on all three.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=60B009
    // Broiler-Falsified-If: this names a shared or a file-backed mapping on the systems it is chosen for
    // Broiler-Human:        PENDING
    private const int MapPrivateAnonymousBsd = 0x02 | 0x1000;

    /// <summary>What <c>mmap</c> answers when it failed.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=BAFAB4
    // Broiler-Falsified-If: this differs from the value the platform answers a failed mapping with, so a failure is read as an address
    // Broiler-Human:        PENDING
    private static readonly void* MapFailed = (void*)(-1);

    /// <summary>Maps a writable, non-executable region.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=61768A
    // Broiler-Falsified-If: this passes any protection other than the readable-and-writable one
    // Broiler-Human:        PENDING
    private static byte* MapUnix(nuint bytes)
    {
        var flags = System.OperatingSystem.IsMacOS() || System.OperatingSystem.IsFreeBSD()
            ? MapPrivateAnonymousBsd
            : MapPrivateAnonymous;

        var mapped = Map(null, bytes, ProtReadWrite, flags, -1, 0);
        return mapped == MapFailed ? null : (byte*)mapped;
    }

    /// <summary>Makes the region readable and executable, and no longer writable.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=C26532
    // Broiler-Falsified-If: this passes any protection that admits a write
    // Broiler-Human:        PENDING
    private static bool ArmUnix(byte* at, nuint bytes) =>
        Protect(at, bytes, ProtReadExecute) == 0 && (!NeedsPublishing || Publish(at, bytes));

    /// <summary>Whether the processor may run what lay at an address before it was written, until it is told otherwise. An x86-64 one may not.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=01E530
    // Broiler-Falsified-If: it answers no on a processor that may run what lay at an address before
    // Broiler-Human:        PENDING
    internal static bool NeedsPublishing =>
        System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture is not (System.Runtime.InteropServices.Architecture.X64 or System.Runtime.InteropServices.Architecture.X86);

    /// <summary>Makes freshly written code visible to the instruction stream, or answers false where the system has no call for that.</summary>
    /// <remarks>
    /// <b>An arm64 processor fetches instructions through a cache of their own</b>, so what was written has to be cleaned out of the data cache and what was fetched before thrown away, with barriers behind both, before any of it
    /// runs. No managed call does that. Apple's systems have one in their system library, and everywhere else it is in the compiler's own library, which .NET is linked with and so is there wherever .NET is. Where it is not, the
    /// mapping is not armed: code that worked by luck would fail another day, on another core, and say nothing.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=DBAC9A
    // Broiler-Falsified-If: a mapping is armed on a processor that keeps instructions in a cache of their own, and neither call was made
    // Broiler-Human:        PENDING
    private static bool Publish(byte* at, nuint bytes)
    {
        try
        {
            if (System.OperatingSystem.IsMacOS() || System.OperatingSystem.IsIOS() || System.OperatingSystem.IsTvOS() || System.OperatingSystem.IsMacCatalyst())
            {
                InvalidateApple(at, bytes);
            }
            else
            {
                ClearCache(at, at + bytes);
            }

            return true;
        }
        catch (System.Exception failure) when (failure is System.DllNotFoundException or System.EntryPointNotFoundException)
        {
            return false;
        }
    }

    /// <summary>Unmaps the region.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=2252AF
    // Broiler-Falsified-If: this unmaps an address or a length the mapping does not own
    // Broiler-Human:        PENDING
    private static void ReleaseUnix(byte* at, nuint bytes) => Unmap(at, bytes);

    /// <summary>Creates a mapping.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=491B84
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("libc", EntryPoint = "mmap", SetLastError = true)]
    private static partial void* Map(
        void* address, nuint length, int protect, int flags, int descriptor, nint offset);

    /// <summary>Changes a mapping's protection.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=70F3E8
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport(
        "libc", EntryPoint = "mprotect", SetLastError = true)]
    private static partial int Protect(void* address, nuint length, int protect);

    /// <summary>Cleans the data cache and throws away the instruction cache from one address up to another.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=AA7CB2
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("libgcc_s.so.1", EntryPoint = "__clear_cache")]
    private static partial void ClearCache(void* begin, void* end);

    /// <summary>The same, as Apple's systems name it.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=39EC84
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("/usr/lib/libSystem.B.dylib", EntryPoint = "sys_icache_invalidate")]
    private static partial void InvalidateApple(void* begin, nuint length);

    /// <summary>Removes a mapping.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=5B2FE6
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport(
        "libc", EntryPoint = "munmap", SetLastError = true)]
    private static partial int Unmap(void* address, nuint length);
}
