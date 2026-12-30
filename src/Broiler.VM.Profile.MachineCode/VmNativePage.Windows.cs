// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           0
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    Critical
// Criteria:         17/17
// Resource impact:  4/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.MachineCode;

// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=BDA384
// Broiler-Falsified-If: this half is reached on a system it was not written for
// Broiler-Human:        PENDING
public sealed unsafe partial class VmNativePage
{
    /// <summary>Reserve and commit, in one call.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=724619
    // Broiler-Falsified-If: this names anything but reserving and committing, or it carries a protection bit
    // Broiler-Human:        PENDING
    private const uint MemCommitAndReserve = 0x3000;

    /// <summary>Release the whole reservation.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=95117F
    // Broiler-Falsified-If: this names a free that leaves the reservation standing
    // Broiler-Human:        PENDING
    private const uint MemRelease = 0x8000;

    /// <summary>Readable and writable, and NOT executable: what a mapping starts as.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=9DE8C2
    // Broiler-Falsified-If: this value admits an execute
    // Broiler-Human:        PENDING
    private const uint PageReadWrite = 0x04;

    /// <summary>
    /// Readable and executable, and NOT writable: what a mapping becomes and stays.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=056695
    // Broiler-Falsified-If: a protection value naming both write and execute permission appears in any source file this component compiles, or outside the stored witness inputs rule X1's negative controls are made of
    // Broiler-Human:        PENDING
    private const uint PageExecuteRead = 0x20;

    /// <summary>Maps a writable, non-executable region.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=5C64B1
    // Broiler-Falsified-If: this passes any protection other than the readable-and-writable one
    // Broiler-Human:        PENDING
    private static byte* MapWindows(nuint bytes) =>
        (byte*)VirtualAlloc(null, bytes, MemCommitAndReserve, PageReadWrite);

    /// <summary>Makes the region readable and executable, and no longer writable.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=733027
    // Broiler-Falsified-If: this passes any protection that admits a write
    // Broiler-Human:        PENDING
    private static bool ArmWindows(byte* at, nuint bytes)
    {
        uint previous;

        if (!VirtualProtect(at, bytes, PageExecuteRead, &previous))
        {
            return false;
        }

        // An arm64 processor may run what lay there before unless this is done, so there it has to have been.
        return FlushInstructionCache(GetCurrentProcess(), at, bytes);
    }

    /// <summary>Tells the system of the one function the code is, by the entry at <paramref name="entry"/>.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=54F594
    // Broiler-Falsified-If: an entry is registered that does not lie in the region, or outlives it
    // Broiler-Human:        PENDING
    private static bool DescribeWindows(byte* at, uint entry) => RtlAddFunctionTable(at + entry, 1, (ulong)at) != 0;

    /// <summary>Takes back what <see cref="DescribeWindows"/> said, before the region goes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=DA3BC6
    // Broiler-Falsified-If: the system still reads an entry of a region that was released
    // Broiler-Human:        PENDING
    private static void ForgetWindows(byte* at, uint entry) => _ = RtlDeleteFunctionTable(at + entry);

    /// <summary>Releases the whole reservation.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=7E36F0
    // Broiler-Falsified-If: this releases an address the mapping does not own, or releases one twice
    // Broiler-Human:        PENDING
    private static void ReleaseWindows(byte* at) => VirtualFree(at, 0, MemRelease);

    /// <summary>Reserves and commits a region with the protection given.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=634738
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial void* VirtualAlloc(void* address, nuint size, uint type, uint protect);

    /// <summary>Changes a committed region's protection.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=3BA5CB
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("kernel32.dll", SetLastError = true)]
    [return: System.Runtime.InteropServices.MarshalAs(
        System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static partial bool VirtualProtect(
        void* address, nuint size, uint protect, uint* previous);

    /// <summary>Releases a reservation.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=65CC8A
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("kernel32.dll", SetLastError = true)]
    [return: System.Runtime.InteropServices.MarshalAs(
        System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static partial bool VirtualFree(void* address, nuint size, uint type);

    /// <summary>Publishes freshly written code to the instruction stream.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=030701
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("kernel32.dll", SetLastError = true)]
    [return: System.Runtime.InteropServices.MarshalAs(
        System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static partial bool FlushInstructionCache(void* process, void* address, nuint size);

    /// <summary>A pseudo-handle for the calling process.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=FCD535
    // Broiler-Falsified-If: this signature differs from the one the platform exports
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("kernel32.dll")]
    private static partial void* GetCurrentProcess();

    /// <summary>Registers entries that say how the functions of a region are unwound.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=3978CC
    // Broiler-Falsified-If: the declaration differs from the system's
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("kernel32.dll")]
    private static partial byte RtlAddFunctionTable(void* entries, uint count, ulong start);

    /// <summary>Removes entries registered before, named by where they lie.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6E1245
    // Broiler-Falsified-If: the declaration differs from the system's
    // Broiler-Human:        PENDING
    [System.Runtime.InteropServices.LibraryImport("kernel32.dll")]
    private static partial byte RtlDeleteFunctionTable(void* entries);
}
