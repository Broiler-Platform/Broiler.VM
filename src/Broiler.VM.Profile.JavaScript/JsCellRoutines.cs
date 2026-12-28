// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   55
// Annotated:        55/55
// Exempt:           1
// Human-reviewed:   0/55
// IP risk:          Low
// Security risk:    Critical
// Criteria:         56/56
// Resource impact:  4/10 max
// Unverified:       55
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>Where the native form of an ordinary function enters managed code: one compiled entry point a routine.</summary>
/// <remarks>
/// <para>
/// <b>Which one a step calls is chosen when the step is written</b>, and no entry point looks at an instruction to find out
/// what it is for: each names what it does.
/// </para>
/// <para>
/// <b>No exception leaves an entry point.</b> A throw is taken by the run, which answers its handler's address or keeps it and
/// leaves.
/// </para>
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; Fingerprint=407CCF
// Broiler-Falsified-If: an exception leaves an entry point, or one does another's work
// Broiler-Human:        PENDING
internal static unsafe class JsCellRoutines
{
    // The run whose code this thread is in. One entered from a routine of another gives it back.
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=9BA4ED
    // Broiler-Falsified-If: an entry point reads a run of another thread, or one whose code has been left
    // Broiler-Human:        PENDING
    [ThreadStatic]
    private static JsEngine.JsCellRun? current;

    /// <summary>Goes on at <paramref name="address"/> until a routine of <paramref name="run"/> leaves.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; Fingerprint=781C30
    // Broiler-Falsified-If: the run that was current is not current again afterwards
    // Broiler-Human:        PENDING
    internal static void Run(JsEngine.JsCellRun run, IUbcUnitRunner runner, nint address)
    {
        var outer = current;
        current = run;

        try
        {
            runner.RunCells(run.Context, address);
        }
        finally
        {
            current = outer;
        }
    }

    /// <summary>A new context: a pinned array with every routine's address in its place.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=ABBE85
    // Broiler-Falsified-If: a routine's address stands in another's place, or the array may move
    // Broiler-Human:        PENDING
    internal static long[] Table()
    {
        var context = GC.AllocateArray<long>(UbcCellContext.FirstRoutine + (int)JsCellRoutine.Count, pinned: true);

        void Set(JsCellRoutine routine, delegate* unmanaged<long, long, long, nint, nint> address) =>
            context[UbcCellContext.FirstRoutine + (int)routine] = (long)address;

        Set(JsCellRoutine.Settle, &Settle);
        Set(JsCellRoutine.Step, &Step);
        Set(JsCellRoutine.Load, &Load);
        Set(JsCellRoutine.LoadScoped, &LoadScoped);
        Set(JsCellRoutine.LoadGlobal, &LoadGlobal);
        Set(JsCellRoutine.Unbound, &Unbound);
        Set(JsCellRoutine.StoreScoped, &StoreScoped);
        Set(JsCellRoutine.InitialiseScoped, &InitialiseScoped);
        Set(JsCellRoutine.StoreGlobal, &StoreGlobal);
        Set(JsCellRoutine.PushScope, &PushScope);
        Set(JsCellRoutine.PopScope, &PopScope);
        Set(JsCellRoutine.CopyScope, &CopyScope);
        Set(JsCellRoutine.LoadArgument, &LoadArgument);
        Set(JsCellRoutine.NewObject, &NewObject);
        Set(JsCellRoutine.TypeOf, &TypeOf);
        Set(JsCellRoutine.Truth, &Truth);
        Set(JsCellRoutine.Increment, &Increment);
        Set(JsCellRoutine.Decrement, &Decrement);
        Set(JsCellRoutine.ToNumeric, &ToNumeric);
        Set(JsCellRoutine.ToNumber, &ToNumber);
        Set(JsCellRoutine.Negate, &Negate);
        Set(JsCellRoutine.BitwiseNot, &BitwiseNot);
        Set(JsCellRoutine.Add, &Add);
        Set(JsCellRoutine.Subtract, &Subtract);
        Set(JsCellRoutine.Multiply, &Multiply);
        Set(JsCellRoutine.Divide, &Divide);
        Set(JsCellRoutine.Remainder, &Remainder);
        Set(JsCellRoutine.Exponent, &Exponent);
        Set(JsCellRoutine.BitwiseOr, &BitwiseOr);
        Set(JsCellRoutine.BitwiseAnd, &BitwiseAnd);
        Set(JsCellRoutine.BitwiseXor, &BitwiseXor);
        Set(JsCellRoutine.ShiftLeft, &ShiftLeft);
        Set(JsCellRoutine.ShiftRight, &ShiftRight);
        Set(JsCellRoutine.ShiftRightUnsigned, &ShiftRightUnsigned);
        Set(JsCellRoutine.LessThan, &LessThan);
        Set(JsCellRoutine.LessThanOrEqual, &LessThanOrEqual);
        Set(JsCellRoutine.GreaterThan, &GreaterThan);
        Set(JsCellRoutine.GreaterThanOrEqual, &GreaterThanOrEqual);
        Set(JsCellRoutine.StrictEquals, &StrictEquals);
        Set(JsCellRoutine.StrictNotEquals, &StrictNotEquals);
        Set(JsCellRoutine.LooseEquals, &LooseEquals);
        Set(JsCellRoutine.LooseNotEquals, &LooseNotEquals);
        Set(JsCellRoutine.InstanceOf, &InstanceOf);
        Set(JsCellRoutine.In, &In);
        Set(JsCellRoutine.GetProperty, &GetProperty);
        Set(JsCellRoutine.SetProperty, &SetProperty);
        Set(JsCellRoutine.GetIndex, &GetIndex);
        Set(JsCellRoutine.SetIndex, &SetIndex);
        Set(JsCellRoutine.Call, &Call);
        Set(JsCellRoutine.Construct, &Construct);
        Set(JsCellRoutine.Return, &Return);
        Set(JsCellRoutine.Throw, &Throw);
        return context;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3D9F38
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Settle(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Settle(fuel);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=2794CF
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Step(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Step(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DCDED1
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Load(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Load(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A7658B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadScoped(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadScoped(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=9B1ED7
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadGlobal(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadGlobal(fuel, at);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3EFC43
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Unbound(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Unbound(fuel, at);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=19444C
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StoreScoped(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.StoreScoped(fuel, at, operands, initialises: false);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=2D98FA
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint InitialiseScoped(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.StoreScoped(fuel, at, operands, initialises: true);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7983E6
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StoreGlobal(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.StoreGlobal(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=5E8268
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint PushScope(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.PushScope(fuel, at);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=8ED2B3
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint PopScope(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.PopScope(fuel, at);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7155F0
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint CopyScope(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.CopyScope(fuel, at);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=FA5ADC
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadArgument(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadArgument(fuel, at);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=FF0DAD
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint NewObject(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.NewObject(fuel, at);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7D0415
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint TypeOf(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.TypeOf(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DDA79D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Truth(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Truth(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=4B48A6
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Increment(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Stepped(fuel, at, operands, increment: true);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0CEB0D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Decrement(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Stepped(fuel, at, operands, increment: false);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C78172
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ToNumeric(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ToNumeric(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=E0D697
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ToNumber(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ToNumber(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1DBEB6
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Negate(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Negate(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0391A7
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint BitwiseNot(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.BitwiseNot(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=BDC173
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Add(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Add(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=5EBE47
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Subtract(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Arithmetic(fuel, at, operands, JsOpcode.Subtract);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=9E0338
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Multiply(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Arithmetic(fuel, at, operands, JsOpcode.Multiply);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=52034B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Divide(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Arithmetic(fuel, at, operands, JsOpcode.Divide);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=64836C
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Remainder(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Arithmetic(fuel, at, operands, JsOpcode.Remainder);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=B2C2B5
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Exponent(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Arithmetic(fuel, at, operands, JsOpcode.Exponent);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=BE45F1
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint BitwiseOr(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Bitwise(fuel, at, operands, JsOpcode.BitwiseOr);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=BF3FB2
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint BitwiseAnd(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Bitwise(fuel, at, operands, JsOpcode.BitwiseAnd);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=641EF7
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint BitwiseXor(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Bitwise(fuel, at, operands, JsOpcode.BitwiseXor);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=117C3F
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ShiftLeft(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Bitwise(fuel, at, operands, JsOpcode.ShiftLeft);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=20196B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ShiftRight(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Bitwise(fuel, at, operands, JsOpcode.ShiftRight);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=660D68
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ShiftRightUnsigned(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Bitwise(fuel, at, operands, JsOpcode.ShiftRightUnsigned);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7B3405
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LessThan(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.LessThan);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F70A92
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LessThanOrEqual(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.LessThanOrEqual);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7BA4BF
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GreaterThan(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.GreaterThan);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7B4D98
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GreaterThanOrEqual(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.GreaterThanOrEqual);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F73E26
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StrictEquals(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.StrictEquals);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=414E3B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StrictNotEquals(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.StrictNotEquals);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=36CCF2
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LooseEquals(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.LooseEquals);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=4E2BDD
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LooseNotEquals(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Compare(fuel, at, operands, JsOpcode.LooseNotEquals);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D7C78D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint InstanceOf(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.InstanceOf(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=62BC19
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint In(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.In(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3EC775
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GetProperty(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.GetProperty(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F48B42
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SetProperty(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SetProperty(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=9DB360
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GetIndex(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.GetIndex(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=5DF25D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SetIndex(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SetIndex(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=BC6C93
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Call(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Call(fuel, at, operands, after);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A82ACD
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Construct(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Construct(fuel, at, operands, after);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=565293
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Return(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Return(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D781D9
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Throw(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Throw(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }
}
