// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   112
// Annotated:        112/112
// Exempt:           37
// Human-reviewed:   0/112
// IP risk:          Low
// Security risk:    High
// Criteria:         29/29
// Resource impact:  3/10 max
// Unverified:       112
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Broiler.VM.Profile.JavaScript.Format;
using Broiler.VM.Ubc;

namespace Broiler.VM.Profile.JavaScript;

// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4AD97C
// Broiler-Human:        PENDING
internal sealed unsafe partial class JsEngine
{
    /// <summary>
    /// One run of emitted code over cells: the frame it began with, the frames that code and its routines entered above it, and the
    /// routines themselves. A callback of the library's, an accessor or a job is a run of its own above this one.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The frames are in the instance's memory and emitted code enters and leaves them by itself.</b> A routine is told which one it works for by
    /// <see cref="UbcCellContext.Cells"/>, and <see cref="Arrive"/> brings what the engine keeps of it up to date: how deep the calls
    /// are, and whose source text is running.
    /// </para>
    /// <para>
    /// <b>No exception crosses emitted code.</b> A routine that throws finds the handler itself and answers where it goes on; what no frame of the run catches is
    /// kept, and thrown once emitted code has been left.
    /// </para>
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=0BE0F6
    // Broiler-Falsified-If: a frame is left standing when the run ends, or an exception crosses emitted code
    // Broiler-Human:        PENDING
    internal sealed unsafe partial class JsCellRun
    {
        // Slack for a routine's fuel, so that a run of cheap instructions does not settle at every routine.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=E0BFDC
        // Broiler-Human:        PENDING
        private const long Unsure = 16;

        private readonly JsEngine engine;
        private readonly JsMemory memory;
        private readonly byte* shared;
        private readonly UbcInstructionCounts? counts;
        private readonly View act;
        private readonly List<JsFrameBeside> besides = [];
        private readonly nint* stubs;
        private readonly long* context;
        private readonly nint[] stubMemory;

        private byte* root;
        private JsStackSite site = null!;

        // What was so when the run began, and is again when it ends: how many frames could be entered, how deep the engine was, and what the run around this one had shared.
        private int granted;
        private int depthThen;
        private int usedThen;
        private int floorThen;
        private int leftThen;

        // What the frames of this run share and those of another do not: how far the stack goes, and whose code runs.
        private nint limit;
        private JsRealm realm = null!;

        // How many instructions a late load's step counted that come after the load.
        private int ahead;

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=774824
        // Broiler-Falsified-If: a frame is left standing when the run ends, or an exception crosses emitted code
        // Broiler-Human:        PENDING
        internal JsCellRun(JsEngine engine)
        {
            this.engine = engine;
            memory = engine.Memory;
            shared = memory.Shared;
            counts = engine.counts;
            Context = JsCellRoutines.Table();
            Context[UbcCellContext.Shared] = (long)shared;
            context = (long*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(Context));
            act = new View(memory, besides);
            stubMemory = GC.AllocateArray<nint>(4, pinned: true);
            stubs = (nint*)Unsafe.AsPointer(ref MemoryMarshal.GetArrayDataReference(stubMemory));
        }

        /// <summary>What emitted code is entered with, laid out by <see cref="UbcCellContext"/>.</summary>
        internal long[] Context { get; }

        /// <summary>What no frame of the run caught.</summary>
        internal Exception? Failure { get; private set; }

        /// <summary>What the frame the run began with answered.</summary>
        internal JsValue Result { get; private set; }

        /// <summary>The run this one was begun from, or null.</summary>
        internal JsCellRun? Outer { get; private set; }

        /// <summary>The frame that runs, or that entered the run above.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1E3178
        // Broiler-Human:        PENDING
        internal byte* Top => (byte*)context[UbcCellContext.Cells];

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=785561
        // Broiler-Human:        PENDING
        internal int DepthOfRoot => depthThen;

        // ---- beginning and ending ------------------------------------------------------------------

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=D12D98
        // Broiler-Falsified-If: the run shares the domain, the limit or the depth of the one around it, or its frame lies over another
        // Broiler-Human:        PENDING
        internal void Begin(JsProgram program, int unit, JsEnvironment environment, int records, JsValue thisValue, JsFrameBeside beside, JsValue[] operands, int height, bool flat)
        {
            Failure = null;
            Result = default;
            ahead = 0;
            var row = memory.RowOf(program, unit) ?? throw new JsAbort(JsAbortKind.InternalDefect, "a unit without cells was run over them");
            var outer = memory.Running;
            var above = outer is null ? null : outer.Top + memory.RowAt(*(byte**)(outer.Top + UbcCellFrame.Row)).FrameBytes;
            var frame = memory.Room(above, row.FrameBytes, out var limit);
            var cells = (JsValueCell*)frame;
            var count = (row.FrameBytes - UbcCellFrame.Bytes) / JsValueCell.Bytes;

            for (var cell = 0; cell < count; cell++)
            {
                cells[cell].Tag = JsType.Empty;
            }

            for (var cell = 0; cell < height; cell++)
            {
                memory.Write(cells + cell, in operands[cell]);
            }

            ulong scope;

            // The variables are the frame's own, so the record they were passed in is not one it stands in, and there is no block made of one that has none.
            if (flat && environment.Block == 0)
            {
                var slots = environment.Slots;

                for (var slot = 0; slot < slots.Length; slot++)
                {
                    memory.Write(cells + row.Cells.Bindings + slot, in slots[slot]);
                }

                begun = 0;
                scope = environment.Parent is { } around ? memory.ReferenceTo(around) : 0;
            }
            else
            {
                scope = begun = memory.ReferenceTo(environment);

                if (flat)
                {
                    var slots = environment.Count;

                    for (var slot = 0; slot < slots; slot++)
                    {
                        cells[row.Cells.Bindings + slot] = *JsMemory.SlotOf(scope, 0, slot);
                    }

                    scope = JsMemory.Outer(scope);
                }
            }

            for (var cell = 0; cell < row.Cells.Kept; cell++)
            {
                memory.Write(cells + row.Cells.KeptAt + cell, cell < beside.Arguments.Length ? beside.Arguments[cell] : JsValue.Undefined);
            }

            beside.Back = 0;
            besides.Add(beside);
            *(byte**)(frame + UbcCellFrame.Before) = null;
            *(ulong*)(frame + UbcCellFrame.Scope) = scope;
            *(ulong*)(frame + UbcCellFrame.Block) = beside.Self is { } self ? memory.ReferenceTo(self) : 0;
            *(byte**)(frame + UbcCellFrame.Row) = row.At;
            *(int*)(frame + UbcCellFrame.Passed) = beside.Arguments.Length;
            *(int*)(frame + UbcCellFrame.From) = 0;
            *(int*)(frame + UbcCellFrame.Beside) = besides.Count;
            *(int*)(frame + UbcCellFrame.Records) = records;
            *(int*)(frame + UbcCellFrame.Levels) = 1;
            *(uint*)(frame + UbcCellFrame.Origin) = memory.OriginOf(engine.activeReferrer);
            ((JsValueCell*)(frame + UbcCellFrame.Made))->Tag = JsType.Undefined;
            memory.Write((JsValueCell*)(frame + UbcCellFrame.Receiver), in thisValue);
            row.Stubs.CopyTo(stubMemory, 0);

            *(nint*)(frame + UbcCellFrame.Back) = stubs[(int)UbcCellStub.Exit];
            Context[UbcCellContext.Entry] = stubs[(int)UbcCellStub.Entry];

            // From here on the frame is one the collector finds.
            root = frame;
            Context[UbcCellContext.Cells] = (long)frame;
            Outer = outer;
            memory.Running = this;
            depthThen = engine.depth;
            usedThen = engine.depthUsed;
            floorThen = engine.depthFloor;
            leftThen = *(int*)(shared + UbcShared.Depth);
            this.limit = limit;
            realm = engine.Realm;
            granted = Math.Max(0, Math.Min(engine.depthHeld - usedThen, engine.MaximumCallDepth - depthThen));
            engine.depthFloor = usedThen + granted;
            *(int*)(shared + UbcShared.Depth) = granted;
            Share(outer);
            act.Forget();
            site = engine.TopSite;
            site.Run = this;
        }

        // It is written again and not put back: a handle that waited in a field of this object is one no collection would have found. What the realm says is there already where another run had it be there.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=343D62
        // Broiler-Falsified-If: emitted code finds another realm's domain, functions or receiver than those of the realm the run is in
        // Broiler-Human:        PENDING
        private void Share(JsCellRun? from)
        {
            *(nint*)(shared + UbcShared.StackLimit) = limit;

            if (from is not null && ReferenceEquals(from.realm, realm))
            {
                return;
            }

            *(uint*)(shared + UbcShared.Domain) = memory.DomainOf(realm);
            memory.Acting((int)memory.DomainOf(realm));
            memory.Write((JsValueCell*)(shared + UbcShared.Receiver), JsValue.Object(realm.GlobalObject));
        }

        /// <summary>Lets go of every frame, however the run ended.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=26000E
        // Broiler-Falsified-If: the run around this one goes on with what this one shared
        // Broiler-Human:        PENDING
        internal void End()
        {
            if (root != null)
            {
                besides.Clear();
                engine.depth = depthThen;
                engine.depthUsed = usedThen;
                engine.depthFloor = floorThen;
                *(int*)(shared + UbcShared.Depth) = leftThen;
                *(long*)(shared + UbcShared.Owed) = 0;
                memory.Running = Outer;
                Outer?.Share(this);
                site.Run = null;
            }

            besides.Clear();
            root = null;
            site = null!;
            realm = null!;
            Outer = null;
            Failure = null;
            Result = default;
            Context[UbcCellContext.Cells] = 0;
        }

        /// <summary>The address at which the frame on top goes on with the instruction at <paramref name="pc"/>.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=7C6EF7
        // Broiler-Human:        PENDING
        internal nint At(int pc)
        {
            var row = memory.RowAt(*(byte**)(Top + UbcCellFrame.Row));
            var address = pc == (int)row.Code.CodeOffset ? row.Begins : row.Program.Universal!.AddressOf(engine.universalRunner!, row.Unit, pc);
            return address != 0 ? address : throw new JsAbort(JsAbortKind.InternalDefect, "a native unit has no address for an instruction something arrived at");
        }

        // ---- a routine's beginning -----------------------------------------------------------------

        /// <summary>What every routine that can fail begins with: the frame it works for, the instruction, and the fuel that ran up before it.</summary>
        /// <remarks>
        /// <b>One comparison finds everything that is not so every time.</b> The view forgets its frame where a collection is due, so that a routine which finds the frame it
        /// left has nothing else to ask.
        /// </remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=84C393
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private View Arrive(long fuel, int pc, bool instruction = true)
        {
            var act = this.act;
            var frame = (byte*)context[UbcCellContext.Cells];

            if (frame != act.Expected || *(byte**)(frame + UbcCellFrame.Row) != act.RowAt)
            {
                Another(frame);
            }

            act.Pc = pc;

            // What entering frames has cost is taken here too: whatever is settled before a host can see something has to be all there is. What the routine has the engine charge for is owed as well.
            var owed = engine.owed + fuel + Entering();
            engine.owed = owed;
            engine.defers = true;

            if (counts is not null)
            {
                Count(fuel, pc, instruction);
            }

            if (owed >= OwedMost + Unsure)
            {
                Pay();
            }

            return act;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=02CDBF
        // Broiler-Human:        PENDING
        private void Another(byte* frame)
        {
            if (memory.Due)
            {
                memory.Collect();
            }

            Moved(frame);

            if (memory.Due)
            {
                act.Forget();
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4D1423
        // Broiler-Human:        PENDING
        private void Count(long fuel, int pc, bool instruction)
        {
            counts!.CountEmitted((ulong)fuel);

            if (instruction)
            {
                Done(pc);
            }
        }

        /// <summary>Has the next routine look again, because a collection is due.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D3C118
        // Broiler-Human:        PENDING
        internal void Look() => act.Forget();

        // What entering frames has cost since it was last taken.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=430D3F
        // Broiler-Human:        PENDING
        internal long Entering()
        {
            var cost = *(long*)(shared + UbcShared.Owed);
            *(long*)(shared + UbcShared.Owed) = 0;
            return cost;
        }

        // The instruction itself is not settled before it has run: a throw out of it leaves it to whoever catches it.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=34FBB6
        // Broiler-Human:        PENDING
        private void Pay()
        {
            engine.owed -= Unsure;
            engine.Settle();
            engine.owed = Unsure;
            memory.Look();
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F38388
        // Broiler-Falsified-If: the engine counts another depth than there are frames, or runs under another function's referrer
        // Broiler-Human:        PENDING
        private void Moved(byte* frame)
        {
            act.Move(frame);
            var used = granted - *(int*)(shared + UbcShared.Depth);
            engine.depth = depthThen + used;
            engine.depthUsed = usedThen + used;

            // It is nearly always the same, and writing a reference costs more than asking.
            if (memory.Origin(*(uint*)(frame + UbcCellFrame.Origin)) is var referrer && !ReferenceEquals(engine.activeReferrer, referrer))
            {
                engine.activeReferrer = referrer;
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DDC6E7
        // Broiler-Human:        PENDING
        private void Done(int pc)
        {
            if (counts is not null)
            {
                counts.CountEmitted(unchecked((ulong)-1L));
                counts.CountRoutine(true, act.Code[pc]);
            }
        }

        // ---- a failure -----------------------------------------------------------------------------

        /// <summary>Finds who catches what a routine threw, and answers where the run goes on, or zero when nobody here does.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=291BB9
        // Broiler-Falsified-If: a throw is caught by a handler that does not cover where its frame stood
        // Broiler-Human:        PENDING
        internal nint Raise(Exception raised)
        {
            try
            {
                if (ahead != 0)
                {
                    counts?.CountEmitted(unchecked((ulong)-(long)ahead));
                    ahead = 0;
                }

                engine.owed += Entering();
                var frame = Top;
                Moved(frame);

                if (raised is JsThrow thrown && Handled(frame))
                {
                    var pc = act.Pc;

                    while (!TryLand(frame, pc, thrown.Value, onlyFinally: false))
                    {
                        pc = *(int*)(frame + UbcCellFrame.From);
                        frame = Pop(frame);
                    }

                    return At(landed);
                }

                if (raised is JsReturnSignal forced && TryLand(frame, act.Pc, JsValue.Object(new JsForcedReturn(forced.Value)), onlyFinally: true))
                {
                    return At(landed);
                }
            }
            catch (Exception failure)
            {
                raised = failure;
            }

            Failure = raised;
            return 0;
        }

        private int landed;

        // Whether a frame of the run catches a throw out of the one on top. If none does the throw leaves the run, unless what ran before it cannot be paid for: that is how the run ends then.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4A4BAF
        // Broiler-Human:        PENDING
        private bool Handled(byte* frame)
        {
            for (var pc = act.Pc; ; frame = *(byte**)(frame + UbcCellFrame.Before))
            {
                var row = memory.RowAt(*(byte**)(frame + UbcCellFrame.Row));

                if (TryFindHandler(row.Program, row.Unit, pc, out _))
                {
                    return true;
                }

                if (frame == root)
                {
                    engine.Settle();
                    return false;
                }

                pc = *(int*)(frame + UbcCellFrame.From);
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=7743A5
        // Broiler-Falsified-If: a frame goes on in another scope than its handler's
        // Broiler-Human:        PENDING
        private bool TryLand(byte* frame, int pc, JsValue value, bool onlyFinally)
        {
            var row = memory.RowAt(*(byte**)(frame + UbcCellFrame.Row));

            if (!(onlyFinally ? TryFindFinally(row.Program, row.Unit, pc, out var region) : TryFindHandler(row.Program, row.Unit, pc, out region)))
            {
                return false;
            }

            ref var records = ref *(int*)(frame + UbcCellFrame.Records);

            for (; records > region.ScopeDepth + 1; records--)
            {
                *(ulong*)(frame + UbcCellFrame.Scope) = JsMemory.Outer(*(ulong*)(frame + UbcCellFrame.Scope));
            }

            memory.Write((JsValueCell*)frame + (int)region.StackHeight, in value);
            landed = (int)region.Handler;
            return true;
        }

        /// <summary>Lets go of a frame that somebody entered, and answers the one that did.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=941CB0
        // Broiler-Falsified-If: what is kept beside a frame outlives it, or another frame's goes with it
        // Broiler-Human:        PENDING
        private byte* Pop(byte* frame)
        {
            if (*(int*)(frame + UbcCellFrame.Beside) != 0)
            {
                besides.RemoveAt(besides.Count - 1);
            }

            var caller = *(byte**)(frame + UbcCellFrame.Before);
            Context[UbcCellContext.Cells] = (long)caller;
            *(int*)(shared + UbcShared.Depth) += *(int*)(frame + UbcCellFrame.Levels);
            Moved(caller);
            return caller;
        }

        // ---- places --------------------------------------------------------------------------------

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=30DA48
        // Broiler-Human:        PENDING
        private JsValue Read(View act, int place)
        {
            Read(act, place, out var value);
            return value;
        }

        /// <summary>The value at a place, made where it is wanted.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2140AE
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Read(View act, int place, out JsValue value)
        {
            if (place >= 0)
            {
                memory.Read((JsValueCell*)act.At + place, out value);
                return;
            }

            Elsewhere(act, place, out value);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9C05B1
        // Broiler-Human:        PENDING
        private void Elsewhere(View act, int place, out JsValue value)
        {
            switch (JsPlace.KindOf(place))
            {
                case JsPlace.Undefined: value = JsValue.Undefined; return;
                case JsPlace.Null: value = JsValue.Null; return;
                case JsPlace.True: value = JsValue.True; return;
                case JsPlace.False: value = JsValue.False; return;
                case JsPlace.This: value = act.ThisValue; return;
                case JsPlace.Constant: value = act.Program.Constants[JsPlace.PayloadOf(place)]; return;
            }

            // The load is an instruction of its own, and is the one that throws. The step counted those behind it too, which are not owed before it has an answer.
            var pc = act.Pc;
            ref readonly var load = ref act.Loads[JsPlace.PayloadOf(place)];
            ahead = load.Ahead;
            engine.owed -= load.Ahead;
            act.Pc = load.Pc;
            Done(load.Pc);

            switch (load.Kind)
            {
                case JsCellLoadKind.Global:
                    value = engine.GetGlobal(act.Program, load.Pc, act.Names[load.Slot], orUndefined: false);
                    break;

                case JsCellLoadKind.Scoped:
                    var slot = JsMemory.SlotOf(act.Scope, load.Outward, load.Slot);
                    value = slot != null ? memory.Read(slot) : default;
                    break;

                case JsCellLoadKind.This:
                    value = act.ThisBinding is { } cell ? cell.Value : act.ThisValue;
                    break;

                default:
                    value = engine.GetGlobal(act.Program, load.Pc, act.Names[load.Slot], orUndefined: true);
                    break;
            }

            if (value.IsEmpty)
            {
                Refuse(act, in load);
            }

            act.Pc = pc;
            engine.owed += load.Ahead;
            ahead = 0;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=514965
        // Broiler-Human:        PENDING
        private void Refuse(View act, in JsCellLoad load)
        {
            if (load.Kind == JsCellLoadKind.This && act.ThisBinding is { } cell)
            {
                _ = engine.ThisBinding(cell);
            }

            if (load.Kind == JsCellLoadKind.Scoped && JsMemory.SlotOf(act.Scope, load.Outward, load.Slot) == null)
            {
                throw new JsAbort(JsAbortKind.InternalDefect, "a scoped load names a record or a slot that is not there");
            }

            engine.ThrowReferenceError("Cannot access a binding before initialisation");
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=02F007
        // Broiler-Human:        PENDING
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private nint Write(View act, long at, in JsValue value)
        {
            memory.Write((JsValueCell*)act.At + (int)(at >> 32), in value);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C54990
        // Broiler-Human:        PENDING
        private static nint Answer(View act, long at, bool truth)
        {
            var cell = (int)(at >> 32);

            // Below zero: whether a truth goes to the target, or the cell a truth is written to turned round.
            switch (cell)
            {
                case -2: return truth ? 2 : 1;
                case -3: return truth ? 1 : 2;
            }

            if (cell < 0)
            {
                cell = ~(cell + 8);
                truth = !truth;
            }

            var written = (JsValueCell*)act.At + cell;
            written->Put(truth ? BitConverter.DoubleToUInt64Bits(1) : 0, JsType.Boolean);
            return 1;
        }

        // ---- the routines of the core --------------------------------------------------------------

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DAA923
        // Broiler-Human:        PENDING
        internal nint Settle(long fuel)
        {
            counts?.CountEmitted((ulong)fuel);
            engine.owed += fuel + Entering();
            engine.Settle();
            memory.Look();
            return 1;
        }

        /// <summary>The frame the run began with was left, with the answer emitted code put where it is shared.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DCD618
        // Broiler-Human:        PENDING
        internal nint Exit(long fuel)
        {
            counts?.CountEmitted((ulong)fuel);
            engine.owed += fuel + Entering();
            Result = memory.Read((JsValueCell*)(shared + UbcShared.Answer));
            return 0;
        }

        /// <summary>A frame something was kept beside was left. The answer is no frame's now, so nothing is collected here.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=18A600
        // Broiler-Falsified-If: the frame returns anywhere but where it was entered from
        // Broiler-Human:        PENDING
        internal nint Beside(long fuel)
        {
            counts?.CountEmitted((ulong)fuel);
            engine.owed += fuel;
            var back = besides[^1].Back;
            besides.RemoveAt(besides.Count - 1);
            return back;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=52FF33
        // Broiler-Human:        PENDING
        internal nint Record(long fuel)
        {
            Begins(fuel);
            var row = memory.RowAt(*(byte**)(Top + UbcCellFrame.Row));
            var front = Top + *(long*)(row.At + UbcUnitRow.First);
            var slots = (int)row.Code.ScopeSlots;
            memory.Prepare(slots);
            *(ulong*)(Top + UbcCellFrame.Scope) =
                memory.RecordFrom(slots, *(ulong*)(Top + UbcCellFrame.Scope), (JsValueCell*)front, row.Code.BindsParameters ? 0 : (int)row.Code.ParameterCount);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=70C2BA
        // Broiler-Human:        PENDING
        internal nint Receiver(long fuel)
        {
            Begins(fuel);
            var receiver = (JsValueCell*)(Top + UbcCellFrame.Receiver);
            memory.Write(receiver, JsValue.Object(engine.ToObjectIn(engine.Realm, memory.Read(receiver))));
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9C2EEF
        // Broiler-Human:        PENDING
        internal nint Excess(long fuel)
        {
            counts?.CountEmitted((ulong)fuel);
            engine.owed += fuel;

            if (*(int*)(Top + UbcCellFrame.Beside) == 0)
            {
                var row = memory.RowAt(*(byte**)(Top + UbcCellFrame.Row));
                var count = *(int*)(Top + UbcCellFrame.Passed);
                Keep(Top, new JsFrameBeside { Passed = memory.RecordFrom(count, 0, (JsValueCell*)(Top + *(long*)(row.At + UbcUnitRow.First)), count), Memory = memory });
            }

            return 1;
        }

        // What stands in front of a unit's first instruction counts no instruction of its own.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=640D95
        // Broiler-Human:        PENDING
        private void Begins(long fuel)
        {
            if (memory.Due)
            {
                memory.Collect();
            }

            counts?.CountEmitted((ulong)fuel);
            engine.owed += fuel;
            Moved(Top);
            act.Pc = (int)act.Row.Code.CodeOffset;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=08625C
        // Broiler-Falsified-If: the frame returns without what is kept beside it being let go of
        // Broiler-Human:        PENDING
        private void Keep(byte* frame, JsFrameBeside beside)
        {
            beside.Back = *(nint*)(frame + UbcCellFrame.Back);
            besides.Add(beside);
            *(int*)(frame + UbcCellFrame.Beside) = besides.Count;
            *(nint*)(frame + UbcCellFrame.Back) = stubs[(int)UbcCellStub.Beside];
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DFEAA5
        // Broiler-Human:        PENDING
        internal nint LoadScoped(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var load = new JsCellLoad(JsCellLoadKind.Scoped, act.Pc, (int)(operands >> 32), (int)operands);
            var slot = JsMemory.SlotOf(act.Scope, load.Outward, load.Slot);

            if (slot == null || slot->Tag == JsType.Empty)
            {
                Refuse(act, in load);
            }

            ((JsValueCell*)act.At)[(int)(at >> 32)] = *slot;
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C710BC
        // Broiler-Human:        PENDING
        internal nint LoadGlobal(long fuel, long at, long operands)
        {
            // The complement of the name is told where one that nobody declared is `undefined`, as it is for `typeof`.
            var act = Arrive(fuel, (int)at);
            var asked = (int)operands;
            var name = act.Names[asked < 0 ? ~asked : asked];
            RememberGlobal(act, (int)(operands >> 32), name, writes: false);
            return Write(act, at, engine.GetGlobal(act.Program, act.Pc, name, orUndefined: asked < 0));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=20592F
        // Broiler-Human:        PENDING
        internal nint Load(long fuel, long at, long operands)
        {
            // A move is no instruction, and the load an operand stands for counts itself.
            var act = Arrive(fuel, (int)at, instruction: false);
            return Write(act, at, Read(act, (int)operands));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C30FC0
        // Broiler-Human:        PENDING
        internal nint Unbound(long fuel, long at)
        {
            _ = Arrive(fuel, (int)at);
            engine.ThrowReferenceError("Cannot access a binding before initialisation");
            return 0;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=15DA90
        // Broiler-Human:        PENDING
        internal nint StoreScoped(long fuel, long at, long operands, bool initialises)
        {
            var act = Arrive(fuel, (int)at);
            Read(act, (int)operands, out var value);
            ref readonly var store = ref act.Loads[(int)(operands >> 32)];
            var slot = JsMemory.SlotOf(act.Scope, store.Outward, store.Slot);

            if (slot == null || (!initialises && slot->Tag == JsType.Empty))
            {
                Refuse(act, in store);
                return 0;
            }

            memory.Write(slot, in value);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9DF34C
        // Broiler-Human:        PENDING
        internal nint StoreGlobal(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            Read(act, (int)operands, out var value);
            var program = act.Program;
            var name = act.Names[(int)(operands >> 32)];
            engine.SetGlobal(program, act.Pc, name, value, act.Row.Code.IsStrictAt(act.Pc));
            RememberGlobal(act, (int)(at >> 32), name, writes: true);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=114F24
        // Broiler-Human:        PENDING
        internal nint PushScope(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            memory.Prepare((int)operands);
            act.Scope = memory.RecordFrom((int)operands, act.Scope, null, 0);
            act.Records++;
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A546FD
        // Broiler-Human:        PENDING
        internal nint PopScope(long fuel, long at)
        {
            var act = Arrive(fuel, (int)at);
            act.Scope = JsMemory.Outer(act.Scope);
            act.Records--;
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=55F5A6
        // Broiler-Human:        PENDING
        internal nint CopyScope(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            memory.Prepare((int)operands);
            act.Scope = memory.RecordFrom((int)operands, JsMemory.Outer(act.Scope), JsMemory.SlotOf(act.Scope, 0, 0), JsMemory.SlotsOf(act.Scope));
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=288E99
        // Broiler-Human:        PENDING
        internal nint LoadArgument(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var index = (int)(operands >> 32);
            return Write(act, at, index < act.Arguments.Length ? act.Arguments[index] : JsValue.Undefined);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=29B5EE
        // Broiler-Human:        PENDING
        internal nint NewObject(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            memory.Prepare(0);
            var root = JsObject.RootUnder(realm.ObjectPrototype, JsShapeKind.Plain);
            var members = act.Operands[(int)(operands >> 32)];
            JsShape? shape = root;

            // What objects came to have that began with these members says how much space this one needs. Before the first of them there is no such shape, and the site is not told yet.
            for (var member = 0; member < members.Length && shape is not null; member++)
            {
                shape = shape.Known(act.Names[members[member]]);
            }

            if (shape is null && *(int*)(SiteAt(act, (int)operands) + Misses) > 1)
            {
                shape = root;
            }

            var room = shape?.Expect(ReferenceEquals(shape, root) ? JsShape.RoomiestBare : JsShape.Roomiest) ?? JsShape.Room(members.Length);
            Made(act, at, memory.NewPlain(root, room));

            if (shape is null)
            {
                Miss(SiteAt(act, (int)operands));
                return 1;
            }

            RememberMaking(act, (int)operands, memory.NumberOf(root), room, *(uint*)(shared + UbcShared.Domain));
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=0CB1E1
        // Broiler-Human:        PENDING
        private static void Made(View act, long at, ulong reference) => ((JsValueCell*)act.At + (int)(at >> 32))->Put(reference, JsValueCell.Laid);

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=9E7B6A
        // Broiler-Human:        PENDING
        internal nint TypeOf(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var tag = CellAt(act, (int)operands)->Tag;

            if (tag == JsType.Object)
            {
                // The tag says nothing of an object that is named by its handle: it may be called or not, or be the one kind that is said to be undefined.
                tag = Read(act, (int)operands).TypeOf() switch { "function" => JsValueCell.Enterable, "object" => JsValueCell.Laid, _ => JsType.Undefined };
            }

            ((JsValueCell*)act.At)[(int)(at >> 32)] = *memory.TypeName(tag);
            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=44CFDA
        // Broiler-Human:        PENDING
        internal nint Truth(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Answer(act, at, Read(act, (int)operands).ToBooleanValue());
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D7F263
        // Broiler-Human:        PENDING
        internal nint Stepped(long fuel, long at, long operands, bool increment)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.NumericStep(Read(act, (int)operands), increment));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1C9D68
        // Broiler-Human:        PENDING
        internal nint ToNumeric(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.ToNumeric(Read(act, (int)operands)));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=192AFE
        // Broiler-Human:        PENDING
        internal nint ToNumber(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, JsValue.Number(engine.ToNumber(Read(act, (int)operands))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=66107E
        // Broiler-Human:        PENDING
        internal nint Negate(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.Negated(Read(act, (int)operands)));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2B3006
        // Broiler-Human:        PENDING
        internal nint BitwiseNot(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            return Write(act, at, engine.Inverted(Read(act, (int)operands)));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B7526C
        // Broiler-Human:        PENDING
        internal nint Add(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);

            if (CellAt(act, (int)operands) is var cell && memory.Joins(cell))
            {
                Read(act, (int)(operands >> 32), out var behind);

                if (behind.Type is JsType.String or JsType.Number)
                {
                    memory.Join((JsValueCell*)act.At + (int)(at >> 32), cell, engine.ToStringValue(behind));
                    return 1;
                }
            }

            Read(act, (int)operands, out var left);
            Read(act, (int)(operands >> 32), out var right);
            return Write(act, at, left.IsNumber && right.IsNumber ? JsValue.Number(left.AsNumber() + right.AsNumber()) : engine.Add(left, right));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=A1D7E3
        // Broiler-Human:        PENDING
        internal nint Arithmetic(long fuel, long at, long operands, JsOpcode opcode)
        {
            var act = Arrive(fuel, (int)at);
            Read(act, (int)operands, out var left);
            return Write(act, at, engine.Arithmetic(opcode, left, Read(act, (int)(operands >> 32))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=DCB0CB
        // Broiler-Human:        PENDING
        internal nint Bitwise(long fuel, long at, long operands, JsOpcode opcode)
        {
            var act = Arrive(fuel, (int)at);
            Read(act, (int)operands, out var left);
            return Write(act, at, engine.Bitwise(opcode, left, Read(act, (int)(operands >> 32))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1BDE29
        // Broiler-Human:        PENDING
        internal nint Compare(long fuel, long at, long operands, JsOpcode opcode)
        {
            var act = Arrive(fuel, (int)at);
            var equality = opcode is JsOpcode.StrictEquals or JsOpcode.StrictNotEquals or JsOpcode.LooseEquals or JsOpcode.LooseNotEquals;

            if (equality && Alike(CellAt(act, (int)operands), CellAt(act, (int)(operands >> 32)), opcode is JsOpcode.StrictEquals or JsOpcode.StrictNotEquals) is { } alike)
            {
                return Answer(act, at, alike == opcode is JsOpcode.StrictEquals or JsOpcode.LooseEquals);
            }

            Read(act, (int)operands, out var left);
            Read(act, (int)(operands >> 32), out var right);

            if (equality)
            {
                memory.AskBoth(CellAt(act, (int)operands), CellAt(act, (int)(operands >> 32)));
            }

            return Answer(act, at, engine.Compared(opcode, in left, in right));
        }

        /// <summary>
        /// Whether two cells hold the same value, where they say so themselves; null where a text, a number or a handle has to be asked, or a loose comparison converts. No object is made
        /// for what lies in a block.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=FB939D
        // Broiler-Falsified-If: it answers otherwise than the comparison of the two values, or answers one that is charged for
        // Broiler-Human:        PENDING
        private static bool? Alike(JsValueCell* left, JsValueCell* right, bool strict)
        {
            if (left == null || right == null)
            {
                return null;
            }

            var (one, other) = (left->Tag, right->Tag);

            if (one == other)
            {
                return one switch
                {
                    JsType.Undefined or JsType.Null => true,
                    JsType.Boolean or JsValueCell.Enterable or JsValueCell.Laid => left->Word == right->Word,
                    _ => null,
                };
            }

            // One object may be named by its handle here and by its block there.
            if (one is JsType.Empty or JsType.Object || other is JsType.Empty or JsType.Object)
            {
                return null;
            }

            // Two of different types: never the same if nothing is converted, which happens to neither of two objects, nor to one beside a value that is none.
            return strict || (one >= JsValueCell.Enterable || one <= JsType.Null) && (other >= JsValueCell.Enterable || other <= JsType.Null) && !(one <= JsType.Null && other <= JsType.Null) ? false : null;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=FC854D
        // Broiler-Human:        PENDING
        internal nint InstanceOf(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var places = act.Operands[(int)operands];
            var subject = CellAt(act, places[0]);

            if (subject != null && !JsPlace.IsLate(places[1]))
            {
                Read(act, places[1], out var whose);

                if (Descends(subject, in whose) is { } descends)
                {
                    RememberDescent(act, (int)(operands >> 32), subject, (JsScriptFunction)whose.AsObject(), descends);
                    return Write(act, at, JsValue.Boolean(descends));
                }
            }

            Read(act, places[0], out var left);
            return Write(act, at, JsValue.Boolean(engine.InstanceOf(left, Read(act, places[1]))));
        }

        /// <summary>
        /// Whether what a cell holds is an instance of a function, where nothing of the program's is asked: the function has no <c>Symbol.hasInstance</c> of its own, and the one it inherits
        /// from the realm's <c>Function.prototype</c> cannot be changed. Null for anything else. No object is made for what lies in a block.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=DD1AFC
        // Broiler-Falsified-If: it answers otherwise than the instanceof of the bytecode form, or for a function whose Symbol.hasInstance a program defined
        // Broiler-Human:        PENDING
        private bool? Descends(JsValueCell* subject, in JsValue whose)
        {
            if (whose.AsObjectOrNull() is not JsScriptFunction function || function.HasSymbols || !ReferenceEquals(function.StoredPrototype, engine.Realm.FunctionPrototype))
            {
                return null;
            }

            if (subject->Tag != JsValueCell.Laid)
            {
                return subject->Tag is JsType.Empty or JsType.Object or JsValueCell.Enterable ? null : false;
            }

            if (function.FindData("prototype", out _) is not (>= 0 and var at) || function.Slot(at).AsObjectOrNull() is not { } target || !memory.TryPrototypeOf(subject->Word, out var above))
            {
                return null;
            }

            for (; above is not null; above = above.StoredPrototype)
            {
                if (ReferenceEquals(above, target))
                {
                    return true;
                }

                // It is asked what it inherits from by calling the program.
                if (above is JsProxy)
                {
                    return null;
                }
            }

            return false;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4A5E76
        // Broiler-Human:        PENDING
        internal nint In(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            Read(act, (int)operands, out var left);
            return Write(act, at, JsValue.Boolean(engine.Contains(left, Read(act, (int)(operands >> 32)))));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=3C7613
        // Broiler-Human:        PENDING
        internal nint GetProperty(long fuel, long at, long operands, nint after)
        {
            var act = Arrive(fuel, (int)at);
            var site = (int)(operands >> 32);

            var cell = CellAt(act, (int)operands);

            if (Asks(act, site, cell) is var asked && asked != null &&
                memory.Accessors(asked, cell->Word)?.Getter is JsScriptFunction getter && Access(act, getter, (int)operands, default, after) is var entry and not 0)
            {
                return entry;
            }

            if (IsUnmade(cell))
            {
                Make(act, cell);
            }

            Read(act, (int)operands, out var target);
            var name = act.Names[act.Sites[site]];

            if (Lies(act, (int)operands, in target) is { } subject)
            {
                RememberRead(act, site, subject, name);
            }
            else if (target.Type is JsType.String or JsType.Object)
            {
                RememberNoted(act, site, in target, name);
            }

            var value = engine.GetNamed(in target, act.Program, act.Pc, name);
            Spare();
            return Write(act, at, in value);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=BC27CE
        // Broiler-Human:        PENDING
        internal nint SetProperty(long fuel, long at, long operands, nint after)
        {
            var act = Arrive(fuel, (int)at);
            var site = (int)(at >> 32);

            var cell = CellAt(act, (int)operands);
            var given = (int)(operands >> 32);

            if (!JsPlace.IsLate(given) && Asks(act, site, cell) is var asked && asked != null &&
                memory.Accessors(asked, cell->Word)?.Setter is JsScriptFunction setter && Access(act, setter, (int)operands, new ReadOnlySpan<int>(in given), after) is var entry and not 0)
            {
                return entry;
            }

            Read(act, (int)operands, out var target);
            Read(act, (int)(operands >> 32), out var value);
            var program = act.Program;
            var name = act.Names[act.Sites[site]];
            var subject = Lies(act, (int)operands, in target);
            var before = subject is null ? null : RememberWrite(act, site, subject, name);
            engine.SetNamed(in target, program, act.Pc, name, in value, act.Row.Code.IsStrictAt(act.Pc));

            if (before is not null)
            {
                RememberAdded(act, site, subject!, before, name);
            }

            return 1;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=D9FA1E
        // Broiler-Human:        PENDING
        internal nint GetIndex(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);

            if (CellAt(act, (int)operands) is var unmade && IsUnmade(unmade))
            {
                if (PassedAt(act, Read(act, (int)(operands >> 32))) is { IsEmpty: false } passed)
                {
                    return Write(act, at, in passed);
                }

                Make(act, unmade);
            }

            Read(act, (int)operands, out var target);
            Read(act, (int)(operands >> 32), out var key);
            _ = Lies(act, (int)operands, in target);
            memory.Ask(CellAt(act, (int)operands));
            return Write(act, at, engine.GetIndexed(target, key));
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E8F80D
        // Broiler-Human:        PENDING
        internal nint SetIndex(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            var places = act.Operands[(int)operands];
            Read(act, places[0], out var target);
            Read(act, places[1], out var key);
            Read(act, places[2], out var value);

            if (Lies(act, places[0], in target) is JsArray array)
            {
                RememberAppend(act, (int)(operands >> 32), array);
            }

            engine.SetIndexed(target, key, value, act.Row.Code.IsStrictAt(act.Pc));
            return 1;
        }

        // ---- calls ---------------------------------------------------------------------------------

        /// <summary>A call emitted code could not make itself: of the library's function, or of one that needs something kept beside its frame.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=03786C
        // Broiler-Human:        PENDING
        internal nint Call(long fuel, long at, long operands, nint after)
        {
            var act = Arrive(fuel, (int)at);
            var places = act.Operands[(int)operands];
            Read(act, places[0], out var callee);
            Read(act, places[1], out var receiver);

            if (act.Cells.Unmade != JsPlace.None)
            {
                if (places.Length == 4 && IsUnmade(CellAt(act, places[3])) && IsUnmade((JsValueCell*)act.At + act.Cells.Unmade) &&
                    callee.AsObjectOrNull() is JsNativeFunction { Forwards: JsForwards.Gathered } apply && ReferenceEquals(apply.Realm, engine.Realm) &&
                    receiver.AsObjectOrNull() is JsScriptFunction whom && Enters(whom, constructing: false))
                {
                    memory.Acts(apply);

                    if (HandOn(act, whom, places[2], after) is var next and not 0)
                    {
                        return next;
                    }
                }

                for (var place = 2; place < places.Length; place++)
                {
                    if (CellAt(act, places[place]) is var operand && IsUnmade(operand))
                    {
                        Make(act, operand);
                    }
                }
            }

            if (callee.AsObjectOrNull() is JsScriptFunction function)
            {
                var enters = Enters(function, constructing: false);

                // A CALL THAT GIVES UP ITS FRAME GIVES IT UP HERE: strict code in tail position, unless it is a construction.
                if ((int)(operands >> 32) < 0 && Replaces(act, callee) is not null)
                {
                    return CallInPlace(act, function, receiver, Gather(act, places, 2), enters);
                }

                if (enters && Enter(act, function, in receiver, places, 2, null, after) is var entry and not 0)
                {
                    return entry;
                }
            }

            if (callee.AsObjectOrNull() is JsNativeFunction native && ReferenceEquals(native.Realm, engine.Realm))
            {
                if (native.Forwards != JsForwards.None && receiver.AsObjectOrNull() is JsScriptFunction target && Enters(target, constructing: false))
                {
                    memory.Acts(native);

                    if (Forward(act, native.Forwards, target, places, at, after) is var entry and not 0)
                    {
                        return entry;
                    }
                }

                if (native.IsDirect && places.Length - 2 <= JsOperands.Most)
                {
                    if (native.Act != UbcCellAct.None)
                    {
                        memory.Acts(native);

                        if (native.Act is UbcCellAct.UnitAt or UbcCellAct.TextAt)
                        {
                            memory.Ask(CellAt(act, places[1]));
                        }
                        else if (native.Act == UbcCellAct.Push && Lies(act, places[1], in receiver) is JsArray array &&
                            act.Cells.CallSites.TryGetValue((int)operands, out var pushes))
                        {
                            RememberAppend(act, pushes, array);
                        }
                    }

                    var operands4 = default(JsOperands);

                    for (var index = 2; index < places.Length; index++)
                    {
                        Read(act, places[index], out operands4[index - 2]);
                    }

                    var answer = engine.CallDirect(native, receiver, ((ReadOnlySpan<JsValue>)operands4)[..(places.Length - 2)]);
                    Spare();
                    return Write(act, at, in answer);
                }
            }

            var given = engine.CallOwing(callee, receiver, Gather(act, places, 2));

            if (callee.AsObject() is JsNativeFunction { Makes: true } && given.AsObjectOrNull() is JsArray list && memory.TryLay(list, out var laid))
            {
                Made(act, at, laid);
                return 1;
            }

            return Write(act, at, in given);
        }

        /// <summary>Enters a function through `apply` with what the frame on top was passed itself; zero for one a run of its own is begun for.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=90543B
        // Broiler-Falsified-If: the function gets another receiver or argument than `apply` with the frame's `arguments` gives it, or the call costs another amount or depth
        // Broiler-Human:        PENDING
        private nint HandOn(View act, JsScriptFunction target, int receiver, nint back)
        {
            var frame = Above(act, target, out var reference);
            var count = *(int*)(act.At + UbcCellFrame.Passed);

            if (frame == null || count > byte.MaxValue || JsPlace.IsLate(receiver))
            {
                return 0;
            }

            // They are where the caller wrote them, in a record where they were too many for that, or values where the frame is the one the run began with.
            var cells = count <= act.Cells.Kept ? (JsValueCell*)act.At + act.Cells.KeptAt : act.Beside is { Passed: var record and not 0 } ? JsMemory.SlotOf(record, 0, 0) : null;
            var values = cells == null ? act.Beside!.Arguments : null;

            engine.owed += (long)CallCharge;
            Deepen();
            --*(int*)(shared + UbcShared.Depth);

            try
            {
                // The list costs a unit for each it has.
                engine.owed += count;
                return Entered(act, target, memory.RowOf(target.Program, target.Unit)!, reference, frame, receiver, default, cells, values, count, 0, back, levels: 2);
            }
            catch
            {
                ++*(int*)(shared + UbcShared.Depth);
                Moved(act.At);
                throw;
            }
        }

        // Whether an operand is the unit's `arguments` before anybody needed the object: nothing else is empty in an operand.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=799F96
        // Broiler-Human:        PENDING
        private static bool IsUnmade(JsValueCell* cell) => cell != null && cell->Tag == JsType.Empty;

        // The object is needed after all, and is the one from here on: the unit's variable has it, and so does every operand that is asked for it.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=3; Fingerprint=1DB04D
        // Broiler-Falsified-If: the operand and the binding hold two objects, or one that says otherwise than one made when the function began
        // Broiler-Human:        PENDING
        private void Make(View act, JsValueCell* operand)
        {
            var binding = (JsValueCell*)act.At + act.Cells.Unmade;

            if (IsUnmade(binding))
            {
                memory.Write(binding, ArgumentsOf(act));
            }

            *operand = *binding;
        }

        // What an index says of an `arguments` nobody needed yet: one that was passed, `undefined` where nothing was and nobody has any, and empty where the object itself has to say.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B62BC4
        // Broiler-Falsified-If: it answers another value than the object made when the function began would have now
        // Broiler-Human:        PENDING
        private JsValue PassedAt(View act, in JsValue key)
        {
            if (!IsUnmade((JsValueCell*)act.At + act.Cells.Unmade) || !key.IsNumber || (int)key.AsNumber() is var index && (index != key.AsNumber() || index < 0))
            {
                return default;
            }

            if (index < *(int*)(act.At + UbcCellFrame.Passed))
            {
                return index < act.Cells.Kept ? memory.Read((JsValueCell*)act.At + act.Cells.KeptAt + index) : act.Beside!.Arguments[index];
            }

            return realm.ObjectPrototype.HasOwnProperty(JsNumberFormat.ToUintString((uint)index)) ? default : JsValue.Undefined;
        }

        // The cell a place is, or null for one that is none.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=18F815
        // Broiler-Human:        PENDING
        private JsValueCell* CellAt(View act, int place) =>
            place >= 0 ? (JsValueCell*)act.At + place
            : JsPlace.KindOf(place) switch
            {
                JsPlace.This => (JsValueCell*)(act.At + UbcCellFrame.Receiver),
                JsPlace.Constant => *(JsValueCell**)(act.RowAt + UbcUnitRow.Held) + JsPlace.PayloadOf(place),
                _ => null,
            };

        /// <summary>
        /// Enters the function that <c>call</c> or <c>apply</c> was called on, in a frame that holds the depth of both calls; zero for one a run of its own is begun for. With more arguments
        /// than an instruction can pass there is no room for them behind a frame, and the function runs before this answers.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E4139D
        // Broiler-Falsified-If: the function gets another receiver, argument, charge or depth than the built-in gives it, or a read of its arguments sees another depth
        // Broiler-Human:        PENDING
        private nint Forward(View act, JsForwards how, JsScriptFunction target, int[] places, long at, nint back)
        {
            var reference = memory.ReferenceTo(target);
            var frame = act.At + act.Row.FrameBytes;

            if (reference == 0 || !ReferenceEquals(target.Realm, engine.Realm) || (nint)frame > *(nint*)(shared + UbcShared.StackLimit))
            {
                return 0;
            }

            // WHERE EVERY OPERAND STANDS, `call` HANDS ON THEIR PLACES, and nothing is made of what is in them.
            var stands = how == JsForwards.Listed && Stands(places, 2);

            // Every operand is read before the built-in is called, whose level the reads of the list are made at.
            var given = stands ? [] : Gather(act, places, 2);
            var receiver = given.Length > 0 ? given[0] : JsValue.Undefined;
            engine.owed += (long)CallCharge;
            Deepen();
            --*(int*)(shared + UbcShared.Depth);

            try
            {
                Moved(act.At);
                JsValue[] arguments;

                if (stands)
                {
                    var passed = Math.Max(places.Length - 3, 0);
                    engine.owed += passed;
                    return Entered(
                        act, target, memory.RowOf(target.Program, target.Unit)!, reference, frame, places.Length > 2 ? places[2] : JsPlace.Of(JsPlace.Undefined),
                        places.AsSpan(places.Length - passed), null, null, passed, 0, back, levels: 2);
                }

                if (how == JsForwards.Listed)
                {
                    arguments = given.Length > 1 ? given[1..] : [];
                    engine.owed += arguments.Length;
                }
                else
                {
                    arguments = JsRealm.FunctionSpreadArguments(engine, given.Length > 1 ? given[1] : JsValue.Undefined);
                }

                if (arguments.Length > byte.MaxValue)
                {
                    var answer = engine.CallOwing(JsValue.Object(target), receiver, arguments);
                    ++*(int*)(shared + UbcShared.Depth);
                    Moved(act.At);
                    return Write(act, at, answer);
                }

                return Entered(act, target, memory.RowOf(target.Program, target.Unit)!, reference, frame, in receiver, arguments, 0, back, levels: 2);
            }
            catch
            {
                ++*(int*)(shared + UbcShared.Depth);
                Moved(act.At);
                throw;
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8674F1
        // Broiler-Human:        PENDING
        internal nint Construct(long fuel, long at, long operands, nint after)
        {
            var act = Arrive(fuel, (int)at);
            var places = act.Operands[(int)operands];
            Read(act, places[0], out var callee);

            if (callee.AsObjectOrNull() is JsScriptFunction function && Enters(function, constructing: true) &&
                Enter(act, function, default, places, 1, callee, after, (int)(operands >> 32)) is var entry and not 0)
            {
                return entry;
            }

            var arguments = Gather(act, places, 1);

            if (ReferenceEquals(callee.AsObjectOrNull(), engine.Realm.ArrayConstructor) && Sparse(arguments, out var length))
            {
                engine.Charge(8);
                memory.Prepare(0);
                var empty = memory.NewListed(JsObject.RootUnder(realm.ArrayPrototype, JsShapeKind.Array), 0, out _);
                JsMemory.Stretch(empty, length);
                Made(act, at, empty);
                return 1;
            }

            return Write(act, at, engine.Construct(callee, arguments));
        }

        /// <summary>Whether <c>new Array</c> with these arguments makes an array without an element, and how long one: with none, or with a number that is a length.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=83AF49
        // Broiler-Falsified-If: it says so where the constructor makes elements or throws, or answers another length than it gives
        // Broiler-Human:        PENDING
        private static bool Sparse(JsValue[] arguments, out uint length)
        {
            length = arguments is [{ IsNumber: true } only] && only.AsNumber() is >= 0 and <= uint.MaxValue and var asked ? (uint)asked : 0;
            return arguments.Length == 0 || (arguments.Length == 1 && arguments[0].IsNumber && length == arguments[0].AsNumber());
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B5088D
        // Broiler-Human:        PENDING
        private JsValue[] Gather(View act, int[] places, int from)
        {
            var count = places.Length - from;
            var arguments = count <= 0 ? [] : new JsValue[count];

            for (var index = 0; index < count; index++)
            {
                arguments[index] = Read(act, places[from + index]);
            }

            return arguments;
        }

        // The object a construction makes, before its function runs.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=90A09A
        // Broiler-Human:        PENDING
        private ulong Make(View act, in JsValue callee, int site)
        {
            engine.owed += 8 - (long)CallCharge;

            // What the site says of the function is what emitted code would go by, and it only came here because it does not enter this one: one that keeps its arguments, say.
            if (SiteAt(act, site) is var at && callee.AsObjectOrNull() is JsScriptFunction { Block: not 0 and var whom } && *(ulong*)(at + UbcSite.Word) == whom &&
                *(long*)(at + UbcSite.Epoch) == JsEpoch.Now && *(int*)(at + UbcSite.Form) is > 0 and var layout)
            {
                return memory.NewPlain(layout, *(int*)(at + UbcSite.How));
            }

            var prototype = engine.GetNamed(in callee, act.Program, act.Pc, "prototype");
            var shape = JsObject.RootUnder(prototype.IsObject ? prototype.AsObject() : engine.FunctionRealm(callee).ObjectPrototype, JsShapeKind.Plain);
            var room = shape.Expect(JsShape.Roomiest);
            var made = memory.NewPlain(shape, room);

            if (prototype.IsObject && callee.AsObjectOrNull() is JsScriptFunction function && function.FindData("prototype", out _) >= 0)
            {
                function.Watch();
                RememberMaking(act, site, memory.NumberOf(shape), room, memory.ReferenceTo(function));
            }

            return made;
        }

        /// <summary>
        /// Enters a guest function in a frame above the one on top, and answers where that begins; zero for one of another realm or that finds no room, which
        /// a run of its own is begun for.
        /// </summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5C3C81
        // Broiler-Falsified-If: guest code runs between the first argument written and the frame's being entered
        // Broiler-Human:        PENDING
        private nint Enter(View act, JsScriptFunction function, in JsValue receiver, int[] places, int from, in JsValue? constructs, nint back, int site = 0)
        {
            var frame = Above(act, function, out var reference);

            if (frame == null)
            {
                return 0;
            }

            var row = memory.RowOf(function.Program, function.Unit)!;

            // The initialisers of a class' fields are guest code as well.
            if (Stands(places, 1) && (constructs is null || function.InstanceElements is null))
            {
                var fresh = constructs is { } whose ? Make(act, in whose, site) : 0;
                return Entered(act, function, row, reference, frame, constructs is null ? places[1] : JsPlace.Of(JsPlace.Undefined), places.AsSpan(from), null, null, places.Length - from, fresh, back);
            }

            // Reading an operand may run guest code, whose frames begin where this one will: so every one is read before the first is written.
            var arguments = Gather(act, places, from);
            var made = constructs is { } callee ? Make(act, in callee, site) : 0;

            if (made != 0 && function.InstanceElements is not null)
            {
                // All of the construction is paid for before the first of them runs. Managed code holds the object for as long as they do.
                engine.owed += (long)CallCharge;
                engine.InitialiseInstanceElements(memory.ObjectOf(made), function);
                engine.owed -= (long)CallCharge;
                Moved(act.At);
            }

            return Entered(act, function, row, reference, frame, in receiver, arguments, made, back);
        }

        /// <summary>Enters a getter or a setter, whose receiver and value stand where they are named, as <see cref="Enter"/> does a function that is called.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=6BE9B4
        // Broiler-Falsified-If: an accessor is entered that a call through the host would refuse, or with another receiver, value, charge or depth
        // Broiler-Human:        PENDING
        private nint Access(View act, JsScriptFunction function, int receiver, ReadOnlySpan<int> value, nint back)
        {
            if (!Enters(function, constructing: false))
            {
                return 0;
            }

            var frame = Above(act, function, out var reference);
            return frame == null ? 0
                : Entered(act, function, memory.RowOf(function.Program, function.Unit)!, reference, frame, receiver, value, null, null, value.Length, 0, back);
        }

        // Where a function's frame begins above the one on top, with the reference to its block; null for one of another realm or that finds no room.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=6F85B3
        // Broiler-Falsified-If: a frame is begun past the limit, or for a function of another realm
        // Broiler-Human:        PENDING
        private byte* Above(View act, JsScriptFunction function, out ulong reference)
        {
            // Its block comes first: a function that has none yet is given one, and with it its scope.
            reference = memory.ReferenceTo(function);
            var frame = act.At + act.Row.FrameBytes;
            return reference == 0 || !ReferenceEquals(function.Realm, engine.Realm) || (nint)frame > *(nint*)(shared + UbcShared.StackLimit) ? null : frame;
        }

        // Whether every operand from one on is somewhere already, so that reading it does nothing else.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=4DE122
        // Broiler-Human:        PENDING
        private static bool Stands(int[] places, int from)
        {
            for (var at = from; at < places.Length; at++)
            {
                if (JsPlace.IsLate(places[at]))
                {
                    return false;
                }
            }

            return true;
        }

        // Has a cell hold what a place does. One that is a cell is copied, and no value is made of it.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=5EEE0C
        // Broiler-Falsified-If: the cell holds another value than the place
        // Broiler-Human:        PENDING
        private void Copy(View act, int place, JsValueCell* into)
        {
            if (CellAt(act, place) is var cell && cell != null)
            {
                *into = *cell;
                return;
            }

            Read(act, place, out var value);
            memory.Write(into, in value);
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=07E95F
        // Broiler-Falsified-If: a frame is entered with another receiver, scope, realm, referrer, depth or charge than a call through the host gives it
        // Broiler-Human:        PENDING
        private nint Entered(
            View act, JsScriptFunction function, JsUnitRow row, ulong reference, byte* frame, in JsValue receiver, JsValue[] arguments, ulong made, nint back, int levels = 1)
        {
            // Nobody else has a use for the shared answer while a frame is being made, and no collection falls between.
            memory.Write((JsValueCell*)(shared + UbcShared.Answer), in receiver);
            return Entered(act, function, row, reference, frame, JsPlace.None, default, null, arguments, arguments.Length, made, back, levels);
        }

        // The arguments are at places of the caller's, in cells next to each other, or in an array; and the receiver is at a place, or is the shared answer.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=2A0350
        // Broiler-Falsified-If: a frame is entered with another receiver, scope, realm, referrer, depth or charge than a call through the host gives it
        // Broiler-Human:        PENDING
        private nint Entered(
            View act, JsScriptFunction function, JsUnitRow row, ulong reference, byte* frame, int receiver, ReadOnlySpan<int> places, JsValueCell* cells, JsValue[]? arguments, int count, ulong made,
            nint back, int levels = 1)
        {
            // The charge comes before the depth is asked for, as with any call: one that is refused for want of it has been paid for.
            engine.owed += (long)CallCharge;
            Deepen();
            *(int*)(frame + UbcCellFrame.Levels) = levels;
            var first = (JsValueCell*)(frame + *(long*)(row.At + UbcUnitRow.First));

            for (var index = 0; index < count; index++)
            {
                if (cells != null)
                {
                    first[index] = cells[index];
                }
                else if (arguments is not null)
                {
                    memory.Write(first + index, in arguments[index]);
                }
                else
                {
                    Copy(act, places[index], first + index);
                }
            }

            var known = JsMemory.Entered(reference);
            *(nint*)(frame + UbcCellFrame.Back) = back;
            *(byte**)(frame + UbcCellFrame.Before) = act.At;
            *(ulong*)(frame + UbcCellFrame.Scope) = known.Around;
            *(ulong*)(frame + UbcCellFrame.Block) = reference;
            *(byte**)(frame + UbcCellFrame.Row) = row.At;
            *(int*)(frame + UbcCellFrame.Passed) = count;
            *(int*)(frame + UbcCellFrame.From) = act.Pc;
            *(int*)(frame + UbcCellFrame.Beside) = 0;
            *(int*)(frame + UbcCellFrame.Records) = 1;
            *(uint*)(frame + UbcCellFrame.Origin) = known.Origin;
            var making = (JsValueCell*)(frame + UbcCellFrame.Made);

            if (made != 0)
            {
                making->Put(made, JsValueCell.Laid);
                *(JsValueCell*)(frame + UbcCellFrame.Receiver) = *making;
            }
            else
            {
                making->Tag = JsType.Undefined;
                var own = (JsValueCell*)(frame + UbcCellFrame.Receiver);

                if (receiver == JsPlace.None)
                {
                    *own = *(JsValueCell*)(shared + UbcShared.Answer);
                }
                else
                {
                    Copy(act, receiver, own);
                }
            }

            if (row.KeepsArguments || (row.Code.IsArrow && !known.Fast))
            {
                Keep(frame, new JsFrameBeside
                {
                    Passed = count == 0 ? 0 : memory.RecordFrom(count, 0, first, count), Memory = memory, ThisBinding = row.Code.IsArrow ? function.LexicalThisBinding : null,
                    NewTarget = row.Code.IsArrow ? function.LexicalNewTarget : made == 0 ? JsValue.Undefined : JsValue.Object(function), Self = function,
                });
            }

            --*(int*)(shared + UbcShared.Depth);
            Context[UbcCellContext.Cells] = (long)frame;
            return row.Front;
        }

        // One more level of call depth for the frame about to be entered: one that was given before and is free, or one asked for now.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=026756
        // Broiler-Falsified-If: a frame is entered that no depth was charged for
        // Broiler-Human:        PENDING
        private void Deepen()
        {
            if (*(int*)(shared + UbcShared.Depth) > 0)
            {
                return;
            }

            Moved(Top);
            engine.DeepenCall();
            engine.depth--;
            engine.depthUsed--;
            granted++;
            engine.depthFloor++;
            ++*(int*)(shared + UbcShared.Depth);
        }

        // Leaves emitted code a level in hand after a call of the library's: it does such a call itself only where one more would be let through, and
        // in the frame that stands deepest nothing else would ever give it one. What that call was given is still held, so nothing is charged here.
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=501B20
        // Broiler-Falsified-If: a level is asked for that is not held already, or one past the guest's ceiling
        // Broiler-Human:        PENDING
        private void Spare()
        {
            if (*(int*)(shared + UbcShared.Depth) <= 0 && engine.depthHeld > engine.depthUsed && engine.depth < engine.MaximumCallDepth)
            {
                Deepen();
            }
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=E06F20
        // Broiler-Falsified-If: the frame given up is returned to, or its caller is not
        // Broiler-Human:        PENDING
        private nint CallInPlace(View act, JsScriptFunction function, JsValue receiver, JsValue[] arguments, bool enters)
        {
            if (act.At == root)
            {
                // The host's call goes on with it, on the frame it was itself called with.
                engine.tail = (function, receiver, arguments);
                Result = default;
                return 0;
            }

            var frame = act.At;
            var back = act.Beside is { } beside ? beside.Back : *(nint*)(frame + UbcCellFrame.Back);
            var from = *(int*)(frame + UbcCellFrame.From);
            var reference = enters && ReferenceEquals(function.Realm, engine.Realm) ? memory.ReferenceTo(function) : 0;
            _ = Pop(frame);
            this.act.Pc = from;

            if (reference != 0)
            {
                return Entered(this.act, function, memory.RowOf(function.Program, function.Unit)!, reference, frame, in receiver, arguments, 0, back);
            }

            var answer = engine.CallOwing(JsValue.Object(function), receiver, arguments);
            memory.Write((JsValueCell*)(shared + UbcShared.Answer), in answer);
            *(nint*)(shared + UbcShared.Back) = back;
            return stubs[(int)UbcCellStub.Resume];
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=C9918E
        // Broiler-Human:        PENDING
        internal nint Throw(long fuel, long at, long operands)
        {
            var act = Arrive(fuel, (int)at);
            Read(act, (int)operands, out var value);

            if (value.AsObjectOrNull() is JsForcedReturn forced)
            {
                // Not a throw: the end of a `finally` a generator was left through, which goes on with leaving.
                return Raise(new JsReturnSignal(forced.Value));
            }

            return Raise(new JsThrow(value, engine.Render(value)));
        }

        // ---- what others see of the frames ---------------------------------------------------------

        // The record the run was begun with. Whoever began it holds that until the run ends, whether or not its frame stands in it.
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=476DE5
        // Broiler-Human:        PENDING
        private ulong begun;

        /// <summary>Marks the record the run was begun with, and those frames were passed their arguments in.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=B86830
        // Broiler-Falsified-If: a frame that stands is not asked
        // Broiler-Human:        PENDING
        internal void Passed()
        {
            memory.Mark(begun);

            foreach (var beside in besides)
            {
                memory.Mark(beside.Passed);
            }
        }

        /// <summary>The run's frames, the one on top first and the one it began with last, each with its function.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=48610C
        // Broiler-Human:        PENDING
        internal List<JsFrameSeen> Seen()
        {
            var seen = new List<JsFrameSeen>();

            for (var frame = Top; frame != null; frame = *(byte**)(frame + UbcCellFrame.Before))
            {
                var beside = BesideOf(frame);
                var block = *(ulong*)(frame + UbcCellFrame.Block);
                seen.Add(new JsFrameSeen(
                    memory.RowAt(*(byte**)(frame + UbcCellFrame.Row)), beside?.Self ?? (block == 0 ? null : memory.FunctionOf(block)),
                    *(int*)(frame + UbcCellFrame.Passed), (nint)frame, beside, 0));
            }

            // Counted from the frame the run began with: what depth is left is the innermost run's to say, and this may be another.
            var depth = depthThen;

            for (var above = seen.Count - 2; above >= 0; above--)
            {
                depth += *(int*)(seen[above].At + UbcCellFrame.Levels);
                seen[above] = seen[above] with { Depth = depth };
            }

            seen[^1] = seen[^1] with { Depth = depthThen };
            return seen;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CFC7D9
        // Broiler-Human:        PENDING
        private JsFrameBeside? BesideOf(byte* frame) => *(int*)(frame + UbcCellFrame.Beside) is var index and not 0 ? besides[index - 1] : null;

        /// <summary>Shows the run's frames, the one on top first, as <see cref="JsEngine.Walk"/> does; false once it was told to stop.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CF2A72
        // Broiler-Human:        PENDING
        internal bool Walk(JsStackSite began, Func<JsScriptFunction?, JsProgram, int, int, string, bool, bool> visit)
        {
            var pc = act.At == Top ? act.Pc : 0;

            for (var frame = Top; frame != root; frame = *(byte**)(frame + UbcCellFrame.Before))
            {
                var row = memory.RowAt(*(byte**)(frame + UbcCellFrame.Row));

                if (!visit(
                        BesideOf(frame)?.Self ?? memory.Known(*(ulong*)(frame + UbcCellFrame.Block)), row.Program, row.Unit, pc,
                        memory.Origin(*(uint*)(frame + UbcCellFrame.Origin)), ((JsValueCell*)(frame + UbcCellFrame.Made))->Tag >= JsType.Object))
                {
                    return false;
                }

                pc = *(int*)(frame + UbcCellFrame.From);
            }

            return visit(began.Function, began.Program!, began.Unit, pc, began.Referrer, began.Construct);
        }

        /// <summary>What a frame was passed, or null where only its parameters say.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=BC2BEE
        // Broiler-Human:        PENDING
        internal JsValue[]? Given(in JsFrameSeen seen) =>
            seen.Beside is { } beside ? beside.Arguments
            : seen.Row.Cells.Kept != 0 ? memory.Values((JsValueCell*)seen.At + seen.Row.Cells.KeptAt, seen.Passed) : null;

        /// <summary>The record the parameters of a frame are in, or a copy of them where they are the frame's own cells.</summary>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=97681C
        // Broiler-Human:        PENDING
        internal JsEnvironment Record(in JsFrameSeen seen)
        {
            var frame = (byte*)seen.At;

            if (!seen.Row.Cells.Flat)
            {
                var scope = *(ulong*)(frame + UbcCellFrame.Scope);

                for (var records = *(int*)(frame + UbcCellFrame.Records); records > 1; records--)
                {
                    scope = JsMemory.Outer(scope);
                }

                return memory.EnvironmentOf(scope)!;
            }

            var slots = (int)seen.Row.Code.ScopeSlots;
            var record = new JsEnvironment(slots, null);

            for (var slot = 0; slot < slots; slot++)
            {
                record.Slots[slot] = memory.Read((JsValueCell*)frame + seen.Row.Cells.Bindings + slot);
            }

            return record;
        }

        /// <summary>The frame a routine works for.</summary>
        /// <remarks>It is of another frame after nearly every call and return, so it holds one managed reference, the unit's row, and what a routine asks of the unit is asked of that.</remarks>
        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=E5C21F
        // Broiler-Human:        PENDING
        internal sealed class View(JsMemory memory, List<JsFrameBeside> besides)
        {
            internal byte* At;

            internal byte* RowAt;

            internal JsUnitRow Row = null!;

            /// <summary>The instruction the routine is for.</summary>
            internal int Pc;

            /// <summary>The frame a routine need not look at again: the one the view is of, or none.</summary>
            internal byte* Expected;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=36649E
            // Broiler-Human:        PENDING
            internal void Forget() => Expected = null;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=2E4E28
            // Broiler-Human:        PENDING
            internal void Move(byte* frame)
            {
                At = Expected = frame;
                RowAt = *(byte**)(frame + UbcCellFrame.Row);

                // It is often the unit it was, and writing a reference costs more than asking.
                if (memory.RowAt(RowAt) is var row && !ReferenceEquals(Row, row))
                {
                    Row = row;
                }
            }

            internal JsProgram Program => Row.Program;

            internal string[] Names => Row.Program.Names;

            internal JsCellLoad[] Loads => Row.Cells.Loads;

            internal int[][] Operands => Row.Cells.Operands;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=52156A
            // Broiler-Human:        PENDING
            internal int[] Sites => Row.Cells.Sites;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=28279B
            // Broiler-Human:        PENDING
            internal int UnitIndex => Row.Unit;

            internal byte[] Code => Row.Program.Code;

            internal JsCellUnit Cells => Row.Cells;

            // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=0; Fingerprint=F8B97F
            // Broiler-Falsified-If: the frame returns anywhere but where it was entered from
            // Broiler-Human:        PENDING
            internal JsFrameBeside? Beside => *(int*)(At + UbcCellFrame.Beside) is var index and not 0 ? besides[index - 1] : null;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=60F06B
            // Broiler-Human:        PENDING
            internal JsValue ThisValue => memory.Read((JsValueCell*)(At + UbcCellFrame.Receiver));

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=8DC2DA
            // Broiler-Human:        PENDING
            internal JsCell? ThisBinding => Beside?.ThisBinding;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=42672B
            // Broiler-Human:        PENDING
            internal JsValue[] Arguments =>
                Beside is { } beside ? beside.Arguments
                : Row.Cells.Kept != 0 ? memory.Values((JsValueCell*)At + Row.Cells.KeptAt, *(int*)(At + UbcCellFrame.Passed)) : [];

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CCF233
            // Broiler-Human:        PENDING
            internal JsFrame? Frame => Beside?.Frame;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=14B6AF
            // Broiler-Human:        PENDING
            internal bool TailCalls => Beside?.TailCalls ?? true;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=59D4BF
            // Broiler-Human:        PENDING
            internal JsScriptFunction? Self => Beside?.Self ?? (*(ulong*)(At + UbcCellFrame.Block) is var block and not 0 ? memory.FunctionOf(block) : null);

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=CCD4EB
            // Broiler-Human:        PENDING
            internal JsValue NewTarget =>
                Beside is { Self: not null } or { Frame: not null } || *(byte**)(At + UbcCellFrame.Before) == null ? Beside!.NewTarget
                : ((JsValueCell*)(At + UbcCellFrame.Made))->Tag >= JsType.Object ? JsValue.Object(Self!) : JsValue.Undefined;

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=B58A32
            // Broiler-Human:        PENDING
            internal ref ulong Scope => ref *(ulong*)(At + UbcCellFrame.Scope);

            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=836D1F
            // Broiler-Human:        PENDING
            internal ref int Records => ref *(int*)(At + UbcCellFrame.Records);

            /// <summary>Whether an arrow made here has nothing of the frame's but its `this`: no construction's target, no binding of its own for `this` and no home object.</summary>
            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=5787A5
            // Broiler-Human:        PENDING
            internal bool MakesPlainArrows
            {
                get
                {
                    if (ThisBinding is not null || NewTarget.Type != JsType.Undefined)
                    {
                        return false;
                    }

                    var function = Beside?.Self ?? (*(ulong*)(At + UbcCellFrame.Block) is var block and not 0 ? memory.Known(block) : null);
                    return function is null || (function.HomeObject is null && function.LexicalActiveFunction is null);
                }
            }

            /// <summary>The scope the frame stands in, as managed code knows it.</summary>
            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=EFE109
            // Broiler-Human:        PENDING
            internal JsEnvironment Innermost => memory.EnvironmentOf(Scope)!;

            /// <summary>The scope the frame began with.</summary>
            // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=1E200B
            // Broiler-Human:        PENDING
            internal JsEnvironment Own
            {
                get
                {
                    var scope = Scope;

                    for (var records = Records; records > 1; records--)
                    {
                        scope = JsMemory.Outer(scope);
                    }

                    return memory.EnvironmentOf(scope)!;
                }
            }
        }
    }
}
