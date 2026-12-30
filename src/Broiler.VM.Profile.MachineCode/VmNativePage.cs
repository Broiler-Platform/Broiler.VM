// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   13
// Annotated:        13/13
// Exempt:           11
// Human-reviewed:   0/13
// IP risk:          Low
// Security risk:    High
// Criteria:         1/1
// Resource impact:  2/10 max
// Unverified:       13
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.VM.Profile.MachineCode;

// Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=24103E
// Broiler-Human:        PENDING
internal enum VmNativePageState
{
    /// <summary>Mapped readable and writable, and not executable.</summary>
    Writable = 0,

    /// <summary>Mapped readable and executable, and not writable.</summary>
    Armed = 1,

    /// <summary>Unmapped. Nothing may be asked of it.</summary>
    Released = 2,
}

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=B573A8
// Broiler-Human:        PENDING
public sealed unsafe partial class VmNativePage : System.IDisposable
{
    private byte* address;
    private readonly nuint length;
    private VmNativePageState state;
    private readonly VmNativeMapping mapping;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1715A5
    // Broiler-Human:        PENDING
    private VmNativePage(VmNativeMapping owned, byte* mapped, nuint bytes)
    {
        mapping = owned;
        address = mapped;
        length = bytes;
        state = VmNativePageState.Writable;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2CBD03
    // Broiler-Human:        PENDING
    private sealed unsafe class VmNativeMapping : System.Runtime.InteropServices.SafeHandle
    {
        private readonly nuint bytes;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=459880
        // Broiler-Human:        PENDING
        internal VmNativeMapping(byte* mapped, nuint length)
            : base(System.IntPtr.Zero, ownsHandle: true)
        {
            bytes = length;
            SetHandle((nint)mapped);
        }

        /// <summary>Where the entry of a function table lies that the system was told of, or minus one.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=3EA7BE
        // Broiler-Human:        PENDING
        internal long Described { get; set; } = -1;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7887B9
        // Broiler-Human:        PENDING
        public override bool IsInvalid => handle == System.IntPtr.Zero;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C88D62
        // Broiler-Human:        PENDING
        protected override bool ReleaseHandle()
        {
            var released = (byte*)handle;

            if (System.OperatingSystem.IsWindows())
            {
                if (Described >= 0)
                {
                    ForgetWindows(released, (uint)Described);
                }

                ReleaseWindows(released);
            }
            else
            {
                ReleaseUnix(released, bytes);
            }

            System.GC.RemoveMemoryPressure((long)bytes);
            return true;
        }
    }

    internal VmNativePageState State => state;

    public nuint Length => length;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=039980
    // Broiler-Human:        PENDING
    public static VmNativePage? TryMap(System.ReadOnlySpan<byte> code)
    {
        if (code.Length == 0)
        {
            return null;
        }

        var bytes = (nuint)code.Length;

        var mapped = System.OperatingSystem.IsWindows()
            ? MapWindows(bytes)
            : MapUnix(bytes);

        if (mapped is null)
        {
            return null;
        }

        var owned = new VmNativeMapping(mapped, bytes);
        System.GC.AddMemoryPressure((long)bytes);

        var page = new VmNativePage(owned, mapped, bytes);
        code.CopyTo(new System.Span<byte>(mapped, code.Length));
        return page;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=D59FB8
    // Broiler-Human:        PENDING
    public bool Arm()
    {
        if (state != VmNativePageState.Writable)
        {
            throw new System.InvalidOperationException(
                "a mapping can be armed only once, and only while it is writable");
        }

        var armed = System.OperatingSystem.IsWindows()
            ? ArmWindows(address, length)
            : ArmUnix(address, length);

        if (!armed)
        {
            return false;
        }

        state = VmNativePageState.Armed;
        return true;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=76AD84
    // Broiler-Human:        PENDING
    public delegate* unmanaged<VmNativeFrame*, int> Entry(uint offset)
    {
        if (state != VmNativePageState.Armed)
        {
            throw new System.InvalidOperationException(
                "an entry point exists only for an armed mapping");
        }

        if (offset >= length)
        {
            throw new System.ArgumentOutOfRangeException(nameof(offset));
        }

        return (delegate* unmanaged<VmNativeFrame*, int>)(address + offset);
    }

    /// <summary>
    /// Has the system walk through the code as through any other function's: on Windows, where that takes an entry of a function table, which lies in the code <paramref name="fromEnd"/> bytes before
    /// its end. It is nothing that running the code needs, so a system that refuses is not a failure.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4F33C1
    // Broiler-Falsified-If: a region that is not armed is described, or an entry outside it
    // Broiler-Human:        PENDING
    public void Describe(uint fromEnd)
    {
        if (state != VmNativePageState.Armed)
        {
            throw new System.InvalidOperationException("a mapping is described once it is armed, and no earlier");
        }

        if (fromEnd is 0 || fromEnd > length)
        {
            throw new System.ArgumentOutOfRangeException(nameof(fromEnd));
        }

        var entry = (uint)(length - fromEnd);

        if (System.OperatingSystem.IsWindows() && mapping.Described < 0 && DescribeWindows(address, entry))
        {
            mapping.Described = entry;
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3E916D
    // Broiler-Human:        PENDING
    public nint At(uint offset)
    {
        if (state != VmNativePageState.Armed)
        {
            throw new System.InvalidOperationException(
                "an address inside a mapping is handed out only once it is armed");
        }

        if (offset >= length)
        {
            throw new System.ArgumentOutOfRangeException(nameof(offset));
        }

        return (nint)(address + offset);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=6B229D
    // Broiler-Human:        PENDING
    public void Dispose()
    {
        if (state == VmNativePageState.Released || address is null)
        {
            return;
        }

        state = VmNativePageState.Released;
        address = null;
        mapping.Dispose();
    }
}
