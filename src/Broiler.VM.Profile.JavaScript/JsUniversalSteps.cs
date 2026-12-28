// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Broiler Code Assurance
// ----------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           1
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  1/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using Broiler.VM.Profile.JavaScript.Format;

namespace Broiler.VM.Profile.JavaScript;

/// <summary>One step of the engine's dispatch body per instruction of the universal family.</summary>
/// <remarks>
/// The steps are the ones the value form instantiates, one instruction each, so an instruction has one
/// implementation whichever container it was read from.
/// </remarks>
// Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B46DAC
// Broiler-Falsified-If: an opcode's entry runs the step of another
// Broiler-Human:        PENDING
internal static unsafe class JsUniversalSteps
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=4CABE9
    // Broiler-Falsified-If: an entry runs the arm of another opcode than its index
    // Broiler-Human:        PENDING
    private static readonly delegate*<JsNativeActivation, void>[] Steps = Build();

    /// <summary>Runs the instruction <paramref name="act"/> stands at; a throw nothing in the unit catches escapes.</summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=B46C29
    // Broiler-Falsified-If: it runs an instruction other than the one the opcode names
    // Broiler-Human:        PENDING
    internal static void Run(JsOpcode opcode, JsNativeActivation act) => Steps[(int)opcode](act);

    // Broiler-AI:           Origin=AI; IP=Low; Security=High; Resources=1; Fingerprint=9E3C00
    // Broiler-Falsified-If: it runs more than the one arm its mode names
    // Broiler-Human:        PENDING
    private static void Step<TMode>(JsNativeActivation act)
        where TMode : struct, IJsExecutionMode =>
        _ = act.Engine.ExecuteCore<TMode>(
            act.Program, act.UnitIndex, act.Environment, act.ThisValue, act.Arguments, act.Self, act.NewTarget, act.ThisBinding, act.Frame, act);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=373982
    // Broiler-Human:        PENDING
    private static void Undefined(JsNativeActivation act) =>
        throw new JsAbort(JsAbortKind.InternalDefect, "the universal family ran an instruction its table does not define");

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=0BFC74
    // Broiler-Human:        PENDING
    private static delegate*<JsNativeActivation, void>[] Build()
    {
        var steps = new delegate*<JsNativeActivation, void>[256];

        for (var index = 0; index < steps.Length; index++)
        {
            steps[index] = &Undefined;
        }

        steps[(int)JsOpcode.LoadUndefined] = &Step<JsValueHelpers.ArmLoadUndefined>;
        steps[(int)JsOpcode.LoadNull] = &Step<JsValueHelpers.ArmLoadNull>;
        steps[(int)JsOpcode.LoadTrue] = &Step<JsValueHelpers.ArmLoadTrue>;
        steps[(int)JsOpcode.LoadFalse] = &Step<JsValueHelpers.ArmLoadFalse>;
        steps[(int)JsOpcode.LoadConstant] = &Step<JsValueHelpers.ArmLoadConstant>;
        steps[(int)JsOpcode.LoadThis] = &Step<JsValueHelpers.ArmLoadThis>;
        steps[(int)JsOpcode.NewArguments] = &Step<JsValueHelpers.ArmNewArguments>;
        steps[(int)JsOpcode.LoadNewTarget] = &Step<JsValueHelpers.ArmLoadNewTarget>;
        steps[(int)JsOpcode.LoadArgument] = &Step<JsValueHelpers.ArmLoadArgument>;
        steps[(int)JsOpcode.RestArguments] = &Step<JsValueHelpers.ArmRestArguments>;
        steps[(int)JsOpcode.LoadScoped] = &Step<JsValueHelpers.ArmLoadScoped>;
        steps[(int)JsOpcode.StoreScoped] = &Step<JsValueHelpers.ArmStoreScoped>;
        steps[(int)JsOpcode.InitialiseScoped] = &Step<JsValueHelpers.ArmInitialiseScoped>;
        steps[(int)JsOpcode.LoadGlobal] = &Step<JsValueHelpers.ArmLoadGlobal>;
        steps[(int)JsOpcode.StoreGlobal] = &Step<JsValueHelpers.ArmStoreGlobal>;
        steps[(int)JsOpcode.LoadGlobalOrUndefined] = &Step<JsValueHelpers.ArmLoadGlobalOrUndefined>;
        steps[(int)JsOpcode.PushScope] = &Step<JsValueHelpers.ArmPushScope>;
        steps[(int)JsOpcode.PopScope] = &Step<JsValueHelpers.ArmPopScope>;
        steps[(int)JsOpcode.CopyScope] = &Step<JsValueHelpers.ArmCopyScope>;
        steps[(int)JsOpcode.DeclareGlobal] = &Step<JsValueHelpers.ArmDeclareGlobal>;
        steps[(int)JsOpcode.PushObjectScope] = &Step<JsValueHelpers.ArmPushObjectScope>;
        steps[(int)JsOpcode.ResolveName] = &Step<JsValueHelpers.ArmResolveName>;
        steps[(int)JsOpcode.NewObject] = &Step<JsValueHelpers.ArmNewObject>;
        steps[(int)JsOpcode.NewArray] = &Step<JsValueHelpers.ArmNewArray>;
        steps[(int)JsOpcode.GetProperty] = &Step<JsValueHelpers.ArmGetProperty>;
        steps[(int)JsOpcode.SetProperty] = &Step<JsValueHelpers.ArmSetProperty>;
        steps[(int)JsOpcode.GetIndex] = &Step<JsValueHelpers.ArmGetIndex>;
        steps[(int)JsOpcode.SetIndex] = &Step<JsValueHelpers.ArmSetIndex>;
        steps[(int)JsOpcode.DefineField] = &Step<JsValueHelpers.ArmDefineField>;
        steps[(int)JsOpcode.DefineIndexed] = &Step<JsValueHelpers.ArmDefineIndexed>;
        steps[(int)JsOpcode.DeleteProperty] = &Step<JsValueHelpers.ArmDeleteProperty>;
        steps[(int)JsOpcode.DeleteIndex] = &Step<JsValueHelpers.ArmDeleteIndex>;
        steps[(int)JsOpcode.DefineGetter] = &Step<JsValueHelpers.ArmDefineGetter>;
        steps[(int)JsOpcode.DefineSetter] = &Step<JsValueHelpers.ArmDefineSetter>;
        steps[(int)JsOpcode.DefineMethod] = &Step<JsValueHelpers.ArmDefineMethod>;
        steps[(int)JsOpcode.LoadSuperProperty] = &Step<JsValueHelpers.ArmLoadSuperProperty>;
        steps[(int)JsOpcode.StoreSuperProperty] = &Step<JsValueHelpers.ArmStoreSuperProperty>;
        steps[(int)JsOpcode.ArrayAppend] = &Step<JsValueHelpers.ArmArrayAppend>;
        steps[(int)JsOpcode.Closure] = &Step<JsValueHelpers.ArmClosure>;
        steps[(int)JsOpcode.Call] = &Step<JsValueHelpers.ArmCall>;
        steps[(int)JsOpcode.Construct] = &Step<JsValueHelpers.ArmConstruct>;
        steps[(int)JsOpcode.Return] = &Step<JsValueHelpers.ArmReturn>;
        steps[(int)JsOpcode.ReturnUndefined] = &Step<JsValueHelpers.ArmReturnUndefined>;
        steps[(int)JsOpcode.CallEval] = &Step<JsValueHelpers.ArmCallEval>;
        steps[(int)JsOpcode.SuperCall] = &Step<JsValueHelpers.ArmSuperCall>;
        steps[(int)JsOpcode.SuperCallForwarded] = &Step<JsValueHelpers.ArmSuperCallForwarded>;
        steps[(int)JsOpcode.NewClass] = &Step<JsValueHelpers.ArmNewClass>;
        steps[(int)JsOpcode.ArrayHoles] = &Step<JsValueHelpers.ArmArrayHoles>;
        steps[(int)JsOpcode.SpreadArray] = &Step<JsValueHelpers.ArmSpreadArray>;
        steps[(int)JsOpcode.SpreadObject] = &Step<JsValueHelpers.ArmSpreadObject>;
        steps[(int)JsOpcode.CallSpread] = &Step<JsValueHelpers.ArmCallSpread>;
        steps[(int)JsOpcode.ConstructSpread] = &Step<JsValueHelpers.ArmConstructSpread>;
        steps[(int)JsOpcode.SuperCallSpread] = &Step<JsValueHelpers.ArmSuperCallSpread>;
        steps[(int)JsOpcode.SetPrototypeLiteral] = &Step<JsValueHelpers.ArmSetPrototypeLiteral>;
        steps[(int)JsOpcode.Add] = &Step<JsValueHelpers.ArmAdd>;
        steps[(int)JsOpcode.Subtract] = &Step<JsValueHelpers.ArmSubtract>;
        steps[(int)JsOpcode.Multiply] = &Step<JsValueHelpers.ArmMultiply>;
        steps[(int)JsOpcode.Divide] = &Step<JsValueHelpers.ArmDivide>;
        steps[(int)JsOpcode.Remainder] = &Step<JsValueHelpers.ArmRemainder>;
        steps[(int)JsOpcode.Exponent] = &Step<JsValueHelpers.ArmExponent>;
        steps[(int)JsOpcode.Negate] = &Step<JsValueHelpers.ArmNegate>;
        steps[(int)JsOpcode.ToNumber] = &Step<JsValueHelpers.ArmToNumber>;
        steps[(int)JsOpcode.Not] = &Step<JsValueHelpers.ArmNot>;
        steps[(int)JsOpcode.BitwiseNot] = &Step<JsValueHelpers.ArmBitwiseNot>;
        steps[(int)JsOpcode.LessThan] = &Step<JsValueHelpers.ArmLessThan>;
        steps[(int)JsOpcode.LessThanOrEqual] = &Step<JsValueHelpers.ArmLessThanOrEqual>;
        steps[(int)JsOpcode.GreaterThan] = &Step<JsValueHelpers.ArmGreaterThan>;
        steps[(int)JsOpcode.GreaterThanOrEqual] = &Step<JsValueHelpers.ArmGreaterThanOrEqual>;
        steps[(int)JsOpcode.StrictEquals] = &Step<JsValueHelpers.ArmStrictEquals>;
        steps[(int)JsOpcode.StrictNotEquals] = &Step<JsValueHelpers.ArmStrictNotEquals>;
        steps[(int)JsOpcode.LooseEquals] = &Step<JsValueHelpers.ArmLooseEquals>;
        steps[(int)JsOpcode.LooseNotEquals] = &Step<JsValueHelpers.ArmLooseNotEquals>;
        steps[(int)JsOpcode.BitwiseOr] = &Step<JsValueHelpers.ArmBitwiseOr>;
        steps[(int)JsOpcode.BitwiseAnd] = &Step<JsValueHelpers.ArmBitwiseAnd>;
        steps[(int)JsOpcode.BitwiseXor] = &Step<JsValueHelpers.ArmBitwiseXor>;
        steps[(int)JsOpcode.ShiftLeft] = &Step<JsValueHelpers.ArmShiftLeft>;
        steps[(int)JsOpcode.ShiftRight] = &Step<JsValueHelpers.ArmShiftRight>;
        steps[(int)JsOpcode.ShiftRightUnsigned] = &Step<JsValueHelpers.ArmShiftRightUnsigned>;
        steps[(int)JsOpcode.TypeOf] = &Step<JsValueHelpers.ArmTypeOf>;
        steps[(int)JsOpcode.InstanceOf] = &Step<JsValueHelpers.ArmInstanceOf>;
        steps[(int)JsOpcode.In] = &Step<JsValueHelpers.ArmIn>;
        steps[(int)JsOpcode.Void] = &Step<JsValueHelpers.ArmVoid>;
        steps[(int)JsOpcode.RequireCoercible] = &Step<JsValueHelpers.ArmRequireCoercible>;
        steps[(int)JsOpcode.ToPropertyKey] = &Step<JsValueHelpers.ArmToPropertyKey>;
        steps[(int)JsOpcode.GetTemplateObject] = &Step<JsValueHelpers.ArmGetTemplateObject>;
        steps[(int)JsOpcode.JumpIfFalse] = &Step<JsValueHelpers.ArmJumpIfFalse>;
        steps[(int)JsOpcode.JumpIfTrue] = &Step<JsValueHelpers.ArmJumpIfTrue>;
        steps[(int)JsOpcode.Throw] = &Step<JsValueHelpers.ArmThrow>;
        steps[(int)JsOpcode.ForInStart] = &Step<JsValueHelpers.ArmForInStart>;
        steps[(int)JsOpcode.ForInNext] = &Step<JsValueHelpers.ArmForInNext>;
        steps[(int)JsOpcode.IterateStart] = &Step<JsValueHelpers.ArmIterateStart>;
        steps[(int)JsOpcode.IterateNext] = &Step<JsValueHelpers.ArmIterateNext>;
        steps[(int)JsOpcode.IterateRest] = &Step<JsValueHelpers.ArmIterateRest>;
        steps[(int)JsOpcode.IterateClose] = &Step<JsValueHelpers.ArmIterateClose>;
        steps[(int)JsOpcode.Yield] = &Step<JsValueHelpers.ArmYield>;
        steps[(int)JsOpcode.YieldDelegate] = &Step<JsValueHelpers.ArmYieldDelegate>;
        steps[(int)JsOpcode.Await] = &Step<JsValueHelpers.ArmAwait>;
        steps[(int)JsOpcode.LoadImport] = &Step<JsValueHelpers.ArmLoadImport>;
        steps[(int)JsOpcode.ThrowImmutable] = &Step<JsValueHelpers.ArmThrowImmutable>;
        steps[(int)JsOpcode.DefineClassElement] = &Step<JsValueHelpers.ArmDefineClassElement>;
        steps[(int)JsOpcode.Pick] = &Step<JsValueHelpers.ArmPick>;
        steps[(int)JsOpcode.NewPrivateName] = &Step<JsValueHelpers.ArmNewPrivateName>;
        steps[(int)JsOpcode.LoadPrivate] = &Step<JsValueHelpers.ArmLoadPrivate>;
        steps[(int)JsOpcode.StorePrivate] = &Step<JsValueHelpers.ArmStorePrivate>;
        steps[(int)JsOpcode.HasPrivate] = &Step<JsValueHelpers.ArmHasPrivate>;
        steps[(int)JsOpcode.RunStaticElements] = &Step<JsValueHelpers.ArmRunStaticElements>;
        steps[(int)JsOpcode.IterateStartAsync] = &Step<JsValueHelpers.ArmIterateStartAsync>;
        steps[(int)JsOpcode.IterateNextAsync] = &Step<JsValueHelpers.ArmIterateNextAsync>;
        steps[(int)JsOpcode.IterateAwaitStep] = &Step<JsValueHelpers.ArmIterateAwaitStep>;
        steps[(int)JsOpcode.IterateCloseAsync] = &Step<JsValueHelpers.ArmIterateCloseAsync>;
        steps[(int)JsOpcode.IterateCloseCheck] = &Step<JsValueHelpers.ArmIterateCloseCheck>;
        steps[(int)JsOpcode.DeclareGlobalLet] = &Step<JsValueHelpers.ArmDeclareGlobalLet>;
        steps[(int)JsOpcode.DeclareGlobalConst] = &Step<JsValueHelpers.ArmDeclareGlobalConst>;
        steps[(int)JsOpcode.InitialiseGlobalLexical] = &Step<JsValueHelpers.ArmInitialiseGlobalLexical>;
        steps[(int)JsOpcode.DeleteGlobalBinding] = &Step<JsValueHelpers.ArmDeleteGlobalBinding>;
        steps[(int)JsOpcode.EnterBody] = &Step<JsValueHelpers.ArmEnterBody>;
        steps[(int)JsOpcode.ImportCall] = &Step<JsValueHelpers.ArmImportCall>;
        steps[(int)JsOpcode.ImportMeta] = &Step<JsValueHelpers.ArmImportMeta>;
        steps[(int)JsOpcode.CallEvalSpread] = &Step<JsValueHelpers.ArmCallEvalSpread>;
        steps[(int)JsOpcode.LoadEvalName] = &Step<JsValueHelpers.ArmLoadEvalName>;
        steps[(int)JsOpcode.LoadEvalNameOrUndefined] = &Step<JsValueHelpers.ArmLoadEvalNameOrUndefined>;
        steps[(int)JsOpcode.StoreEvalName] = &Step<JsValueHelpers.ArmStoreEvalName>;
        steps[(int)JsOpcode.LoadEvalNameWithBase] = &Step<JsValueHelpers.ArmLoadEvalNameWithBase>;
        steps[(int)JsOpcode.DeleteEvalName] = &Step<JsValueHelpers.ArmDeleteEvalName>;
        steps[(int)JsOpcode.WithBaseObject] = &Step<JsValueHelpers.ArmWithBaseObject>;
        steps[(int)JsOpcode.StoreEvalVariable] = &Step<JsValueHelpers.ArmStoreEvalVariable>;
        steps[(int)JsOpcode.SetEvalVariable] = &Step<JsValueHelpers.ArmSetEvalVariable>;
        steps[(int)JsOpcode.DisposeScope] = &Step<JsValueHelpers.ArmDisposeScope>;
        steps[(int)JsOpcode.DisposeAdd] = &Step<JsValueHelpers.ArmDisposeAdd>;
        steps[(int)JsOpcode.DisposeFold] = &Step<JsValueHelpers.ArmDisposeFold>;
        steps[(int)JsOpcode.DisposeStep] = &Step<JsValueHelpers.ArmDisposeStep>;
        steps[(int)JsOpcode.DisposeEnd] = &Step<JsValueHelpers.ArmDisposeEnd>;
        steps[(int)JsOpcode.ToNumeric] = &Step<JsValueHelpers.ArmToNumeric>;
        steps[(int)JsOpcode.Increment] = &Step<JsValueHelpers.ArmIncrement>;
        steps[(int)JsOpcode.Decrement] = &Step<JsValueHelpers.ArmDecrement>;
        steps[(int)JsOpcode.LoadSuperPropertyKeepKey] = &Step<JsValueHelpers.ArmLoadSuperPropertyKeepKey>;
        steps[(int)JsOpcode.ThrowReferenceError] = &Step<JsValueHelpers.ArmThrowReferenceError>;
        steps[(int)JsOpcode.GetTemplateObjectWide] = &Step<JsValueHelpers.ArmGetTemplateObjectWide>;
        steps[(int)JsOpcode.GetObjectBinding] = &Step<JsValueHelpers.ArmGetObjectBinding>;
        steps[(int)JsOpcode.SetObjectBinding] = &Step<JsValueHelpers.ArmSetObjectBinding>;
        return steps;
    }
}
