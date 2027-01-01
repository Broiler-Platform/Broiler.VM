// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   135
// Annotated:        135/135
// Exempt:           1
// Human-reviewed:   0/135
// IP risk:          Low
// Security risk:    Critical
// Criteria:         136/136
// Resource impact:  4/10 max
// Unverified:       135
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
    // Broiler-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; Fingerprint=4F9FEB
    // Broiler-Falsified-If: a routine's address stands in another's place, or the array may move
    // Broiler-Human:        PENDING
    internal static long[] Table()
    {
        var context = GC.AllocateArray<long>(UbcCellContext.FirstRoutine + (int)JsCellRoutine.Count, pinned: true);

        void Set(JsCellRoutine routine, delegate* unmanaged<long, long, long, nint, nint> address) =>
            context[UbcCellContext.FirstRoutine + (int)routine] = (long)address;

        Set(JsCellRoutine.Settle, &Settle);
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
        Set(JsCellRoutine.Throw, &Throw);
        Set(JsCellRoutine.NewArguments, &NewArguments);
        Set(JsCellRoutine.LoadNewTarget, &LoadNewTarget);
        Set(JsCellRoutine.RestArguments, &RestArguments);
        Set(JsCellRoutine.DeclareGlobal, &DeclareGlobal);
        Set(JsCellRoutine.DeclareLexical, &DeclareLexical);
        Set(JsCellRoutine.InitialiseLexical, &InitialiseLexical);
        Set(JsCellRoutine.DeleteGlobal, &DeleteGlobal);
        Set(JsCellRoutine.PushObjectScope, &PushObjectScope);
        Set(JsCellRoutine.ResolveName, &ResolveName);
        Set(JsCellRoutine.LoadEvalName, &LoadEvalName);
        Set(JsCellRoutine.StoreEvalName, &StoreEvalName);
        Set(JsCellRoutine.LoadEvalNameWithBase, &LoadEvalNameWithBase);
        Set(JsCellRoutine.DeleteEvalName, &DeleteEvalName);
        Set(JsCellRoutine.WithBaseObject, &WithBaseObject);
        Set(JsCellRoutine.StoreEvalVariable, &StoreEvalVariable);
        Set(JsCellRoutine.SetEvalVariable, &SetEvalVariable);
        Set(JsCellRoutine.NewArray, &NewArray);
        Set(JsCellRoutine.GetObjectBinding, &GetObjectBinding);
        Set(JsCellRoutine.SetObjectBinding, &SetObjectBinding);
        Set(JsCellRoutine.DefineField, &DefineField);
        Set(JsCellRoutine.DefineIndexed, &DefineIndexed);
        Set(JsCellRoutine.SetPrototypeLiteral, &SetPrototypeLiteral);
        Set(JsCellRoutine.DefineAccessor, &DefineAccessor);
        Set(JsCellRoutine.ArrayAppend, &ArrayAppend);
        Set(JsCellRoutine.ArrayHoles, &ArrayHoles);
        Set(JsCellRoutine.SpreadArray, &SpreadArray);
        Set(JsCellRoutine.SpreadObject, &SpreadObject);
        Set(JsCellRoutine.DeleteProperty, &DeleteProperty);
        Set(JsCellRoutine.DeleteIndex, &DeleteIndex);
        Set(JsCellRoutine.Closure, &Closure);
        Set(JsCellRoutine.DefineMethod, &DefineMethod);
        Set(JsCellRoutine.LoadSuperProperty, &LoadSuperProperty);
        Set(JsCellRoutine.LoadSuperPropertyKeepKey, &LoadSuperPropertyKeepKey);
        Set(JsCellRoutine.StoreSuperProperty, &StoreSuperProperty);
        Set(JsCellRoutine.NewClass, &NewClass);
        Set(JsCellRoutine.DefineClassElement, &DefineClassElement);
        Set(JsCellRoutine.RunStaticElements, &RunStaticElements);
        Set(JsCellRoutine.NewPrivateName, &NewPrivateName);
        Set(JsCellRoutine.LoadPrivate, &LoadPrivate);
        Set(JsCellRoutine.StorePrivate, &StorePrivate);
        Set(JsCellRoutine.HasPrivate, &HasPrivate);
        Set(JsCellRoutine.SuperCall, &SuperCall);
        Set(JsCellRoutine.SuperCallSpread, &SuperCallSpread);
        Set(JsCellRoutine.SuperCallForwarded, &SuperCallForwarded);
        Set(JsCellRoutine.RequireCoercible, &RequireCoercible);
        Set(JsCellRoutine.ToPropertyKey, &ToPropertyKey);
        Set(JsCellRoutine.GetTemplateObject, &GetTemplateObject);
        Set(JsCellRoutine.GetTemplateObjectWide, &GetTemplateObjectWide);
        Set(JsCellRoutine.ForInStart, &ForInStart);
        Set(JsCellRoutine.ForInNext, &ForInNext);
        Set(JsCellRoutine.IterateStart, &IterateStart);
        Set(JsCellRoutine.IterateNext, &IterateNext);
        Set(JsCellRoutine.IterateRest, &IterateRest);
        Set(JsCellRoutine.IterateClose, &IterateClose);
        Set(JsCellRoutine.IterateStartAsync, &IterateStartAsync);
        Set(JsCellRoutine.IterateNextAsync, &IterateNextAsync);
        Set(JsCellRoutine.IterateAwaitStep, &IterateAwaitStep);
        Set(JsCellRoutine.IterateCloseAsync, &IterateCloseAsync);
        Set(JsCellRoutine.IterateCloseCheck, &IterateCloseCheck);
        Set(JsCellRoutine.LoadImport, &LoadImport);
        Set(JsCellRoutine.ThrowImmutable, &ThrowImmutable);
        Set(JsCellRoutine.ThrowReferenceError, &ThrowReferenceError);
        Set(JsCellRoutine.ImportCall, &ImportCall);
        Set(JsCellRoutine.ImportMeta, &ImportMeta);
        Set(JsCellRoutine.DisposeScope, &DisposeScope);
        Set(JsCellRoutine.DisposeAdd, &DisposeAdd);
        Set(JsCellRoutine.DisposeFold, &DisposeFold);
        Set(JsCellRoutine.DisposeStep, &DisposeStep);
        Set(JsCellRoutine.DisposeEnd, &DisposeEnd);
        Set(JsCellRoutine.CallEval, &CallEval);
        Set(JsCellRoutine.CallEvalSpread, &CallEvalSpread);
        Set(JsCellRoutine.CallSpread, &CallSpread);
        Set(JsCellRoutine.ConstructSpread, &ConstructSpread);
        Set(JsCellRoutine.EnterBody, &EnterBody);
        Set(JsCellRoutine.YieldDelegate, &YieldDelegate);
        Set(JsCellRoutine.Yield, &Yield);
        Set(JsCellRoutine.Await, &Await);
        Set(JsCellRoutine.Record, &Record);
        Set(JsCellRoutine.Receiver, &Receiver);
        Set(JsCellRoutine.Excess, &Excess);
        Set(JsCellRoutine.Beside, &Beside);
        Set(JsCellRoutine.Exit, &Exit);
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=FE1F24
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadGlobal(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadGlobal(fuel, at, operands);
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=9C5279
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint PushScope(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.PushScope(fuel, at, operands);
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=B55CB5
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint CopyScope(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.CopyScope(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=31AA0D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadArgument(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadArgument(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=3524D5
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint NewObject(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.NewObject(fuel, at, operands);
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=BF8B29
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GetProperty(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.GetProperty(fuel, at, operands, after);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D96D0C
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SetProperty(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SetProperty(fuel, at, operands, after);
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

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7DF84B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint NewArguments(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.NewArguments(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=76AF1D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadNewTarget(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadNewTarget(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7A463E
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint RestArguments(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.RestArguments(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=815FFD
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DeclareGlobal(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DeclareGlobal(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=612A7C
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DeclareLexical(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DeclareLexical(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A71CB8
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint InitialiseLexical(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.InitialiseLexical(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=5B2B99
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DeleteGlobal(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DeleteGlobal(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=EE27D0
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint PushObjectScope(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.PushObjectScope(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A08289
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ResolveName(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ResolveName(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=809A1A
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadEvalName(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadEvalName(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6239B5
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StoreEvalName(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.StoreEvalName(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=52C974
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadEvalNameWithBase(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadEvalNameWithBase(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D4A2EB
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DeleteEvalName(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DeleteEvalName(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=72FFA2
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint WithBaseObject(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.WithBaseObject(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0F85DA
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StoreEvalVariable(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.StoreEvalVariable(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C3BA63
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SetEvalVariable(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SetEvalVariable(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6DD953
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint NewArray(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.NewArray(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=439C9B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GetObjectBinding(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.GetObjectBinding(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=05DD01
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SetObjectBinding(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SetObjectBinding(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=412DE8
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DefineField(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DefineField(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=B9275F
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DefineIndexed(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DefineIndexed(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=4224CE
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SetPrototypeLiteral(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SetPrototypeLiteral(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=361AD9
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DefineAccessor(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DefineAccessor(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=12185E
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ArrayAppend(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ArrayAppend(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=40CB16
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ArrayHoles(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ArrayHoles(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=EAB501
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SpreadArray(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SpreadArray(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A34B3E
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SpreadObject(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SpreadObject(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=561DAA
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DeleteProperty(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DeleteProperty(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7A7935
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DeleteIndex(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DeleteIndex(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=718E66
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Closure(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Closure(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=BB8FF0
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DefineMethod(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DefineMethod(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=51355D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadSuperProperty(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadSuperProperty(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1E6BF3
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadSuperPropertyKeepKey(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadSuperPropertyKeepKey(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=AC1B2F
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StoreSuperProperty(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.StoreSuperProperty(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7FD18E
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint NewClass(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.NewClass(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F109A1
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DefineClassElement(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DefineClassElement(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=458886
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint RunStaticElements(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.RunStaticElements(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A98C0F
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint NewPrivateName(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.NewPrivateName(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DB566B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadPrivate(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadPrivate(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0AE1D1
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint StorePrivate(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.StorePrivate(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=CA0EC7
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint HasPrivate(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.HasPrivate(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=61823D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SuperCall(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SuperCall(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=358F98
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SuperCallSpread(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SuperCallSpread(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1F9ABF
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint SuperCallForwarded(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.SuperCallForwarded(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=CCA172
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint RequireCoercible(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.RequireCoercible(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=7ADFEC
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ToPropertyKey(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ToPropertyKey(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1C34A1
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GetTemplateObject(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.GetTemplateObject(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=51E115
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint GetTemplateObjectWide(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.GetTemplateObjectWide(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=EF2E77
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ForInStart(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ForInStart(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0D64BC
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ForInNext(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ForInNext(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=EFD629
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateStart(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateStart(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=EC6051
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateNext(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateNext(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=FE7171
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateRest(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateRest(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C20F36
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateClose(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateClose(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F4C932
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateStartAsync(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateStartAsync(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=C89971
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateNextAsync(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateNextAsync(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D44626
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateAwaitStep(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateAwaitStep(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=19F1BB
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateCloseAsync(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateCloseAsync(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=353E37
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint IterateCloseCheck(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.IterateCloseCheck(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=650C4E
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint LoadImport(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.LoadImport(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=A20904
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ThrowImmutable(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ThrowImmutable(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=CCF6C8
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ThrowReferenceError(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ThrowReferenceError(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=387EAD
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ImportCall(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ImportCall(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=0B278B
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ImportMeta(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ImportMeta(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=D6D622
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DisposeScope(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DisposeScope(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=CDE3B5
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DisposeAdd(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DisposeAdd(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F1FABA
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DisposeFold(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DisposeFold(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=9F11DA
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DisposeStep(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DisposeStep(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=F4C94C
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint DisposeEnd(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.DisposeEnd(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=FAA0B2
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint CallEval(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.CallEval(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6D754E
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint CallEvalSpread(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.CallEvalSpread(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=02AAB7
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint CallSpread(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.CallSpread(fuel, at, operands, after);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1F8E28
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint ConstructSpread(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.ConstructSpread(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=E14791
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint EnterBody(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.EnterBody(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=EB38BB
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint YieldDelegate(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.YieldDelegate(fuel, at, operands);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=46E8F2
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Yield(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Suspend(fuel, at, operands, JsSuspension.Yield);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=6DA236
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Await(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Suspend(fuel, at, operands, JsSuspension.Await);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=793D09
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Record(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Record(fuel);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=DDAE49
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Receiver(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Receiver(fuel);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=B19C9D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Excess(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Excess(fuel);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=614D4D
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Beside(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Beside(fuel);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=60B859
    // Broiler-Falsified-If: an exception leaves it
    // Broiler-Human:        PENDING
    [UnmanagedCallersOnly]
    private static nint Exit(long fuel, long at, long operands, nint after)
    {
        var run = current!;

        try
        {
            return run.Exit(fuel);
        }
        catch (Exception raised)
        {
            return run.Raise(raised);
        }
    }
}
