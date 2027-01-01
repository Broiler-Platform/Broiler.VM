# Human Review: Broiler.VM

GENERATED - DO NOT EDIT MANUALLY. Regenerate with
`BROILER_ASSURANCE_WRITE=1 dotnet test Broiler.VM.slnx -c Release`, which rewrites this file,
`CODE-ASSURANCE.md`, `assurance.manifest.json` and every generated source header from the
product tree.

> **Status: PENDING.** Human-reviewed: 0 of 7042 relevant units. No package
> may be published from this component, no RID claimed and no milestone accepted until every
> relevant unit carries a decision, which is update rule 8 in the status ledger.

## 1. How To Use This File

This section is the canonical mark legend for the component. The evidence bundles and the
status ledger link here rather than repeating the tables. There are two vocabularies, they are
different kinds of thing, and they must never be mixed. Both are closed sets, and rule H1
refuses a mark in any review document that this section does not publish.

### Evidence verdicts - stated about a piece of evidence

| Mark | Meaning |
|---|---|
| `[MET]` | Demonstrated. An execution, artefact or log in a retained bundle shows it. |
| `[PART]` | Partly demonstrated. What is not shown is named on the same row. |
| `[UNMET]` | Not discharged. The condition is stated and not satisfied. |
| `[N/A]` | Not claimed at this milestone. The milestone that owns it is named. |

### Review verdicts - stated in an evidence bundle about a gate clause

| Mark | Meaning |
|---|---|
| `[ ]` | Not yet read. |
| `[A]` | Accepted as stated. |
| `[C]` | Accepted with a condition. The condition is recorded beside it. |
| `[R]` | Rejected. The defect is recorded. |
| `[?]` | Cannot be judged from what is here. What is missing is named. |

**No verdict in this file is a mark.** A decision about a code unit is the
`// Broiler-Human:` line on that unit's declaration, and every table below is read out of
those lines. There is nothing here to fill in and nothing here to leave blank.

## 2. How A Review Is Recorded

In one place: the `// Broiler-Human:` line of the assurance annotation that sits on the
declaration being read. Nothing in this file is edited by hand, no second document carries a
per-item checklist, and no list of permitted aliases exists to be added to.

```csharp
// Broiler-AI:           Origin=AI; Spec=ADR-0007 s6; IP=Low; Security=High; Resources=7; Fingerprint=630EF7
// Broiler-Falsified-If: new T[] is reached before TryReserve returns true
// Broiler-Human:        PENDING
```

The last line has four shapes. A human writes three of them; the generator writes the fourth
and may never invent an alias, which rule J4 asserts in both directions.

| Line | Meaning |
|---|---|
| `PENDING` | Nobody has recorded a decision for this unit. The generator leaves it exactly as it stands. |
| `<alias>` | A human states their own alias and leaves the machine field to the generator, which fills it with the declaration's fingerprint at the next run. |
| `<alias>; Fingerprint=<six hex>` | A decision bound to one exact version of one declaration. |
| `STALE; Previous=<alias>@<fingerprint>` | Written by the generator when the code moved after a decision. Only a human clears it, by stating their alias again. |

A human may state their own `IP=`, `Security=` and `Resources=` assessment beside their alias,
which is how a reader disagrees with the machine assessment on the line above: an assessment is
a comment and moves no fingerprint, so there is nowhere else to say it.

**No branch, commit or tag is recorded in this file.** Each decision names the fingerprint of
the declaration it was made against, and the state machine compares that value with the
declaration as it now stands. A commit says a tree moved; a fingerprint says whether this unit
did, which is the narrower and the more useful of the two.

This file is produced on every pull request by the review lane in `.github/workflows/`, and the
publish lane refuses to run while any relevant unit is unresolved, any fingerprint is out of
date, any annotation is malformed or any generated artefact is stale.

## 3. Summary

| Metric | Value |
|---|---:|
| Files scanned | 348 |
| Code units | 12487 |
| Relevant | 7042 |
| Exempt | 5445 |
| Assessed | 7042 of 7042 (100%) |
| Human reviewed | 0 of 7042 (0%) |
| Unverified | 7042 |
| Aliases naming a decision | 0 |

## 4. Review States

One row per state of the machine that reads the two lines. The states are computed from the
annotations and the current fingerprints; nothing stores them.

| State | Units |
|---|---:|
| NEW | 0 |
| AI_ASSESSED | 0 |
| HUMAN_PENDING | 7042 |
| HUMAN_APPROVED_PENDING_FINGERPRINT | 0 |
| VERIFIED | 0 |
| STALE | 0 |
| EXEMPT | 5445 |

## 5. Aliases In The Tree

No alias appears on a human line anywhere in the product tree. Nobody has recorded a
decision about any unit of this component.

## 6. Coverage By File

One row per covered file, carrying that file's generated header. `Unverified` counts the
relevant units in a state that blocks a release.

| File | Units | Relevant | Exempt | Unverified | IP risk | Security risk | Criteria |
|---|---:|---:|---:|---:|---|---|---:|
| `src/Broiler.VM.Abstractions/VmArtifactDescriptor.cs` | 12 | 4 | 8 | 4 | Low | Low | 0/0 |
| `src/Broiler.VM.Abstractions/VmBudgetVocabulary.cs` | 38 | 14 | 24 | 14 | Low | Low | 0/0 |
| `src/Broiler.VM.Abstractions/VmControlResult.cs` | 24 | 12 | 12 | 12 | Low | Low | 0/0 |
| `src/Broiler.VM.Abstractions/VmCoreContract.cs` | 3 | 3 | 0 | 3 | None | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmDescriptorValues.cs` | 37 | 14 | 23 | 14 | Low | Low | 0/0 |
| `src/Broiler.VM.Abstractions/VmDiagnostics.cs` | 116 | 36 | 80 | 36 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmFeatureManifestId.cs` | 19 | 14 | 5 | 14 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmGuestLoad.cs` | 31 | 11 | 20 | 11 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmHostCapabilityDescriptor.cs` | 53 | 19 | 34 | 19 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmIdentityPrimitives.cs` | 94 | 47 | 47 | 47 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmLifecycleObjects.cs` | 65 | 23 | 42 | 23 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmLimitPolicy.cs` | 32 | 18 | 14 | 18 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmLimitVector.cs` | 49 | 27 | 22 | 27 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmOutcome.cs` | 25 | 7 | 18 | 7 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmProfileContracts.cs` | 76 | 42 | 34 | 42 | Low | High | 9/8 |
| `src/Broiler.VM.Abstractions/VmProfileDescriptor.cs` | 34 | 3 | 31 | 3 | None | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmProfileId.cs` | 30 | 23 | 7 | 23 | Low | High | 9/7 |
| `src/Broiler.VM.Abstractions/VmReason.cs` | 95 | 8 | 87 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Abstractions/VmStageResults.cs` | 106 | 65 | 41 | 65 | Low | Medium | 0/0 |
| `src/Broiler.VM.Abstractions/VmTransferTypes.cs` | 23 | 8 | 15 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Abstractions/VmVerifiedArtifact.cs` | 54 | 17 | 37 | 17 | Low | Medium | 4/0 |
| `src/Broiler.VM.Binary/IVmBoundedAllocationMeter.cs` | 5 | 5 | 0 | 5 | Low | High | 3/3 |
| `src/Broiler.VM.Binary/VmBoundedAllocator.cs` | 3 | 3 | 0 | 3 | Low | High | 3/3 |
| `src/Broiler.VM.Binary/VmBoundedReadStatus.cs` | 10 | 1 | 9 | 1 | Low | Low | 0/0 |
| `src/Broiler.VM.Binary/VmBoundedReader.cs` | 36 | 22 | 14 | 22 | Low | High | 20/19 |
| `src/Broiler.VM.Binary/VmReadBounds.cs` | 11 | 3 | 8 | 3 | Low | Low | 0/0 |
| `src/Broiler.VM.Binary/VmSectionFrame.cs` | 10 | 3 | 7 | 3 | Low | Low | 0/0 |
| `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` | 51 | 21 | 30 | 21 | Low | High | 13/12 |
| `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` | 85 | 52 | 33 | 52 | Low | Critical | 35/32 |
| `src/Broiler.VM.Emitter.X86/Arm/ArmAssembler.cs` | 93 | 68 | 25 | 68 | Low | High | 5/5 |
| `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` | 77 | 50 | 27 | 50 | Low | High | 20/20 |
| `src/Broiler.VM.Emitter.X86/Arm/UbcArmEmitter.cs` | 18 | 17 | 1 | 17 | Low | High | 3/3 |
| `src/Broiler.VM.Emitter.X86/Arm/UbcNativeForms.cs` | 8 | 7 | 1 | 7 | Low | Medium | 0/0 |
| `src/Broiler.VM.Emitter.X86/Arm/X64Reader.cs` | 107 | 17 | 90 | 17 | Low | High | 6/6 |
| `src/Broiler.VM.Emitter.X86/UbcMachineForm.cs` | 14 | 10 | 4 | 10 | Low | Critical | 5/5 |
| `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` | 27 | 26 | 1 | 26 | Low | Critical | 7/7 |
| `src/Broiler.VM.Emitter.X86/UbcX86Pattern.cs` | 18 | 18 | 0 | 18 | Low | High | 4/4 |
| `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` | 54 | 31 | 23 | 31 | Low | Critical | 29/29 |
| `src/Broiler.VM.Emitter.X86/X86Assembler.cs` | 58 | 33 | 25 | 33 | Low | Critical | 13/13 |
| `src/Broiler.VM.Emitter.X86/X86CellActs.cs` | 24 | 22 | 2 | 22 | Low | Critical | 14/14 |
| `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` | 105 | 74 | 31 | 74 | Low | Critical | 39/36 |
| `src/Broiler.VM.Emitter.X86/X86CellFields.cs` | 44 | 42 | 2 | 42 | Low | Critical | 29/29 |
| `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` | 49 | 46 | 3 | 46 | Low | Critical | 24/23 |
| `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` | 104 | 80 | 24 | 80 | Low | Critical | 51/50 |
| `src/Broiler.VM.Emitter.X86/X86Marks.cs` | 9 | 5 | 4 | 5 | Low | Medium | 0/0 |
| `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` | 97 | 61 | 36 | 61 | Low | High | 13/13 |
| `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` | 87 | 63 | 24 | 63 | Low | Critical | 42/42 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/AssemblyMarker.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/CompilationStack.cs` | 3 | 3 | 0 | 3 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` | 28 | 24 | 4 | 24 | Low | High | 11/11 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` | 54 | 45 | 9 | 45 | Low | High | 14/14 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` | 42 | 37 | 5 | 37 | Low | High | 14/14 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Walk.cs` | 31 | 18 | 13 | 18 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Assembly.cs` | 6 | 6 | 0 | 6 | None | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Calls.cs` | 14 | 14 | 0 | 14 | None | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Classes.cs` | 10 | 10 | 0 | 10 | None | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.ControlFlow.cs` | 15 | 15 | 0 | 15 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Emission.cs` | 22 | 22 | 0 | 22 | None | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Eval.cs` | 9 | 9 | 0 | 9 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Exceptions.cs` | 11 | 11 | 0 | 11 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Expressions.cs` | 3 | 3 | 0 | 3 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Functions.cs` | 11 | 11 | 0 | 11 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Hoisting.cs` | 12 | 10 | 2 | 10 | None | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Literals.cs` | 15 | 15 | 0 | 15 | Low | High | 3/3 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Modules.cs` | 16 | 16 | 0 | 16 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` | 32 | 32 | 0 | 32 | Low | High | 11/11 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Operators.cs` | 18 | 18 | 0 | 18 | None | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Patterns.cs` | 16 | 13 | 3 | 13 | None | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.ResourceScopes.cs` | 7 | 7 | 0 | 7 | Low | High | 3/3 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Statements.cs` | 9 | 9 | 0 | 9 | None | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.SupportingTypes.cs` | 106 | 23 | 83 | 23 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.cs` | 75 | 27 | 48 | 27 | Low | High | 2/1 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompilerUnicode.cs` | 8 | 7 | 1 | 7 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontend.cs` | 15 | 9 | 6 | 9 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontendDiagnostics.Texts.cs` | 6 | 6 | 0 | 6 | Low | Medium | 4/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontendDiagnostics.cs` | 5 | 5 | 0 | 5 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsJsonModule.cs` | 5 | 5 | 0 | 5 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` | 54 | 28 | 26 | 28 | None | High | 10/9 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsNativeBackend.cs` | 19 | 12 | 7 | 12 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsNumericAdmission.cs` | 16 | 14 | 2 | 14 | None | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsRegularExpressionValidator.cs` | 7 | 6 | 1 | 6 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` | 53 | 50 | 3 | 50 | Low | High | 14/13 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Abi.cs` | 9 | 7 | 2 | 7 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` | 78 | 52 | 26 | 52 | Low | High | 13/13 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` | 34 | 29 | 5 | 29 | Low | High | 17/17 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Walk.cs` | 28 | 16 | 12 | 16 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceConstructCensus.cs` | 6 | 6 | 0 | 6 | None | High | 3/3 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceConstructs.cs` | 59 | 4 | 55 | 4 | None | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceControlFlow.cs` | 8 | 8 | 0 | 8 | None | Medium | 4/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceLowering.cs` | 22 | 22 | 0 | 22 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceParseOptions.cs` | 19 | 11 | 8 | 11 | None | High | 4/3 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceProgramBuilder.cs` | 35 | 24 | 11 | 24 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` | 45 | 33 | 12 | 33 | None | High | 20/19 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceDiagnostics.cs` | 53 | 6 | 47 | 6 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourcePrograms.cs` | 12 | 10 | 2 | 10 | None | High | 6/4 |
| `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` | 55 | 43 | 12 | 43 | None | High | 10/10 |
| `src/Broiler.VM.Profile.JavaScript.Format/AssemblyMarker.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptArtifactWriter.cs` | 20 | 17 | 3 | 17 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptFormat.cs` | 26 | 14 | 12 | 14 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptOpcode.cs` | 40 | 10 | 30 | 10 | None | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsArtifactReader.cs` | 18 | 16 | 2 | 16 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsArtifactWriter.cs` | 43 | 43 | 0 | 43 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` | 128 | 63 | 65 | 63 | None | High | 8/8 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsIntlData.cs` | 33 | 3 | 30 | 3 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsNativeEmitter.cs` | 27 | 17 | 10 | 17 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsNativeFrame.cs` | 17 | 3 | 14 | 3 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsNativeScan.cs` | 26 | 13 | 13 | 13 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsNativeTemplates.cs` | 51 | 32 | 19 | 32 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsNumericManifest.cs` | 5 | 5 | 0 | 5 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsOpcode.cs` | 178 | 27 | 151 | 27 | None | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsSurfaces.cs` | 20 | 20 | 0 | 20 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsTextSegmentation.cs` | 7 | 4 | 3 | 4 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsUnicodeData.cs` | 3 | 3 | 0 | 3 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsUnicodeTables.g.cs` | 24 | 2 | 22 | 2 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` | 25 | 14 | 11 | 14 | Low | Critical | 11/11 |
| `src/Broiler.VM.Profile.JavaScript.Intl/JsCalendarTables.g.cs` | 2 | 1 | 1 | 1 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Intl/JsCldrData.cs` | 13 | 10 | 3 | 10 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Intl/JsCldrTables.g.cs` | 25 | 1 | 24 | 1 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Intl/JsTzdbTables.g.cs` | 5 | 1 | 4 | 1 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript.Intl/JsUnicodeTables.g.cs` | 3 | 2 | 1 | 2 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/AssemblyMarker.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JavaScriptDiagnostics.cs` | 81 | 7 | 74 | 7 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript/JavaScriptExecutor.cs` | 42 | 18 | 24 | 18 | Low | High | 8/6 |
| `src/Broiler.VM.Profile.JavaScript/JavaScriptLanguageEdition.cs` | 13 | 13 | 0 | 13 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JavaScriptPosition.cs` | 10 | 6 | 4 | 6 | None | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` | 52 | 34 | 18 | 34 | Low | High | 17/17 |
| `src/Broiler.VM.Profile.JavaScript/JavaScriptValue.cs` | 28 | 20 | 8 | 20 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` | 58 | 32 | 26 | 32 | Low | High | 11/11 |
| `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` | 31 | 4 | 27 | 4 | Low | Critical | 14/14 |
| `src/Broiler.VM.Profile.JavaScript/JsArray.cs` | 30 | 26 | 4 | 26 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` | 37 | 33 | 4 | 33 | Low | High | 14/14 |
| `src/Broiler.VM.Profile.JavaScript/JsBinary.cs` | 83 | 53 | 30 | 53 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` | 298 | 105 | 193 | 105 | Low | High | 37/37 |
| `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` | 136 | 135 | 1 | 135 | Low | Critical | 136/136 |
| `src/Broiler.VM.Profile.JavaScript/JsClone.cs` | 92 | 30 | 62 | 30 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.JavaScript/JsCollections.cs` | 117 | 70 | 47 | 70 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsComposition.cs` | 9 | 1 | 8 | 1 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Async.cs` | 8 | 8 | 0 | 8 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Atomics.cs` | 11 | 9 | 2 | 9 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Bindings.cs` | 19 | 13 | 6 | 13 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` | 34 | 30 | 4 | 30 | Low | High | 21/19 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` | 85 | 85 | 0 | 85 | Low | Critical | 25/25 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` | 149 | 112 | 37 | 112 | Low | High | 29/29 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` | 22 | 22 | 0 | 22 | Low | High | 13/13 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Cells.cs` | 30 | 19 | 11 | 19 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Classes.cs` | 18 | 18 | 0 | 18 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` | 21 | 21 | 0 | 21 | Low | High | 9/9 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Dispatch.cs` | 5 | 5 | 0 | 5 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` | 10 | 10 | 0 | 10 | Low | High | 9/9 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.EvalDeclarations.cs` | 13 | 13 | 0 | 13 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.ExceptionHandling.cs` | 5 | 5 | 0 | 5 | Low | Critical | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Finalization.cs` | 16 | 12 | 4 | 12 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Generators.cs` | 5 | 5 | 0 | 5 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` | 11 | 11 | 0 | 11 | Low | High | 7/7 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Instructions.cs` | 35 | 35 | 0 | 35 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Iteration.cs` | 11 | 11 | 0 | 11 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` | 18 | 16 | 2 | 16 | Low | High | 7/7 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` | 26 | 21 | 5 | 21 | Low | High | 11/11 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` | 16 | 16 | 0 | 16 | Low | High | 9/9 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` | 18 | 18 | 0 | 18 | Low | High | 7/7 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Properties.cs` | 26 | 24 | 2 | 24 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Realms.cs` | 15 | 11 | 4 | 11 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` | 31 | 17 | 14 | 17 | Low | High | 22/22 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` | 28 | 21 | 7 | 21 | Low | Critical | 16/16 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.ShadowRealm.cs` | 7 | 7 | 0 | 7 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Stack.cs` | 30 | 16 | 14 | 16 | Low | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Templates.cs` | 3 | 3 | 0 | 3 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.Universal.cs` | 15 | 9 | 6 | 9 | Low | Critical | 6/6 |
| `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` | 54 | 30 | 24 | 30 | Low | High | 13/13 |
| `src/Broiler.VM.Profile.JavaScript/JsEvalMap.cs` | 34 | 16 | 18 | 16 | Low | High | 3/3 |
| `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` | 46 | 28 | 18 | 28 | Low | High | 12/12 |
| `src/Broiler.VM.Profile.JavaScript/JsFunction.cs` | 109 | 60 | 49 | 60 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.JavaScript/JsGenerator.cs` | 72 | 18 | 54 | 18 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` | 29 | 14 | 15 | 14 | Low | High | 7/7 |
| `src/Broiler.VM.Profile.JavaScript/JsHostObject.cs` | 14 | 10 | 4 | 10 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` | 107 | 91 | 16 | 91 | Low | High | 47/47 |
| `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` | 140 | 59 | 81 | 59 | Low | High | 11/11 |
| `src/Broiler.VM.Profile.JavaScript/JsIntlDataSet.cs` | 5 | 2 | 3 | 2 | Low | Low | 1/0 |
| `src/Broiler.VM.Profile.JavaScript/JsIntlTables.cs` | 22 | 13 | 9 | 13 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsLocalTimeZone.cs` | 25 | 17 | 8 | 17 | Low | Medium | 3/0 |
| `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` | 69 | 53 | 16 | 53 | Low | High | 31/31 |
| `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` | 66 | 53 | 13 | 53 | Low | High | 31/31 |
| `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` | 44 | 24 | 20 | 24 | Low | High | 8/8 |
| `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` | 11 | 10 | 1 | 10 | Low | High | 9/9 |
| `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` | 121 | 70 | 51 | 70 | Low | High | 20/20 |
| `src/Broiler.VM.Profile.JavaScript/JsModule.cs` | 52 | 15 | 37 | 15 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsNativeAbi.cs` | 3 | 3 | 0 | 3 | Low | Critical | 3/3 |
| `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` | 23 | 14 | 9 | 14 | Low | Critical | 18/18 |
| `src/Broiler.VM.Profile.JavaScript/JsNativePage.cs` | 7 | 4 | 3 | 4 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsNumberFormat.cs` | 7 | 7 | 0 | 7 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsObject.cs` | 115 | 80 | 35 | 80 | Low | High | 25/25 |
| `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` | 9 | 9 | 0 | 9 | Low | Critical | 9/9 |
| `src/Broiler.VM.Profile.JavaScript/JsPattern.cs` | 15 | 15 | 0 | 15 | Low | High | 4/4 |
| `src/Broiler.VM.Profile.JavaScript/JsProgram.cs` | 67 | 20 | 47 | 20 | Low | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript/JsProxy.cs` | 44 | 37 | 7 | 37 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Array.cs` | 40 | 39 | 1 | 39 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.ArrayFromAsync.cs` | 23 | 14 | 9 | 14 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.AsyncGenerator.cs` | 19 | 14 | 5 | 14 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Base64.cs` | 12 | 12 | 0 | 12 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.BigInt.cs` | 6 | 5 | 1 | 5 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Binary.cs` | 46 | 38 | 8 | 38 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Boolean.cs` | 4 | 4 | 0 | 4 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` | 53 | 36 | 17 | 36 | Low | High | 22/22 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.CollectionIterators.cs` | 4 | 4 | 0 | 4 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Collections.cs` | 36 | 29 | 7 | 29 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Date.cs` | 27 | 18 | 9 | 18 | Low | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.DateTimeFormat.cs` | 25 | 20 | 5 | 20 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.DisplayNames.cs` | 10 | 7 | 3 | 7 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Disposal.cs` | 57 | 36 | 21 | 36 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.DurationFormat.cs` | 16 | 13 | 3 | 13 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Dynamic.cs` | 6 | 5 | 1 | 5 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Error.cs` | 12 | 9 | 3 | 9 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Function.cs` | 12 | 9 | 3 | 9 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Generator.cs` | 12 | 9 | 3 | 9 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Global.cs` | 10 | 9 | 1 | 9 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Intl.cs` | 40 | 28 | 12 | 28 | Low | Medium | 4/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Iterator.cs` | 31 | 18 | 13 | 18 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.IteratorHelpers.cs` | 28 | 19 | 9 | 19 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Json.cs` | 40 | 30 | 10 | 30 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Lexical.cs` | 15 | 7 | 8 | 7 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.ListFormat.cs` | 11 | 8 | 3 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Locale.cs` | 13 | 9 | 4 | 9 | Low | Low | 1/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Math.cs` | 16 | 15 | 1 | 15 | Low | Medium | 1/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Number.cs` | 8 | 8 | 0 | 8 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.NumberFormat.cs` | 33 | 28 | 5 | 28 | Low | Medium | 2/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Object.cs` | 50 | 33 | 17 | 33 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.PluralRules.cs` | 9 | 6 | 3 | 6 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Promise.cs` | 36 | 30 | 6 | 30 | Low | High | 3/3 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Proxy.cs` | 8 | 6 | 2 | 6 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Reflect.cs` | 6 | 6 | 0 | 6 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.RegExp.Legacy.cs` | 12 | 9 | 3 | 9 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.RegExp.Matcher.cs` | 41 | 29 | 12 | 29 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.RegExp.cs` | 64 | 48 | 16 | 48 | Medium | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.RelativeTimeFormat.cs` | 11 | 8 | 3 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Segmenter.cs` | 24 | 13 | 11 | 13 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.ShadowRealm.cs` | 7 | 5 | 2 | 5 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Shared.cs` | 14 | 12 | 2 | 12 | Low | High | 3/3 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.String.cs` | 19 | 19 | 0 | 19 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Symbol.cs` | 48 | 26 | 22 | 26 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.Temporal.cs` | 21 | 13 | 8 | 13 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.TemporalDuration.cs` | 8 | 8 | 0 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.TemporalInstant.cs` | 10 | 10 | 0 | 10 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.TemporalPlainDate.cs` | 6 | 6 | 0 | 6 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.TemporalPlainDateTime.cs` | 5 | 5 | 0 | 5 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.TemporalPlainTime.cs` | 7 | 7 | 0 | 7 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.TemporalYearMonthDay.cs` | 5 | 5 | 0 | 5 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.TemporalZonedDateTime.cs` | 5 | 5 | 0 | 5 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsRealm.cs` | 57 | 27 | 30 | 27 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsShape.cs` | 55 | 30 | 25 | 30 | Low | High | 9/9 |
| `src/Broiler.VM.Profile.JavaScript/JsShared.cs` | 19 | 9 | 10 | 9 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.JavaScript/JsSymbol.cs` | 8 | 2 | 6 | 2 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsTemporal.Calendar.cs` | 52 | 24 | 28 | 24 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsTemporal.Conversions.cs` | 26 | 26 | 0 | 26 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsTemporal.Durations.cs` | 14 | 14 | 0 | 14 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsTemporal.Options.cs` | 29 | 29 | 0 | 29 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsTemporal.Zones.cs` | 20 | 20 | 0 | 20 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsTemporalObjects.cs` | 30 | 16 | 14 | 16 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsTemporalParser.cs` | 8 | 8 | 0 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsThrow.cs` | 12 | 6 | 6 | 6 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsUnicode.cs` | 9 | 8 | 1 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsUnicodeTables.g.cs` | 13 | 2 | 11 | 2 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` | 88 | 70 | 18 | 70 | Low | Critical | 19/18 |
| `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` | 88 | 59 | 29 | 59 | Low | High | 16/15 |
| `src/Broiler.VM.Profile.JavaScript/JsValue.cs` | 57 | 34 | 23 | 34 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` | 115 | 66 | 49 | 66 | Low | High | 17/15 |
| `src/Broiler.VM.Profile.MachineCode/AssemblyMarker.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodeArtifactWriter.cs` | 2 | 2 | 0 | 2 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` | 22 | 13 | 9 | 13 | Low | Critical | 9/9 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodeFormat.cs` | 15 | 8 | 7 | 8 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodePayloads.cs` | 8 | 4 | 4 | 4 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodeProfile.cs` | 14 | 8 | 6 | 8 | Low | Critical | 1/1 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodeProgram.cs` | 10 | 3 | 7 | 3 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodeReadAdapter.cs` | 8 | 5 | 3 | 5 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.MachineCode/MachineCodeVerifier.cs` | 15 | 11 | 4 | 11 | Low | Critical | 4/4 |
| `src/Broiler.VM.Profile.MachineCode/VmNativeFrame.cs` | 17 | 3 | 14 | 3 | Low | Low | 0/0 |
| `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` | 16 | 15 | 1 | 15 | Low | Critical | 14/14 |
| `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` | 17 | 17 | 0 | 17 | Low | Critical | 17/17 |
| `src/Broiler.VM.Profile.MachineCode/VmNativePage.cs` | 24 | 13 | 11 | 13 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.WebAssembly/AssemblyMarker.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` | 75 | 48 | 27 | 48 | Low | Critical | 29/28 |
| `src/Broiler.VM.Profile.WebAssembly/WasmEntryPoint.cs` | 8 | 8 | 0 | 8 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` | 58 | 39 | 19 | 39 | Low | Critical | 22/19 |
| `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` | 84 | 47 | 37 | 47 | Low | Critical | 20/17 |
| `src/Broiler.VM.Profile.WebAssembly/WasmFamilyTable.cs` | 26 | 25 | 1 | 25 | Low | High | 6/6 |
| `src/Broiler.VM.Profile.WebAssembly/WasmFamilyVerifier.cs` | 10 | 10 | 0 | 10 | Low | Critical | 8/6 |
| `src/Broiler.VM.Profile.WebAssembly/WasmFormat.cs` | 22 | 8 | 14 | 8 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.WebAssembly/WasmLeb128.cs` | 18 | 12 | 6 | 12 | Low | Critical | 6/6 |
| `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` | 116 | 61 | 55 | 61 | Low | Critical | 32/30 |
| `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` | 15 | 12 | 3 | 12 | Low | Critical | 7/7 |
| `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` | 95 | 49 | 46 | 49 | Low | Critical | 7/7 |
| `src/Broiler.VM.Profile.WebAssembly/WasmName.cs` | 2 | 2 | 0 | 2 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.WebAssembly/WasmOpcode.cs` | 173 | 1 | 172 | 1 | Low | Medium | 0/0 |
| `src/Broiler.VM.Profile.WebAssembly/WasmPacing.cs` | 7 | 4 | 3 | 4 | Low | High | 3/3 |
| `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` | 14 | 12 | 2 | 12 | Low | High | 8/8 |
| `src/Broiler.VM.Profile.WebAssembly/WasmReferenceMemory.cs` | 7 | 7 | 0 | 7 | Low | Critical | 5/5 |
| `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` | 20 | 19 | 1 | 19 | Low | Critical | 10/10 |
| `src/Broiler.VM.Profile.WebAssembly/WasmTable.cs` | 9 | 8 | 1 | 8 | Low | High | 5/5 |
| `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` | 41 | 24 | 17 | 24 | Low | Critical | 7/7 |
| `src/Broiler.VM.Profile.WebAssembly/WasmTrapKind.cs` | 10 | 1 | 9 | 1 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.WebAssembly/WasmTypes.cs` | 45 | 20 | 25 | 20 | Low | High | 1/1 |
| `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` | 115 | 77 | 38 | 77 | Low | Critical | 54/53 |
| `src/Broiler.VM.Profile.WebAssembly/WebAssemblyDiagnostics.cs` | 101 | 5 | 96 | 5 | Low | High | 3/3 |
| `src/Broiler.VM.Profile.WebAssembly/WebAssemblyPayloads.cs` | 42 | 15 | 27 | 15 | Low | High | 2/2 |
| `src/Broiler.VM.Profile.WebAssembly/WebAssemblyProfile.cs` | 19 | 15 | 4 | 15 | Low | High | 7/6 |
| `src/Broiler.VM.Runtime/VmAggregateBudget.cs` | 43 | 23 | 20 | 23 | Low | Medium | 0/0 |
| `src/Broiler.VM.Runtime/VmArtifactLoadMediator.cs` | 17 | 6 | 11 | 6 | Low | Medium | 1/0 |
| `src/Broiler.VM.Runtime/VmBudgetLevel.cs` | 22 | 16 | 6 | 16 | Low | Medium | 2/0 |
| `src/Broiler.VM.Runtime/VmCanonicalCatalogEncoding.cs` | 5 | 5 | 0 | 5 | Low | Medium | 0/0 |
| `src/Broiler.VM.Runtime/VmCapabilityBinding.cs` | 22 | 10 | 12 | 10 | Low | Medium | 0/0 |
| `src/Broiler.VM.Runtime/VmCatalog.cs` | 47 | 24 | 23 | 24 | Low | Medium | 0/0 |
| `src/Broiler.VM.Runtime/VmCatalogValidation.cs` | 47 | 5 | 42 | 5 | Low | Low | 0/0 |
| `src/Broiler.VM.Runtime/VmCeilingResolution.cs` | 4 | 4 | 0 | 4 | Low | Medium | 0/0 |
| `src/Broiler.VM.Runtime/VmDescriptorValidation.cs` | 10 | 10 | 0 | 10 | Low | Low | 0/0 |
| `src/Broiler.VM.Runtime/VmExecutionScope.cs` | 29 | 16 | 13 | 16 | Low | Medium | 2/0 |
| `src/Broiler.VM.Runtime/VmFuelPreAdmissions.cs` | 13 | 11 | 2 | 11 | Low | Medium | 10/0 |
| `src/Broiler.VM.Runtime/VmInstanceImplementation.cs` | 45 | 28 | 17 | 28 | Low | High | 11/3 |
| `src/Broiler.VM.Runtime/VmInstantiation.cs` | 15 | 9 | 6 | 9 | Low | Medium | 3/0 |
| `src/Broiler.VM.Runtime/VmLimitPrecedence.cs` | 3 | 3 | 0 | 3 | Low | High | 1/1 |
| `src/Broiler.VM.Runtime/VmMeter.cs` | 52 | 31 | 21 | 31 | Low | Medium | 20/0 |
| `src/Broiler.VM.Runtime/VmNativePipeline.cs` | 8 | 3 | 5 | 3 | Low | Low | 0/0 |
| `src/Broiler.VM.Runtime/VmOperation.cs` | 55 | 26 | 29 | 26 | Low | Medium | 4/0 |
| `src/Broiler.VM.Runtime/VmProfileRuntimeState.cs` | 15 | 6 | 9 | 6 | Low | Medium | 0/0 |
| `src/Broiler.VM.Runtime/VmRuntime.cs` | 62 | 36 | 26 | 36 | Low | High | 13/2 |
| `src/Broiler.VM.Runtime/VmRuntimeCreationOptions.cs` | 55 | 22 | 33 | 22 | Low | Medium | 0/0 |
| `src/Broiler.VM.Runtime/VmRuntimeState.cs` | 18 | 8 | 10 | 8 | Low | Low | 0/0 |
| `src/Broiler.VM.Runtime/VmVerification.cs` | 12 | 8 | 4 | 8 | Low | High | 3/3 |
| `src/Broiler.VM.Ubc/AssemblyMarker.cs` | 1 | 1 | 0 | 1 | None | None | 0/0 |
| `src/Broiler.VM.Ubc/UbcArtifact.cs` | 98 | 20 | 78 | 20 | Low | Medium | 0/0 |
| `src/Broiler.VM.Ubc/UbcArtifactReader.cs` | 42 | 28 | 14 | 28 | Low | Critical | 25/25 |
| `src/Broiler.VM.Ubc/UbcArtifactWriter.cs` | 53 | 43 | 10 | 43 | Low | Low | 5/0 |
| `src/Broiler.VM.Ubc/UbcCells.cs` | 228 | 81 | 147 | 81 | Low | Critical | 6/6 |
| `src/Broiler.VM.Ubc/UbcComposition.cs` | 70 | 21 | 49 | 21 | Low | Critical | 12/11 |
| `src/Broiler.VM.Ubc/UbcDiagnostics.cs` | 61 | 1 | 60 | 1 | Low | High | 1/1 |
| `src/Broiler.VM.Ubc/UbcEffects.cs` | 24 | 11 | 13 | 11 | Low | High | 5/3 |
| `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` | 153 | 68 | 85 | 68 | Low | Critical | 17/16 |
| `src/Broiler.VM.Ubc/UbcFamilyRegistrationOfT.cs` | 3 | 3 | 0 | 3 | Low | Medium | 0/0 |
| `src/Broiler.VM.Ubc/UbcFormat.cs` | 33 | 17 | 16 | 17 | Low | Medium | 0/0 |
| `src/Broiler.VM.Ubc/UbcInstructionCounts.cs` | 22 | 15 | 7 | 15 | Low | Medium | 0/0 |
| `src/Broiler.VM.Ubc/UbcInstructionTable.cs` | 80 | 24 | 56 | 24 | Low | High | 7/7 |
| `src/Broiler.VM.Ubc/UbcNativeCode.cs` | 40 | 17 | 23 | 17 | Low | Critical | 16/16 |
| `src/Broiler.VM.Ubc/UbcOpcodes.cs` | 60 | 11 | 49 | 11 | Low | High | 3/2 |
| `src/Broiler.VM.Ubc/UbcPatterns.cs` | 66 | 19 | 47 | 19 | Low | High | 2/2 |
| `src/Broiler.VM.Ubc/UbcPrimitives.cs` | 190 | 34 | 156 | 34 | Low | Critical | 18/10 |
| `src/Broiler.VM.Ubc/UbcProgramReader.cs` | 13 | 9 | 4 | 9 | Low | Medium | 1/0 |
| `src/Broiler.VM.Ubc/UbcRefusal.cs` | 26 | 17 | 9 | 17 | Low | High | 5/4 |
| `src/Broiler.VM.Ubc/UbcSlotTypes.cs` | 33 | 14 | 19 | 14 | Low | High | 2/1 |
| `src/Broiler.VM.Ubc/UbcVerifiedProgram.cs` | 57 | 12 | 45 | 12 | Low | High | 7/5 |
| `src/Broiler.VM.Ubc/UbcVerifier.cs` | 106 | 62 | 44 | 62 | Low | Critical | 40/35 |

## 7. Decisions Recorded

No unit in this component carries a decision on its human line. Every one of them reads
`PENDING`.

## 8. Decisions The Code Has Outrun

No unit carries a decision that the code has since moved past.

## 9. Where A Decision Is Required First

The units at the top of the security vocabulary, with the observation that would show each
one wrong and the human line it carries. The set is read from the assessments rather than
written out, so a unit that becomes `High` joins it at the next generation.

- `Broiler.VM.Abstractions.IVmVerifiedState` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=none cited, `9B3EE1`, PENDING
  - Falsified if: the core calls anything on a stored state, or a state reachable from a shared handle can be mutated
- `Broiler.VM.Abstractions.IVmInstanceState` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=none cited, `FC8DAD`, PENDING
  - Falsified if: the core reads an instance state, or one reaches an executor other than the profile that made it
- `Broiler.VM.Abstractions.IVmProfileContinuation` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=none cited, `9DB83C`, PENDING
  - Falsified if: the core inspects a continuation, or one is handed back to an operation it was not captured from
- `Broiler.VM.Abstractions.VmInvocationRequest` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=none cited, `B2651B`, PENDING
  - Falsified if: the core decodes, re-encodes or trims the entry-point bytes rather than carrying them verbatim
- `Broiler.VM.Abstractions.IVmProfileVerifier` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=none cited, `8ED829`, PENDING
  - Falsified if: a verifier whose declared identity differs from the descriptor naming it is admitted to a catalog
- `Broiler.VM.Abstractions.IVmProfileVerifier.Verify(in VmArtifactDescriptor, ReadOnlySpan<byte>, IVmVerificationContext, CancellationToken)` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=ADR-0006 s6, `D0C5A4`, PENDING
  - Falsified if: the payload arrives as anything but a span, or a second member here can answer a verification
- `Broiler.VM.Abstractions.VmExecutionStepKind` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=none cited, `15A717`, PENDING
  - Falsified if: a member's numeric value changes, or a kind exists the core's step-to-stage mapping has no arm for
- `Broiler.VM.Abstractions.VmExecutorFactory` in `src/Broiler.VM.Abstractions/VmProfileContracts.cs` - Security=High, Spec=none cited, `CC8727`, PENDING
  - Falsified if: an executor is created on a path that does not instantiate, or its type is rooted by reflection
- `Broiler.VM.Abstractions.VmProfileId` in `src/Broiler.VM.Abstractions/VmProfileId.cs` - Security=High, Spec=none cited, `A3276E`, PENDING
  - Falsified if: Equals, ==, CompareTo or GetHashCode folds case, or a stored id is not the text the caller supplied
- `Broiler.VM.Abstractions.VmProfileId.TryParse(ReadOnlySpan<char>, out VmProfileId)` in `src/Broiler.VM.Abstractions/VmProfileId.cs` - Security=High, Spec=ADR-0002 s1, `D48449`, PENDING
  - Falsified if: an id is returned for a candidate the grammar rejects, or it stores anything but the candidate
- `Broiler.VM.Abstractions.VmProfileId.Parse(ReadOnlySpan<char>)` in `src/Broiler.VM.Abstractions/VmProfileId.cs` - Security=High, Spec=ADR-0002 s1, `D4412E`, PENDING
  - Falsified if: it accepts a candidate TryParse refuses, or its message names bounds the constants above do not
- `Broiler.VM.Abstractions.VmProfileId.TryValidateGrammar(ReadOnlySpan<char>, int, int, int, int, out byte)` in `src/Broiler.VM.Abstractions/VmProfileId.cs` - Security=High, Spec=ADR-0002 s1, `622977`, PENDING
  - Falsified if: a label count, label length or total length outside its bound validates, or an empty label does
- `Broiler.VM.Abstractions.VmProfileId.TryValidate(ReadOnlySpan<char>, out byte)` in `src/Broiler.VM.Abstractions/VmProfileId.cs` - Security=High, Spec=ADR-0002 s1, `6B9AA7`, PENDING
  - Falsified if: it passes bounds other than the five constants above, or the label count is not dots plus one
- `Broiler.VM.Abstractions.VmProfileId.IsAsciiLetter(char)` in `src/Broiler.VM.Abstractions/VmProfileId.cs` - Security=High, Spec=ADR-0002 s1, `C1992B`, PENDING
  - Falsified if: true is returned for a character outside A-Z and a-z - try the neighbours '@', '[', '`' and '{'
- `Broiler.VM.Abstractions.VmProfileId.IsAsciiAlphanumeric(char)` in `src/Broiler.VM.Abstractions/VmProfileId.cs` - Security=High, Spec=ADR-0002 s1, `204317`, PENDING
  - Falsified if: it accepts a non-ASCII letter or digit, or rejects one of 0-9; the neighbours are '/' and ':'
- `Broiler.VM.Binary.IVmBoundedAllocationMeter` in `src/Broiler.VM.Binary/IVmBoundedAllocationMeter.cs` - Security=High, Spec=none cited, `A95709`, PENDING
  - Falsified if: a member that can refuse has no way to say so in its return value, so refusal must be thrown
- `Broiler.VM.Binary.IVmBoundedAllocationMeter.TryReserve(ulong)` in `src/Broiler.VM.Binary/IVmBoundedAllocationMeter.cs` - Security=High, Spec=none cited, `612753`, PENDING
  - Falsified if: a false return has already charged the allowance, or a true one reserves nothing
- `Broiler.VM.Binary.IVmBoundedAllocationMeter.TryChargeWork(ulong)` in `src/Broiler.VM.Binary/IVmBoundedAllocationMeter.cs` - Security=High, Spec=none cited, `E14B16`, PENDING
  - Falsified if: false is returned here for a cancellation, which the caller latches as a spent work allowance
- `Broiler.VM.Binary.VmBoundedAllocator` in `src/Broiler.VM.Binary/VmBoundedAllocator.cs` - Security=High, Spec=none cited, `30CDFD`, PENDING
  - Falsified if: a member here allocates without taking both a bounds value and a meter
- `Broiler.VM.Binary.VmBoundedAllocator.TryAllocate<T>(in VmReadBounds, IVmBoundedAllocationMeter, uint, out T[])` in `src/Broiler.VM.Binary/VmBoundedAllocator.cs` - Security=High, Spec=ADR-0007 s6, `630EF7`, PENDING
  - Falsified if: the count is sized before its bound comparison, or the element-size product is not checked
- `Broiler.VM.Binary.VmBoundedAllocator.TryAllocateExact<T>(in VmReadBounds, IVmBoundedAllocationMeter, ulong, out T[])` in `src/Broiler.VM.Binary/VmBoundedAllocator.cs` - Security=High, Spec=ADR-0007 s6, `5185F6`, PENDING
  - Falsified if: new T[] is reached before TryReserve returns true, or a failed allocation keeps its reservation
- `Broiler.VM.Binary.VmBoundedReader` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `CCF177`, PENDING
  - Falsified if: a public member examines bytes or advances position while Status is not Ok
- `Broiler.VM.Binary.VmBoundedReader.VmBoundedReader(System.ReadOnlySpan<byte>, in VmReadBounds, IVmBoundedAllocationMeter)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `CB0FB0`, PENDING
  - Falsified if: it forwards a granularity other than 1, so an existing caller's poll cadence changes
- `Broiler.VM.Binary.VmBoundedReader.VmBoundedReader(System.ReadOnlySpan<byte>, in VmReadBounds, IVmBoundedAllocationMeter, ulong)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=ADR-0007, `83214B`, PENDING
  - Falsified if: a source longer than MaxArtifactBytes leaves Status Ok, or a granularity below 1 stops the reader polling at all
- `Broiler.VM.Binary.VmBoundedReader.Remaining` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `D3559E`, PENDING
  - Falsified if: position can exceed bytes.Length, so the subtraction wraps to a remainder larger than the span
- `Broiler.VM.Binary.VmBoundedReader.TryReadByte(out byte)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `EADE4A`, PENDING
  - Falsified if: bytes is indexed on a path where TryConsume(1) returned false, or the (int) index leaves the span
- `Broiler.VM.Binary.VmBoundedReader.TryReadUInt32LittleEndian(out uint)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `C27CF7`, PENDING
  - Falsified if: a window shorter than four bytes reaches the shifts, or the assembly is not little-endian
- `Broiler.VM.Binary.VmBoundedReader.TryReadUInt64LittleEndian(out ulong)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `78E696`, PENDING
  - Falsified if: a window shorter than eight bytes reaches the loop, or the descending loop is not little-endian
- `Broiler.VM.Binary.VmBoundedReader.TryReadVarUInt32(out uint)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `A13073`, PENDING
  - Falsified if: two distinct byte sequences both return true with the same value, or the (uint) cast drops bits
- `Broiler.VM.Binary.VmBoundedReader.TryReadVarUInt64(out ulong)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `69F550`, PENDING
  - Falsified if: two distinct byte sequences both return true with one value; shift 63 is the case to try
- `Broiler.VM.Binary.VmBoundedReader.TryReadDeclaredCount(out uint)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `D8A056`, PENDING
  - Falsified if: a count is returned before its comparison with MaxDeclaredCount, or no path here calls TryReserve
- `Broiler.VM.Binary.VmBoundedReader.TryReadBytes(ulong, out System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `58DE6E`, PENDING
  - Falsified if: window is set on a path where TryTake returned false, or its length is not the length asked for
- `Broiler.VM.Binary.VmBoundedReader.TryEnterSection(ulong, out VmSectionFrame)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `2E1BF5`, PENDING
  - Falsified if: a frame is minted before the length, section-count and depth bounds have all been compared
- `Broiler.VM.Binary.VmBoundedReader.TryExitSection(in VmSectionFrame)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `D4F2B9`, PENDING
  - Falsified if: a frame this reader never minted reaches here and Start + DeclaredLength wraps
- `Broiler.VM.Binary.VmBoundedReader.TrySkipSectionBody(in VmSectionFrame)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `E174C9`, PENDING
  - Falsified if: the end sum wraps past the bytes.Length test, or position advances on a refused ChargeWork
- `Broiler.VM.Binary.VmBoundedReader.TryChargeWork(ulong)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `D3A8E1`, PENDING
  - Falsified if: the meter is charged while Status is not Ok, so a spent reader keeps spending the allowance
- `Broiler.VM.Binary.VmBoundedReader.TryTake(ulong, out System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `6D9975`, PENDING
  - Falsified if: the (int) casts narrow an index or length TryConsume allowed, so the slice leaves the span
- `Broiler.VM.Binary.VmBoundedReader.TryConsume(ulong)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `7DE9F2`, PENDING
  - Falsified if: position advances past a failed bound test or a refused ChargeWork, or the addition is unchecked
- `Broiler.VM.Binary.VmBoundedReader.TryReadVarUInt64Core(int, out ulong)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `DE9CB5`, PENDING
  - Falsified if: an over-long encoding is accepted: a group past maxBits, an overflowing tail, a zero continuation
- `Broiler.VM.Binary.VmBoundedReader.ChargeWork(ulong)` in `src/Broiler.VM.Binary/VmBoundedReader.cs` - Security=High, Spec=none cited, `04F760`, PENDING
  - Falsified if: WorkBudgetExhausted is latched for a Poll that returned false under cancellation, not exhaustion, or a charge is batched, or work accumulates past the granularity without a poll
- `Broiler.VM.Emitter.Bytecode.UbcBytecodeEmitter.NativeForm(UbcNativeCode, UbcInstructionCounts?)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `FC0136`, PENDING
  - Falsified if: the form runs an emission its verifier did not admit, or carries another contract version than the emitter did
- `Broiler.VM.Emitter.Bytecode.UbcBytecodeExecutorFactory.Create<TFamily>(UbcFamilyRegistration<TFamily>, UbcFamilyDeclaration, IVmExecutionEnvironment)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `680245`, PENDING
  - Falsified if: the executor made here runs a family other than the type argument, or one registration's executor serves another's programs
- `Broiler.VM.Emitter.Bytecode.UbcContinuation` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `74C552`, PENDING
  - Falsified if: a continuation restores a plane other than the one captured, or is resumed by an executor that did not capture it
- `Broiler.VM.Emitter.Bytecode.UbcExecutor<TFamily>` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=ADR-0013, `0DCB04`, PENDING
  - Falsified if: a step is answered with an instance, continuation or payload another executor made, or a guest program's fault is answered as a contract violation
- `Broiler.VM.Emitter.Bytecode.UbcExecutor.Instantiate(VmVerifiedArtifact, CancellationToken)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=ADR-0013, `A46D00`, PENDING
  - Falsified if: a handle this executor's family did not verify is instantiated, an instance is published whose admission was not ready or whose start unit did not complete, a unit the program does not have is entered, or a state this executor does not answer as instantiated outlives the step without being abandoned
- `Broiler.VM.Emitter.Bytecode.UbcExecutor.Invoke(IVmInstanceState, in VmInvocationRequest, CancellationToken)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=ADR-0013, `E00A94`, PENDING
  - Falsified if: an entry point starts a unit the program does not have or one not flagged as an entry, an answer of no kind starts anything, the family resolves before the fuel unit is charged, or another executor's instance is run
- `Broiler.VM.Emitter.Bytecode.UbcExecutor.Resume(IVmInstanceState, IVmProfileContinuation, CancellationToken)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `CE985A`, PENDING
  - Falsified if: a continuation is resumed twice, or into an instance it was not captured from
- `Broiler.VM.Emitter.Bytecode.UbcUnitRunner<TFamily>` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `9BE97D`, PENDING
  - Falsified if: a run reads or writes state of another run
- `Broiler.VM.Emitter.Bytecode.UbcUnitRunner.Prepare(UbcVerifiedProgram)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `59BECA`, PENDING
  - Falsified if: it answers true for a program of a native form whose code this process cannot enter
- `Broiler.VM.Emitter.Bytecode.UbcUnitRunner.CellAddress(UbcVerifiedProgram, int, int)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `952CAC`, PENDING
  - Falsified if: the bytecode form answers an address
- `Broiler.VM.Emitter.Bytecode.UbcUnitRunner.RunCells(long[], nint)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `FC40A8`, PENDING
  - Falsified if: a form with no emitted code goes on
- `Broiler.VM.Emitter.Bytecode.UbcUnitRunner.Run(UbcVerifiedProgram, int, int, object, IUbcValuePlane)` in `src/Broiler.VM.Emitter.Bytecode/UbcBytecodeEmitter.cs` - Security=High, Spec=none cited, `A5819D`, PENDING
  - Falsified if: it runs a unit the program does not have
- `Broiler.VM.Emitter.Bytecode.UbcLoopMeter` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=ADR-0007, `622222`, PENDING
  - Falsified if: fuel charged since the last poll can exceed the family's bound, or a handler's fuel charge escapes the count
- `Broiler.VM.Emitter.Bytecode.UbcLoopMeter.Spend(ulong)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `279C20`, PENDING
  - Falsified if: a charge is split so that work since the last poll passes the bound, or a refused piece is answered as spent
- `Broiler.VM.Emitter.Bytecode.UbcLoopMeter.TryCharge(VmBudgetDimension, ulong)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `78EF54`, PENDING
  - Falsified if: fuel a handler charges reaches the core's meter without being counted toward the bound
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter<TFamily>` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=Critical, Spec=ADR-0013, `D44C3E`, PENDING
  - Falsified if: an instruction's effect happens before its fuel is charged, a frame is pushed without CallDepth being charged, or a slot is read or written outside the heights the walk proved
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Start(int, ReadOnlySpan<byte>)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `DBE661`, PENDING
  - Falsified if: an entry unit runs with locals the family did not bind left holding a previous operation's values
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.RunStart(int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=ADR-0013, `050744`, PENDING
  - Falsified if: a start unit with a parameter or a result runs, or its return asks the family for a completion payload
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Resume(UbcContinuation)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `B3D7C1`, PENDING
  - Falsified if: a resumption continues with a plane other than the one captured, at an instruction other than the one after the suspending row, or with a frame standing whose depth is not charged
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.RunHosted(UbcVerifiedProgram, int, int, IUbcValuePlane)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `8682CA`, PENDING
  - Falsified if: a run that ended any other way answers that a handler left it
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Run()` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `CF6CE1`, PENDING
  - Falsified if: a native form's run is answered with a step no instruction of it ended with
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Frames` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `82BC05`, PENDING
  - Falsified if: emitted code is handed an array the collector may move
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.PaidDepth` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `278962`, PENDING
  - Falsified if: it counts a frame whose depth was refused or never charged
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Region(byte)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `F767EA`, PENDING
  - Falsified if: it answers another instance's region
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Settle(ulong, ulong)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `A07BB6`, PENDING
  - Falsified if: a refused charge or a false poll lets the operation go on
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Call(int, int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `6605FE`, PENDING
  - Falsified if: the callee's frame differs from the one the loop pushes for the same call
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Return(int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `1451E9`, PENDING
  - Falsified if: the caller goes on at another instruction than after its call
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Trap(int, byte, ushort)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `42F7B5`, PENDING
  - Falsified if: the trap's position is another instruction's
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Routine(int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `5DF3E6`, PENDING
  - Falsified if: the operation goes on after a routine that did not answer next
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Left()` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `5A322B`, PENDING
  - Falsified if: the operation goes on after it
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Over(VmExecutionStep)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `6E81C6`, PENDING
  - Falsified if: the operation goes on after it, or ends in another step than it was handed
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.ActivationAt(int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `4A61D7`, PENDING
  - Falsified if: the bases it names are not the ones the loop computes for the same instruction
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Unpaid()` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `4614D7`, PENDING
  - Falsified if: depth is given back that a standing frame was charged for, or given back twice
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.FrameArray(int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `9908A9`, PENDING
  - Falsified if: emitted code is given frames the collector may move
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Observed(UbcInstructionRow?, byte)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `6B3B02`, PENDING
  - Falsified if: an instruction whose effect outlasts a refused charge, or that leaves the frame, is answered false
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.RunLoop<TPace>()` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=Critical, Spec=ADR-0013, `BA91F5`, PENDING
  - Falsified if: a common row is executed with another meaning than Appendix A gives it, or a family status its row's kind does not admit is acted on rather than answered as a contract violation
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Returned(ref UbcActivation, UbcVerifiedProgram, in UbcFrameRecord, in UbcInstruction, int, int, out VmExecutionStep)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `080F45`, PENDING
  - Falsified if: a result lands anywhere but in the caller's stack where the call's inputs began
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Enter(UbcVerifiedProgram, int, int, int, int, int, int, int, bool)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=Critical, Spec=none cited, `0E1797`, PENDING
  - Falsified if: a frame is pushed without its CallDepth and fuel charged first, the CallDepth charged for a frame that never stands is kept after Enter returns or throws, a callee's parameter local is the caller's own slot or another slot than the ones the caller named, or a callee's non-parameter locals start holding anything but zero and the family's empty value
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Number(UbcVerifiedProgram)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `275E40`, PENDING
  - Falsified if: a frame below is given another program than it was pushed with
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Grow(int, int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `4E1448`, PENDING
  - Falsified if: a plane grows by bytes that were not charged to the allocated-bytes allowance first
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Unwind(ref UbcActivation, object?)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=ADR-0013, `20CB32`, PENDING
  - Falsified if: an outer region lands before an inner one covering the same instruction, or a landing leaves either plane above the region's entry height
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.HandlerAt(UbcUnitCode, int, uint)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `1552AC`, PENDING
  - Falsified if: it answers a handler of a region that does not cover the instruction
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Suspend(ref UbcActivation, int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=High, Spec=none cited, `C399F6`, PENDING
  - Falsified if: a slot below the arguments is missing from the continuation, the capture's bytes are not charged, or a parked continuation still holds CallDepth
- `Broiler.VM.Emitter.Bytecode.UbcInterpreter.Fits(UbcInstructionRow, in UbcInstruction, UbcVerifiedProgram, UbcUnitCode, out int, out int)` in `src/Broiler.VM.Emitter.Bytecode/UbcInterpreter.cs` - Security=Critical, Spec=ADR-0013, `FA4308`, PENDING
  - Falsified if: a request is performed whose callee would read a slot of another type than the walk proved, return other slots than the row pushes, or bind parameters from other slots than the ones its row's form places them in
- `Broiler.VM.Emitter.X86.ArmAssembler.Finish()` in `src/Broiler.VM.Emitter.X86/Arm/ArmAssembler.cs` - Security=High, Spec=none cited, `93EF39`, PENDING
  - Falsified if: a branch or an address goes anywhere but to its label, or one out of its reach is written
- `Broiler.VM.Emitter.X86.ArmAssembler.Constant(int, long)` in `src/Broiler.VM.Emitter.X86/Arm/ArmAssembler.cs` - Security=High, Spec=none cited, `43BC74`, PENDING
  - Falsified if: the register holds any other bits than the value
- `Broiler.VM.Emitter.X86.ArmAssembler.Memory(bool, bool, int, int, int, int)` in `src/Broiler.VM.Emitter.X86/Arm/ArmAssembler.cs` - Security=High, Spec=none cited, `E93A6A`, PENDING
  - Falsified if: an offset the form cannot hold is written as though it could
- `Broiler.VM.Emitter.X86.ArmAssembler.Memory(bool, bool, int, int, int, int, bool)` in `src/Broiler.VM.Emitter.X86/Arm/ArmAssembler.cs` - Security=High, Spec=none cited, `41F04A`, PENDING
  - Falsified if: an offset the form cannot hold is written as though it could
- `Broiler.VM.Emitter.X86.ArmAssembler.Logical(long, bool, out uint)` in `src/Broiler.VM.Emitter.X86/Arm/ArmAssembler.cs` - Security=High, Spec=none cited, `30602E`, PENDING
  - Falsified if: a constant is given fields that stand for another
- `Broiler.VM.Emitter.X86.ArmRenderer.Render(X86Code, X86Marks, Predicate<ulong>?, out string?)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `DC5044`, PENDING
  - Falsified if: a program is rendered though one of its instructions has no rule, or the code rendered of one emission differs from one time to the next
- `Broiler.VM.Emitter.X86.ArmRenderer.Read(ReadOnlySpan<byte>, X86Marks, out int[], out int)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `2C27E4`, PENDING
  - Falsified if: an instruction is read across a table, or a jump into the middle of one is let through
- `Broiler.VM.Emitter.X86.ArmRenderer.Known(X86Code)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `D0BB3A`, PENDING
  - Falsified if: flags or a place are reached by a way the emission has and this does not follow
- `Broiler.VM.Emitter.X86.ArmRenderer.Pushed(Routine, int)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `3212C2`, PENDING
  - Falsified if: what a chain of routines pushes at the most is more than this answers
- `Broiler.VM.Emitter.X86.ArmRenderer.Halves(in X64Instruction, ushort)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `6500A9`, PENDING
  - Falsified if: a high half that a store writes out is not one the instruction before it had
- `Broiler.VM.Emitter.X86.ArmRenderer.Looked()` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `227C55`, PENDING
  - Falsified if: an instruction is written without flags, or without a vector's high half, that something behind it looks at
- `Broiler.VM.Emitter.X86.ArmRenderer.Condition(byte, Source)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `A2F9D6`, PENDING
  - Falsified if: a condition answers otherwise than on the other processor after the same instruction over the same values, one of them a NaN
- `Broiler.VM.Emitter.X86.ArmRenderer.Write()` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `DC883F`, PENDING
  - Falsified if: an entry leaves a register changed that the caller keeps, or the stack pointer off a multiple of sixteen
- `Broiler.VM.Emitter.X86.ArmRenderer.Read(in X64Instruction, bool, int, int)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `5442CA`, PENDING
  - Falsified if: an instruction is read across a table, or a jump into the middle of one is let through
- `Broiler.VM.Emitter.X86.ArmRenderer.One(int, in X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `F3BCF8`, PENDING
  - Falsified if: an instruction does something else than the one it is rendered of
- `Broiler.VM.Emitter.X86.ArmRenderer.Table(in X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `9DCDD4`, PENDING
  - Falsified if: a word of a table that says no distance is changed
- `Broiler.VM.Emitter.X86.ArmRenderer.Arithmetic(in X64Instruction, bool)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `D88BE6`, PENDING
  - Falsified if: a sum, a difference or bits put together differ from the other processor's, or are not written back
- `Broiler.VM.Emitter.X86.ArmRenderer.Bytes(in X64Instruction, bool, bool)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `22F0FE`, PENDING
  - Falsified if: a byte written changes what is above it, or two bytes are compared with what is above them
- `Broiler.VM.Emitter.X86.ArmRenderer.Shift(in X64Instruction, bool)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `AB3C56`, PENDING
  - Falsified if: a shift by the bits of a register or more differs from the other processor's
- `Broiler.VM.Emitter.X86.ArmRenderer.Move(in X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `854F7C`, PENDING
  - Falsified if: a constant or a move differs in any bit, or four bytes moved leave something above them
- `Broiler.VM.Emitter.X86.ArmRenderer.Divide(int, in X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `C60100`, PENDING
  - Falsified if: a quotient is written whose dividend had a high half other than its sign or nothing
- `Broiler.VM.Emitter.X86.ArmRenderer.Numbers(int, in X64Instruction, bool)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `539B0F`, PENDING
  - Falsified if: a vector's load, store or join moves other bytes than the instruction it is rendered of
- `Broiler.VM.Emitter.X86.ArmRenderer.Number(in X64Instruction, bool, int, int, bool)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `113603`, PENDING
  - Falsified if: a number differs in any bit from what the processor makes of the same operation, or a high half that is looked at is lost
- `Broiler.VM.Emitter.X86.ArmRenderer.ToInteger(in X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `7E68E1`, PENDING
  - Falsified if: a number no whole number of the size stands for, or a NaN, is answered as anything but the least one
- `Broiler.VM.Emitter.X86.ArmRenderer.Placed(X86Code, out string?)` in `src/Broiler.VM.Emitter.X86/Arm/ArmRenderer.cs` - Security=High, Spec=none cited, `583D3A`, PENDING
  - Falsified if: an entry, a step, a table's distance or a place in a constant is not where its instruction was rendered to
- `Broiler.VM.Emitter.X86.UbcArmEmitter.HostForm` in `src/Broiler.VM.Emitter.X86/Arm/UbcArmEmitter.cs` - Security=High, Spec=none cited, `036C31`, PENDING
  - Falsified if: it names the form in a process that is not arm64
- `Broiler.VM.Emitter.X86.UbcArmEmitter.Code(UbcCodeMapper)` in `src/Broiler.VM.Emitter.X86/Arm/UbcArmEmitter.cs` - Security=High, Spec=none cited, `1EA16A`, PENDING
  - Falsified if: the arm64 verifier is joined to another form's runner
- `Broiler.VM.Emitter.X86.UbcArmEmitter.ArmForm.Write(UbcPattern)` in `src/Broiler.VM.Emitter.X86/Arm/UbcArmEmitter.cs` - Security=High, Spec=none cited, `2BBBEA`, PENDING
  - Falsified if: the bytes written depend on the bound, on what pays or on the machine
- `Broiler.VM.Emitter.X86.X64Reader.TryRead(ReadOnlySpan<byte>, int, out X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/X64Reader.cs` - Security=High, Spec=none cited, `65E49D`, PENDING
  - Falsified if: bytes are read as an instruction other than the one a disassembler reads there
- `Broiler.VM.Emitter.X86.X64Reader.Reader.Read(ref X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/X64Reader.cs` - Security=High, Spec=none cited, `65DF80`, PENDING
  - Falsified if: bytes are read as an instruction other than the one a disassembler reads there
- `Broiler.VM.Emitter.X86.X64Reader.Reader.One(byte, ref X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/X64Reader.cs` - Security=High, Spec=none cited, `8E68DD`, PENDING
  - Falsified if: an opcode or a prefix the emitter does not write is read as one it does
- `Broiler.VM.Emitter.X86.X64Reader.Reader.Two(ref X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/X64Reader.cs` - Security=High, Spec=none cited, `429115`, PENDING
  - Falsified if: an opcode or a prefix the emitter does not write is read as one it does
- `Broiler.VM.Emitter.X86.X64Reader.Reader.Vector(byte, ref X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/X64Reader.cs` - Security=High, Spec=none cited, `908CFF`, PENDING
  - Falsified if: an opcode or a prefix the emitter does not write is read as one it does
- `Broiler.VM.Emitter.X86.X64Reader.Reader.Operands(ref X64Instruction)` in `src/Broiler.VM.Emitter.X86/Arm/X64Reader.cs` - Security=High, Spec=none cited, `BBE558`, PENDING
  - Falsified if: a register, a base, an index or an offset is read otherwise than the processor reads it
- `Broiler.VM.Emitter.X86.UbcMachineForm.Emit(UbcVerifiedProgram)` in `src/Broiler.VM.Emitter.X86/UbcMachineForm.cs` - Security=High, Spec=none cited, `2FF2A6`, PENDING
  - Falsified if: the emission differs between two calls over one program and form, or names another form than it was written in
- `Broiler.VM.Emitter.X86.UbcMachineForm.TryCompile(UbcFamilyRegistration, VmFeatureManifestId, ReadOnlySpan<byte>, out byte[], out string)` in `src/Broiler.VM.Emitter.X86/UbcMachineForm.cs` - Security=High, Spec=none cited, `06D200`, PENDING
  - Falsified if: it answers true for an artifact the family's verifier refuses, or the bytecode it writes back is not the bytecode it was given
- `Broiler.VM.Emitter.X86.UbcMachineForm.TryDefer(ReadOnlySpan<byte>, out byte[], out string)` in `src/Broiler.VM.Emitter.X86/UbcMachineForm.cs` - Security=High, Spec=none cited, `CF846B`, PENDING
  - Falsified if: it answers an artifact whose bytecode is not the bytecode it was given, or one that a verifier runs code it did not write for
- `Broiler.VM.Emitter.X86.UbcMachineForm.Write(UbcVerifiedProgram, ulong, Predicate<ulong>?, out string?)` in `src/Broiler.VM.Emitter.X86/UbcMachineForm.cs` - Security=High, Spec=none cited, `68E7B6`, PENDING
  - Falsified if: two programs that are the same get other bytes
- `Broiler.VM.Emitter.X86.UbcMachineForm.Same(UbcVerifiedProgram, X86Code, UbcEmission)` in `src/Broiler.VM.Emitter.X86/UbcMachineForm.cs` - Security=Critical, Spec=none cited, `6105B7`, PENDING
  - Falsified if: an emission is admitted that differs from the code in a byte, a symbol or a field
- `Broiler.VM.Emitter.X86.UbcX86Emitter` in `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` - Security=Critical, Spec=none cited, `BC7E0A`, PENDING
  - Falsified if: code of one convention is executed under the other
- `Broiler.VM.Emitter.X86.UbcX86Emitter.HostForm` in `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` - Security=High, Spec=none cited, `C654BC`, PENDING
  - Falsified if: it names a form of another architecture or convention than this process's
- `Broiler.VM.Emitter.X86.UbcX86Emitter.Code(string, UbcCodeMapper)` in `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` - Security=Critical, Spec=none cited, `782516`, PENDING
  - Falsified if: it joins one form's verifier to another convention's runner
- `Broiler.VM.Emitter.X86.UbcX86Emitter.X86Form.Runs` in `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` - Security=High, Spec=none cited, `F64CED`, PENDING
  - Falsified if: it answers yes in a process of another architecture or convention
- `Broiler.VM.Emitter.X86.UbcX86Emitter.X86Form.Write(UbcPattern)` in `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` - Security=High, Spec=none cited, `E0BDFE`, PENDING
  - Falsified if: the bytes written depend on the bound or on what pays
- `Broiler.VM.Emitter.X86.UbcX86Verifier` in `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` - Security=Critical, Spec=none cited, `948E10`, PENDING
  - Falsified if: a section that differs in any byte, symbol or header field from the emitter's is admitted
- `Broiler.VM.Emitter.X86.UbcX86Verifier.TryAdmit(UbcVerifiedProgram, UbcEmission, IVmMeter, out object?, out VmBudgetDimension?)` in `src/Broiler.VM.Emitter.X86/UbcX86Emitter.cs` - Security=Critical, Spec=none cited, `96F2C3`, PENDING
  - Falsified if: it admits an emission one byte of which this assembly would not have written for the program
- `Broiler.VM.Emitter.X86.UbcX86Pattern.Look(ReadOnlySpan<char>, int, bool, Span<int>, ulong, UbcPatternRoom)` in `src/Broiler.VM.Emitter.X86/UbcX86Pattern.cs` - Security=High, Spec=none cited, `2D4B1E`, PENDING
  - Falsified if: a text or a stack moves while the code runs, or an exception crosses it
- `Broiler.VM.Emitter.X86.UbcX86Pattern.Stacks(ref X86PatternContext, UbcPatternRoom)` in `src/Broiler.VM.Emitter.X86/UbcX86Pattern.cs` - Security=High, Spec=none cited, `58CDFC`, PENDING
  - Falsified if: the top of a stack is not as far from its bottom as it was
- `Broiler.VM.Emitter.X86.UbcX86Pattern.Pay(ref X86PatternContext, UbcPatternRoom, ref bool)` in `src/Broiler.VM.Emitter.X86/UbcX86Pattern.cs` - Security=High, Spec=none cited, `FEC1C6`, PENDING
  - Falsified if: a look is charged other sums, or at other points, than the library's own machine charges
- `Broiler.VM.Emitter.X86.UbcX86Pattern.Routine(ref X86PatternContext, UbcPatternRoom, ReadOnlySpan<char>, ref bool)` in `src/Broiler.VM.Emitter.X86/UbcX86Pattern.cs` - Security=High, Spec=none cited, `FBDDEF`, PENDING
  - Falsified if: a step that is done here answers otherwise than the contract says of it
- `Broiler.VM.Emitter.X86.UbcMappedCode` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `B5F0D0`, PENDING
  - Falsified if: the memory is writable while it is executable, or is released while this is reachable and in use
- `Broiler.VM.Emitter.X86.UbcMappedCode.Address` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `1B64CC`, PENDING
  - Falsified if: it is read after the memory was released
- `Broiler.VM.Emitter.X86.UbcCodeMapper` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `C33B85`, PENDING
  - Falsified if: it answers memory whose bytes are not the ones it was given
- `Broiler.VM.Emitter.X86.UbcX86Program` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `A23866`, PENDING
  - Falsified if: a program's pages hold other bytes than the emission its verifier admitted
- `Broiler.VM.Emitter.X86.UbcX86Program.mapped` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `B67D12`, PENDING
  - Falsified if: it holds a mapping of bytes other than this program's
- `Broiler.VM.Emitter.X86.UbcX86Program.Map(UbcCodeMapper)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `DA199B`, PENDING
  - Falsified if: the bytes are mapped twice for one program, or a page other than an executable copy of them is answered
- `Broiler.VM.Emitter.X86.UbcX86Program.Entry(int, int)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `311C96`, PENDING
  - Falsified if: it answers an address that is not the first byte of an instruction the emitter marked as an entry
- `Broiler.VM.Emitter.X86.UbcX86Program.Front(int)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `14BD60`, PENDING
  - Falsified if: an address is answered while the code is not mapped
- `Broiler.VM.Emitter.X86.UbcX86Context` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `50239C`, PENDING
  - Falsified if: a field is, or holds, a managed reference, or lies where the layout names another
- `Broiler.VM.Emitter.X86.UbcX86Runner` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `7376B0`, PENDING
  - Falsified if: emitted code is entered for a program another verifier admitted, or an exception unwinds through an emitted frame
- `Broiler.VM.Emitter.X86.UbcX86Runner.current` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `1CE1C5`, PENDING
  - Falsified if: it names a run other than the innermost one on this thread while emitted code is entered
- `Broiler.VM.Emitter.X86.UbcX86Runner.Prepare(UbcVerifiedProgram)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `FA1537`, PENDING
  - Falsified if: it answers true for code of the other convention, or without an armed mapping of it
- `Broiler.VM.Emitter.X86.UbcX86Runner.CellAddress(UbcVerifiedProgram, int, int)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `7BFE69`, PENDING
  - Falsified if: it answers an address in another program's code, or of a step nothing may arrive at
- `Broiler.VM.Emitter.X86.UbcX86Runner.RunCells(long[], nint)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `287BE8`, PENDING
  - Falsified if: the context is not pinned while emitted code reads it
- `Broiler.VM.Emitter.X86.UbcX86Runner.Write(UbcPattern)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `EF8174`, PENDING
  - Falsified if: code is written or mapped for a form this process does not run
- `Broiler.VM.Emitter.X86.UbcX86Runner.Run(UbcMachine)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `BDDABA`, PENDING
  - Falsified if: emitted code is entered with a context, a frame or an address that is not of the operation on top, or an exception crosses an emitted frame
- `Broiler.VM.Emitter.X86.UbcX86Runner.Settle(int, long)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `CE5AFE`, PENDING
  - Falsified if: an exception leaves it, or emitted code goes on after the operation ended
- `Broiler.VM.Emitter.X86.UbcX86Runner.Call(int, long, int)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `CD02C9`, PENDING
  - Falsified if: an exception leaves it, or emitted code goes on after the operation ended
- `Broiler.VM.Emitter.X86.UbcX86Runner.Return(int, long)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `B00A5A`, PENDING
  - Falsified if: an exception leaves it, or emitted code goes on after the operation ended
- `Broiler.VM.Emitter.X86.UbcX86Runner.Trap(int, long, int)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `E229B8`, PENDING
  - Falsified if: an exception leaves it, or emitted code goes on after the operation ended
- `Broiler.VM.Emitter.X86.UbcX86Runner.Routine(int, long)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `C6FB0D`, PENDING
  - Falsified if: an exception leaves it, or emitted code goes on after the operation ended
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `F1B546`, PENDING
  - Falsified if: an entry point reaches the pass of another thread or of a run that is not the innermost
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass.Stand()` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `01E511`, PENDING
  - Falsified if: the machine is told of a frame emitted code did not leave on top
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass.Settle(long, long)` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `4A129F`, PENDING
  - Falsified if: a refused charge lets emitted code go on
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass.GoOn()` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=High, Spec=none cited, `17EA0A`, PENDING
  - Falsified if: emitted code goes on with a limit or a region from before the routine
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass.Locate()` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `8B0395`, PENDING
  - Falsified if: an address is answered while the context holds a plane, frames or a region the machine has replaced
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass.Frames()` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `BFB2C7`, PENDING
  - Falsified if: the array may move while the address is in use
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass.FrameLimit()` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `697E91`, PENDING
  - Falsified if: emitted code may push a frame past the array, or one that is not paid for
- `Broiler.VM.Emitter.X86.UbcX86Runner.Pass.Regions()` in `src/Broiler.VM.Emitter.X86/UbcX86Runner.cs` - Security=Critical, Spec=none cited, `9EA4FA`, PENDING
  - Falsified if: the context holds a region the family has replaced, or a count that is not the array's own
- `Broiler.VM.Emitter.X86.X86Assembler` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=Critical, Spec=none cited, `582041`, PENDING
  - Falsified if: a displacement is filled in with the way to any place but its label, or bytes are handed out with one that is not
- `Broiler.VM.Emitter.X86.X86Assembler.Grow(int)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `755CFD`, PENDING
  - Falsified if: memory is taken that was not paid for, or a byte that was never written leaves this class
- `Broiler.VM.Emitter.X86.X86Assembler.Next(int)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `4C42E0`, PENDING
  - Falsified if: two instructions are given the same bytes while the room is not refused
- `Broiler.VM.Emitter.X86.X86Assembler.Release(int)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `A8F785`, PENDING
  - Falsified if: a jump or a distance to a label let go of is still to be filled in
- `Broiler.VM.Emitter.X86.X86Assembler.Settle()` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `66ECB5`, PENDING
  - Falsified if: a distance filled in is not the one between its two labels
- `Broiler.VM.Emitter.X86.X86Assembler.Slot(int, int, params ReadOnlySpan<byte>)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `C23EE3`, PENDING
  - Falsified if: the operand it encodes is not the eight bytes of that slot of the frame
- `Broiler.VM.Emitter.X86.X86Assembler.Context(int, int, params ReadOnlySpan<byte>)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `7335E6`, PENDING
  - Falsified if: the bytes address another offset from r12 than the one given
- `Broiler.VM.Emitter.X86.X86Assembler.Memory(int, int, int, params ReadOnlySpan<byte>)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `5C52AE`, PENDING
  - Falsified if: the bytes address another register or displacement than the ones given
- `Broiler.VM.Emitter.X86.X86Assembler.Displaced(int, int)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `7DF236`, PENDING
  - Falsified if: the displacement encoded is another than the one given
- `Broiler.VM.Emitter.X86.X86Assembler.Distance(int, int)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `629584`, PENDING
  - Falsified if: the four bytes are not the distance between the two labels
- `Broiler.VM.Emitter.X86.X86Assembler.Offset(int)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `3F8BED`, PENDING
  - Falsified if: the four bytes are not the label's offset from the first byte of the code
- `Broiler.VM.Emitter.X86.X86Assembler.Relative(int)` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=High, Spec=none cited, `A60ABB`, PENDING
  - Falsified if: the four bytes are not the distance from their own end to the label
- `Broiler.VM.Emitter.X86.X86Assembler.Finish()` in `src/Broiler.VM.Emitter.X86/X86Assembler.cs` - Security=Critical, Spec=none cited, `B4484E`, PENDING
  - Falsified if: it answers bytes in which some branch does not reach its label
- `Broiler.VM.Emitter.X86.X86CellEmitter.Act(UbcCellStep, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=Critical, Spec=none cited, `9DEEB4`, PENDING
  - Falsified if: another function than the callee is acted for, or the answer, the charge or what is left behind differs from the routine's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Argument(int, in UbcCellPlace, bool, int)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `65C870`, PENDING
  - Falsified if: the register holds the bits of a value that is no number
- `Broiler.VM.Emitter.X86.X86CellEmitter.Address(in UbcCellPlace, int)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `3666FB`, PENDING
  - Falsified if: rax is the address of another cell than the place
- `Broiler.VM.Emitter.X86.X86CellEmitter.Copied(in UbcCellPlace, bool)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `048BB5`, PENDING
  - Falsified if: xmm0 holds another value than the place, or half of one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Common(ulong, bool[])` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `E81BB8`, PENDING
  - Falsified if: the common code is longer
- `Broiler.VM.Emitter.X86.X86CellEmitter.Common()` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `ADA74F`, PENDING
  - Falsified if: a unit calls a part that is not there
- `Broiler.VM.Emitter.X86.X86CellEmitter.Whole(UbcCellAct)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `48A20B`, PENDING
  - Falsified if: the answer is another number than the family's, or has another sign where it is zero
- `Broiler.VM.Emitter.X86.X86CellEmitter.Between(bool)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `E6FC2F`, PENDING
  - Falsified if: the answer is not the one of the two the family gives, a zero's sign included
- `Broiler.VM.Emitter.X86.X86CellEmitter.Counted(int)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=High, Spec=none cited, `19D2C4`, PENDING
  - Falsified if: edx is another number than the one in xmm0
- `Broiler.VM.Emitter.X86.X86CellEmitter.UnitIn(int)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=Critical, Spec=none cited, `8C21E0`, PENDING
  - Falsified if: memory that is not the text's is read, or another text's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Text(int)` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=Critical, Spec=none cited, `137B66`, PENDING
  - Falsified if: a cell is read that is none of the table's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Pushing()` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=Critical, Spec=none cited, `D8BD36`, PENDING
  - Falsified if: an element is written where there is no room, or where something the block inherits from may have it
- `Broiler.VM.Emitter.X86.X86CellEmitter.Popping()` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=Critical, Spec=none cited, `E9F086`, PENDING
  - Falsified if: an element is taken from a block that keeps it, or a hole is the answer
- `Broiler.VM.Emitter.X86.X86CellEmitter.Matching()` in `src/Broiler.VM.Emitter.X86/X86CellActs.cs` - Security=Critical, Spec=none cited, `81B8FF`, PENDING
  - Falsified if: two texts are taken for the same that are not, or the other way round, or the comparison costs what the family's does not
- `Broiler.VM.Emitter.X86.X86CellEmitter` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=Critical, Spec=none cited, `7FDF79`, PENDING
  - Falsified if: a cell's reference is read or written, a cell is taken for a number without its tag having said so on every path, or a routine is told less fuel than has run up
- `Broiler.VM.Emitter.X86.X86CellEmitter.Write(UbcCellUnit)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `7A4D3A`, PENDING
  - Falsified if: a step something may arrive at relies on what the step before it left
- `Broiler.VM.Emitter.X86.X86CellEmitter.Step(in UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `22FBFD`, PENDING
  - Falsified if: a step does something other than its kind says
- `Broiler.VM.Emitter.X86.X86CellEmitter.Guard(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `E2DE67`, PENDING
  - Falsified if: the step goes on with a cell of the tag it guards against
- `Broiler.VM.Emitter.X86.X86CellEmitter.Leaves(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `0E968C`, PENDING
  - Falsified if: a frame the routine entered does not come back to where its answer is taken
- `Broiler.VM.Emitter.X86.X86CellEmitter.Write(in Later)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `FA6345`, PENDING
  - Falsified if: a record is written as another kind than it was put off as, or with its labels exchanged
- `Broiler.VM.Emitter.X86.X86CellEmitter.Sames(in UbcCellStep, int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `92CB1C`, PENDING
  - Falsified if: two cells go the way of what is the same though the family's routine would find them different, or the other way round
- `Broiler.VM.Emitter.X86.X86CellEmitter.SameValues(in UbcCellStep, int, int, int, bool)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `14B35F`, PENDING
  - Falsified if: a truth value is written that the family's routine would not have answered
- `Broiler.VM.Emitter.X86.X86CellEmitter.Jumps(in UbcCellStep, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `BF07BC`, PENDING
  - Falsified if: a jump whose operands are not numbers goes on without its routine, or another way than it answers
- `Broiler.VM.Emitter.X86.X86CellEmitter.Holdings(in UbcCellStep, int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `A48885`, PENDING
  - Falsified if: a value goes another way than the family's routine would have answered
- `Broiler.VM.Emitter.X86.X86CellEmitter.Count(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `BDB8E2`, PENDING
  - Falsified if: another number than the one given is added, taken off or compared
- `Broiler.VM.Emitter.X86.X86CellEmitter.CountQuietly(int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `7F4128`, PENDING
  - Falsified if: the flags change, or another number is added
- `Broiler.VM.Emitter.X86.X86CellEmitter.Test()` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `6CE4EE`, PENDING
  - Falsified if: a loop goes round without its fuel being tested
- `Broiler.VM.Emitter.X86.X86CellEmitter.Call(in UbcCellStep, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=Critical, Spec=none cited, `12711D`, PENDING
  - Falsified if: a register the convention does not keep is live across the call
- `Broiler.VM.Emitter.X86.X86CellEmitter.Arguments(in UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `7899E3`, PENDING
  - Falsified if: a routine is told of another instruction, other operands or other fuel
- `Broiler.VM.Emitter.X86.X86CellEmitter.CallHere(in UbcCellStep, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=Critical, Spec=none cited, `50FC66`, PENDING
  - Falsified if: a register the convention does not keep is live across the call, or an answer goes another way than it would through the shared code
- `Broiler.VM.Emitter.X86.X86CellEmitter.Returns(int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `83470E`, PENDING
  - Falsified if: a routine is told another address than the one its frame's answer is taken at
- `Broiler.VM.Emitter.X86.X86CellEmitter.Throughs()` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=Critical, Spec=none cited, `A4B85F`, PENDING
  - Falsified if: a return in it answers no call, a routine finds the stack unaligned or without the room its convention gives it, or the count is not empty after it
- `Broiler.VM.Emitter.X86.X86CellEmitter.Answered(in UbcCellStep, int[])` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `EAED1F`, PENDING
  - Falsified if: an answer that is an address or zero falls through
- `Broiler.VM.Emitter.X86.X86CellEmitter.Beside(UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `0F76EE`, PENDING
  - Falsified if: the fuel the routine was told is counted again
- `Broiler.VM.Emitter.X86.X86CellEmitter.Routine(in UbcCellStep, int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `831F62`, PENDING
  - Falsified if: a step whose operands are not numbers goes on without its routine, or its fuel is counted twice or not at all
- `Broiler.VM.Emitter.X86.X86CellEmitter.Goes(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `B63779`, PENDING
  - Falsified if: what is counted behind the label is counted twice
- `Broiler.VM.Emitter.X86.X86CellEmitter.ByTag(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `785D4E`, PENDING
  - Falsified if: a cell is read that is not the one behind the texts of one unit that the tag names, or an empty one is an answer
- `Broiler.VM.Emitter.X86.X86CellEmitter.At(int, int, int, params System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=Critical, Spec=none cited, `7E55CA`, PENDING
  - Falsified if: the field is the reference's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Asks(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `A8AC73`, PENDING
  - Falsified if: a cell whose tag was not asked is taken for a number
- `Broiler.VM.Emitter.X86.X86CellEmitter.Copy(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `38490D`, PENDING
  - Falsified if: a value whose tag says it is a reference is copied without the routine
- `Broiler.VM.Emitter.X86.X86CellEmitter.Compute(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `35AFD1`, PENDING
  - Falsified if: an answer differs from the routine's for the same two numbers
- `Broiler.VM.Emitter.X86.X86CellEmitter.Remainder(UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `B7720E`, PENDING
  - Falsified if: the answer of two whole numbers above zero is not their remainder
- `Broiler.VM.Emitter.X86.X86CellEmitter.Compare(UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `956822`, PENDING
  - Falsified if: a comparison with a NaN is true, or goes the way of a true one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Same(UbcCellStep, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `148A51`, PENDING
  - Falsified if: two values are taken for the same that are not, or the other way round
- `Broiler.VM.Emitter.X86.X86CellEmitter.SameValue(UbcCellStep, int, int, bool)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `436FA7`, PENDING
  - Falsified if: as above, or the truth is written the wrong way round
- `Broiler.VM.Emitter.X86.X86CellEmitter.Alike(in UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `7D500D`, PENDING
  - Falsified if: the flags say anything of two other values
- `Broiler.VM.Emitter.X86.X86CellEmitter.None(UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `F94329`, PENDING
  - Falsified if: another value than the two that are none is taken for one
- `Broiler.VM.Emitter.X86.X86CellEmitter.BesideJump(UbcCellStep, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `7E9EEC`, PENDING
  - Falsified if: the routine's answer goes the way of the other one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Truth(UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `5147EA`, PENDING
  - Falsified if: a NaN, a zero or an absent value is true
- `Broiler.VM.Emitter.X86.X86CellEmitter.Holds(int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellEmitter.cs` - Security=High, Spec=none cited, `90DFA3`, PENDING
  - Falsified if: a value that is neither a block nor a text with a unit is taken for true
- `Broiler.VM.Emitter.X86.X86CellEmitter` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `7FDF79`, PENDING
  - Falsified if: a cell is read or written that is not the one the family's routine would, or a block that was given back is
- `Broiler.VM.Emitter.X86.X86CellEmitter.Laid(in UbcCellPlace, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `95A049`, PENDING
  - Falsified if: rax is the address of a block of another kind, or one that was given back
- `Broiler.VM.Emitter.X86.X86CellEmitter.Epoch(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `020E19`, PENDING
  - Falsified if: an older epoch passes
- `Broiler.VM.Emitter.X86.X86CellEmitter.Known(in UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `39A87A`, PENDING
  - Falsified if: rdx is anything but the offset of the field in a block of the layout compared, or the address of the cell that answers for it
- `Broiler.VM.Emitter.X86.X86CellEmitter.AtSite()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `E52988`, PENDING
  - Falsified if: rcx is not the site of the unit whose frame rbx is
- `Broiler.VM.Emitter.X86.X86CellEmitter.Second(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `A3FBE6`, PENDING
  - Falsified if: a layout the site does not name is taken for one of its two
- `Broiler.VM.Emitter.X86.X86CellEmitter.Further(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `C08BD9`, PENDING
  - Falsified if: a way of another site or layout is followed
- `Broiler.VM.Emitter.X86.X86CellEmitter.Way(int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `FF97EA`, PENDING
  - Falsified if: rcx is anywhere but at an entry of the table whose site is the one it was at
- `Broiler.VM.Emitter.X86.X86CellEmitter.Own(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `D465F0`, PENDING
  - Falsified if: rdx is not the address the way says, or the way is of another layout
- `Broiler.VM.Emitter.X86.X86CellEmitter.Finding()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `C8B7A5`, PENDING
  - Falsified if: a cell is answered that the family's routine would not have answered, or a getter's call is not paid for
- `Broiler.VM.Emitter.X86.X86CellEmitter.Placing()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `C48070`, PENDING
  - Falsified if: a block is given a layout with a field it has no room for, or an address is answered that the family's routine would not have written to
- `Broiler.VM.Emitter.X86.X86CellEmitter.Descends(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `F85BAA`, PENDING
  - Falsified if: an answer is written that the site has for another layout, another block, another domain or an epoch that is over
- `Broiler.VM.Emitter.X86.X86CellEmitter.Field(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `6339D1`, PENDING
  - Falsified if: the destination holds another field, or one of an epoch that is over
- `Broiler.VM.Emitter.X86.X86CellEmitter.SetField(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `13764A`, PENDING
  - Falsified if: a field is written that the site does not say, or one is added to a block that takes none
- `Broiler.VM.Emitter.X86.X86CellEmitter.Index(in UbcCellPlace, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `C6B0A7`, PENDING
  - Falsified if: edx is not the whole number the place holds
- `Broiler.VM.Emitter.X86.X86CellEmitter.Indexed(int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `57EF9E`, PENDING
  - Falsified if: rdx is the address of a cell that is no element
- `Broiler.VM.Emitter.X86.X86CellEmitter.Element(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `362328`, PENDING
  - Falsified if: the destination holds another element, or a hole
- `Broiler.VM.Emitter.X86.X86CellEmitter.SetElement(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `B8009B`, PENDING
  - Falsified if: an element is written that is not there, or one is added where something the block inherits from may have it
- `Broiler.VM.Emitter.X86.X86CellEmitter.Behind(in UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `6FFB05`, PENDING
  - Falsified if: a block gets an element it has no room for, or one where something it inherits from may have it
- `Broiler.VM.Emitter.X86.X86CellEmitter.Raw(int)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `8B32F2`, PENDING
  - Falsified if: an index past the last element passes
- `Broiler.VM.Emitter.X86.X86CellEmitter.Reading()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `2613E1`, PENDING
  - Falsified if: xmm0 holds another number than the family's routine would answer
- `Broiler.VM.Emitter.X86.X86CellEmitter.Noting()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `11AB62`, PENDING
  - Falsified if: it answers with a note about another value, of an epoch that is over or of another domain, or with another text's length
- `Broiler.VM.Emitter.X86.X86CellEmitter.Writing()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `D61D9E`, PENDING
  - Falsified if: the element holds other bytes than the family's routine would write
- `Broiler.VM.Emitter.X86.X86CellEmitter.Making()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `1F5AA2`, PENDING
  - Falsified if: a field of the block is not empty, or the block stays on the list
- `Broiler.VM.Emitter.X86.X86CellEmitter.Named(byte)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `501390`, PENDING
  - Falsified if: xmm0 is another reference, or has another tag
- `Broiler.VM.Emitter.X86.X86CellEmitter.Make(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `1DDEFB`, PENDING
  - Falsified if: the destination names a block somebody else has, or one that is not empty
- `Broiler.VM.Emitter.X86.X86CellEmitter.MakingPlain()` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=High, Spec=none cited, `13B8D3`, PENDING
  - Falsified if: a block is made by a site of another domain or of an epoch that is over
- `Broiler.VM.Emitter.X86.X86CellEmitter.MakeListed(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `2A7906`, PENDING
  - Falsified if: the block says it has more elements than were written, or space it has not
- `Broiler.VM.Emitter.X86.X86CellEmitter.MakingEntered(bool)` in `src/Broiler.VM.Emitter.X86/X86CellFields.cs` - Security=Critical, Spec=none cited, `3F1F07`, PENDING
  - Falsified if: the block is entered through another row, record, domain or receiver than the family's routine would give it
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stubs(IUbcCellSource)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `79E110`, PENDING
  - Falsified if: a stub goes on with another frame than the context names
- `Broiler.VM.Emitter.X86.X86CellEmitter.Whole(int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `E47EAB`, PENDING
  - Falsified if: the routine is not told what has run up, or where the frame is
- `Broiler.VM.Emitter.X86.X86CellEmitter.Deref(int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `67C4D5`, PENDING
  - Falsified if: code goes on with the block after a generation that differs from the reference's, or with a reference that is zero
- `Broiler.VM.Emitter.X86.X86CellEmitter.Record(in UbcCellStep, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `7D8030`, PENDING
  - Falsified if: a slot past the record's count is read or written
- `Broiler.VM.Emitter.X86.X86CellEmitter.Slot(in UbcCellStep, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `325686`, PENDING
  - Falsified if: a slot past the record's count is read or written
- `Broiler.VM.Emitter.X86.X86CellEmitter.Reach(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `DFE7DD`, PENDING
  - Falsified if: an empty slot is answered as a value
- `Broiler.VM.Emitter.X86.X86CellEmitter.Put(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `48C030`, PENDING
  - Falsified if: a slot is written that the step says must have a value and has none
- `Broiler.VM.Emitter.X86.X86CellEmitter.Allocate(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `60D8AE`, PENDING
  - Falsified if: a block stays on its list after it is given out, or is given out twice
- `Broiler.VM.Emitter.X86.X86CellEmitter.Refer()` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `DDCE03`, PENDING
  - Falsified if: the reference does not name the block in r11
- `Broiler.VM.Emitter.X86.X86CellEmitter.Enter(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `BCEAED`, PENDING
  - Falsified if: a frame is entered with a cell the unit's front does not empty, past the stack's limit or the depth given, or in another domain than the block's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Forwards(UbcCellStep, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `16E126`, PENDING
  - Falsified if: another function than the callee's receiver is entered, or with another receiver, argument, charge or depth than the family's function calls it with
- `Broiler.VM.Emitter.X86.X86CellEmitter.Calls(in UbcCellStep, UbcCellAct, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `646AEC`, PENDING
  - Falsified if: it goes on where the callee is another function
- `Broiler.VM.Emitter.X86.X86CellEmitter.HandOn(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `E46733`, PENDING
  - Falsified if: the unit is entered with other arguments than the frame was passed, or after the unit has been given something else for them
- `Broiler.VM.Emitter.X86.X86CellEmitter.Through(in UbcCellStep, bool, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=Critical, Spec=none cited, `5DA56B`, PENDING
  - Falsified if: a frame is entered past the stack's limit or the depth given, in another domain than the block's, or with a cell that is no argument
- `Broiler.VM.Emitter.X86.X86CellEmitter.Entered(in UbcCellStep, int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `E6E374`, PENDING
  - Falsified if: a call the routine makes is one level deeper or less deep than it was
- `Broiler.VM.Emitter.X86.X86CellEmitter.Entering(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `B30001`, PENDING
  - Falsified if: a frame begins with a word of the frame that was there before it, or the caller is not given back when it is left
- `Broiler.VM.Emitter.X86.X86CellEmitter.Whole(in UbcCellPlace)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `4645DD`, PENDING
  - Falsified if: xmm0 holds another value than the place, or half of one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Leave(in UbcCellPlace)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `D7348A`, PENDING
  - Falsified if: a frame returns to another frame's address, or a constructor's answer that is no object is taken
- `Broiler.VM.Emitter.X86.X86CellEmitter.Write(UbcCellFront)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `2DDA48`, PENDING
  - Falsified if: a routine that may collect is called while a cell of the frame was never written
- `Broiler.VM.Emitter.X86.X86CellEmitter.Keep(UbcCellFront)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `EB9E5C`, PENDING
  - Falsified if: a cell the unit keeps an argument in is left as it was found, or an argument past them is lost
- `Broiler.VM.Emitter.X86.X86CellEmitter.HowMany(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `3A7CD8`, PENDING
  - Falsified if: the number is written after the unit has been given something else for its arguments
- `Broiler.VM.Emitter.X86.X86CellEmitter.Argument(UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=Critical, Spec=none cited, `1A4F38`, PENDING
  - Falsified if: a cell is read that is none of those the unit keeps, or that nothing was passed for
- `Broiler.VM.Emitter.X86.X86CellEmitter.Empty(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellFrames.cs` - Security=High, Spec=none cited, `AD6104`, PENDING
  - Falsified if: a cell between the two is left as it was found
- `Broiler.VM.Emitter.X86.X86CellEmitter` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `7FDF79`, PENDING
  - Falsified if: a stretch leaves another value in a cell, goes another way or costs other fuel than its steps written one by one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `475706`, PENDING
  - Falsified if: a register is taken for a cell's value that the cell does not have, or a way out leaves a cell another step reads unwritten
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.End(ReadOnlySpan<UbcCellStep>, ReadOnlySpan<bool>, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `70F237`, PENDING
  - Falsified if: something may arrive at a step within it, or its fuel has to be tested before its end
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Writes(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `6EB490`, PENDING
  - Falsified if: a step writes another cell
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Reads(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `468CCB`, PENDING
  - Falsified if: a step reads another cell
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Write(int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `001339`, PENDING
  - Falsified if: the two copies come together with other fuel uncounted, or with an operand that waits in one of them alone
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Ordinary(int, int, int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `2D01BF`, PENDING
  - Falsified if: a step relies on one before it, or is told other fuel than has run up when the quick copy leaves there
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Waits(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `427A9B`, PENDING
  - Falsified if: an operand is left out that is read behind the stretch
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Lasts(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `3426B7`, PENDING
  - Falsified if: a register is given up that alone has a value somebody reads
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Take(bool)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `520E2C`, PENDING
  - Falsified if: what the register alone had of a cell is lost, or the step still needs it
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Release(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `D851B3`, PENDING
  - Falsified if: what the register alone had of a cell is lost
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.New(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `1FF8CE`, PENDING
  - Falsified if: a register is still taken to have the cell's value
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Define(int, int, int, Sort, bool, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `830A9A`, PENDING
  - Falsified if: the cell's memory is left with another number and nobody knows
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Down(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `6B1DF7`, PENDING
  - Falsified if: the memory has another number afterwards, or another tag than a number's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Down(int, int, int, bool, bool)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `D21197`, PENDING
  - Falsified if: another number than the register's is written
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Leave()` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `FDABC5`, PENDING
  - Falsified if: the other copy reads a cell whose number is in a register alone
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Back(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `7DCC66`, PENDING
  - Falsified if: a register is taken for something on both ways that was put there on one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Still(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `434A7F`, PENDING
  - Falsified if: a register has been given to somebody since and it says nothing
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Out(int, ulong)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `CD312A`, PENDING
  - Falsified if: an operand that is needed there and is in a register alone is not written, or another number is
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Ask(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `086C7C`, PENDING
  - Falsified if: a cell is taken for a number that is none
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Number(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `005F07`, PENDING
  - Falsified if: the register has another number than the cell
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Low(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `4D7BBF`, PENDING
  - Falsified if: the bits are others than the language's conversion gives
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Into(int, bool, bool)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `3F3341`, PENDING
  - Falsified if: an operand is changed that is read again
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Plain(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `4B3A6F`, PENDING
  - Falsified if: the cell holds another value than the step's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Anything(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `6AE353`, PENDING
  - Falsified if: anything is still known of the cell
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Copy(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `48212B`, PENDING
  - Falsified if: the destination holds another value than the cell
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Keep(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `1A3E78`, PENDING
  - Falsified if: the destination holds another number than the cell
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Compute(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `2938EB`, PENDING
  - Falsified if: an answer differs from the ordinary step's for the same numbers
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Arithmetic(in UbcCellStep, byte)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `93E887`, PENDING
  - Falsified if: the answer is another than the operation's for the two numbers in their order
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Integral(int, ulong, bool, out int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `894ADD`, PENDING
  - Falsified if: it says so of a number that is not, or of a zero whose sign shows
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Sum(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `483A51`, PENDING
  - Falsified if: the answer is not the exact sum, or a zero of another sign
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Bits(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `969B2C`, PENDING
  - Falsified if: the answer is another than the language's for the lowest bits of the two
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Remainder(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `485BFE`, PENDING
  - Falsified if: the answer of two whole numbers, the first not below zero and the second above it, is not their remainder
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Above(int, int, ulong, bool)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `784E14`, PENDING
  - Falsified if: the register has another number than the operand, or one below zero, or a zero that has a sign or will not do
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Compare(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `D61214`, PENDING
  - Falsified if: a comparison with a NaN is true, or goes the way of a true one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Test(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `DF4C43`, PENDING
  - Falsified if: a NaN or a zero is true
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Reach(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `139817`, PENDING
  - Falsified if: an empty slot is answered as a value, or the destination holds another value than the slot
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Record(int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `A0141D`, PENDING
  - Falsified if: the register has the address of another record, or of one that was given back
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Block(in UbcCellPlace, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `C5F872`, PENDING
  - Falsified if: the register has the address of a block of another kind, or one that was given back
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Index(in UbcCellPlace)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `4A6122`, PENDING
  - Falsified if: edx is not the whole number the place holds, or one that is below zero passes for an index
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Listed(int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `CAE851`, PENDING
  - Falsified if: rdx is the address of a cell that is no element of the block
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Element(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `A9ECE3`, PENDING
  - Falsified if: the destination holds another element, or a hole
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Held(int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `CAD64F`, PENDING
  - Falsified if: the least number there is passes
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.SetElement(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `88B62E`, PENDING
  - Falsified if: an element is written that is not there, or with another value
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Put(in UbcCellPlace, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `99E5CA`, PENDING
  - Falsified if: another value is written, or half of one
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Sites()` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `1A7F08`, PENDING
  - Falsified if: the register has the address of another unit's
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.First(int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `D8AF0A`, PENDING
  - Falsified if: rdx is anything but the address of the field in a block of the layout compared
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Further(int, int, int, int, int, int)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=High, Spec=none cited, `F8D7CA`, PENDING
  - Falsified if: the code is told of another block, site or layout
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.Field(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `FE8CFC`, PENDING
  - Falsified if: the destination holds another field, or one of an epoch that is over
- `Broiler.VM.Emitter.X86.X86CellEmitter.Stretch.SetField(in UbcCellStep)` in `src/Broiler.VM.Emitter.X86/X86CellStretches.cs` - Security=Critical, Spec=none cited, `A1EF10`, PENDING
  - Falsified if: a field is written that the site does not say, or with another value
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Emit(UbcPattern, bool, X86Marks?)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `ABD7BD`, PENDING
  - Falsified if: two patterns that are the same get other bytes under one convention
- `Broiler.VM.Emitter.X86.X86PatternEmitter.All(bool)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `C504CE`, PENDING
  - Falsified if: a step's code stands anywhere but where a jump to the step goes
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Enter(bool)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `83CA12`, PENDING
  - Falsified if: a register the caller keeps is changed when the code comes back, or a frame of its own stands between two calls
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Search()` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `B8E091`, PENDING
  - Falsified if: a start is passed over that the first test holds at, or one is charged for a test twice
- `Broiler.VM.Emitter.X86.X86PatternEmitter.One(int)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `99A51D`, PENDING
  - Falsified if: a step does something else than the contract says of it
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Plain(int)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `DBF13F`, PENDING
  - Falsified if: a step does something else than the contract says of it
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Run(int, int)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `A58238`, PENDING
  - Falsified if: a run gives back a character it did not take, or takes one more than it may
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Leave(int, int?)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `2FF6F7`, PENDING
  - Falsified if: a way is written where there is no room for it
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Set(int, int?)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `C63072`, PENDING
  - Falsified if: a register's write is not undone when the way it was made on fails
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Holds(UbcPatternStep, int, bool, bool)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `4902D7`, PENDING
  - Falsified if: a character passes a test it does not pass, or one is read that lies outside the text
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Plain(UbcPatternStep)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `904510`, PENDING
  - Falsified if: a step does something else than the contract says of it
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Character(bool)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `2CA903`, PENDING
  - Falsified if: half a pair is read as a character where the pattern takes pairs whole, or a pair the start splits as one
- `Broiler.VM.Emitter.X86.X86PatternEmitter.Afford(int)` in `src/Broiler.VM.Emitter.X86/X86PatternEmitter.cs` - Security=High, Spec=none cited, `145A0B`, PENDING
  - Falsified if: work is done before its charge is paid for
- `Broiler.VM.Emitter.X86.X86Code.Entries` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `D2E263`, PENDING
  - Falsified if: an offset is recorded for an instruction whose code relies on anything the instruction before it left behind
- `Broiler.VM.Emitter.X86.X86Layout` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `353290`, PENDING
  - Falsified if: an offset is another field's
- `Broiler.VM.Emitter.X86.X86UnitEmitter` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `BBAE22`, PENDING
  - Falsified if: an instruction written inline has another effect on the frame than the loop gives it, or an address outside the frame's own slots is written
- `Broiler.VM.Emitter.X86.X86UnitEmitter.pending` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `0346FA`, PENDING
  - Falsified if: it differs from the cost of the instructions written since the last addition to r13
- `Broiler.VM.Emitter.X86.X86UnitEmitter.raxSlot` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `D40012`, PENDING
  - Falsified if: it names a slot whose bits rax does not hold
- `Broiler.VM.Emitter.X86.X86UnitEmitter.xmmSlot` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `692AA2`, PENDING
  - Falsified if: it names a slot whose binary64 xmm0 does not hold
- `Broiler.VM.Emitter.X86.X86UnitEmitter.X86UnitEmitter(bool, X86Marks?)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `EE9134`, PENDING
  - Falsified if: the registers it is told to use are not those of the convention its form is named for
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Described()` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `0D7D30`, PENDING
  - Falsified if: a frame of the code is unwound to anywhere but its caller
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Emit(UbcVerifiedProgram, bool, int, ulong, Predicate<ulong>?, X86Marks?)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `05C61F`, PENDING
  - Falsified if: two calls over one program answer different bytes
- `Broiler.VM.Emitter.X86.X86UnitEmitter.End()` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `B1E4BD`, PENDING
  - Falsified if: a row names another unit's prologue or class
- `Broiler.VM.Emitter.X86.X86UnitEmitter.OnlyWords(UbcUnitCode)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `7F411C`, PENDING
  - Falsified if: a unit with a value slot is one
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Unit(UbcVerifiedProgram, UbcUnitCode, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `E12E49`, PENDING
  - Falsified if: an instruction control can reach has no code, or code reads a word above the height the walk proved
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Written(UbcUnitCode, UbcCellUnit?)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `C09C53`, PENDING
  - Falsified if: an instruction before the one that hands over is not written, or one after it is
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Unwritable(UbcVerifiedProgram)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `7F801D`, PENDING
  - Falsified if: a program is written of which some instruction has no code and is no routine
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Inline(UbcVerifiedProgram, UbcUnitCode, in UbcInstruction)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `C08BC6`, PENDING
  - Falsified if: an instruction that moves a value slot is written here
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Bound(UbcVerifiedProgram)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `951D71`, PENDING
  - Falsified if: an emission is longer than it
- `Broiler.VM.Emitter.X86.X86UnitEmitter.HandOver(int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `7E198D`, PENDING
  - Falsified if: the routine runs with fuel run up that it is not told of
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Targets(UbcVerifiedProgram, UbcUnitCode)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `A1470C`, PENDING
  - Falsified if: an instruction some jump, table or region reaches is not marked
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Instruction(int, in UbcInstruction, bool[])` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `B3A03C`, PENDING
  - Falsified if: an inline form leaves other words, or takes another branch, than the loop executing the same instruction
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Entering(int, int, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `C3766E`, PENDING
  - Falsified if: the callee's frame begins below the caller's top, or its arguments are not the top slots
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Prologue(UbcUnitCode)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `734414`, PENDING
  - Falsified if: a frame is pushed whose depth is not paid for or whose words pass the plane's end
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Return(int, int, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `BE349C`, PENDING
  - Falsified if: a frame the machine pushed is popped here, or a result lands above where the call's inputs began
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Table(ImmutableArray<int>, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `326867`, PENDING
  - Falsified if: a selector past the last target reads past the table
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Stated(int, in UbcInstruction, UbcInstructionRow, UbcInline, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `43F82C`, PENDING
  - Falsified if: an element past the region's end is read or written, or a unit is entered whose type is not the operand's
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Regions()` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `B7E414`, PENDING
  - Falsified if: a region moves and the register is not read again
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Trapping(int, int, byte, ushort)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `70F915`, PENDING
  - Falsified if: the trap leaves with another instruction's index, or without its own cost charged
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Cost(int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `C10BAC`, PENDING
  - Falsified if: the fuel run up at a point of the code is not the number of instructions executed since the last settlement
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Flush()` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `8135F8`, PENDING
  - Falsified if: the flags or registers an instruction already written relies on are lost here
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Test(int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `835D38`, PENDING
  - Falsified if: a cycle of the unit exists on which this is never executed
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Call(int, int, int, long)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `7DCEBC`, PENDING
  - Falsified if: a register the convention does not keep is live across the call
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Leave(int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `2C4A20`, PENDING
  - Falsified if: managed code is entered without the frame on top being said, or fuel handed over is counted again
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Overwritten(int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `A37ADB`, PENDING
  - Falsified if: a register is still taken to hold a slot written since
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Load(int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `CF4197`, PENDING
  - Falsified if: it reads a slot other than the one named at its frame offset
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Store(int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `C9C61A`, PENDING
  - Falsified if: it writes a slot other than the one named at its frame offset
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Move(int, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `FCF351`, PENDING
  - Falsified if: the slot moved to does not hold the word of the slot moved from, or the cached slot is taken for another
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Comparison(UbcPrimitive)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `5BA049`, PENDING
  - Falsified if: a comparison is given a condition that differs from the primitive's meaning for some operands
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Fuses(int, bool[])` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `97F1E5`, PENDING
  - Falsified if: it answers true for a jump some other instruction transfers to
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Compared(Compare, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `E3B175`, PENDING
  - Falsified if: an unordered operand makes a comparison true that the primitive table answers false
- `Broiler.VM.Emitter.X86.X86UnitEmitter.CompareAndJump(int, in UbcInstruction, Compare, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `BB20A5`, PENDING
  - Falsified if: the fused pair branches where the comparison and the jump executed apart would not
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Writes(UbcVerifiedProgram, UbcInstructionRow, UbcPrimitive)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=High, Spec=none cited, `24DAD4`, PENDING
  - Falsified if: a region is addressed whose elements are not bytes, or whose size only the family can say
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Primitive(int, in UbcInstruction, UbcInstructionRow, UbcPrimitive, int, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `D950A1`, PENDING
  - Falsified if: the word it leaves differs from UbcPrimitives.Evaluate's in any bit for some operands
- `Broiler.VM.Emitter.X86.X86UnitEmitter.Access(int, in UbcInstruction, UbcInstructionRow, UbcPrimitive, int, int)` in `src/Broiler.VM.Emitter.X86/X86UnitEmitter.cs` - Security=Critical, Spec=none cited, `EBB710`, PENDING
  - Falsified if: a byte past the region's length is read or written
- `Broiler.VM.Profile.JavaScript.Compiler.CompilationStack` in `src/Broiler.VM.Profile.JavaScript.Compiler/CompilationStack.cs` - Security=High, Spec=none cited, `2C7737`, PENDING
  - Falsified if: a compilation walks a syntax tree on the caller's stack
- `Broiler.VM.Profile.JavaScript.Compiler.CompilationStack.Run<T>(System.Func<T>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/CompilationStack.cs` - Security=High, Spec=none cited, `97F713`, PENDING
  - Falsified if: the compilation runs on the calling thread, or an exception it raised does not reach the caller
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `420490`, PENDING
  - Falsified if: a BigInt literal outside an admitting manifest, a BigInt wider than the format's ceiling, or a module specifier that is not well-formed reaches the numeric admission or the lowering unrefused, a source the wide parser admitted is refused here, or an admitted BigInt's value differs from the one the wide path gave at SJL-13.3 step 2's base
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.Walk(ProgramNode, SliceParseOptions, bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `BFCEEB`, PENDING
  - Falsified if: any statement of the program is not walked
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.Statement(Statement)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `BF9FF8`, PENDING
  - Falsified if: a statement's child that the walk visited at SJL-13.3 step 2's base is not visited, is visited in another order, or a child it did not visit there is visited
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.Function(FunctionNode)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `351A63`, PENDING
  - Falsified if: a function's parameters or body are not walked
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.Pattern(Pattern)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `A09662`, PENDING
  - Falsified if: a pattern's key, default or reference that the walk visited at SJL-13.3 step 2's base is not visited, or is visited in another order
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.Class(ClassNode)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `D0B532`, PENDING
  - Falsified if: a class's heritage, key or member function that the walk visited at SJL-13.3 step 2's base is not visited or is visited in another order, a decorator is visited, or a field's initialiser is read one function deeper
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.Key(SyntaxNode)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `DE00FA`, PENDING
  - Falsified if: a BigInt key is refused as outside the manifest, or is admitted past the format's ceiling
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.Expression(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `A38956`, PENDING
  - Falsified if: an expression's child that the walk visited at SJL-13.3 step 2's base is not visited, is visited in another order, or a child it did not visit there is visited
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.BigIntLiteral(NumericLiteral)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `DC1BCC`, PENDING
  - Falsified if: a BigInt literal is admitted under a manifest that does not admit BigInt, or past the format's ceiling
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.BigIntKey(NumericLiteral)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `1E4939`, PENDING
  - Falsified if: a BigInt wider than the format's constant ceiling is admitted, or one within it is refused
- `Broiler.VM.Profile.JavaScript.Compiler.JsAdmissionWalk.ModuleSpecifier(StringLiteral)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsAdmissionWalk.cs` - Security=High, Spec=none cited, `304210`, PENDING
  - Falsified if: a module specifier holding a lone surrogate is admitted, or a well-formed one refused
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `ACB9B6`, PENDING
  - Falsified if: a word this type writes decodes as an instruction other than the one its method name states, or a branch it patched reaches an offset other than its bound label
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.ToArray()` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `911DEE`, PENDING
  - Falsified if: the four bytes this method writes for a word are not that word's little-endian representation
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.Branch(int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `56C339`, PENDING
  - Falsified if: a site this method records is left carrying its placeholder word after TryFix has answered true
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.BranchIf(JsArm64Condition, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `C4E165`, PENDING
  - Falsified if: the condition field of the word this method writes is not the condition it was given
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.TryFix(out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `CFE6F8`, PENDING
  - Falsified if: a displacement outside the encodable range is written into a branch word instead of being refused
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.Scaled(int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `1F7360`, PENDING
  - Falsified if: an offset outside the encodable range is written into an instruction word instead of raising
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.PairOffset(int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `0B2388`, PENDING
  - Falsified if: an offset outside the signed seven-bit range is written into a pair instruction instead of raising
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.StorePairPreIndex(int, int, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `A28B68`, PENDING
  - Falsified if: the word this method writes moves the stack pointer by an amount other than the offset it was given
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.LoadPairPostIndex(int, int, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `835BE5`, PENDING
  - Falsified if: the word this method writes leaves the stack pointer at a value other than its entry value plus the offset
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.Return()` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `BB9CCC`, PENDING
  - Falsified if: the word this method writes is anything but a plain return through the link register
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.SetIfCondition(int, JsArm64Condition)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `7A2EBF`, PENDING
  - Falsified if: the word this method writes sets its destination to one in the case where the condition it was given does not hold
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.LoadDouble(int, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `C29FF5`, PENDING
  - Falsified if: the word this method writes names an integer register rather than a floating-point one
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.StoreDouble(int, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `764A8D`, PENDING
  - Falsified if: the word this method writes names an integer register rather than a floating-point one
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Assembler.CompareDouble(int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Assembler.cs` - Security=High, Spec=none cited, `437B58`, PENDING
  - Falsified if: the word this method writes compares the two registers in the opposite order
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Frame` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `79329A`, PENDING
  - Falsified if: a field offset here differs from the offset the runtime gives that field of JsNativeFrame
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Frame.StackFrameBytes` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `708AA7`, PENDING
  - Falsified if: the prologue leaves the stack pointer at an address that is not a multiple of sixteen
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Frame.UndefinedBits` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `279E6F`, PENDING
  - Falsified if: an admitted operator distinguishes this bit pattern from a NaN the emitted code could itself produce
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `5C4732`, PENDING
  - Falsified if: this component maps, protects or executes memory on behalf of an arm64 emission, or emits a template for an instruction whose JavaScript semantics that template does not implement
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.TryEmit(JsAssembledProgram, out JsNativeEmission, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `D64417`, PENDING
  - Falsified if: this method answers true for a program containing a unit it emitted no entry point for, or answers true having emitted a template for an instruction it does not admit
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.EmitUnit(JsArm64Assembler, JsAssembledProgram, int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `60ADDC`, PENDING
  - Falsified if: an offset this pass treats as unreachable is the target of a branch it emitted
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.Prologue(JsArm64Assembler)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `9051BC`, PENDING
  - Falsified if: a register this prologue saves is not restored by the epilogue to the same stack slot
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.Epilogue(JsArm64Assembler)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `A20958`, PENDING
  - Falsified if: this epilogue leaves the stack pointer at a value other than its value on entry to the unit
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.Charge(JsArm64Assembler, int, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `92DD0E`, PENDING
  - Falsified if: a block charges a number of units other than the count of bytecode instructions it contains
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.EmitInstruction(JsArm64Assembler, JsAssembledProgram, JsArm64Walk, int, int[], int, int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `104389`, PENDING
  - Falsified if: a template here computes something other than what this profile's interpreter computes for the same instruction over Number operands
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.Binary(JsArm64Assembler, int, JsArm64Operation)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `1D962A`, PENDING
  - Falsified if: the operands are loaded in an order that makes a subtraction or a division compute the reverse
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.Compare(JsArm64Assembler, int, bool, JsArm64Condition)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `ACABB6`, PENDING
  - Falsified if: a comparison answers true for a pair in which either operand is a NaN
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.Falsy(JsArm64Assembler, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `ED52A4`, PENDING
  - Falsified if: this template answers false for a NaN operand
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Backend.JumpIfTrue(JsArm64Assembler, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Backend.cs` - Security=High, Spec=none cited, `2772AF`, PENDING
  - Falsified if: this template branches for an operand that is a zero or a NaN
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Walk` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Walk.cs` - Security=High, Spec=none cited, `BEBD3B`, PENDING
  - Falsified if: an offset this pass reports a height or a flat slot for is reached by a path on which that height or that slot is different
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Walk.LocalSlots` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Walk.cs` - Security=High, Spec=none cited, `108210`, PENDING
  - Falsified if: an emitted instruction addresses a local slot at or beyond this count
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Walk.TryTrace(out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Walk.cs` - Security=High, Spec=none cited, `338F05`, PENDING
  - Falsified if: this method answers true for a unit in which some reachable offset is reached with two different entry states
- `Broiler.VM.Profile.JavaScript.Compiler.JsArm64Walk.Step(int, int[], bool[], int, System.Collections.Generic.Queue<(int At, int[] Scopes, bool[] Slots, int Height)>, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsArm64Walk.cs` - Security=High, Spec=none cited, `76E929`, PENDING
  - Falsified if: this method reports a frame effect for an instruction that differs from what this profile's interpreter does to its operand stack and scopes
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.SweepAgainstTheNumericManifest(JsAssembledProgram)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Assembly.cs` - Security=High, Spec=none cited, `375AB9`, PENDING
  - Falsified if: an artifact naming the numeric manifest is produced carrying an instruction that manifest does not admit
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.CompileChain(ChainExpression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Calls.cs` - Security=High, Spec=none cited, `838E5B`, PENDING
  - Falsified if: a link after a short-circuited one is evaluated, or the two paths meet at different heights
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.BinderAdmitted(SliceSourceSpan, string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Emission.cs` - Security=High, Spec=none cited, `F3944D`, PENDING
  - Falsified if: the lowering refuses a source with a language early error rather than failing, or lowers past one
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.ProtectSomething(int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Exceptions.cs` - Security=High, Spec=none cited, `EAD16F`, PENDING
  - Falsified if: a region is emitted whose start offset equals its end offset
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.UnwindAbove(int, Exit?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Exceptions.cs` - Security=High, Spec=none cited, `8C6605`, PENDING
  - Falsified if: an exit that owns regions is unwound without its start being answered, or a region open at the jump is left with no instruction outside the answered starts
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.CompileFunction(SyntaxNode, SliceSourceSpan, string, System.Collections.Generic.IReadOnlyList<Pattern>, System.Collections.Generic.IReadOnlyList<Statement>, Expression?, bool, bool, bool, int, int, JsFormat.FunctionFlags, bool, bool, bool, bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Functions.cs` - Security=High, Spec=none cited, `C65140`, PENDING
  - Falsified if: a function's unit differs in any byte, position or source span from the one the lowering made of the wide parser's tree for it, other than where its arguments object, its body's own variable environment or its direct-eval marks follow the shared model's facts (rows FF3, FF4, FF5) where the binder's differed, or where an arguments binding a block function's evaluation creates is read and written through its gate
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.CompileTemplate(TemplateLiteral)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Literals.cs` - Security=High, Spec=none cited, `C9AE08`, PENDING
  - Falsified if: a substitution coerces through `valueOf` before `toString`, or a Symbol substitution does not throw
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitToString(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Literals.cs` - Security=High, Spec=none cited, `A371A7`, PENDING
  - Falsified if: the two paths reach the call at different operand-stack heights
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitTemplateStrings(TemplateLiteral)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Literals.cs` - Security=High, Spec=none cited, `C00925`, PENDING
  - Falsified if: two evaluations of one call site produce two strings objects, or the cache is reachable from guest code
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.ReExport(Statement, out string, out System.Collections.Generic.IReadOnlyList<(SliceSourceSpan Span, string Key, string Value)>?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Modules.cs` - Security=High, Spec=none cited, `5BE60F`, PENDING
  - Falsified if: an export written with a from clause is not a re-export, whatever its specifier, the empty one included, one with no from clause is, or its attributes differ from the wide parser's
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitGatedResolve(string, SyntaxNode, ushort, int, System.Collections.Generic.List<int>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `1BAF7A`, PENDING
  - Falsified if: a with object or eval variable is asked more than once, a record past a made arguments binding is asked, the records past a binding not made are not asked, or a gate read is not kept for the write
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitGatedStore(SliceSourceSpan, string, SyntaxNode, int, System.Collections.Generic.List<int>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `F92F15`, PENDING
  - Falsified if: the write goes to a binding other than the one the kept gate answers select, a binding made when resolved and deleted since is not made again, or a made binding's slot is overwritten by a write past its gate
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitResolveBefore(string, SyntaxNode, ushort, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `CA2782`, PENDING
  - Falsified if: the search reaches a record at or past the binding past the gates, or a record the model's resolution searches past the gates is not asked
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitStoreSearch(SliceSourceSpan, string, SyntaxNode, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `B8B993`, PENDING
  - Falsified if: a record outside limit is asked, or the static binding is written when a with object or eval variable within it answered
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.Shadowable(string, SyntaxNode, out int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `21154A`, PENDING
  - Falsified if: the bound reaches a record at or beyond the binding this name resolves to
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.Shadowable(string, SyntaxNode, out int, out bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `AE87D4`, PENDING
  - Falsified if: the bound reaches a record at or beyond the binding this name resolves to, or a function that may hold eval variables inside the bound is not reported
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.Shadowable(string, SyntaxNode, int, out int, out bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `44B70B`, PENDING
  - Falsified if: the bound reaches a record at or beyond the binding this name resolves to past the gates passed, or stops at a gate the read has passed
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitDynamicNameSearch(string, SyntaxNode, int, bool, bool, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `3145C1`, PENDING
  - Falsified if: a record outside limit is asked, the fall-back is reached when a with object or eval variable within it answered, or a callee's receiver is an eval-variables object
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.TryResolveGated(string, int, out int, out int, out bool, out int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `D39F82`, PENDING
  - Falsified if: a slot past fewer or more gates than asked is answered, or a gated slot is answered without its gate
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitArgumentsGate(int, int, int, System.Action, int, bool, bool, bool, (int Hops, int Slot))` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `E01518`, PENDING
  - Falsified if: the binding's slot is read or written while its declaration has not made it, or the name past it is read or written once it has
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitStaticCallee(string, SyntaxNode, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Names.cs` - Security=High, Spec=none cited, `B3C80A`, PENDING
  - Falsified if: a callee that reaches an arguments binding a block function's evaluation creates is called against anything but undefined once the binding is made, or the receiver of the reference past it is lost while it is not
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitStaticDelete(Identifier, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Operators.cs` - Security=High, Spec=none cited, `BEDC1A`, PENDING
  - Falsified if: a slot binding other than a made arguments binding a block function's evaluation creates is answered deletable, or that binding is answered not deletable or survives the deletion
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitDeleteSearch(Identifier, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Operators.cs` - Security=High, Spec=none cited, `D8EB9C`, PENDING
  - Falsified if: a record outside reachable is asked, the name is evaluated, or the static deletion runs when a with object or eval variable within reachable answered
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.BeginDisposal(SliceSourceSpan, bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.ResourceScopes.cs` - Security=High, Spec=none cited, `83FAFA`, PENDING
  - Falsified if: a resource registered in the list can be left without its scope being disposed, by falling off the end, a jump, a return, a throw or a forced return
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EndDisposal(Exit)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.ResourceScopes.cs` - Security=High, Spec=none cited, `FDF86E`, PENDING
  - Falsified if: the handler of a resource scope runs a disposer the normal path already ran, or re-raises anything other than the folded completion or the forced return it was entered with
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitDisposal(Exit, bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.ResourceScopes.cs` - Security=High, Spec=none cited, `5B2B12`, PENDING
  - Falsified if: an asynchronous disposal is emitted into a unit that may not await, or a rejected disposer's reason escapes without being folded into the completion
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.EmitAnnexBAlias(string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.Statements.cs` - Security=High, Spec=none cited, `61DB79`, PENDING
  - Falsified if: the write lands on the block's own binding rather than the hoisting scope's
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.UnitBuffer.Leave(int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.SupportingTypes.cs` - Security=High, Spec=none cited, `9DE8CE`, PENDING
  - Falsified if: a region of the statement at the given level, or of one nested in it, is closed with a row covering an instruction between start and the cursor at the call
- `Broiler.VM.Profile.JavaScript.Compiler.JsCompiler.TryReadProgramRequest(System.ReadOnlySpan<byte>, out JsScriptUnit)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsCompiler.cs` - Security=High, Spec=none cited, `E8A098`, PENDING
  - Falsified if: a payload that begins with a reserved mark, or with the eval or script mark and no well-formed request, is answered as source to compile
- `Broiler.VM.Profile.JavaScript.Compiler.JsFrontend` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontend.cs` - Security=High, Spec=none cited, `008648`, PENDING
  - Falsified if: a source the wide path parsed is parsed under another goal, strictness, function context, top-level-await switch or nesting bound than its options and eval flags give, or a unit the parse or the admission walk refused reaches the numeric admission or the binder
- `Broiler.VM.Profile.JavaScript.Compiler.JsFrontend.Parsed.SemanticRefusals` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontend.cs` - Security=High, Spec=none cited, `9C95F9`, PENDING
  - Falsified if: a unit the model refuses is reported with a list other than the library's first refusal, or before the admission walk's or the numeric admission's refusal of the same unit
- `Broiler.VM.Profile.JavaScript.Compiler.JsFrontend.Parse(string, SliceParseOptions, bool, bool, bool, System.Collections.Generic.IReadOnlyList<string>?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontend.cs` - Security=High, Spec=none cited, `956428`, PENDING
  - Falsified if: a unit with a syntax diagnostic or an admission refusal answers a tree, a unit only the model refuses and the admission walk admits answers anything but the model-off parse's tree with the model's refusals and no model, or a unit parsed with the model that nothing refuses answers anything but its tree and its model with no refusal
- `Broiler.VM.Profile.JavaScript.Compiler.JsFrontend.CheckDynamicFunction(Format.JsFormat.FunctionRequestKind, string, string, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontend.cs` - Security=High, Spec=none cited, `484D1A`, PENDING
  - Falsified if: a parameter text or body text the library refuses under its goal and kind is answered with no refusal, or one it admits with one
- `Broiler.VM.Profile.JavaScript.Compiler.JsFrontend.Request(string, SliceParseOptions, bool, bool, System.Collections.Generic.IReadOnlyList<string>?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontend.cs` - Security=High, Spec=none cited, `ED4001`, PENDING
  - Falsified if: the caller's forced strictness does not force strict code, an eval unit's function flag does not admit new.target, a script's options admit top-level await, a module's nesting bound differs from its options', or a refused unit reports more than one parse diagnostic
- `Broiler.VM.Profile.JavaScript.Compiler.JsFrontendDiagnostics` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontendDiagnostics.cs` - Security=High, Spec=none cited, `88B6FF`, PENDING
  - Falsified if: a library diagnostic reaches a caller under a registry code other than the one frontend-mapping.tsv gives its shared code, or at another line or column than the library reported
- `Broiler.VM.Profile.JavaScript.Compiler.JsFrontendDiagnostics.Map(SyntaxDiagnostic, string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsFrontendDiagnostics.cs` - Security=High, Spec=none cited, `EFDE9C`, PENDING
  - Falsified if: the registry code, line or column of the answer differs from the mapping's code for the diagnostic's shared code and the library's span
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `3B79EF`, PENDING
  - Falsified if: a list the view answers holds a name, a function or an alias the model's scope does not, or in an order other than the scope's, or the view computes a fact the model answers
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.AdmitsAnnexB(FunctionDeclaration)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `3692F7`, PENDING
  - Falsified if: a block-level declaration is answered admitted where the model gives it no alias, or not admitted where it gives one
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.ContinueTarget(ContinueStatement)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `25FCFB`, PENDING
  - Falsified if: a continue is answered a statement other than the iteration statement the model's TargetOf names
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.NamedEvaluationName(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `140BB3`, PENDING
  - Falsified if: a value is answered a name other than the model's NamedEvaluationName of its definition, or a name where the model gives none
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.NamedByKey(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `4BE75D`, PENDING
  - Falsified if: a value is answered named by its key where the model's NamedEvaluationKey gives no key, or not where it gives one
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.ResolvesDynamically(SyntaxNode, int, out bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `334D9C`, PENDING
  - Falsified if: a name the model resolves dynamically through a with scope or a sloppy direct eval's variables before the lowering's Annex B alias of arguments, or past the gates asked about, is answered static, one it resolves otherwise is answered dynamic, or a search that passes a direct eval's variables is answered as passing none
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.ArgumentsAliasByName(SyntaxNode)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `563BBD`, PENDING
  - Falsified if: an alias of arguments is answered by name where no direct-eval candidate stands in its function's code or nested code, or answered not by name where one does
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.GainsByEval(Scope)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `858675`, PENDING
  - Falsified if: an entry the model adds for a sloppy direct eval is answered false, or one it adds for a block function's arguments alone is answered true
- `Broiler.VM.Profile.JavaScript.Compiler.JsModelView.Hoisted(SyntaxNode, bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsModelView.cs` - Security=High, Spec=none cited, `FCD167`, PENDING
  - Falsified if: a hoisting scope answers a var name, a function or a lexical name its model scope does not declare, in another order or multiplicity, or Annex B aliases in strict code
- `Broiler.VM.Profile.JavaScript.Compiler.JsNumericAdmission` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsNumericAdmission.cs` - Security=High, Spec=none cited, `27925C`, PENDING
  - Falsified if: a construct outside the numeric manifest reaches the lowering unrefused, or a construct the manifest admits is refused
- `Broiler.VM.Profile.JavaScript.Compiler.JsNumericAdmission.Statement(Statement, bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsNumericAdmission.cs` - Security=High, Spec=none cited, `E77E9B`, PENDING
  - Falsified if: a statement kind this pass does not recognise reaches the lowering
- `Broiler.VM.Profile.JavaScript.Compiler.JsNumericAdmission.Function(FunctionDeclaration, bool)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsNumericAdmission.cs` - Security=High, Spec=none cited, `2378ED`, PENDING
  - Falsified if: a function body that can fall off its end is admitted, or a function that closes over an enclosing binding is
- `Broiler.VM.Profile.JavaScript.Compiler.JsNumericAdmission.Expression(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsNumericAdmission.cs` - Security=High, Spec=none cited, `E6FB09`, PENDING
  - Falsified if: an expression kind this pass does not recognise reaches the lowering
- `Broiler.VM.Profile.JavaScript.Compiler.JsNumericAdmission.Call(CallExpression, SliceSourceSpan)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsNumericAdmission.cs` - Security=High, Spec=none cited, `E63526`, PENDING
  - Falsified if: a call whose callee is not a function this program declares is admitted
- `Broiler.VM.Profile.JavaScript.Compiler.JsRegularExpressionValidator` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsRegularExpressionValidator.cs` - Security=High, Spec=none cited, `CBE35E`, PENDING
  - Falsified if: a literal the runtime compiles is refused, or one it refuses, or whose flags the language refuses, is admitted
- `Broiler.VM.Profile.JavaScript.Compiler.JsRegularExpressionValidator.Validate(string, string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsRegularExpressionValidator.cs` - Security=High, Spec=none cited, `449A80`, PENDING
  - Falsified if: the answer for a literal differs in outcome from the one the runtime's RegExp constructor gives its pattern and flags
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `B90ED1`, PENDING
  - Falsified if: for a source the wide path accepted at SJL-13.3 step 2's base, a span, an anchor, a key, a name, a prologue length or an operator read here differs from the one the lowering read there
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.Unwrap(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `5116A5`, PENDING
  - Falsified if: a parenthesised expression is read as anything but the expression it holds, or seeing through one recurses
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.PrologueLength(System.Collections.Generic.IReadOnlyList<Statement>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `65881B`, PENDING
  - Falsified if: a statement the wide parser read as a directive is counted as a body statement, or one it read as a body statement is counted as a directive
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.Key(SyntaxNode, System.Collections.Generic.IReadOnlyDictionary<NumericLiteral, System.Numerics.BigInteger>, out Expression?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `17A295`, PENDING
  - Falsified if: a key's spelling differs from the wide parser's for any literal key
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.SourceOrNone(StringLiteral?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `3C7AAF`, PENDING
  - Falsified if: a module specifier written as the empty string is read apart from a missing one, or either reads as anything but empty
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.ImportBindings(ImportDeclaration, System.Collections.Generic.IReadOnlyList<Token>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `A88474`, PENDING
  - Falsified if: an import's bindings, their order, names or spans differ from the wide parser's
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.DeclarationExports(Statement)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `27D2ED`, PENDING
  - Falsified if: an exported declaration's names, their order or span differ from the wide parser's
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.NameSpan(MemberExpression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `64DA41`, PENDING
  - Falsified if: a dotted member's name is placed anywhere but at the name, or a computed, private or super member's at all
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.AnonymousDefault(ProgramNode)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `4AB1B6`, PENDING
  - Falsified if: an anonymous default class or function is not found, or a named one, an expression or a nested declaration is taken for it
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.DeclaredName(BindingIdentifier?, SyntaxNode, SyntaxNode?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `4D4E7D`, PENDING
  - Falsified if: the anonymous default class or function is named anything but default, or another anonymous one is named default
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.FindConstructor(ClassNode, System.Collections.Generic.IReadOnlyDictionary<NumericLiteral, System.Numerics.BigInteger>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `7E928D`, PENDING
  - Falsified if: a class's constructor differs from the one the wide parser's tree gave the lowering
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.Head(SyntaxNode)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `F869AB`, PENDING
  - Falsified if: a loop head's kind, name, pattern, target, initialiser or disposal differs from the wide parser's
- `Broiler.VM.Profile.JavaScript.Compiler.JsTreeFacts.Exports(Statement, System.Collections.Generic.IReadOnlyList<Token>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsTreeFacts.cs` - Security=High, Spec=none cited, `A157BD`, PENDING
  - Falsified if: an export's names, their order, spans or local names differ from the wide parser's
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Abi` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Abi.cs` - Security=High, Spec=none cited, `5B0412`, PENDING
  - Falsified if: a field of a row here differs from the calling convention that row names
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Abi.Windows` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Abi.cs` - Security=High, Spec=none cited, `9FC3BF`, PENDING
  - Falsified if: this row names a frame-pointer register, a shadow-space size or a callee-saved set the Windows x64 convention does not
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Abi.SystemV` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Abi.cs` - Security=High, Spec=none cited, `38DF78`, PENDING
  - Falsified if: this row names a frame-pointer register, a shadow-space size or a callee-saved set the System V AMD64 convention does not
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Abi.Host` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Abi.cs` - Security=High, Spec=none cited, `BD9956`, PENDING
  - Falsified if: this is consulted anywhere on a path that decides what bytes to emit
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Abi.FrameBytes` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Abi.cs` - Security=High, Spec=none cited, `715C84`, PENDING
  - Falsified if: this is not a multiple of sixteen, or it does not leave room for both the shadow space and the frame-pointer spill
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Abi.FramePointerSlot` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Abi.cs` - Security=High, Spec=none cited, `EB800D`, PENDING
  - Falsified if: this offset lands inside the shadow space a callee may overwrite
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `9E1CB2`, PENDING
  - Falsified if: a branch this encoder writes carries fewer than four bytes of displacement, or a byte sequence it emits differs from the architecture manual's encoding for the instruction it names
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.TryBind(int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `CE5E20`, PENDING
  - Falsified if: a patched displacement is not the distance from the end of the branch instruction to the bind point
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.TryFinish(out byte[], out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `DFEB4F`, PENDING
  - Falsified if: bytes are handed out while any branch site still holds an unpatched displacement
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.ModRmMemory(int, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `51DD3D`, PENDING
  - Falsified if: a memory operand based on RSP or R12 is encoded without the SIB byte the architecture requires
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.Ret()` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `3376B8`, PENDING
  - Falsified if: an emitted return removes any argument bytes from the stack
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.AddMemory32Immediate32(JsX64Register, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `7539CE`, PENDING
  - Falsified if: this instruction writes more than four bytes of the frame
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.SubMemory32Immediate32(JsX64Register, int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `F4ECE1`, PENDING
  - Falsified if: this instruction writes more than four bytes of the frame
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.Jump(int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `E457CA`, PENDING
  - Falsified if: this emits the two-byte EB form
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.JumpIf(JsX64Condition, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `212DC1`, PENDING
  - Falsified if: this emits the two-byte 7x form
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.Call(int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `767753`, PENDING
  - Falsified if: a call whose target is not a code unit of the same artifact is emitted
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.CallRegister(JsX64Register)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `4A18FF`, PENDING
  - Falsified if: the backend emits one of these
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.MovsdLoad(int, JsX64Register, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `07711B`, PENDING
  - Falsified if: a REX prefix is written ahead of a mandatory SSE prefix
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Assembler.Ucomisd(int, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Assembler.cs` - Security=High, Spec=none cited, `D1BB8D`, PENDING
  - Falsified if: a comparison this backend emits answers true for an unordered pair
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Frame` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `5FA1CA`, PENDING
  - Falsified if: a field offset here differs from the offset the runtime gives that field of JsNativeFrame
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `35D721`, PENDING
  - Falsified if: an emitted unit answers a value the interpreter does not answer for the same bytecode and the same inputs
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.SemanticVersion` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `656FFA`, PENDING
  - Falsified if: a template in this file changes without this number changing
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.TryEmit(JsNativeProgramImage, out byte[], out JsNativeSymbolRow[], out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `86EFA0`, PENDING
  - Falsified if: an emission is produced in which some code unit has no emitted entry point
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.TryReadBindings(JsNativeProgramImage, out System.Collections.Generic.Dictionary<int, int>, out System.Collections.Generic.HashSet<int>, out System.Collections.Generic.HashSet<int>, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `FD3618`, PENDING
  - Falsified if: a binding this sweep records as function-valued is written a Number by any instruction of the artifact
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitUnit(JsX64Assembler, JsNativeProgramImage, int, int[], System.Collections.Generic.Dictionary<int, int>, System.Collections.Generic.HashSet<int>, System.Collections.Generic.HashSet<int>, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `9A32C1`, PENDING
  - Falsified if: a path out of an emitted unit leaves the frame's slab pointer or remaining-slot count other than it found them
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitPrologue(JsX64Assembler, JsX64UnitPlan, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `DA1CCC`, PENDING
  - Falsified if: the prologue advances the slab pointer before it has checked that the region fits
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitFuelCharge(JsX64Assembler, JsX64UnitPlan)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `BF26B8`, PENDING
  - Falsified if: a unit entry or a back edge is emitted without this sequence
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitEpilogues(JsX64Assembler, JsX64UnitPlan, int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `9BCE24`, PENDING
  - Falsified if: any exit restores the stack pointer or the callee-saved register differently from the others
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitInstruction(JsX64Assembler, JsNativeProgramImage, JsX64Walk, JsX64UnitPlan, JsFunctionRow, int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `EB7312`, PENDING
  - Falsified if: a template here computes a different value from the interpreter's case for the same instruction
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitLoadGlobal(JsX64Assembler, JsX64UnitPlan, JsX64Value[], int, int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `64963B`, PENDING
  - Falsified if: a read of an uninitialised realm binding answers a value rather than a throw
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitStoreGlobal(JsX64Assembler, JsX64UnitPlan, JsX64Value[], int, int, JsOpcode, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `BDACE8`, PENDING
  - Falsified if: an assignment to a `const` realm binding is emitted rather than refused
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitArithmetic(JsX64Assembler, JsX64UnitPlan, JsX64Value[], int, JsOpcode, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `2D960A`, PENDING
  - Falsified if: an operand that is not a Number reaches one of these instructions
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitNot(JsX64Assembler, JsX64UnitPlan, int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `455D61`, PENDING
  - Falsified if: this answers false for NaN or for negative zero
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitComparison(JsX64Assembler, JsX64UnitPlan, JsX64Value[], int, JsOpcode, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `86F63E`, PENDING
  - Falsified if: a relational comparison with a NaN operand answers true
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitBranch(JsX64Assembler, JsX64UnitPlan, int, int, int, int, JsOpcode)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `483910`, PENDING
  - Falsified if: a branch to an offset at or before this one is emitted without a fuel charge
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Backend.EmitCall(JsX64Assembler, JsNativeProgramImage, JsX64UnitPlan, JsX64Value[], int, int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Backend.cs` - Security=High, Spec=none cited, `A494F3`, PENDING
  - Falsified if: a call is emitted to a unit whose parameter count differs from the argument count
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64ValueKind` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Walk.cs` - Security=High, Spec=none cited, `BF16E6`, PENDING
  - Falsified if: a value of a kind other than Number reaches an arithmetic instruction this emitter wrote
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Walk` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Walk.cs` - Security=High, Spec=none cited, `6C19B6`, PENDING
  - Falsified if: a depth-and-index pair resolves here to a slot other than the one the interpreter's scope chain would reach
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Walk.TryResolveSlot(int, int, int, out int, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Walk.cs` - Security=High, Spec=none cited, `EDDD0C`, PENDING
  - Falsified if: an index outside the named scope's declared size resolves to a slot rather than a refusal
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Walk.TryTrace(out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Walk.cs` - Security=High, Spec=none cited, `63023E`, PENDING
  - Falsified if: an offset is marked reachable with a state some path to it does not produce
- `Broiler.VM.Profile.JavaScript.Compiler.JsX64Walk.Step(int, JsX64Value[], int[], System.Collections.Generic.Stack<(int, JsX64Value[], int[])>, out string)` in `src/Broiler.VM.Profile.JavaScript.Compiler/JsX64Walk.cs` - Security=High, Spec=none cited, `98D4B8`, PENDING
  - Falsified if: this walk's height for an instruction differs from the format's own stack-effect table
- `Broiler.VM.Profile.JavaScript.Compiler.SliceConstructCensus` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceConstructCensus.cs` - Security=High, Spec=none cited, `C0354E`, PENDING
  - Falsified if: a construct present in a source is not counted, or a count includes a construct the source does not contain
- `Broiler.VM.Profile.JavaScript.Compiler.SliceConstructCensus.Take(System.Collections.Generic.IEnumerable<string>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceConstructCensus.cs` - Security=High, Spec=none cited, `D6A3DE`, PENDING
  - Falsified if: a source that parses contributes no counts, or a source that does not parse is counted as containing nothing
- `Broiler.VM.Profile.JavaScript.Compiler.SliceConstructCensus.TakeOnTheDeclaredStack(System.Collections.Generic.IEnumerable<string>)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceConstructCensus.cs` - Security=High, Spec=none cited, `2F2224`, PENDING
  - Falsified if: a source is tokenized, parsed or walked on the caller's stack rather than the declared one
- `Broiler.VM.Profile.JavaScript.Compiler.SliceManifest` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceConstructs.cs` - Security=High, Spec=none cited, `9ADE31`, PENDING
  - Falsified if: a construct this returns true for has no lowering, or one it returns false for is lowered anyway
- `Broiler.VM.Profile.JavaScript.Compiler.SliceManifest.Admits(SliceConstructKind)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceConstructs.cs` - Security=High, Spec=none cited, `18FE9D`, PENDING
  - Falsified if: this admits a kind for which no lowering exists
- `Broiler.VM.Profile.JavaScript.Compiler.SliceParseOptions.MaximumSupportedNestingDepth` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceParseOptions.cs` - Security=High, Spec=none cited, `2C4111`, PENDING
  - Falsified if: a source parsed at this bound terminates the process
- `Broiler.VM.Profile.JavaScript.Compiler.SliceParseOptions.MaximumTreeDepth` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceParseOptions.cs` - Security=High, Spec=none cited, `6DB2AB`, PENDING
  - Falsified if: a source whose tree is deeper than this bound is compiled rather than refused
- `Broiler.VM.Profile.JavaScript.Compiler.SliceParseOptions.MaximumNestingDepth` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceParseOptions.cs` - Security=High, Spec=none cited, `587E68`, PENDING
  - Falsified if: a source nested deeper than this bound terminates the process instead of being refused, or a bound outside its range is taken
- `Broiler.VM.Profile.JavaScript.Compiler.SliceCompilation` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `A28A22`, PENDING
  - Falsified if: a result carries artifact bytes and a diagnostic at once
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `9A3F54`, PENDING
  - Falsified if: two compilations of one source under one options value differ by a byte, or an early error reaches the verifier as an artifact
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.Compile(string, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `CCBB5B`, PENDING
  - Falsified if: a stage runs over a tree the previous stage refused
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.CompileOnTheDeclaredStack(string, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `A5C2B4`, PENDING
  - Falsified if: a stage below runs on the caller's stack rather than the declared one
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.Lower(string, ProgramNode, Sem.SemanticModel, System.Collections.Generic.IReadOnlyList<Token>, SliceAllocation, bool, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `5A8737`, PENDING
  - Falsified if: the operand stack is not empty at any statement boundary
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerStatement(Statement, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `E41166`, PENDING
  - Falsified if: any statement lowering leaves the operand stack at a different height than it entered with
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerIf(IfStatement, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `541C79`, PENDING
  - Falsified if: the two arms of a branch reach the join at different operand-stack heights
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerWhile(WhileStatement, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `94FFB2`, PENDING
  - Falsified if: the body is reachable with the test false, or a `break` does not leave the loop
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerDoWhile(DoWhileStatement, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `BB5E5B`, PENDING
  - Falsified if: the body runs zero times, or a `continue` reaches the loop top rather than the test
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerFor(ForStatement, SliceParseOptions)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `248985`, PENDING
  - Falsified if: a `continue` skips the update expression, which turns a counting loop into an endless one
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerExpression(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `3204A3`, PENDING
  - Falsified if: any expression lowering leaves other than exactly one value on the stack
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerBinary(BinaryExpression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `B52372`, PENDING
  - Falsified if: operands are evaluated out of order, or an unhandled binary operator is emitted
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerLogical(LogicalExpression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `ADBBC3`, PENDING
  - Falsified if: the value of either operator is coerced to Boolean, or the right operand is evaluated when the left short-circuits
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerConditional(ConditionalExpression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `94CA8E`, PENDING
  - Falsified if: both arms are evaluated, or the two arms leave different heights at the join
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerAssignment(AssignmentExpression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `7D12E0`, PENDING
  - Falsified if: an assignment expression's value is not the value assigned
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.OpcodeFor(BinaryOperator, SourceSpan)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `3BC8F2`, PENDING
  - Falsified if: a loose equality is lowered onto a strict one
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.LowerIdentifierReference(Identifier)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `A8F0F9`, PENDING
  - Falsified if: a reference whose binding is already initialised lowers to the fault, or one in the dead zone lowers to a read
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.InDeadZone(Identifier)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `A7B64A`, PENDING
  - Falsified if: a `var` is reported in the dead zone, or a lexical binding is not reported before its initialiser is lowered
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourceCompiler.Position(SourceSpan)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs` - Security=High, Spec=none cited, `BA61A3`, PENDING
  - Falsified if: this writes a row at an offset not greater than the previous row's, or a row with a zero coordinate
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourcePrograms.RefusedModules` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourcePrograms.cs` - Security=High, Spec=none cited, `CC5358`, PENDING
  - Falsified if: any program here is refused with a code other than the one recorded beside it
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourcePrograms.Accepted` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourcePrograms.cs` - Security=High, Spec=none cited, `11701F`, PENDING
  - Falsified if: any program here runs to a value other than the one recorded beside it
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourcePrograms.Refused` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourcePrograms.cs` - Security=High, Spec=none cited, `ACE5A3`, PENDING
  - Falsified if: any source here compiles, or is refused with a code other than the one recorded beside it
- `Broiler.VM.Profile.JavaScript.Compiler.SliceSourcePrograms.Nested(int)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourcePrograms.cs` - Security=High, Spec=none cited, `4CD3B4`, PENDING
  - Falsified if: this source terminates the process at any depth instead of being refused
- `Broiler.VM.Profile.JavaScript.Compiler.SliceStaticSemantics` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `E72C08`, PENDING
  - Falsified if: an early error is reported here that the library makes, or this stage analyses scope itself
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `D3AA7D`, PENDING
  - Falsified if: an admitted unit's refusal list differs from the slice parser's walk order over the same constructs, or a name the model binds is refused by RS3
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Allocate(Sem.SemanticModel)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `D8E741`, PENDING
  - Falsified if: an input accepted at the base gets a slot order other than the base's
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Statement(Statement)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `F16352`, PENDING
  - Falsified if: a statement kind the slice parser read as a construct is walked without its construct node
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Expression(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `7308B2`, PENDING
  - Falsified if: an expression kind the slice parser read as a construct is walked without its construct node, or a link is placed anywhere but its token
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Chain(Expression)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `D2C3DF`, PENDING
  - Falsified if: a chain's constructs come out in an order other than the slice parser's pre-order over the same source
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Assigned(Identifier, SourceSpan)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `76F239`, PENDING
  - Falsified if: an assignment to a constant the model binds is admitted, or one to a mutable binding is refused
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Reference(Identifier)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `347B72`, PENDING
  - Falsified if: a reference the model resolves to a binding of the unit is refused, or one it resolves as Global is admitted
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Unresolvable(Sem.Resolution)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `A8400B`, PENDING
  - Falsified if: a Dynamic resolution whose fallback is a binding of the unit is refused
- `Broiler.VM.Profile.JavaScript.Compiler.SliceModelSemantics.Construct(SliceConstructKind, SourceSpan, System.Action?)` in `src/Broiler.VM.Profile.JavaScript.Compiler/SliceStaticSemantics.cs` - Security=High, Spec=none cited, `8C5C2B`, PENDING
  - Falsified if: a construct the manifest does not admit is not refused, or its children are not walked
- `Broiler.VM.Profile.JavaScript.Format.JavaScriptOpcodes` in `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptOpcode.cs` - Security=High, Spec=none cited, `7F5FC6`, PENDING
  - Falsified if: an opcode's declared width differs from what the encoder writes or the executor reads, or a declared stack effect differs from what the executor performs
- `Broiler.VM.Profile.JavaScript.Format.JavaScriptOpcodes.IsDefined(byte)` in `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptOpcode.cs` - Security=High, Spec=none cited, `B722F8`, PENDING
  - Falsified if: a byte this returns true for has no arm in the verifier's stack-effect switch or in the executor's dispatch
- `Broiler.VM.Profile.JavaScript.Format.JavaScriptOpcodes.OperandWidth(JavaScriptOpcode)` in `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptOpcode.cs` - Security=High, Spec=none cited, `5F48AB`, PENDING
  - Falsified if: the width returned here differs from the bytes the encoder emits for the same opcode
- `Broiler.VM.Profile.JavaScript.Format.JavaScriptOpcodes.PopCount(JavaScriptOpcode)` in `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptOpcode.cs` - Security=High, Spec=none cited, `DA56F1`, PENDING
  - Falsified if: an opcode pops a different number of values in the executor than this reports
- `Broiler.VM.Profile.JavaScript.Format.JavaScriptOpcodes.PushCount(JavaScriptOpcode)` in `src/Broiler.VM.Profile.JavaScript.Format/JavaScriptOpcode.cs` - Security=High, Spec=none cited, `2E9BD0`, PENDING
  - Falsified if: an opcode pushes a different number of values in the executor than this reports
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.EvalWithPrivateNamesRequestMark` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `938FDC`, PENDING
  - Falsified if: a payload this mark begins is read as anything but eval code with its flags, its visible private names and its source, or a source that begins with this byte is sent as a program
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.EvalRequest(EvalRequestFlags, string, System.Collections.Generic.IReadOnlyList<string>)` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `3F34FB`, PENDING
  - Falsified if: the payload does not read back, through TryReadEvalRequest, as the flags, the names in their order and the source it was given
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.TryReadEvalRequest(System.ReadOnlySpan<byte>, out EvalRequestFlags, out string, out System.Collections.Generic.IReadOnlyList<string>)` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `4723B2`, PENDING
  - Falsified if: a malformed payload is answered true, or a well-formed one false or with other flags, names or source than were written
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.FunctionRequestMark` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `707A26`, PENDING
  - Falsified if: a payload this mark begins is read as anything but a dynamic function's kind, parameters and body, or a guest String that begins with this byte is sent as a program
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.FunctionSource(FunctionRequestKind, string, string)` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `61A1B3`, PENDING
  - Falsified if: the source differs from the one the Function constructor assembled before this method existed for the same kind, parameters and body
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.FunctionRequest(FunctionRequestKind, string, string)` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `FFCA41`, PENDING
  - Falsified if: the payload does not read back, through TryReadFunctionRequest, as the kind and texts it was given
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.TryReadFunctionRequest(System.ReadOnlySpan<byte>, out FunctionRequestKind, out string, out string)` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `397211`, PENDING
  - Falsified if: a malformed payload is answered true, or a well-formed one with another kind or other texts than were written
- `Broiler.VM.Profile.JavaScript.Format.JsFormat.ScriptRequestMark` in `src/Broiler.VM.Profile.JavaScript.Format/JsFormat.cs` - Security=High, Spec=none cited, `F9CFC2`, PENDING
  - Falsified if: a guest-initiated load can send a payload that begins with this byte
- `Broiler.VM.Profile.JavaScript.Format.JsNativeValues` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeEmitter.cs` - Security=High, Spec=none cited, `5F6922`, PENDING
  - Falsified if: an arithmetic operation over ordinary Numbers produces either of these bit patterns
- `Broiler.VM.Profile.JavaScript.Format.JsNativeValues.UninitialisedBits` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeEmitter.cs` - Security=High, Spec=none cited, `10ECDD`, PENDING
  - Falsified if: a realm binding is readable by emitted code before an initialiser stored to it
- `Broiler.VM.Profile.JavaScript.Format.JsNativeAbiProbe` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeEmitter.cs` - Security=High, Spec=none cited, `68CB0A`, PENDING
  - Falsified if: a field offset here differs from the offset the trampoline that fills it computes
- `Broiler.VM.Profile.JavaScript.Format.JsNativeAbiProbeLayout` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeEmitter.cs` - Security=High, Spec=none cited, `A42497`, PENDING
  - Falsified if: an offset here differs from the offset the runtime gives that field
- `Broiler.VM.Profile.JavaScript.Format.JsNativeFrame` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeFrame.cs` - Security=High, Spec=none cited, `B132E7`, PENDING
  - Falsified if: a field of this structure holds a reference the collector traces, or its declared offsets differ from the layout the runtime gives it
- `Broiler.VM.Profile.JavaScript.Format.JsNativeScan` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeScan.cs` - Security=High, Spec=none cited, `31ACE8`, PENDING
  - Falsified if: a payload this scan accepts carries a byte no backend of this build could have emitted
- `Broiler.VM.Profile.JavaScript.Format.JsNativeScan.Scan(JsNativeArchitecture, byte[], JsNativeSymbolRow[], uint, System.Collections.Generic.ICollection<string>?)` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeScan.cs` - Security=High, Spec=none cited, `E9805F`, PENDING
  - Falsified if: a byte sequence no backend of this build can emit is accepted, or a sequence one of them emits is refused
- `Broiler.VM.Profile.JavaScript.Format.JsNativeTemplates` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeTemplates.cs` - Security=High, Spec=none cited, `14F65E`, PENDING
  - Falsified if: a template here differs from the bytes the encoder method it names emits, or a byte sequence a backend emits matches no template here
- `Broiler.VM.Profile.JavaScript.Format.JsNativeTemplates.Admits(JsNativeFieldKind, long)` in `src/Broiler.VM.Profile.JavaScript.Format/JsNativeTemplates.cs` - Security=High, Spec=none cited, `CEE484`, PENDING
  - Falsified if: a value no backend of this build asks an encoder for is admitted by one of these arms
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=Critical, Spec=none cited, `5FD144`, PENDING
  - Falsified if: a height or depth it answers is not the verifier's at that instruction, or a binding it keeps out of the scope records can be reached from outside the activation
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.IsSuspension(JsOpcode)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=Critical, Spec=none cited, `BC9016`, PENDING
  - Falsified if: an arm of the dispatch loop can suspend its frame and its opcode is not one of these
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.JsUnitLayout(int, int, int, int[], int[], int, int, int[], int[], int)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=High, Spec=none cited, `B2AA9F`, PENDING
  - Falsified if: a field is given another value than TryRead found
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.Unreached` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=High, Spec=none cited, `9EC458`, PENDING
  - Falsified if: something outside the activation can hold the record of a depth at or above it
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.HeightAt(int)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=Critical, Spec=none cited, `782F5C`, PENDING
  - Falsified if: it answers a height for an offset outside the unit or not an instruction start, or a height other than the verifier's abstract height there
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.DepthAt(int)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=High, Spec=none cited, `74F33E`, PENDING
  - Falsified if: it answers a depth other than the verifier's scope depth at a reached instruction
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.ResidentBaseOf(int)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=Critical, Spec=none cited, `941DCD`, PENDING
  - Falsified if: two resident environments share a word, a resident word overlaps the arguments or the operand stack, or a depth a closure, an eval, a with, a name search or a mapped arguments object can reach answers a word
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.ResidentSlotsOf(int)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=High, Spec=none cited, `3D2019`, PENDING
  - Falsified if: it answers fewer words than an instance of the environment at that depth declares
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.TryRead(JsNativeProgramImage, int, bool, out JsUnitLayout, out string)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=Critical, Spec=none cited, `E76022`, PENDING
  - Falsified if: a depth is resident that a closure, an eval, a with, a name search or a mapped arguments object can reach
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.Walk(JsNativeProgramImage, int, int, int, int[], int[], out string)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=Critical, Spec=none cited, `7D275C`, PENDING
  - Falsified if: it answers a height or depth at an instruction other than the verifier's, or accepts a join of two different states
- `Broiler.VM.Profile.JavaScript.Format.JsUnitLayout.Seed(int, int, int, int, int[], int[], System.Collections.Generic.Stack<int>, out string)` in `src/Broiler.VM.Profile.JavaScript.Format/JsUnitLayout.cs` - Security=High, Spec=none cited, `732B2F`, PENDING
  - Falsified if: it records a state at an offset outside the unit, or accepts a second state that differs from the first
- `Broiler.VM.Profile.JavaScript.JavaScriptReadAdapter` in `src/Broiler.VM.Profile.JavaScript/JavaScriptDiagnostics.cs` - Security=High, Spec=none cited, `09884A`, PENDING
  - Falsified if: a charge made through this adapter reaches a dimension other than the one named, or a released byte count is charged rather than released
- `Broiler.VM.Profile.JavaScript.JavaScriptInstance` in `src/Broiler.VM.Profile.JavaScript/JavaScriptExecutor.cs` - Security=High, Spec=none cited, `E818FA`, PENDING
  - Falsified if: two instances over one shared handle observe each other's locals, or any instance state is reachable from that handle
- `Broiler.VM.Profile.JavaScript.JavaScriptContinuation` in `src/Broiler.VM.Profile.JavaScript/JavaScriptExecutor.cs` - Security=High, Spec=none cited, `38E70F`, PENDING
  - Falsified if: this milestone constructs one, or a resume presented with one is answered as anything but a contract violation
- `Broiler.VM.Profile.JavaScript.JavaScriptExecutor` in `src/Broiler.VM.Profile.JavaScript/JavaScriptExecutor.cs` - Security=High, Spec=none cited, `E9D7AE`, PENDING
  - Falsified if: any input makes a member here throw, or an answer is produced that is not one of the five step kinds
- `Broiler.VM.Profile.JavaScript.JavaScriptExecutor.Instantiate(VmVerifiedArtifact, CancellationToken)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptExecutor.cs` - Security=High, Spec=none cited, `EBAA11`, PENDING
  - Falsified if: a handle this profile did not verify produces an instance
- `Broiler.VM.Profile.JavaScript.JavaScriptExecutor.Invoke(IVmInstanceState, in VmInvocationRequest, CancellationToken)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptExecutor.cs` - Security=High, Spec=none cited, `80552B`, PENDING
  - Falsified if: an unknown entry point is reported as anything but a language fault, or a foreign instance state runs
- `Broiler.VM.Profile.JavaScript.JavaScriptExecutor.Run(JavaScriptInstance, int)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptExecutor.cs` - Security=High, Spec=none cited, `1C127C`, PENDING
  - Falsified if: the operand stack is sized from anything but the maximum the verifier computed, or an index used here was not proved in range before execution
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `EA198F`, PENDING
  - Falsified if: a second static accessor or an aggregate profile-listing type appears in this graph, or the descriptor accepts a manifest this build does not implement
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.TurnEntryPoint` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `E75436`, PENDING
  - Falsified if: a turn runs outside a step, or reaches an embedder no composition registered
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.MaxUnchargedWork` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `FF262C`, PENDING
  - Falsified if: the declaration's uncharged-work row and this constant disagree
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.HostSurfaceBindingIndex` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `F33DA9`, PENDING
  - Falsified if: a realm carries a host object in a composition that did not register this slot
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.SourceProviderCapability` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `0E9FDF`, PENDING
  - Falsified if: this profile obtains executable bytes by any route but a provider registered under this identity
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.ResolveCapability` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `D7A399`, PENDING
  - Falsified if: this profile opens a file, follows a specifier, or honours a module request the host was not asked to rule on
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.HostSurfaceCapability` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `FA1E2A`, PENDING
  - Falsified if: this profile invokes this binding rather than only asking whether it is bound
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.DescriptorAdmitting(params VmFeatureManifestId[])` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `A90981`, PENDING
  - Falsified if: a descriptor built here accepts an optional surface its caller did not name
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.DescriptorReEmittingWith(IJsNativeEmitter, params VmFeatureManifestId[])` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `AF83C0`, PENDING
  - Falsified if: a descriptor built here admits a native payload whose bytes its emitter does not reproduce
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.DescriptorComposing(JsComposition)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `383947`, PENDING
  - Falsified if: a descriptor built here admits the internationalization surface without its data, or builds an Intl from data it was not handed
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.DescriptorHostingRealms(IJsHostSurface, params VmFeatureManifestId[])` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `EA065A`, PENDING
  - Falsified if: a descriptor built here installs a surface in a runtime that registered no permission
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.DescriptorSweepingFinalization(IJsHostSurface?, params VmFeatureManifestId[])` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `C32B6B`, PENDING
  - Falsified if: a descriptor built here sweeps anywhere but at a host drain or step, or a descriptor built by any other door sweeps at all
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.DescriptorOverUniversalBytecode(Broiler.VM.Ubc.UbcForm, JsComposition?)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `D7B19A`, PENDING
  - Falsified if: an artifact runs in a form other than the one named
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.Build(ImmutableArray<string>, IJsNativeEmitter?, IJsHostSurface?, bool, bool, IJsIntlData?, Broiler.VM.Ubc.UbcInstructionCounts?, string?)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `8FBEC6`, PENDING
  - Falsified if: a row here disagrees with decision JSD-0004 or JSD-0008 without a dated record of the correction
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.Defaults()` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `B1B19D`, PENDING
  - Falsified if: a default here is zero on a dimension this profile declares inapplicable, or any default exceeds its maximum
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.UniversalDefaults(bool)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `616957`, PENDING
  - Falsified if: a dimension other than AllocatedBytes, LiveBytes, VerifierWork, ArtifactBytes and NestedLoadBytes differs from the profile's own defaults, or a default exceeds its maximum
- `Broiler.VM.Profile.JavaScript.JavaScriptProfile.Matrix()` in `src/Broiler.VM.Profile.JavaScript/JavaScriptProfile.cs` - Security=High, Spec=none cited, `AAA8EB`, PENDING
  - Falsified if: a row says charged for a dimension no code path charges, or inapplicable for one that is reachable
- `Broiler.VM.Profile.JavaScript.JavaScriptValue.ToInt32()` in `src/Broiler.VM.Profile.JavaScript/JavaScriptValue.cs` - Security=High, Spec=none cited, `0FCB4A`, PENDING
  - Falsified if: ToInt32 of 2147483648 is not -2147483648, or of NaN or an infinity is not 0
- `Broiler.VM.Profile.JavaScript.JavaScriptValue.ToUint32()` in `src/Broiler.VM.Profile.JavaScript/JavaScriptValue.cs` - Security=High, Spec=none cited, `975A59`, PENDING
  - Falsified if: ToUint32 of -1 is not 4294967295, or of a value above 2^53 disagrees with the specification's modulo
- `Broiler.VM.Profile.JavaScript.JavaScriptValue.StrictlyEquals(JavaScriptValue)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptValue.cs` - Security=High, Spec=none cited, `4BA1F7`, PENDING
  - Falsified if: NaN is strictly equal to itself, or +0 is not strictly equal to -0, or 1 is strictly equal to true
- `Broiler.VM.Profile.JavaScript.JavaScriptValue.LessThan(JavaScriptValue, JavaScriptValue)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptValue.cs` - Security=High, Spec=none cited, `C91DA6`, PENDING
  - Falsified if: any relational comparison involving NaN answers true
- `Broiler.VM.Profile.JavaScript.JavaScriptProgram` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `7FCF90`, PENDING
  - Falsified if: anything reachable from this state can be mutated after verification returns, or two runtimes sharing one handle observe each other through it
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `76B52E`, PENDING
  - Falsified if: any input makes Verify throw, or a check this class performs can be reached for the first time during execution
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.Verify(in VmArtifactDescriptor, ReadOnlySpan<byte>, IVmVerificationContext, CancellationToken)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `DF40E5`, PENDING
  - Falsified if: a payload byte is read on a path that answers UnsupportedProfile
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.ReadAndCheckManifest(in VmArtifactDescriptor, ref VmBoundedReader)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `8F409F`, PENDING
  - Falsified if: an artifact naming an unaccepted manifest verifies, or the two mismatches report the same diagnostic code
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.ReadSection(ref VmBoundedReader, in VmReadBounds, JavaScriptReadAdapter, ref uint, ref SectionSet, uint, CancellationToken)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `BDD2F7`, PENDING
  - Falsified if: a section body is read before its kind's order and uniqueness are checked, or an unknown kind is skipped rather than refused
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.ReadLimits(ref VmBoundedReader, ref SectionSet)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `44D3AC`, PENDING
  - Falsified if: a declared maximum is used before its ceiling comparison
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.ReadReserved(ref VmBoundedReader, JavaScriptDiagnosticCode)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `3469E2`, PENDING
  - Falsified if: a reserved section carrying a non-zero count verifies
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.Link(ref SectionSet, in VmReadBounds, JavaScriptReadAdapter)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `5B4895`, PENDING
  - Falsified if: an artifact admitted here contains a jump to a non-boundary, a join whose two heights differ, an unreachable instruction, or a path that reaches the end of the code without returning
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.InvalidInCode(VmReason, JavaScriptDiagnosticCode, ulong, in SectionSet)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `B800EB`, PENDING
  - Falsified if: a code-section offset is reported with the artifact-relative section index, or a read-stage offset with a section index
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.Stopped(CancellationToken)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `6383D8`, PENDING
  - Falsified if: a wall-clock exhaustion during verification is reported as a cancellation, or a cancellation as a resource exhaustion
- `Broiler.VM.Profile.JavaScript.JavaScriptVerifier.FromReader(ref VmBoundedReader, ulong)` in `src/Broiler.VM.Profile.JavaScript/JavaScriptVerifier.cs` - Security=High, Spec=none cited, `B519B7`, PENDING
  - Falsified if: a ceiling breach is mapped onto an invalid artifact, or a framing failure onto a resource exhaustion
- `Broiler.VM.Profile.JavaScript.JsActivation` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=Critical, Spec=none cited, `5DF6F9`, PENDING
  - Falsified if: an object a routine touches is reachable only from an emitted frame
- `Broiler.VM.Profile.JavaScript.JsActivation.JsActivation(JsEngine, JsProgram, int, JsEnvironment?, JsValue, JsValue[], JsScriptFunction?, JsValue, JsCell?, JsFrame?)` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `DA9A70`, PENDING
  - Falsified if: an activation is created with entry values other than the ones the dispatch loop was called with
- `Broiler.VM.Profile.JavaScript.JsActivation.Code` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `FC891D`, PENDING
  - Falsified if: this is any array other than the program's own code section
- `Broiler.VM.Profile.JavaScript.JsActivation.Stack` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `5C6FE1`, PENDING
  - Falsified if: a step runs over a stack other than the one the entry built or borrowed from the frame
- `Broiler.VM.Profile.JavaScript.JsActivation.Scopes` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `A0CC86`, PENDING
  - Falsified if: a step runs over a scope list other than the one the entry built or borrowed from the frame
- `Broiler.VM.Profile.JavaScript.JsActivation.Sp` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `1FED1E`, PENDING
  - Falsified if: a step starts at a height other than the one the previous step or the entry stopped at
- `Broiler.VM.Profile.JavaScript.JsActivation.Pc` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=Critical, Spec=none cited, `4E6E02`, PENDING
  - Falsified if: a handler starts a step at any offset other than this one
- `Broiler.VM.Profile.JavaScript.JsActivation.Exited` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `05335F`, PENDING
  - Falsified if: a handler runs an instruction after the activation exited
- `Broiler.VM.Profile.JavaScript.JsActivation.Prepaid` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `8F2832`, PENDING
  - Falsified if: an instruction of an activation this is true for runs uncharged
- `Broiler.VM.Profile.JavaScript.JsActivation.Made` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `AF1B46`, PENDING
  - Falsified if: a call that is not a construction answers it
- `Broiler.VM.Profile.JavaScript.JsActivation.Plane()` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `DE3496`, PENDING
  - Falsified if: it is a plane over a stack this activation had before
- `Broiler.VM.Profile.JavaScript.JsActivation.Landed` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `3B3559`, PENDING
  - Falsified if: a step that landed leaves this false, or one that did not land leaves it true
- `Broiler.VM.Profile.JavaScript.JsActivation.Pending` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=High, Spec=none cited, `C651DA`, PENDING
  - Falsified if: an exception a step caught is dropped rather than raised by the managed frame that entered the emitted code
- `Broiler.VM.Profile.JavaScript.JsActivation.Caller` in `src/Broiler.VM.Profile.JavaScript/JsActivation.cs` - Security=Critical, Spec=none cited, `B4D511`, PENDING
  - Falsified if: a called activation names none, or one other than the activation whose call it is
- `Broiler.VM.Profile.JavaScript.JsArray.TryShift(int, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsArray.cs` - Security=High, Spec=none cited, `DAAE74`, PENDING
  - Falsified if: the array differs afterwards from one whose elements were moved one by one
- `Broiler.VM.Profile.JavaScript.JsArray.TryDrop(int)` in `src/Broiler.VM.Profile.JavaScript/JsArray.cs` - Security=High, Spec=none cited, `CAEA90`, PENDING
  - Falsified if: an element that may not be deleted is dropped, or one the array holds elsewhere is left
- `Broiler.VM.Profile.JavaScript.JsArray.SetDense(int, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsArray.cs` - Security=High, Spec=none cited, `20FD84`, PENDING
  - Falsified if: an element of another array, or one past those there are, is written
- `Broiler.VM.Profile.JavaScript.JsArray.Move(JsLaid)` in `src/Broiler.VM.Profile.JavaScript/JsArray.cs` - Security=High, Spec=none cited, `92E834`, PENDING
  - Falsified if: an element was not copied, or a value is still read from here
- `Broiler.VM.Profile.JavaScript.JsBigInt.Policy` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `CE45A3`, PENDING
  - Falsified if: an operation runs under another policy than MaximumBits, or a value the policy refuses is constructed
- `Broiler.VM.Profile.JavaScript.JsBigInt.JsBigInt(BigInteger)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `BCC7BF`, PENDING
  - Falsified if: an instance holding a magnitude wider than MaximumBits is constructed
- `Broiler.VM.Profile.JavaScript.JsBigInt.FromConstant(bool, ReadOnlySpan<byte>)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `7FD4A2`, PENDING
  - Falsified if: a payload decodes to an integer other than the one its bytes spell
- `Broiler.VM.Profile.JavaScript.JsBigInt.ToDecimalString(WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `126ABC`, PENDING
  - Falsified if: a wider BigInt is converted to text for the same charge as a narrower one, or the text differs from the integer
- `Broiler.VM.Profile.JavaScript.JsBigInt.ToRadixString(int, WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `5A9097`, PENDING
  - Falsified if: a wider BigInt is converted for the same charge as a narrower one, or the digits differ from the integer in that radix
- `Broiler.VM.Profile.JavaScript.JsBigInt.Of(ResultStatus, BigInteger)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `102039`, PENDING
  - Falsified if: a status other than Completed answers a value, or a Completed result is dropped
- `Broiler.VM.Profile.JavaScript.JsBigInt.Multiply(JsBigInt, JsBigInt, WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `7119BF`, PENDING
  - Falsified if: a product the operands' widths prove too wide is computed before it is refused
- `Broiler.VM.Profile.JavaScript.JsBigInt.Power(JsBigInt, JsBigInt, WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `049FCE`, PENDING
  - Falsified if: a power the operands prove too wide is multiplied out before it is refused
- `Broiler.VM.Profile.JavaScript.JsBigInt.ShiftLeft(JsBigInt, JsBigInt, WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `19840A`, PENDING
  - Falsified if: a shift the widths prove too wide allocates before it is refused
- `Broiler.VM.Profile.JavaScript.JsBigInt.ShiftRight(JsBigInt, JsBigInt, WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `5695F9`, PENDING
  - Falsified if: a shift the widths prove too wide allocates before it is refused
- `Broiler.VM.Profile.JavaScript.JsBigInt.AsUintN(ulong, JsBigInt, WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `769C52`, PENDING
  - Falsified if: a negative value modulo a width past the ceiling allocates before it is refused
- `Broiler.VM.Profile.JavaScript.JsBigInt.ToNumber(WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `278CFC`, PENDING
  - Falsified if: a BigInt converts to a Number other than the nearest one with ties to even, or a value at or past 2 ** 1024 - 2 ** 970 converts to a finite Number
- `Broiler.VM.Profile.JavaScript.JsBigInt.CompareToNumber(double, WorkCharge)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `077ACE`, PENDING
  - Falsified if: a BigInt and a Number compare other than their mathematical values do, or either is rounded to compare
- `Broiler.VM.Profile.JavaScript.JsBigInt.TryParseStringInteger(string, WorkCharge, out JsBigInt?, out int)` in `src/Broiler.VM.Profile.JavaScript/JsBigInt.cs` - Security=High, Spec=none cited, `7D08EE`, PENDING
  - Falsified if: a text outside StringIntegerLiteral answers a value, or a value past the ceiling is answered rather than reported with its sign
- `Broiler.VM.Profile.JavaScript.JsElements.ReadValue(byte[], int, JsElementKind, bool)` in `src/Broiler.VM.Profile.JavaScript/JsBinary.cs` - Security=High, Spec=none cited, `14E1E9`, PENDING
  - Falsified if: a BigInt64 element reads as anything but the two's-complement integer of its eight bytes, a BigUint64 element as anything but their unsigned integer, or either as a Number
- `Broiler.VM.Profile.JavaScript.JsElements.BigIntElement(JsElementKind, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsBinary.cs` - Security=High, Spec=none cited, `64D478`, PENDING
  - Falsified if: a BigInt64 element reads as anything but the two's-complement integer of its bits, or a BigUint64 element as anything but their unsigned integer
- `Broiler.VM.Profile.JavaScript.JsElements.WriteValue(byte[], int, JsElementKind, JsValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsBinary.cs` - Security=High, Spec=none cited, `1F0293`, PENDING
  - Falsified if: a BigInt element stores anything but its value modulo 2**64, or a value of the other content type is stored rather than refused
- `Broiler.VM.Profile.JavaScript.JsElements.ElementOf(JsElementKind, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsBinary.cs` - Security=High, Spec=none cited, `50F640`, PENDING
  - Falsified if: a BigInt kind stores a value converted from a Number, a String or an object on this engine-less path
- `Broiler.VM.Profile.JavaScript.JsArrayBuffer.Pin(JsMemory, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsBinary.cs` - Security=High, Spec=none cited, `83954F`, PENDING
  - Falsified if: a block goes on naming bytes this buffer has let go of
- `Broiler.VM.Profile.JavaScript.JsArrayBuffer.TryReplaceStorage(byte[])` in `src/Broiler.VM.Profile.JavaScript/JsBinary.cs` - Security=High, Spec=none cited, `073D97`, PENDING
  - Falsified if: a resize is committed on a fixed-length or detached buffer, past the maximum, or loses a byte of the common prefix or exposes a stale byte past it
- `Broiler.VM.Profile.JavaScript.JsCellUnit` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `64930F`, PENDING
  - Falsified if: a step names a cell past Cells, or a binding something outside the activation reaches is one of them
- `Broiler.VM.Profile.JavaScript.JsCellUnit.StepOf(int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `DE52A7`, PENDING
  - Falsified if: it answers a step written for another instruction
- `Broiler.VM.Profile.JavaScript.JsTypedCosts` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `68FD41`, PENDING
  - Falsified if: an amount differs from what the typed body spends on the same path
- `Broiler.VM.Profile.JavaScript.JsTypedCosts.Read(JsUniversalCode, int, int, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `2BEEEF`, PENDING
  - Falsified if: a cost is another instruction's, or splits an instruction anywhere but after the last of it that can throw
- `Broiler.VM.Profile.JavaScript.JsCellLowering` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `E675CB`, PENDING
  - Falsified if: a step reads an operand after something wrote over it, a load happens in another order than the instructions say, or an instruction's fuel is counted twice or never
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Lower(JsNativeProgramImage, string[], int, int, JsTypedCosts?, List<UbcCellStep>)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `7FAD1D`, PENDING
  - Falsified if: it depends on anything but the program
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Keeps(int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `27CAE4`, PENDING
  - Falsified if: an instruction loads an argument from a cell past those set aside
- `Broiler.VM.Profile.JavaScript.JsCellLowering.HandsOn(JsFormat.FunctionFlags, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `E8AC6D`, PENDING
  - Falsified if: somebody finds the mark where the object should be, or the object made late says otherwise than one made at once
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Renames(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `7262F3`, PENDING
  - Falsified if: an instruction runs before the ones found that does not stand before them, or those run twice or not at all, or give the object to a parameter it is joined to
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Own(int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `318CCC`, PENDING
  - Falsified if: a slot of another scope is answered as one of the function's own
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Taker(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `4B9924`, PENDING
  - Falsified if: another instruction reads or copies the operand
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Typed(JsTypedCosts)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `02FC21`, PENDING
  - Falsified if: a parameter that is no Number reaches the body counted as if all were
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Begins()` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `494D10`, PENDING
  - Falsified if: a miss goes anywhere but to the first instruction of the body that assumes nothing
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Bound(int, bool)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `79F27E`, PENDING
  - Falsified if: a binding is called known on a path that never gave it a value
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Binding(int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `74603E`, PENDING
  - Falsified if: a slot past its record's own is given a cell of the next
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Outward(int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `6C17E1`, PENDING
  - Falsified if: a depth that is cells is counted as a record
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Assign(int, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `F577F6`, PENDING
  - Falsified if: the cell holds another value afterwards than the place stood for
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Stands(int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `6A38DD`, PENDING
  - Falsified if: a place only a routine can read is answered as one a step can
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Vacate(int, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `CBDAA4`, PENDING
  - Falsified if: an operand still stands in the cell when it is written
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Home(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `F47354`, PENDING
  - Falsified if: another operand's value is written over
- `Broiler.VM.Profile.JavaScript.JsCellLowering.HomeAll(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `890A01`, PENDING
  - Falsified if: an operand below the count is not in its own cell afterwards
- `Broiler.VM.Profile.JavaScript.JsCellLowering.LoadLate(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `808F69`, PENDING
  - Falsified if: a load is made after something that can be seen and stood behind it
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Towards(int, ref int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `CEFD77`, PENDING
  - Falsified if: a value goes to a variable the instructions after it do not store it in, or one that is still read
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Write()` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `8C0537`, PENDING
  - Falsified if: an instruction something arrives at has no step of its own, or a step relies there on what fell into it
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Waits()` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `397EA3`, PENDING
  - Falsified if: an operand's cell past the number is read later without having been written
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Instruction(int, ref int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `FAB49B`, PENDING
  - Falsified if: an instruction is written as another, or its operands are taken in another order
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Require(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `7E77B3`, PENDING
  - Falsified if: a load of a binding with no value goes on
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Entered(int, ref int, int, bool)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `EC2A00`, PENDING
  - Falsified if: an operand is read after another one's reading could have changed it
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Acts(string, int, out int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `DB089A`, PENDING
  - Falsified if: the cost is another than the call and the built-in charge
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Handed(int, ref int, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `971E93`, PENDING
  - Falsified if: emitted code enters a function with the arguments of the frame though the call was given something else
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Key(int, ref int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `C5CF48`, PENDING
  - Falsified if: a key that is an object is left as it is, or is converted before a base that has no properties is refused
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Computes(int, UbcCellOperation)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `3F3CCD`, PENDING
  - Falsified if: the operands are called numbers known here and are not
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Take(bool, out int, out int, out ulong, out long)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `03F7B8`, PENDING
  - Falsified if: the routine is told of another operand than the step computes with
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Compared(int, ref int, UbcCellOperation, JsCellRoutine)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `52305F`, PENDING
  - Falsified if: the jump or the value has the sense of another comparison than the instruction's
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Does(int, ref int, JsCellRoutine, int, int, int, params ReadOnlySpan<int>)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `9A4D56`, PENDING
  - Falsified if: a routine is told another operand, or an operand it leaves is not where it was
- `Broiler.VM.Profile.JavaScript.JsCellLowering.Goes(int, JsCellRoutine, int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `11E051`, PENDING
  - Falsified if: a value is left on the way that has none
- `Broiler.VM.Profile.JavaScript.JsCellLowering.InTailPosition(int)` in `src/Broiler.VM.Profile.JavaScript/JsCellLowering.cs` - Security=High, Spec=none cited, `B6CDBE`, PENDING
  - Falsified if: a call whose frame is still needed is written as one in tail position
- `Broiler.VM.Profile.JavaScript.JsCellRoutines` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=Critical, Spec=none cited, `407CCF`, PENDING
  - Falsified if: an exception leaves an entry point, or one does another's work
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.current` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `9BA4ED`, PENDING
  - Falsified if: an entry point reads a run of another thread, or one whose code has been left
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Run(JsEngine.JsCellRun, IUbcUnitRunner, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=Critical, Spec=none cited, `781C30`, PENDING
  - Falsified if: the run that was current is not current again afterwards
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Table()` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=Critical, Spec=none cited, `4F9FEB`, PENDING
  - Falsified if: a routine's address stands in another's place, or the array may move
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Settle(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `3D9F38`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Load(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `DCDED1`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadScoped(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `A7658B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadGlobal(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `FE1F24`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Unbound(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `3EFC43`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StoreScoped(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `19444C`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.InitialiseScoped(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `2D98FA`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StoreGlobal(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7983E6`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.PushScope(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `9C5279`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.PopScope(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `8ED2B3`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.CopyScope(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `B55CB5`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadArgument(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `31AA0D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.NewObject(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `3524D5`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.TypeOf(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7D0415`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Truth(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `DDA79D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Increment(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `4B48A6`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Decrement(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `0CEB0D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ToNumeric(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `C78172`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ToNumber(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `E0D697`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Negate(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `1DBEB6`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.BitwiseNot(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `0391A7`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Add(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `BDC173`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Subtract(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `5EBE47`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Multiply(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `9E0338`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Divide(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `52034B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Remainder(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `64836C`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Exponent(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `B2C2B5`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.BitwiseOr(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `BE45F1`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.BitwiseAnd(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `BF3FB2`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.BitwiseXor(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `641EF7`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ShiftLeft(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `117C3F`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ShiftRight(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `20196B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ShiftRightUnsigned(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `660D68`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LessThan(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7B3405`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LessThanOrEqual(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `F70A92`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.GreaterThan(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7BA4BF`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.GreaterThanOrEqual(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7B4D98`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StrictEquals(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `F73E26`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StrictNotEquals(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `414E3B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LooseEquals(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `36CCF2`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LooseNotEquals(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `4E2BDD`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.InstanceOf(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `D7C78D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.In(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `62BC19`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.GetProperty(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `BF8B29`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SetProperty(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `D96D0C`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.GetIndex(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `9DB360`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SetIndex(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `5DF25D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Call(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `BC6C93`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Construct(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `A82ACD`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Throw(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `D781D9`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.NewArguments(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7DF84B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadNewTarget(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `76AF1D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.RestArguments(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7A463E`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DeclareGlobal(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `815FFD`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DeclareLexical(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `612A7C`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.InitialiseLexical(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `A71CB8`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DeleteGlobal(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `5B2B99`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.PushObjectScope(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `EE27D0`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ResolveName(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `A08289`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadEvalName(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `809A1A`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StoreEvalName(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `6239B5`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadEvalNameWithBase(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `52C974`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DeleteEvalName(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `D4A2EB`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.WithBaseObject(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `72FFA2`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StoreEvalVariable(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `0F85DA`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SetEvalVariable(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `C3BA63`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.NewArray(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `6DD953`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.GetObjectBinding(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `439C9B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SetObjectBinding(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `05DD01`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DefineField(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `412DE8`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DefineIndexed(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `B9275F`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SetPrototypeLiteral(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `4224CE`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DefineAccessor(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `361AD9`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ArrayAppend(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `12185E`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ArrayHoles(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `40CB16`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SpreadArray(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `EAB501`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SpreadObject(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `A34B3E`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DeleteProperty(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `561DAA`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DeleteIndex(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7A7935`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Closure(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `718E66`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DefineMethod(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `BB8FF0`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadSuperProperty(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `51355D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadSuperPropertyKeepKey(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `1E6BF3`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StoreSuperProperty(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `AC1B2F`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.NewClass(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7FD18E`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DefineClassElement(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `F109A1`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.RunStaticElements(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `458886`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.NewPrivateName(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `A98C0F`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadPrivate(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `DB566B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.StorePrivate(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `0AE1D1`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.HasPrivate(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `CA0EC7`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SuperCall(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `61823D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SuperCallSpread(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `358F98`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.SuperCallForwarded(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `1F9ABF`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.RequireCoercible(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `CCA172`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ToPropertyKey(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `7ADFEC`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.GetTemplateObject(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `1C34A1`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.GetTemplateObjectWide(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `51E115`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ForInStart(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `EF2E77`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ForInNext(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `0D64BC`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateStart(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `EFD629`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateNext(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `EC6051`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateRest(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `FE7171`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateClose(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `C20F36`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateStartAsync(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `F4C932`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateNextAsync(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `C89971`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateAwaitStep(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `D44626`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateCloseAsync(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `19F1BB`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.IterateCloseCheck(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `353E37`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.LoadImport(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `650C4E`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ThrowImmutable(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `A20904`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ThrowReferenceError(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `CCF6C8`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ImportCall(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `387EAD`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ImportMeta(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `0B278B`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DisposeScope(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `D6D622`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DisposeAdd(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `CDE3B5`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DisposeFold(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `F1FABA`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DisposeStep(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `9F11DA`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.DisposeEnd(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `F4C94C`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.CallEval(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `FAA0B2`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.CallEvalSpread(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `6D754E`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.CallSpread(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `02AAB7`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.ConstructSpread(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `1F8E28`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.EnterBody(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `E14791`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.YieldDelegate(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `EB38BB`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Yield(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `46E8F2`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Await(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `6DA236`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Record(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `793D09`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Receiver(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `DDAE49`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Excess(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `B19C9D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Beside(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `614D4D`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCellRoutines.Exit(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsCellRoutines.cs` - Security=High, Spec=none cited, `60B859`, PENDING
  - Falsified if: an exception leaves it
- `Broiler.VM.Profile.JavaScript.JsCloneCarrier` in `src/Broiler.VM.Profile.JavaScript/JsClone.cs` - Security=High, Spec=none cited, `D07D0E`, PENDING
  - Falsified if: a carrier holds a JsObject, a JsValue or any other reference into the realm that produced it
- `Broiler.VM.Profile.JavaScript.JsCloneCarrier.MaxEntries` in `src/Broiler.VM.Profile.JavaScript/JsClone.cs` - Security=High, Spec=none cited, `8888D4`, PENDING
  - Falsified if: a serialization completes with more entries than this
- `Broiler.VM.Profile.JavaScript.JsCloneCarrier.MaxBytes` in `src/Broiler.VM.Profile.JavaScript/JsClone.cs` - Security=High, Spec=none cited, `7362FC`, PENDING
  - Falsified if: a serialization completes holding more bytes than this
- `Broiler.VM.Profile.JavaScript.JsCloneCarrier.ChargeFor(long, long)` in `src/Broiler.VM.Profile.JavaScript/JsClone.cs` - Security=High, Spec=none cited, `ECD920`, PENDING
  - Falsified if: the charge does not grow with the carrier's entries and copied bytes
- `Broiler.VM.Profile.JavaScript.JsCloneCarrier.TryClaimMoved()` in `src/Broiler.VM.Profile.JavaScript/JsClone.cs` - Security=High, Spec=none cited, `A72265`, PENDING
  - Falsified if: two adoptions of one carrier holding moved bytes both succeed
- `Broiler.VM.Profile.JavaScript.JsHostCloneCarrier` in `src/Broiler.VM.Profile.JavaScript/JsClone.cs` - Security=High, Spec=none cited, `B2EC01`, PENDING
  - Falsified if: a carrier exposes its graph, holds a reference into a realm, or is adopted by a realm of another profile build
- `Broiler.VM.Profile.JavaScript.JsFinalizationRegistryObject` in `src/Broiler.VM.Profile.JavaScript/JsCollections.cs` - Security=High, Spec=none cited, `66E399`, PENDING
  - Falsified if: a cleanup callback runs outside a host-requested drain, or any guest code runs from a CLR finalizer
- `Broiler.VM.Profile.JavaScript.JsFinalizationRegistryObject.Mark(JsEngine, IJsFinalizationEligibility)` in `src/Broiler.VM.Profile.JavaScript/JsCollections.cs` - Security=High, Spec=none cited, `3EB7E0`, PENDING
  - Falsified if: a registration is marked whose target the eligibility answered alive, or a marked registration is unmarked
- `Broiler.VM.Profile.JavaScript.JsEngine.ResumeAsync(JsAsyncCall, JsResumeMode, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Async.cs` - Security=High, Spec=none cited, `AFA905`, PENDING
  - Falsified if: an async call whose body is already on the interpreter's stack is resumed again, or a program that awaits without end is a hang rather than an exhaustion
- `Broiler.VM.Profile.JavaScript.JsEngine.EnqueueAsyncGenerator(JsValue, JsResumeMode, JsValue, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Async.cs` - Security=High, Spec=none cited, `CB6E30`, PENDING
  - Falsified if: a call of `next`, `return` or `throw` on an async generator answers anything but a promise, or two calls made before the first settles are answered out of order
- `Broiler.VM.Profile.JavaScript.JsEngine.ResumeAsyncGenerator(JsAsyncGenerator, JsResumeMode, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Async.cs` - Security=High, Spec=none cited, `97634E`, PENDING
  - Falsified if: an async generator whose body is on the interpreter's stack is resumed again, or an `await` inside an async generator body settles a request the way a `yield` does
- `Broiler.VM.Profile.JavaScript.JsEngine.DelegateAsync(JsFrame, JsValue[], ref int, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Async.cs` - Security=High, Spec=none cited, `197F48`, PENDING
  - Falsified if: an inner step of an async `yield*` reaches the outer body unawaited, or a `return` or a `throw` that arrives while one is suspended is not offered to the inner iterator first
- `Broiler.VM.Profile.JavaScript.JsEngine` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Atomics.cs` - Security=High, Spec=none cited, `7BBE7E`, PENDING
  - Falsified if: a blocking wait runs where the host did not say it may block, or an asynchronous waiter settles outside a host drain
- `Broiler.VM.Profile.JavaScript.JsEngine.WaitBlocking(JsSharedBlock, int, int, long, double)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Atomics.cs` - Security=High, Spec=none cited, `85560E`, PENDING
  - Falsified if: a blocking wait runs in an agent whose host did not say it may block, outlives its operation's allowance, or leaves its waiter in the list
- `Broiler.VM.Profile.JavaScript.JsEngine.Notify(JsSharedBlock, int, double)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Atomics.cs` - Security=High, Spec=none cited, `9A832B`, PENDING
  - Falsified if: a notification wakes a waiter on another index or block, or more waiters than it was asked to
- `Broiler.VM.Profile.JavaScript.JsEngine.SettleWaiters(bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Atomics.cs` - Security=High, Spec=none cited, `36E089`, PENDING
  - Falsified if: an asynchronous waiter's promise settles anywhere but at a host drain or step, or a drain waits past its allowance
- `Broiler.VM.Profile.JavaScript.JsEngine.ResolveEvalName(JsEnvironment, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Bindings.cs` - Security=High, Spec=none cited, `51634C`, PENDING
  - Falsified if: a name is answered from a slot the view's site row chain does not name, or from a record past a declarative binding of the same name
- `Broiler.VM.Profile.JavaScript.JsEngine.EvalPrivateNameDeclared(JsEnvironment, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Bindings.cs` - Security=High, Spec=none cited, `EC3089`, PENDING
  - Falsified if: it asks a with object or runs guest code, or answers true for a name no declarative row on the site's row chain names
- `Broiler.VM.Profile.JavaScript.JsEngine.EvalVisiblePrivateNames(JsProgram, JsEvalSite, JsEnvironment)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Bindings.cs` - Security=High, Spec=none cited, `4DE5C4`, PENDING
  - Falsified if: a name a class around the site declares is left out, a name no class around it declares is answered, a walk that cannot finish answers anything but null, or the walk charges fuel
- `Broiler.VM.Profile.JavaScript.JsEngine.WriteEvalName(JsEnvironment, string, JsValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Bindings.cs` - Security=High, Spec=none cited, `9A1600`, PENDING
  - Falsified if: a write through the map reaches a slot the map does not name, or succeeds on an immutable or uninitialised binding
- `Broiler.VM.Profile.JavaScript.JsEngine.ResolveName(JsEnvironment, int, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Bindings.cs` - Security=High, Spec=none cited, `9FC287`, PENDING
  - Falsified if: this walk answers with anything but an object a `PushObjectScope` placed on the chain
- `Broiler.VM.Profile.JavaScript.JsEngine.CallOwing(JsValue, JsValue, JsValue[])` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `C1CEC2`, PENDING
  - Falsified if: host code runs while the run still owes, or another amount is charged than the instructions and the call come to
- `Broiler.VM.Profile.JavaScript.JsEngine.EnterDepth()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `AB27F1`, PENDING
  - Falsified if: a call that passes it has not been probed, is past the counted bound without a RangeError, or has not taken one depth that LeaveCall gives back
- `Broiler.VM.Profile.JavaScript.JsEngine.Deeper()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `038420`, PENDING
  - Falsified if: a level is taken past the counted bound without a RangeError, or is kept once what took it has ended
- `Broiler.VM.Profile.JavaScript.JsEngine.NativeLevel` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `1E6884`, PENDING
  - Falsified if: disposing of it gives back other than the one level it stands for
- `Broiler.VM.Profile.JavaScript.JsEngine.NativeLevel.Dispose()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `09DD91`, PENDING
  - Falsified if: disposing of it gives back other than the one level it stands for
- `Broiler.VM.Profile.JavaScript.JsEngine.DeepenCall()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `D76A32`, PENDING
  - Falsified if: a call past the guest's ceiling or the host's is let through
- `Broiler.VM.Profile.JavaScript.JsEngine.EnterFrame()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `F2A7B7`, PENDING
  - Falsified if: a guest call that is a frame is charged otherwise than one through the host
- `Broiler.VM.Profile.JavaScript.JsEngine.depthHeld` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `B759FD`, PENDING
  - Falsified if: it is above the levels in use when the engine is not running
- `Broiler.VM.Profile.JavaScript.JsEngine.depthUsed` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `E3AEBB`, PENDING
  - Falsified if: it is not the number of calls that stand
- `Broiler.VM.Profile.JavaScript.JsEngine.ChargeDepth()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `DD3581`, PENDING
  - Falsified if: a level the meter refuses is entered
- `Broiler.VM.Profile.JavaScript.JsEngine.ReleaseDepth()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `79ABC0`, PENDING
  - Falsified if: a level is given back twice, or kept once no call stands
- `Broiler.VM.Profile.JavaScript.JsEngine.ReleaseKept()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `54B885`, PENDING
  - Falsified if: a level is given back that a call or a run still has
- `Broiler.VM.Profile.JavaScript.JsEngine.TryPayCalls(int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `B4A0D3`, PENDING
  - Falsified if: it answers true where a call would have met a ceiling, or charges another amount than the calls would have
- `Broiler.VM.Profile.JavaScript.JsEngine.LeaveCall()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `5C07BD`, PENDING
  - Falsified if: it is run other than once for each EnterDepth that returned
- `Broiler.VM.Profile.JavaScript.JsEngine.ExecuteCall(JsScriptFunction, JsCodeUnit, JsEnvironment, JsValue, JsValue[], JsValue, JsCell?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `6BB327`, PENDING
  - Falsified if: a recorded frame outlives its call, or a frame that is not a sloppy plain function's is recorded
- `Broiler.VM.Profile.JavaScript.JsEngine.LegacyCaller(JsScriptFunction)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `9915D3`, PENDING
  - Falsified if: it answers a strict function, a built-in, or a function that did not make the call
- `Broiler.VM.Profile.JavaScript.JsEngine.LegacyArguments(JsScriptFunction)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `8EA994`, PENDING
  - Falsified if: it answers an object for a function that is not running, or for a call other than its latest
- `Broiler.VM.Profile.JavaScript.JsEngine.InTailPosition(JsProgram, int, int, int, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `C72F91`, PENDING
  - Falsified if: a call is made from the loop while its caller's frame still has an instruction to run, a handler to land in, or a value to construct
- `Broiler.VM.Profile.JavaScript.JsEngine.BindParameters(JsProgram, JsCodeUnit, JsScriptFunction, JsFrame, JsValue, JsValue[])` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Calls.cs` - Security=High, Spec=none cited, `E1EDFC`, PENDING
  - Falsified if: a generator over a non-simple parameter list reports a binding failure at its first resumption rather than at its call
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.ArgumentsOf(View)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `7977BC`, PENDING
  - Falsified if: an element that the language joins to a parameter is not
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RestArguments(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `AF3FD2`, PENDING
  - Falsified if: the array has another element than the bytecode form's, or an element that was not paid for
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.WithBaseObject(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `3DC647`, PENDING
  - Falsified if: guest code is given the object a function's eval variables are kept in
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Closure(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `FDBA4B`, PENDING
  - Falsified if: the function sees another scope, this, new.target or home object than the one that made it has
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.LoadSuperProperty(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `0BF68B`, PENDING
  - Falsified if: the key is converted before the this binding or the home object is read
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.LoadSuperPropertyKeepKey(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `364AE5`, PENDING
  - Falsified if: the key is converted before the this binding or the home object is read
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.StoreSuperProperty(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `C5F153`, PENDING
  - Falsified if: the key is converted before the this binding or the home object is read
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.NewClass(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `C161CB`, PENDING
  - Falsified if: the class extends something other than its heritage
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.DefineClassElement(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `EFFBFF`, PENDING
  - Falsified if: an element is recorded for another class
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.NewPrivateName(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `A08BDA`, PENDING
  - Falsified if: two evaluations of one class share a private name
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.LoadPrivate(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `FA3078`, PENDING
  - Falsified if: an object without the name answers
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.StorePrivate(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `A10EA1`, PENDING
  - Falsified if: an object without the name is given it
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.SuperCall(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `16F6BB`, PENDING
  - Falsified if: the constructed object is not bound as this
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.SuperCallSpread(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `DD6FA4`, PENDING
  - Falsified if: the constructed object is not bound as this
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.SuperCallForwarded(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `12EE67`, PENDING
  - Falsified if: the constructed object is not bound as this
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.CallEval(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=Critical, Spec=none cited, `A4FFE6`, PENDING
  - Falsified if: a call of anything but the intrinsic is evaluated in the caller's scope, or a call of it is not
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.CallEvalSpread(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=Critical, Spec=none cited, `96A8A1`, PENDING
  - Falsified if: a call of anything but the intrinsic is evaluated in the caller's scope, or a call of it is not
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.CallSpread(long, long, long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `2917B5`, PENDING
  - Falsified if: a call in tail position leaves its frame on the stack
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.ConstructSpread(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `43FE8E`, PENDING
  - Falsified if: the constructor is given other arguments than the spread left
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Suspend(long, long, long, JsSuspension)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `093E24`, PENDING
  - Falsified if: a value of the frame's own is not in its cell when it comes back
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.EnterBody(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `6F0072`, PENDING
  - Falsified if: a body begins before its first value is asked for, or runs its parameters twice
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.YieldDelegate(long, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `7048D5`, PENDING
  - Falsified if: a resumption reaches another iterator than the one delegated to
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Active(View)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `4BE145`, PENDING
  - Falsified if: an arrow answers itself
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Replaces(View, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=High, Spec=none cited, `D3C62B`, PENDING
  - Falsified if: a frame is given up for a class constructor, a generator or an async function, or by one that constructs
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Evaluates(View, long, JsValue, JsValue, JsValue[], bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellInstructions.cs` - Security=Critical, Spec=none cited, `83F5FB`, PENDING
  - Falsified if: a call of anything but the intrinsic is evaluated in the caller's scope, or a call of it is not
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `0BE0F6`, PENDING
  - Falsified if: a frame is left standing when the run ends, or an exception crosses emitted code
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.JsCellRun(JsEngine)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `774824`, PENDING
  - Falsified if: a frame is left standing when the run ends, or an exception crosses emitted code
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Begin(JsProgram, int, JsEnvironment, int, JsValue, JsFrameBeside, JsValue[], int, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `D12D98`, PENDING
  - Falsified if: the run shares the domain, the limit or the depth of the one around it, or its frame lies over another
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Share(JsCellRun?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `343D62`, PENDING
  - Falsified if: emitted code finds another realm's domain, functions or receiver than those of the realm the run is in
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.End()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `26000E`, PENDING
  - Falsified if: the run around this one goes on with what this one shared
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Moved(byte*)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `F38388`, PENDING
  - Falsified if: the engine counts another depth than there are frames, or runs under another function's referrer
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Raise(Exception)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `291BB9`, PENDING
  - Falsified if: a throw is caught by a handler that does not cover where its frame stood
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.TryLand(byte*, int, JsValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `7743A5`, PENDING
  - Falsified if: a frame goes on in another scope than its handler's
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Pop(byte*)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `941CB0`, PENDING
  - Falsified if: what is kept beside a frame outlives it, or another frame's goes with it
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Beside(long)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `18A600`, PENDING
  - Falsified if: the frame returns anywhere but where it was entered from
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Keep(byte*, JsFrameBeside)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `08625C`, PENDING
  - Falsified if: the frame returns without what is kept beside it being let go of
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Alike(JsValueCell*, JsValueCell*, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `FB939D`, PENDING
  - Falsified if: it answers otherwise than the comparison of the two values, or answers one that is charged for
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Descends(JsValueCell*, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `DD1AFC`, PENDING
  - Falsified if: it answers otherwise than the instanceof of the bytecode form, or for a function whose Symbol.hasInstance a program defined
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.HandOn(View, JsScriptFunction, int, nint)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `90543B`, PENDING
  - Falsified if: the function gets another receiver or argument than `apply` with the frame's `arguments` gives it, or the call costs another amount or depth
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Make(View, JsValueCell*)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `1DB04D`, PENDING
  - Falsified if: the operand and the binding hold two objects, or one that says otherwise than one made when the function began
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.PassedAt(View, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `B62BC4`, PENDING
  - Falsified if: it answers another value than the object made when the function began would have now
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Forward(View, JsForwards, JsScriptFunction, int[], long, nint)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `E4139D`, PENDING
  - Falsified if: the function gets another receiver, argument, charge or depth than the built-in gives it, or a read of its arguments sees another depth
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Sparse(JsValue[], out uint)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `83AF49`, PENDING
  - Falsified if: it says so where the constructor makes elements or throws, or answers another length than it gives
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Enter(View, JsScriptFunction, in JsValue, int[], int, in JsValue?, nint, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `5C3C81`, PENDING
  - Falsified if: guest code runs between the first argument written and the frame's being entered
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Access(View, JsScriptFunction, int, ReadOnlySpan<int>, nint)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `6BE9B4`, PENDING
  - Falsified if: an accessor is entered that a call through the host would refuse, or with another receiver, value, charge or depth
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Above(View, JsScriptFunction, out ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `6F85B3`, PENDING
  - Falsified if: a frame is begun past the limit, or for a function of another realm
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Copy(View, int, JsValueCell*)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `5EEE0C`, PENDING
  - Falsified if: the cell holds another value than the place
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Entered(View, JsScriptFunction, JsUnitRow, ulong, byte*, in JsValue, JsValue[], ulong, nint, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `07E95F`, PENDING
  - Falsified if: a frame is entered with another receiver, scope, realm, referrer, depth or charge than a call through the host gives it
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Entered(View, JsScriptFunction, JsUnitRow, ulong, byte*, int, ReadOnlySpan<int>, JsValueCell*, JsValue[]?, int, ulong, nint, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `2A0350`, PENDING
  - Falsified if: a frame is entered with another receiver, scope, realm, referrer, depth or charge than a call through the host gives it
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Deepen()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `026756`, PENDING
  - Falsified if: a frame is entered that no depth was charged for
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Spare()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `501B20`, PENDING
  - Falsified if: a level is asked for that is not held already, or one past the guest's ceiling
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.CallInPlace(View, JsScriptFunction, JsValue, JsValue[], bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `E06F20`, PENDING
  - Falsified if: the frame given up is returned to, or its caller is not
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Passed()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `B86830`, PENDING
  - Falsified if: a frame that stands is not asked
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.View.Beside` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellRun.cs` - Security=High, Spec=none cited, `F8B97F`, PENDING
  - Falsified if: the frame returns anywhere but where it was entered from
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Lies(View, int, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `D90010`, PENDING
  - Falsified if: the operand names another object afterwards
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.TellField(byte*, int, int, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `230E7A`, PENDING
  - Falsified if: the table is told of a layout what the site is not to be told of it
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.Tell(byte*, int, int, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `C51501`, PENDING
  - Falsified if: the two ways of a site have one layout, or a way says what is not so of its layout
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberRead(View, int, JsObject, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `232089`, PENDING
  - Falsified if: emitted code reads another value than the lookup would find, or none where a getter answers
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberAccessor(byte*, JsObject, JsObject, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `75D097`, PENDING
  - Falsified if: the table is told of an accessor that something nearer to the subject hides
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberNoted(View, int, in JsValue, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `076BBE`, PENDING
  - Falsified if: a note is made of a value that may change, or be hidden, without the epoch moving
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberWrite(View, int, JsObject, string, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `1009D6`, PENDING
  - Falsified if: emitted code writes a property that is read-only, or where a setter answers
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.AccessorOf(JsObject, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `ED9CD3`, PENDING
  - Falsified if: it answers an object though one before it has the property, or may have it in a way its slots do not say
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberAdded(View, int, JsObject, JsShape, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `10AC6E`, PENDING
  - Falsified if: emitted code has an object be of a layout that does not say what was added to it
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberMaking(View, int, int, int, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `FA2765`, PENDING
  - Falsified if: emitted code makes a block with more fields than its size has, or takes it off another size's list
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberDescent(View, int, JsValueCell*, JsScriptFunction, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `C5F30A`, PENDING
  - Falsified if: the answer changes for that layout while the epoch stands: by the function's prototype property, its own symbols, or what either of the two inherits from
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberAppend(View, int, JsArray)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `F4B6C0`, PENDING
  - Falsified if: something up the chain has, or answers for, a property named by an index
- `Broiler.VM.Profile.JavaScript.JsEngine.JsCellRun.RememberGlobal(View, int, string, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.CellSites.cs` - Security=High, Spec=none cited, `963708`, PENDING
  - Falsified if: emitted code reads or writes a binding in its dead zone, a constant, or a property that is not plain data
- `Broiler.VM.Profile.JavaScript.JsEngine.RowsOf(JsMemory, JsProgram, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Cells.cs` - Security=High, Spec=none cited, `3F52FD`, PENDING
  - Falsified if: a row holds another unit's address, or an offset of arguments its cells do not have
- `Broiler.VM.Profile.JavaScript.JsEngine.RunOverCells(JsProgram, int, JsCellUnit, JsEnvironment?, JsValue, JsValue[], JsScriptFunction?, JsValue, JsCell?, JsFrame?, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Cells.cs` - Security=High, Spec=none cited, `2C2E45`, PENDING
  - Falsified if: an activation is entered at another instruction, height or scope than the bytecode form would enter it at
- `Broiler.VM.Profile.JavaScript.JsEngine.RunCells(JsProgram, int, JsEnvironment, int, JsValue, JsFrameBeside, JsValue[], int, int, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Cells.cs` - Security=High, Spec=none cited, `A3E0E2`, PENDING
  - Falsified if: a frame of the run stands after it
- `Broiler.VM.Profile.JavaScript.JsEngine.Resume(JsActivation, JsFrame)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Cells.cs` - Security=High, Spec=none cited, `4E54DC`, PENDING
  - Falsified if: a frame goes on anywhere but after the instruction it left at, or at the handler around that
- `Broiler.VM.Profile.JavaScript.JsEngine.TryLand(JsActivation, JsReturnSignal)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Cells.cs` - Security=High, Spec=none cited, `43C9EC`, PENDING
  - Falsified if: a finally that does not cover the offset runs, or one that does is passed over
- `Broiler.VM.Profile.JavaScript.JsEngine.ToNumberFromText(string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `887C51`, PENDING
  - Falsified if: a longer numeric string is read for the same charge as a shorter one
- `Broiler.VM.Profile.JavaScript.JsEngine.ToNumeric(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `5C1B6B`, PENDING
  - Falsified if: an object operand is converted to a primitive twice, or a BigInt reaches ToNumber through this operation
- `Broiler.VM.Profile.JavaScript.JsEngine.BigIntText(JsBigInt)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `88DC16`, PENDING
  - Falsified if: a wider BigInt is converted to text for the same charge as a narrower one
- `Broiler.VM.Profile.JavaScript.JsEngine.ToBigInt(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `66E934`, PENDING
  - Falsified if: a Number, undefined, null or a Symbol converts to a BigInt, or a String outside StringIntegerLiteral answers anything but a SyntaxError
- `Broiler.VM.Profile.JavaScript.JsEngine.PrimitiveToBigInt(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `3F8F47`, PENDING
  - Falsified if: a Number, undefined, null or a Symbol converts to a BigInt
- `Broiler.VM.Profile.JavaScript.JsEngine.StringToBigIntOrThrow(string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `6F23CC`, PENDING
  - Falsified if: a text outside StringIntegerLiteral answers a value, or a value past the ceiling is answered
- `Broiler.VM.Profile.JavaScript.JsEngine.NumberToBigInt(double)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `63282C`, PENDING
  - Falsified if: a Number that is not an integer converts to a BigInt, or an integral one converts to any integer but its own
- `Broiler.VM.Profile.JavaScript.JsEngine.ToElementValue(JsElementKind, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `574D3D`, PENDING
  - Falsified if: a BigInt kind accepts a Number, a Number kind accepts a BigInt, or either converts with the other content type's operation
- `Broiler.VM.Profile.JavaScript.JsEngine.BigIntToNumber(JsBigInt)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Conversions.cs` - Security=High, Spec=none cited, `37D187`, PENDING
  - Falsified if: a BigInt converts to a Number other than the nearest one with ties to even
- `Broiler.VM.Profile.JavaScript.JsEngine.Execute(JsProgram, int, JsEnvironment?, JsValue, JsValue[], JsScriptFunction?, JsValue, JsCell?, JsFrame?, string?, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Dispatch.cs` - Security=High, Spec=none cited, `69B28F`, PENDING
  - Falsified if: a program whose form differs from the engine's reaches ExecuteCore or emitted code
- `Broiler.VM.Profile.JavaScript.JsEngine.ExecuteCore<TMode>(JsProgram, int, JsEnvironment?, JsValue, JsValue[], JsScriptFunction?, JsValue, JsCell?, JsFrame?, JsActivation?, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Dispatch.cs` - Security=High, Spec=none cited, `E6EFD9`, PENDING
  - Falsified if: the entry instantiation runs an instruction, the one-step instantiation runs more or fewer than one, or the interpreted instantiation behaves differently from the loop before it was made generic
- `Broiler.VM.Profile.JavaScript.JsEngine.Evaluate(JsValue[], bool, JsFormat.FunctionFlags)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `978175`, PENDING
  - Falsified if: guest source becomes executable bytes without passing through the mediator
- `Broiler.VM.Profile.JavaScript.JsEngine.EvaluateFunction(JsFormat.FunctionRequestKind, string, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `7E6B9A`, PENDING
  - Falsified if: guest source becomes executable bytes without passing through the mediator, or the charge differs from one and the assembled source's UTF-8 bytes
- `Broiler.VM.Profile.JavaScript.JsEngine.RunProgramRequest(byte[])` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `29C2E6`, PENDING
  - Falsified if: an answer runs that is not a program of this profile, checked by the core, with a main entry, or a provider's refusal is answered other than as a SyntaxError
- `Broiler.VM.Profile.JavaScript.JsEngine.EvaluateDirect(JsProgram, int, int, JsEnvironment, int, JsValue[], JsValue, JsCell?, JsValue, JsScriptFunction?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `14E72F`, PENDING
  - Falsified if: a direct eval with no site row at a module's top level, or in a script body whose current record is not its entry record, evaluates the source instead of throwing an EvalError
- `Broiler.VM.Profile.JavaScript.JsEngine.EvaluateGlobal(string, JsFormat.EvalRequestFlags, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `9043CA`, PENDING
  - Falsified if: guest source becomes executable bytes without passing through the mediator, or a global evaluation's lexical declaration becomes a binding of the realm
- `Broiler.VM.Profile.JavaScript.JsEngine.EvaluateScript(string, string, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `8E57A6`, PENDING
  - Falsified if: a host script's source becomes executable bytes without passing through the mediator, or an answer that is not a script compiled under the requested strictness runs
- `Broiler.VM.Profile.JavaScript.JsEngine.LoadEvalCode(JsFormat.EvalRequestFlags, string, System.Collections.Generic.IReadOnlyList<string>?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `2F7BD6`, PENDING
  - Falsified if: guest source becomes executable bytes without passing through the mediator, or an answer that is not eval code compiled under the requested flags is returned
- `Broiler.VM.Profile.JavaScript.JsEngine.EvaluateAtSite(JsProgram, JsEvalSite, JsEnvironment, string, JsValue, JsCell?, JsValue, JsScriptFunction?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `32680A`, PENDING
  - Falsified if: guest source becomes executable bytes without passing through the mediator, or an answer that is not eval code compiled under the site's flags runs
- `Broiler.VM.Profile.JavaScript.JsEngine.EvalBoundary(JsEnvironment, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Eval.cs` - Security=High, Spec=none cited, `46ECBC`, PENDING
  - Falsified if: it answers a record that was not entered as an eval boundary
- `Broiler.VM.Profile.JavaScript.JsEngine.InstantiateEvalDeclarations(JsEvalView, JsEnvironment?, JsEvalDeclaration)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.EvalDeclarations.cs` - Security=High, Spec=none cited, `9CDD79`, PENDING
  - Falsified if: a binding is created in the caller's scope or on the global object before a later check of the same evaluation throws, or a declared name is made a binding past a lexical binding of the same name that is not a catch parameter
- `Broiler.VM.Profile.JavaScript.JsEngine.InstantiateGlobalDeclarations(JsScriptDeclaration)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.EvalDeclarations.cs` - Security=High, Spec=none cited, `25A998`, PENDING
  - Falsified if: a binding is created on the global object or in the global lexical environment before a later check of the same script throws, or a lexical declaration is admitted over an existing global lexical declaration or a non-configurable global property
- `Broiler.VM.Profile.JavaScript.JsEngine.SetEvalVariable(JsEnvironment, string, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.EvalDeclarations.cs` - Security=High, Spec=none cited, `3533CB`, PENDING
  - Falsified if: the binding is made anywhere but the given record's eval variables, is made not deletable, or a binding already there is not written
- `Broiler.VM.Profile.JavaScript.JsEngine.WriteEvalVariable(JsEnvironment, string, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.EvalDeclarations.cs` - Security=High, Spec=none cited, `423D5B`, PENDING
  - Falsified if: the write reaches a record other than the evaluation's variable environment, or writes a name its instantiation did not declare
- `Broiler.VM.Profile.JavaScript.JsEngine.Land(List<JsEnvironment>, JsValue[], ref int, ref int, JsRegion, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ExceptionHandling.cs` - Security=High, Spec=none cited, `C47FDB`, PENDING
  - Falsified if: a landing keeps a scope deeper than its region's, leaves the stack at any height but the region's plus the value, or resumes anywhere but the region's handler
- `Broiler.VM.Profile.JavaScript.JsEngine.TryLand(JsActivation, int, Exception)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ExceptionHandling.cs` - Security=Critical, Spec=none cited, `8A33AB`, PENDING
  - Falsified if: it lands an exception the interpreter's filter would not land at the same instruction, or lands one elsewhere than the interpreter would
- `Broiler.VM.Profile.JavaScript.JsEngine` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Finalization.cs` - Security=High, Spec=none cited, `7BBE7E`, PENDING
  - Falsified if: a cleanup callback runs outside a job a host-requested sweep queued, the collector is read anywhere but at a #drain-jobs or #step-jobs sweep, or any guest code runs from a CLR finalizer
- `Broiler.VM.Profile.JavaScript.JsEngine.SweepFinalization()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Finalization.cs` - Security=High, Spec=none cited, `8BAE05`, PENDING
  - Falsified if: a sweep runs anywhere but at the start of a #drain-jobs or before a #step-jobs turn, or queues a second cleanup job for a registry that has one queued
- `Broiler.VM.Profile.JavaScript.JsEngine.ResumeGenerator(JsValue, JsResumeMode, JsValue, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Generators.cs` - Security=High, Spec=none cited, `EBE580`, PENDING
  - Falsified if: a generator resumed while its own body is running re-enters that body, or a completed generator runs any instruction
- `Broiler.VM.Profile.JavaScript.JsEngine.Delegate(JsFrame, JsValue[], ref int, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Generators.cs` - Security=High, Spec=none cited, `7787AD`, PENDING
  - Falsified if: a `return` or a `throw` that arrives while a `yield*` is suspended is not offered to the inner iterator first
- `Broiler.VM.Profile.JavaScript.JsEngine.DynamicImport(JsProgram, string, JsValue, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` - Security=High, Spec=none cited, `ADB554`, PENDING
  - Falsified if: this throws instead of rejecting, or a specifier reaches bytes without passing through the mediator or the artifact's own records
- `Broiler.VM.Profile.JavaScript.JsEngine.EvaluateInto(JsProgram, int, JsPromiseObject, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` - Security=High, Spec=none cited, `50B9DF`, PENDING
  - Falsified if: the promise settles before every module of the graph has finished, or a failure escapes as a throw
- `Broiler.VM.Profile.JavaScript.JsEngine.LinkAndEvaluate(JsProgram, int, JsPromiseObject, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` - Security=High, Spec=none cited, `F6359B`, PENDING
  - Falsified if: the promise settles other than through the job queue, or a failure escapes as a throw
- `Broiler.VM.Profile.JavaScript.JsEngine.LinkHostModule(string, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` - Security=High, Spec=none cited, `85EF5C`, PENDING
  - Falsified if: a module body runs before a host asks for an evaluation, or a module request is answered without the mediator
- `Broiler.VM.Profile.JavaScript.JsEngine.CompleteImport(string, string, JsPromiseObject, object?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` - Security=High, Spec=none cited, `A17F66`, PENDING
  - Falsified if: a deferred import settles other than through the job queue, or a failure escapes as a throw
- `Broiler.VM.Profile.JavaScript.JsEngine.TryOwnRequest(JsProgram, string, string, out (JsProgram Program, int Index))` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` - Security=High, Spec=none cited, `5AFEC6`, PENDING
  - Falsified if: one module key is evaluated twice in one realm
- `Broiler.VM.Profile.JavaScript.JsEngine.MediatedModule(string, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Imports.cs` - Security=High, Spec=none cited, `025D72`, PENDING
  - Falsified if: a module request is answered by an artifact whose root is not a module body
- `Broiler.VM.Profile.JavaScript.JsEngine.SetEvalVariableOf(JsEnvironment, int, string, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Instructions.cs` - Security=High, Spec=none cited, `CBBB99`, PENDING
  - Falsified if: a name is set in an object record or an eval view
- `Broiler.VM.Profile.JavaScript.JsEngine.BaseOfName(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Instructions.cs` - Security=High, Spec=none cited, `9A61BC`, PENDING
  - Falsified if: guest code is given the object a function's eval variables are kept in
- `Broiler.VM.Profile.JavaScript.JsEngine.ReadSuper(JsScriptFunction?, JsValue, JsCell?, ref JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Instructions.cs` - Security=High, Spec=none cited, `DD09FF`, PENDING
  - Falsified if: the key is converted before the this binding or the home object is read
- `Broiler.VM.Profile.JavaScript.JsEngine.WriteSuper(JsScriptFunction?, JsValue, JsCell?, JsValue, JsValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Instructions.cs` - Security=High, Spec=none cited, `243836`, PENDING
  - Falsified if: the key is converted before the this binding or the home object is read
- `Broiler.VM.Profile.JavaScript.JsEngine.PrivateName(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Instructions.cs` - Security=High, Spec=none cited, `03C8D4`, PENDING
  - Falsified if: two evaluations of one class share a private name
- `Broiler.VM.Profile.JavaScript.JsEngine.IsOwnStep(JsIteratorRecord)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Iteration.cs` - Security=High, Spec=none cited, `DCE7D1`, PENDING
  - Falsified if: it answers true where calling the record's `next` would do anything but take that step, a step in progress and another realm's function included
- `Broiler.VM.Profile.JavaScript.JsEngine.StepsOwn(JsIteratorRecord, out JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Iteration.cs` - Security=High, Spec=none cited, `0E4DE8`, PENDING
  - Falsified if: it reads the array otherwise, or in another order, than the iterator would, or runs the guest's code at another depth
- `Broiler.VM.Profile.JavaScript.JsEngine.CaptureJobContext()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` - Security=High, Spec=none cited, `057D7A`, PENDING
  - Falsified if: a callback a later job calls is registered without this being asked at its registration
- `Broiler.VM.Profile.JavaScript.JsEngine.RegisterIn(object?, Action)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` - Security=High, Spec=none cited, `F81336`, PENDING
  - Falsified if: a callback registered here has a context other than the one given, or one registered afterwards has it
- `Broiler.VM.Profile.JavaScript.JsEngine.DrainJobs()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` - Security=High, Spec=none cited, `412B02`, PENDING
  - Falsified if: a job runs at a point the host did not ask for, or an endless queue is a hang rather than an exhaustion
- `Broiler.VM.Profile.JavaScript.JsEngine.StepOneJob(out JsThrow?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` - Security=High, Spec=none cited, `5BCA39`, PENDING
  - Falsified if: more than one job runs in a step, or a step reports a queue state the queue does not have
- `Broiler.VM.Profile.JavaScript.JsEngine.OfferJob(JsJob)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` - Security=High, Spec=none cited, `0908CB`, PENDING
  - Falsified if: a registry whose cleanup did not run counts as one that has it queued
- `Broiler.VM.Profile.JavaScript.JsEngine.RunInJobContext(object?, Action)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` - Security=High, Spec=none cited, `6479C7`, PENDING
  - Falsified if: code registered where nobody could be asked runs in a composition whose embedder answers for contexts
- `Broiler.VM.Profile.JavaScript.JsEngine.DropPendingJobs()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Jobs.cs` - Security=High, Spec=none cited, `59F781`, PENDING
  - Falsified if: a queued job runs during an unwind
- `Broiler.VM.Profile.JavaScript.JsEngine.StackBackstopReached()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `94E6AA`, PENDING
  - Falsified if: the stack backstop produces a result naming no dimension, or a refused charge commits anything
- `Broiler.VM.Profile.JavaScript.JsEngine.ChargeText(int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `626201`, PENDING
  - Falsified if: a text operation's charge does not grow with the input the guest controls
- `Broiler.VM.Profile.JavaScript.JsEngine.WorkCharge` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `BD45AA`, PENDING
  - Falsified if: a shared conversion charges through it a total, or exhausts at a point, other than this engine's own charge for the same text did before SJL-3.4
- `Broiler.VM.Profile.JavaScript.JsEngine.UnicodeCharge` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `939542`, PENDING
  - Falsified if: a normalization or case mapping charges through it a total, or exhausts at a point, other than this engine's own charge for the same text did before SJL-7.4
- `Broiler.VM.Profile.JavaScript.JsEngine.SegmentationCharge` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `06F2B2`, PENDING
  - Falsified if: a segmentation reads a code point it has not charged for through this meter
- `Broiler.VM.Profile.JavaScript.JsEngine.ChargeHostCrossing(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `8F4650`, PENDING
  - Falsified if: a crossing of the host surface completes without charging HostCalls
- `Broiler.VM.Profile.JavaScript.JsEngine.defers` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `726279`, PENDING
  - Falsified if: host code runs, or a host is answered, while it is set or while anything is owed
- `Broiler.VM.Profile.JavaScript.JsEngine.EnterHost()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `57BB43`, PENDING
  - Falsified if: it returns while something is owed
- `Broiler.VM.Profile.JavaScript.JsEngine.Charge(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `FFF574`, PENDING
  - Falsified if: a host sees what an instruction did that the allowance does not reach
- `Broiler.VM.Profile.JavaScript.JsEngine.RetainOrAbort(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `33BB21`, PENDING
  - Falsified if: a retention the LiveBytes ceiling refuses returns normally or leaves the allocation to happen
- `Broiler.VM.Profile.JavaScript.JsEngine.GiveBack(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Metering.cs` - Security=High, Spec=none cited, `2EE0F1`, PENDING
  - Falsified if: bytes are given back that nothing retained
- `Broiler.VM.Profile.JavaScript.JsEngine.RunModuleGraph(JsProgram, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `6350BB`, PENDING
  - Falsified if: a module body runs twice in one realm, or a module body runs before every module's declarations are initialised
- `Broiler.VM.Profile.JavaScript.JsEngine.Evaluated(JsProgram, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `7F2D10`, PENDING
  - Falsified if: a module body runs twice in one realm, or the entry graph's failure is reported nowhere
- `Broiler.VM.Profile.JavaScript.JsEngine.Instantiate(JsProgram)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `89D00D`, PENDING
  - Falsified if: a module body runs before every module of its artifact has its declarations initialised
- `Broiler.VM.Profile.JavaScript.JsEngine.EvaluateModule(JsModuleInstance)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `E142C5`, PENDING
  - Falsified if: a module body runs twice in one realm, runs before a module it requests has finished, or a module that does not depend on an awaiting module waits for it
- `Broiler.VM.Profile.JavaScript.JsEngine.InnerModuleEvaluation(JsModuleInstance, List<JsModuleInstance>, ref int, out JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `7A5C10`, PENDING
  - Falsified if: a module body runs before every module it requests has run or started, or a module waiting on async dependencies runs before they finish
- `Broiler.VM.Profile.JavaScript.JsEngine.HoldBackAncestors(JsModuleInstance)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `B7CF0F`, PENDING
  - Falsified if: a module runs that waits for one the embedder left out
- `Broiler.VM.Profile.JavaScript.JsEngine.AsyncModuleExecutionFulfilled(JsModuleInstance)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `3283DF`, PENDING
  - Falsified if: the modules one completion releases run in an order other than the one the walk reached them in, or a module runs while something it waits on has not finished
- `Broiler.VM.Profile.JavaScript.JsEngine.AsyncModuleExecutionRejected(JsModuleInstance, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `C99045`, PENDING
  - Falsified if: a module that waits on one whose async evaluation threw later runs, or a module not waiting on it is failed
- `Broiler.VM.Profile.JavaScript.JsEngine.Confirm(JsProgram)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Modules.cs` - Security=High, Spec=none cited, `055D2A`, PENDING
  - Falsified if: a module request is honoured without the composition being asked, or a refusal is treated as an answer
- `Broiler.VM.Profile.JavaScript.JsEngine.BigIntBinary(JsOpcode, JsValue, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` - Security=High, Spec=none cited, `587695`, PENDING
  - Falsified if: a Number operand is mixed into a BigInt result, a BigInt is read as a Number, a zero divisor or negative exponent answers anything but a RangeError, or >>> answers a value
- `Broiler.VM.Profile.JavaScript.JsEngine.NumericStep(JsValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` - Security=High, Spec=none cited, `CDF54F`, PENDING
  - Falsified if: a BigInt operand is stepped through a double or answers a Number, or a Number operand answers anything but x + 1 or x - 1
- `Broiler.VM.Profile.JavaScript.JsEngine.BigIntResult(JsBigInt?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` - Security=High, Spec=none cited, `FAB1EA`, PENDING
  - Falsified if: an operation whose result is past JsBigInt.MaximumBits answers a value or escapes as anything but a RangeError
- `Broiler.VM.Profile.JavaScript.JsEngine.BigIntOrder(JsValue, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` - Security=High, Spec=none cited, `6CABC0`, PENDING
  - Falsified if: a BigInt and a Number or String are ordered other than by their mathematical values, or either is read through a double
- `Broiler.VM.Profile.JavaScript.JsEngine.OrderAgainstNumber(JsBigInt, double)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` - Security=High, Spec=none cited, `050A90`, PENDING
  - Falsified if: a BigInt is ordered against a Number other than by their mathematical values
- `Broiler.VM.Profile.JavaScript.JsEngine.ChargeComparison(JsValue, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` - Security=High, Spec=none cited, `FF3066`, PENDING
  - Falsified if: comparing two long equal strings costs what comparing two short ones costs
- `Broiler.VM.Profile.JavaScript.JsEngine.BigIntEqualsText(JsBigInt, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Operators.cs` - Security=High, Spec=none cited, `5872E8`, PENDING
  - Falsified if: a String that is not an integer, or spells another integer, is answered equal
- `Broiler.VM.Profile.JavaScript.JsEngine.LeavesIndices(JsObject)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Properties.cs` - Security=High, Spec=none cited, `7EECF1`, PENDING
  - Falsified if: something up the chain has, or answers for, such a property
- `Broiler.VM.Profile.JavaScript.JsEngine.NamesNoIndex(JsObject)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Properties.cs` - Security=High, Spec=none cited, `C235A6`, PENDING
  - Falsified if: it says so of an object that has an indexed property, or can come to have one without the epoch moving
- `Broiler.VM.Profile.JavaScript.JsEngine` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Realms.cs` - Security=High, Spec=none cited, `7BBE7E`, PENDING
  - Falsified if: a function runs in a realm other than its own, or a built-in of one realm hands a guest of another its intrinsics
- `Broiler.VM.Profile.JavaScript.JsEngine.FunctionRealm(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Realms.cs` - Security=High, Spec=none cited, `52CDF8`, PENDING
  - Falsified if: a function's realm is answered as any realm but the one running when it was made, or a revoked proxy answers a realm
- `Broiler.VM.Profile.JavaScript.JsEngine.PrototypeFromConstructor(JsValue, JsObject)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Realms.cs` - Security=High, Spec=none cited, `B714F4`, PENDING
  - Falsified if: a new.target whose prototype is not an object answers an intrinsic of any realm but its own
- `Broiler.VM.Profile.JavaScript.JsEngine.CreateRealm()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Realms.cs` - Security=High, Spec=none cited, `28AC81`, PENDING
  - Falsified if: a created realm is built from a surface set other than the engine's, is not charged, or shares a global object or an intrinsic with another realm
- `Broiler.VM.Profile.JavaScript.JsPath` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `872BFF`, PENDING
  - Falsified if: Shape is set while Holder, Slot and Next are of another lookup
- `Broiler.VM.Profile.JavaScript.JsPath.Shape` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `0EF8D3`, PENDING
  - Falsified if: it is the shape of another object than the one the path was walked from
- `Broiler.VM.Profile.JavaScript.JsPath.Holder` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `F956F5`, PENDING
  - Falsified if: the property the path was walked to is another object's
- `Broiler.VM.Profile.JavaScript.JsPath.Next` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `6F4CF0`, PENDING
  - Falsified if: adding the property to an object of the first shape leads to another shape
- `Broiler.VM.Profile.JavaScript.JsPath.Epoch` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `92FCD7`, PENDING
  - Falsified if: it is later than the walk it dates
- `Broiler.VM.Profile.JavaScript.JsPath.Slot` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `9A2C93`, PENDING
  - Falsified if: the holder keeps another property in that slot
- `Broiler.VM.Profile.JavaScript.JsRemembered` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `35C579`, PENDING
  - Falsified if: it is read for an instruction other than the one it was written for
- `Broiler.VM.Profile.JavaScript.JsRemembered.First` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `5D3DF7`, PENDING
  - Falsified if: it is a path another instruction walked
- `Broiler.VM.Profile.JavaScript.JsRemembered.Second` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `C4F834`, PENDING
  - Falsified if: it is a path another instruction walked
- `Broiler.VM.Profile.JavaScript.JsRemembered.Binding` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `CBBE77`, PENDING
  - Falsified if: a later declaration of the name replaced it and the epoch did not move
- `Broiler.VM.Profile.JavaScript.JsRemembered.Global` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `C68C50`, PENDING
  - Falsified if: it is not the global object of the realm the name was looked up in
- `Broiler.VM.Profile.JavaScript.JsEngine.Entry(JsProgram, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `63A886`, PENDING
  - Falsified if: the entry answered still holds a path another instruction walked
- `Broiler.VM.Profile.JavaScript.JsEngine.GetNamed(in JsValue, JsProgram, int, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `BEF549`, PENDING
  - Falsified if: it answers another value than GetProperty
- `Broiler.VM.Profile.JavaScript.JsEngine.LaidPath(JsObject, JsProgram, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `9994CA`, PENDING
  - Falsified if: the way is one of another shape
- `Broiler.VM.Profile.JavaScript.JsEngine.InSlots(JsObject, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `C20E72`, PENDING
  - Falsified if: an object answers the name from anywhere but a slot and this answers true
- `Broiler.VM.Profile.JavaScript.JsEngine.RememberRead(JsObject, JsProgram, int, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `6AD334`, PENDING
  - Falsified if: it remembers a path past an object that answers the name, or that has no slots to go by
- `Broiler.VM.Profile.JavaScript.JsEngine.Remember(JsProgram, int, in JsPath)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `C7A8A1`, PENDING
  - Falsified if: the entry it writes keeps the binding or the global object of a global lookup beside the path
- `Broiler.VM.Profile.JavaScript.JsEngine.SetNamed(in JsValue, JsProgram, int, string, in JsValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `AF9852`, PENDING
  - Falsified if: it leaves the object otherwise than SetProperty would
- `Broiler.VM.Profile.JavaScript.JsEngine.NothingRefuses(JsObject, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `15C495`, PENDING
  - Falsified if: it answers true where a write would call a setter, reach a proxy, or be refused
- `Broiler.VM.Profile.JavaScript.JsEngine.GetGlobal(JsProgram, int, string, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `19FF54`, PENDING
  - Falsified if: it answers another value than the dispatch body's LoadGlobal
- `Broiler.VM.Profile.JavaScript.JsEngine.SetGlobal(JsProgram, int, string, JsValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `9CADB7`, PENDING
  - Falsified if: it writes otherwise than the dispatch body's StoreGlobal
- `Broiler.VM.Profile.JavaScript.JsEngine.RememberGlobal(JsProgram, int, JsLexicalBinding?, JsPath)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Remembered.cs` - Security=High, Spec=none cited, `2F8260`, PENDING
  - Falsified if: the entry it writes is dated before the lookup it records
- `Broiler.VM.Profile.JavaScript.JsEngine.owed` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `D0DC29`, PENDING
  - Falsified if: an engine answers its host with instructions run and never charged
- `Broiler.VM.Profile.JavaScript.JsEngine.Settle()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `6BD8BE`, PENDING
  - Falsified if: an instruction run is charged twice or not at all
- `Broiler.VM.Profile.JavaScript.JsEngine.SettleLot()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `AD794F`, PENDING
  - Falsified if: more than a lot is owed when it returns
- `Broiler.VM.Profile.JavaScript.JsEngine.RunRows(JsActivation, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `24E75A`, PENDING
  - Falsified if: a frame this run pushed still stands when it returns or throws
- `Broiler.VM.Profile.JavaScript.JsEngine.SettleUnless(bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `77C05E`, PENDING
  - Falsified if: a run ends that no other is around and leaves something owed
- `Broiler.VM.Profile.JavaScript.JsEngine.Handled(JsActivation, JsActivation)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `E46814`, PENDING
  - Falsified if: it answers false while a handler of the run covers the instruction its frame stands at, or while the run owes anything
- `Broiler.VM.Profile.JavaScript.JsEngine.Return(JsActivation, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `74DF32`, PENDING
  - Falsified if: an activation a frame still runs is given to another call
- `Broiler.VM.Profile.JavaScript.JsEngine.Push(JsActivation, JsScriptFunction, JsValue, ReadOnlySpan<JsValue>, JsValue, JsObject?)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `52F858`, PENDING
  - Falsified if: the function is entered with another receiver, scope, realm, referrer, depth or charge than a call through the host gives it
- `Broiler.VM.Profile.JavaScript.JsEngine.Pop(JsActivation)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `53CA87`, PENDING
  - Falsified if: something Push set is left as it was during the call
- `Broiler.VM.Profile.JavaScript.JsEngine.Enters(JsScriptFunction, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `05AEC3`, PENDING
  - Falsified if: a generator, an async function, a class constructor called without new, or a derived constructor is answered true
- `Broiler.VM.Profile.JavaScript.JsEngine.Rows(JsActivation, ref JsActivation, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=Critical, Spec=none cited, `2A304A`, PENDING
  - Falsified if: an arm answers another value, another order of effects or another strictness than the dispatch body's arm
- `Broiler.VM.Profile.JavaScript.JsEngine.StepOne(JsActivation)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `67C965`, PENDING
  - Falsified if: it runs an instruction other than the one at the activation's offset
- `Broiler.VM.Profile.JavaScript.JsEngine.Unwound(JsActivation)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `47F5EB`, PENDING
  - Falsified if: the answer of the call is pushed anywhere but where the frame's own would have been
- `Broiler.VM.Profile.JavaScript.JsEngine.Outward(JsEnvironment?, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `58B1CE`, PENDING
  - Falsified if: it answers a record another number of steps out, or null for one that is there
- `Broiler.VM.Profile.JavaScript.JsEngine.Compared(JsOpcode, in JsValue, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `A648C0`, PENDING
  - Falsified if: it answers another truth value than the dispatch body's arm for the opcode pushes
- `Broiler.VM.Profile.JavaScript.JsEngine.ComparedSlowly(JsOpcode, JsValue, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Rows.cs` - Security=High, Spec=none cited, `8AF9FC`, PENDING
  - Falsified if: it answers another truth value, or charges another amount, than the dispatch body's arm for the opcode
- `Broiler.VM.Profile.JavaScript.JsEngine` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ShadowRealm.cs` - Security=High, Spec=none cited, `7BBE7E`, PENDING
  - Falsified if: a function runs in a ShadowRealm with a host member, or anything but a primitive or a wrapper crosses its boundary
- `Broiler.VM.Profile.JavaScript.JsEngine.CreateShadowRealm()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ShadowRealm.cs` - Security=High, Spec=none cited, `C4010D`, PENDING
  - Falsified if: a shadow realm is built uncharged, with a host member on its global, or from another surface set
- `Broiler.VM.Profile.JavaScript.JsEngine.ShadowRealmEvaluate(JsRealm, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ShadowRealm.cs` - Security=High, Spec=none cited, `C59BE7`, PENDING
  - Falsified if: source evaluated in a ShadowRealm compiles anywhere but through the engine's one mediator, or an exception object or a non-callable object crosses out of it
- `Broiler.VM.Profile.JavaScript.JsEngine.GetWrappedValue(JsRealm, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ShadowRealm.cs` - Security=High, Spec=none cited, `31925B`, PENDING
  - Falsified if: a non-callable object crosses a ShadowRealm boundary, or a callable crosses as itself
- `Broiler.VM.Profile.JavaScript.JsEngine.WrappedFunctionCall(JsObject, JsValue, JsValue[])` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ShadowRealm.cs` - Security=High, Spec=none cited, `74CAB2`, PENDING
  - Falsified if: a wrapped function hands its target an object, answers its caller an object, or lets the target's exception cross
- `Broiler.VM.Profile.JavaScript.JsEngine.ShadowRealmImportValue(JsRealm, string, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.ShadowRealm.cs` - Security=High, Spec=none cited, `F2BFDD`, PENDING
  - Falsified if: a module imported for a ShadowRealm loads anywhere but through the engine's one mediator, or its export crosses unwrapped
- `Broiler.VM.Profile.JavaScript.JsEngine.TemplateObject(JsProgram, int, JsValue[], int, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Templates.cs` - Security=High, Spec=none cited, `E52C8E`, PENDING
  - Falsified if: two evaluations of one site answer different objects, two sites answer one object, or the answer is observably not frozen
- `Broiler.VM.Profile.JavaScript.JsEngine.TemplateObject(JsProgram, int, ReadOnlySpan<JsValue>, ReadOnlySpan<JsValue>)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Templates.cs` - Security=High, Spec=none cited, `21AFAD`, PENDING
  - Falsified if: two evaluations of one site answer different objects, two sites answer one object, or the answer is observably not frozen
- `Broiler.VM.Profile.JavaScript.JsEngine.WritesPatterns` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Universal.cs` - Security=High, Spec=none cited, `D7B2F9`, PENDING
  - Falsified if: it answers no in an instance whose units are run as machine code
- `Broiler.VM.Profile.JavaScript.JsEngine.UniversalActivation` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Universal.cs` - Security=High, Spec=none cited, `378D29`, PENDING
  - Falsified if: it is not the activation of the innermost run while a handler of that run executes
- `Broiler.VM.Profile.JavaScript.JsEngine.RunUniversal(JsProgram, int, JsEnvironment?, JsValue, JsValue[], JsScriptFunction?, JsValue, JsCell?, JsFrame?, bool)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Universal.cs` - Security=High, Spec=none cited, `007065`, PENDING
  - Falsified if: an activation is entered at another instruction, height or scope than the interpreter would enter it at
- `Broiler.VM.Profile.JavaScript.JsEngine.Quick(JsActivation, JsOpcode, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Universal.cs` - Security=High, Spec=none cited, `99A610`, PENDING
  - Falsified if: an arm answers another value, another order of effects or another strictness than the dispatch body's arm
- `Broiler.VM.Profile.JavaScript.JsEngine.Typed(JsActivation, ref UbcActivation, byte, ulong, int)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Universal.cs` - Security=High, Spec=none cited, `8A63FA`, PENDING
  - Falsified if: a row answers another value than the JavaScript instruction it was written for gives the same operands
- `Broiler.VM.Profile.JavaScript.JsEngine.RequireInstanceForm(JsProgram)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.Universal.cs` - Security=Critical, Spec=none cited, `B0ABA7`, PENDING
  - Falsified if: a guest-loaded program of the other form, or of the numeric manifest's machine code, runs in this instance
- `Broiler.VM.Profile.JavaScript.JsEngine.Loader` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `67C7AE`, PENDING
  - Falsified if: a mediator is used outside the invocation that supplied it
- `Broiler.VM.Profile.JavaScript.JsEngine.EndHostStep()` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `39C37F`, PENDING
  - Falsified if: an abort latched at the seam is dropped when the step ends
- `Broiler.VM.Profile.JavaScript.JsEngine.MaximumCallDepth` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `321EE5`, PENDING
  - Falsified if: a program recursing past this bound terminates the process rather than throwing a catchable RangeError
- `Broiler.VM.Profile.JavaScript.JsEngine.reportingDepth` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `DA5D1D`, PENDING
  - Falsified if: this stays set after the refusal has been thrown, so a later recursion is unbounded
- `Broiler.VM.Profile.JavaScript.JsEngine.instanced` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `832748`, PENDING
  - Falsified if: two instances of one module key exist in one realm
- `Broiler.VM.Profile.JavaScript.JsEngine.legacyFrames` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `0A03E0`, PENDING
  - Falsified if: an entry stays after its call has ended, or the order of the entries is not the order of the calls
- `Broiler.VM.Profile.JavaScript.JsEngine.tail` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `4339E9`, PENDING
  - Falsified if: a tail call is left pending when the frame that made it has been answered for, or is made by any loop but the one that entered that frame
- `Broiler.VM.Profile.JavaScript.JsEngine.LineOf(JsThrow)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `2FAB35`, PENDING
  - Falsified if: guest code runs in here
- `Broiler.VM.Profile.JavaScript.JsEngine.AtRest(JsValue, string)` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `EE218F`, PENDING
  - Falsified if: guest code or an embedder's handler runs in here
- `Broiler.VM.Profile.JavaScript.IJsExecutionMode` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `7F0A56`, PENDING
  - Falsified if: two modes share one compiled loop
- `Broiler.VM.Profile.JavaScript.JsInterpreted` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `C77696`, PENDING
  - Falsified if: the loop instantiated over this mode stops before a return, a suspension or an escaping exception
- `Broiler.VM.Profile.JavaScript.JsEntryMode` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `1EFA23`, PENDING
  - Falsified if: the loop instantiated over this mode charges for or runs an instruction
- `Broiler.VM.Profile.JavaScript.JsStepOne` in `src/Broiler.VM.Profile.JavaScript/JsEngine.cs` - Security=High, Spec=none cited, `7C71EA`, PENDING
  - Falsified if: the loop instantiated over this mode runs more than one instruction, or another than the one at the activation's offset
- `Broiler.VM.Profile.JavaScript.JsEvalMap` in `src/Broiler.VM.Profile.JavaScript/JsEvalMap.cs` - Security=High, Spec=none cited, `66E8A0`, PENDING
  - Falsified if: a site, shape or declaration row reaches the executor without the verifier having checked it against the code and function tables
- `Broiler.VM.Profile.JavaScript.JsEvalView` in `src/Broiler.VM.Profile.JavaScript/JsEvalMap.cs` - Security=High, Spec=none cited, `6138EF`, PENDING
  - Falsified if: a name resolved through a view reaches a record other than the ones the view's own site row describes
- `Broiler.VM.Profile.JavaScript.JsEvalVariables` in `src/Broiler.VM.Profile.JavaScript/JsEvalMap.cs` - Security=High, Spec=none cited, `60C215`, PENDING
  - Falsified if: an eval-variables object becomes reachable from guest code, as a receiver, a property value or through a prototype
- `Broiler.VM.Profile.JavaScript.JsPause` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `6E5458`, PENDING
  - Falsified if: anything reachable from the realm is published through this payload
- `Broiler.VM.Profile.JavaScript.JsContinuation` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `231B03`, PENDING
  - Falsified if: a continuation is honoured against an instance that did not produce it
- `Broiler.VM.Profile.JavaScript.JsInstance.Environment` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `1C7767`, PENDING
  - Falsified if: this environment is asked for a mediator outside an invocation it supplied one for
- `Broiler.VM.Profile.JavaScript.JsExecution.RunHostTurn(VmProfileId, JsInstance, IJsHostSurface)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `2305F4`, PENDING
  - Falsified if: a turn touches the realm outside the step bracket it opens
- `Broiler.VM.Profile.JavaScript.JsExecution.InstallHostSurface(JsEngine, IJsHostSurface)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `21F471`, PENDING
  - Falsified if: an embedder that throws leaves an instance a caller can obtain
- `Broiler.VM.Profile.JavaScript.JsExecution.StepEntryPoint` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `815A20`, PENDING
  - Falsified if: a guest pause creates a core suspension, or a step runs more than one job
- `Broiler.VM.Profile.JavaScript.JsExecution.StepJobs(VmProfileId, JsInstance, int)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `C994A2`, PENDING
  - Falsified if: a step parks with an empty queue, or completes with a job still due
- `Broiler.VM.Profile.JavaScript.JsExecution.Resume(VmProfileId, IVmInstanceState, IVmProfileContinuation)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `5DF4EF`, PENDING
  - Falsified if: a continuation is honoured against an instance that did not produce it
- `Broiler.VM.Profile.JavaScript.JsExecution.Unwind(IVmProfileContinuation)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `CE785F`, PENDING
  - Falsified if: guest code runs during an unwind
- `Broiler.VM.Profile.JavaScript.JsExecution.RunOnGuestStack(JsEngine, Action)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `174B74`, PENDING
  - Falsified if: host-supplied setup runs on the caller's stack
- `Broiler.VM.Profile.JavaScript.JsExecution.RunOnGuestStack(JsInstance, uint?)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `7E9AF8`, PENDING
  - Falsified if: guest code runs on the caller's stack, or an exception the guest raised does not reach the caller
- `Broiler.VM.Profile.JavaScript.JsExecution.RunOneJobOnGuestStack(JsInstance)` in `src/Broiler.VM.Profile.JavaScript/JsExecution.cs` - Security=High, Spec=none cited, `513002`, PENDING
  - Falsified if: a job runs on the caller's stack, or a job that throws ends the stepping
- `Broiler.VM.Profile.JavaScript.JsEnvironment` in `src/Broiler.VM.Profile.JavaScript/JsFunction.cs` - Security=High, Spec=none cited, `D0AAD1`, PENDING
  - Falsified if: a lookup by name reaches a slot of a declarative record
- `Broiler.VM.Profile.JavaScript.JsEnvironment.JsEnvironment(int, JsEnvironment?, JsEvalView)` in `src/Broiler.VM.Profile.JavaScript/JsFunction.cs` - Security=High, Spec=none cited, `7A7A67`, PENDING
  - Falsified if: a boundary record is created with a parent other than the calling frame's current record
- `Broiler.VM.Profile.JavaScript.JsEnvironment.EvalVariables` in `src/Broiler.VM.Profile.JavaScript/JsFunction.cs` - Security=High, Spec=none cited, `FF611F`, PENDING
  - Falsified if: a lookup by name reaches a slot of this record rather than a binding an evaluation introduced
- `Broiler.VM.Profile.JavaScript.JsEnvironment.Move(JsMemory, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsFunction.cs` - Security=High, Spec=none cited, `FE2AFA`, PENDING
  - Falsified if: a slot is read from the record after it moved, or a second block is given to it
- `Broiler.VM.Profile.JavaScript.JsEnvironment.IsReplaceable` in `src/Broiler.VM.Profile.JavaScript/JsFunction.cs` - Security=High, Spec=none cited, `5985AD`, PENDING
  - Falsified if: it says so of a record that has more than its slots and what is around it
- `Broiler.VM.Profile.JavaScript.JsNativeFunction.Makes` in `src/Broiler.VM.Profile.JavaScript/JsFunction.cs` - Security=High, Spec=none cited, `FA856F`, PENDING
  - Falsified if: it is set on a built-in that keeps such an array, or answers with one that was there before
- `Broiler.VM.Profile.JavaScript.JsFrame` in `src/Broiler.VM.Profile.JavaScript/JsGenerator.cs` - Security=High, Spec=none cited, `9F431B`, PENDING
  - Falsified if: a generator resumed after a suspension observes an operand stack, a scope chain or an instruction pointer other than the one it suspended with
- `Broiler.VM.Profile.JavaScript.JsForcedReturn` in `src/Broiler.VM.Profile.JavaScript/JsGenerator.cs` - Security=High, Spec=none cited, `4AB7F8`, PENDING
  - Falsified if: a `catch` clause in a generator body observes the value a `return()` forced, or a `finally` block does not run for one
- `Broiler.VM.Profile.JavaScript.JsGenerator` in `src/Broiler.VM.Profile.JavaScript/JsGenerator.cs` - Security=High, Spec=none cited, `FDED37`, PENDING
  - Falsified if: a generator whose body is on the interpreter's stack can be resumed again, or a completed generator runs any part of its body
- `Broiler.VM.Profile.JavaScript.JsAsyncCall` in `src/Broiler.VM.Profile.JavaScript/JsGenerator.cs` - Security=High, Spec=none cited, `17AAD5`, PENDING
  - Falsified if: an async call whose body is on the interpreter's stack is resumed again, or a suspended async call is reachable from anything the allowance is not already counting
- `Broiler.VM.Profile.JavaScript.JsAsyncGenerator` in `src/Broiler.VM.Profile.JavaScript/JsGenerator.cs` - Security=High, Spec=none cited, `F8D803`, PENDING
  - Falsified if: two requests made before the first settles are answered out of order, or a request reaches a body that is already on the interpreter's stack
- `Broiler.VM.Profile.JavaScript.JsGuestThread` in `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` - Security=High, Spec=none cited, `5CD8D9`, PENDING
  - Falsified if: a body runs on the caller's stack, or in a context other than its own caller's; or a thread outlives its engine's last invocation by more than the time it is kept
- `Broiler.VM.Profile.JavaScript.JsGuestThread.Run(Action)` in `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` - Security=High, Spec=none cited, `EA26F4`, PENDING
  - Falsified if: two bodies run on one thread at once, or an exception a body raised does not reach its caller
- `Broiler.VM.Profile.JavaScript.JsGuestThread.Worker` in `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` - Security=High, Spec=none cited, `C57B26`, PENDING
  - Falsified if: a body handed over is never run, or is run twice
- `Broiler.VM.Profile.JavaScript.JsGuestThread.Worker.Run(Action, ExecutionContext?, IVmMeter, bool)` in `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` - Security=High, Spec=none cited, `33F05C`, PENDING
  - Falsified if: it returns before the body has ended
- `Broiler.VM.Profile.JavaScript.JsGuestThread.Worker.Serve()` in `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` - Security=High, Spec=none cited, `599DF2`, PENDING
  - Falsified if: it ends while a caller that took it waits
- `Broiler.VM.Profile.JavaScript.JsGuestThread.Worker.Undisturbed(Func<Worker, bool>)` in `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` - Security=High, Spec=none cited, `60BF09`, PENDING
  - Falsified if: an interrupt raised between two bodies leaves the thread's first frame
- `Broiler.VM.Profile.JavaScript.JsGuestThread.Worker.RunHanded(ExecutionContext)` in `src/Broiler.VM.Profile.JavaScript/JsGuestThread.cs` - Security=High, Spec=none cited, `EB9736`, PENDING
  - Falsified if: a waiting thread refers to the last body it ran
- `Broiler.VM.Profile.JavaScript.JsHostObject` in `src/Broiler.VM.Profile.JavaScript/JsHostObject.cs` - Security=High, Spec=none cited, `5BF8DC`, PENDING
  - Falsified if: a handler is consulted for a name this object's own storage already holds
- `Broiler.VM.Profile.JavaScript.JsHostObject.TryGetOwnProperty(string, out JsProperty)` in `src/Broiler.VM.Profile.JavaScript/JsHostObject.cs` - Security=High, Spec=none cited, `DA875B`, PENDING
  - Falsified if: the handler answers a key the base found
- `Broiler.VM.Profile.JavaScript.JsHostObject.SetOwnProperty(string, JsProperty)` in `src/Broiler.VM.Profile.JavaScript/JsHostObject.cs` - Security=High, Spec=none cited, `539B64`, PENDING
  - Falsified if: an assignment reaches the handler for a key this object's storage already holds
- `Broiler.VM.Profile.JavaScript.JsHostObject.OfferNamedWrite(string, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostObject.cs` - Security=High, Spec=none cited, `810985`, PENDING
  - Falsified if: an exception the handler raises unwinds through interpreter frames untranslated
- `Broiler.VM.Profile.JavaScript.JsHostObject.DeleteOwnProperty(string)` in `src/Broiler.VM.Profile.JavaScript/JsHostObject.cs` - Security=High, Spec=none cited, `889091`, PENDING
  - Falsified if: an index key reaches the deletion hook, or the ordinary deletion is skipped after the hook returned
- `Broiler.VM.Profile.JavaScript.JsHostRealm` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `88DEB7`, PENDING
  - Falsified if: a crossing runs outside a step, on another thread, or without charging HostCalls
- `Broiler.VM.Profile.JavaScript.JsHostRealm.EndStep()` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `7D1F4F`, PENDING
  - Falsified if: an operation whose allowance was spent completes because host code caught the abort
- `Broiler.VM.Profile.JavaScript.JsHostRealm.DefineIndex(JsHostValue, uint, JsHostValue, JsHostPropertyFlags)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `19C400`, PENDING
  - Falsified if: an index defined here is not found by an operation that walks length
- `Broiler.VM.Profile.JavaScript.JsHostRealm.TryReadArrayBuffer(JsHostValue, out byte[])` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `99F943`, PENDING
  - Falsified if: a guest-writable property or function decides the answer, or the realm's own storage is answered
- `Broiler.VM.Profile.JavaScript.JsHostRealm.TryReadArrayBuffer(JsHostValue, Span<byte>, out int)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `C8C85D`, PENDING
  - Falsified if: a destination is written when the answer is not Copied, or is written before the charge is admitted
- `Broiler.VM.Profile.JavaScript.JsHostRealm.NewArrayBuffer(ReadOnlySpan<byte>)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `933BED`, PENDING
  - Falsified if: a buffer is answered after its fuel or live-bytes charge was refused, or a later write to the caller's memory changes it
- `Broiler.VM.Profile.JavaScript.JsHostRealm.BufferBytes(JsHostValue, out byte[]?)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `78A87E`, PENDING
  - Falsified if: an object that is not the realm's own buffer type answers Copied
- `Broiler.VM.Profile.JavaScript.JsHostRealm.DetachArrayBuffer(JsHostValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `130E87`, PENDING
  - Falsified if: a buffer this detaches can still be read or written through any view, or a guest reaches this without a function an embedder installed
- `Broiler.VM.Profile.JavaScript.JsHostRealm.ShareBlock(JsHostValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `4E8C20`, PENDING
  - Falsified if: anything but a fixed-length SharedArrayBuffer's block leaves a realm through this, or a block is handed out as the bytes of an ArrayBuffer
- `Broiler.VM.Profile.JavaScript.JsHostRealm.AdoptBlock(JsHostSharedBlock)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `B94967`, PENDING
  - Falsified if: a realm that did not admit the shared surface adopts a block, or adopting copies the bytes
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Invoke(JsHostValue, JsHostValue, ReadOnlySpan<JsHostValue>)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `43C953`, PENDING
  - Falsified if: a guest call from host code skips the call-depth charge or lets a JsAbort escape as a guest throw
- `Broiler.VM.Profile.JavaScript.JsHostRealm.EvaluateScript(string, string, bool)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `8A4FA7`, PENDING
  - Falsified if: a host script runs outside a step, without charging HostCalls, or lets a JsAbort escape as a guest throw
- `Broiler.VM.Profile.JavaScript.JsHostRealm.EnqueueJob(Action)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `39DBA7`, PENDING
  - Falsified if: a host job and a guest job run in an order neither queue decided
- `Broiler.VM.Profile.JavaScript.JsHostRealm.DrainJobs(int)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `5D1E1F`, PENDING
  - Falsified if: a drain runs more than its limit, or a throwing job discards the queue behind it
- `Broiler.VM.Profile.JavaScript.JsHostRealm.CaptureJobContext(IJsHostJobContexts)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `1D4AF0`, PENDING
  - Falsified if: the embedder is asked outside a step or without a charge, or what it raises reaches guest code or unwinds through interpreter frames as it is
- `Broiler.VM.Profile.JavaScript.JsHostRealm.RunInJobContext(IJsHostJobContexts, object?, Action)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `FEE10B`, PENDING
  - Falsified if: a job runs twice, or after the call that offered it, or on another thread; or a throw or an abort of a job's is lost to an embedder that catches everything
- `Broiler.VM.Profile.JavaScript.JsHostRealm.NewPromiseCapability()` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `89D517`, PENDING
  - Falsified if: the promise is built through a binding a guest can replace
- `Broiler.VM.Profile.JavaScript.JsHostRealm.ResolvePromise(JsHostPromiseCapability, JsHostValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `402C27`, PENDING
  - Falsified if: a second resolution changes the promise or queues a reaction
- `Broiler.VM.Profile.JavaScript.JsHostRealm.RejectPromise(JsHostPromiseCapability, JsHostValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `586445`, PENDING
  - Falsified if: a rejection after a resolution changes the promise or queues a reaction
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Settle(JsHostPromiseCapability, JsHostValue, bool)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `549E2B`, PENDING
  - Falsified if: a capability another realm minted settles a promise in this one
- `Broiler.VM.Profile.JavaScript.JsHostRealm.LoadModule(string, string)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `10116B`, PENDING
  - Falsified if: a module reaches the realm without the artifact provider, a module body runs, or one key answers two handles
- `Broiler.VM.Profile.JavaScript.JsHostRealm.EvaluateModule(JsHostModule)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `93C911`, PENDING
  - Falsified if: two calls answer two promises, a module body runs twice, the promise fulfils while a module of the graph is still suspended, or it fulfils for a graph holding an errored module
- `Broiler.VM.Profile.JavaScript.JsHostRealm.CompleteModuleRequest(JsHostModuleRequest)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `7F1061`, PENDING
  - Falsified if: a request settles twice, settles outside a step of its own realm, or settles other than through the job queue
- `Broiler.VM.Profile.JavaScript.JsHostRealm.FailModuleRequest(JsHostModuleRequest, JsHostErrorKind, string)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `19B8BE`, PENDING
  - Falsified if: a failed request settles twice, or settles outside a step of its own realm
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Claim(JsHostModuleRequest)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `4A9400`, PENDING
  - Falsified if: a request another realm offered, or one still being offered, is settled here
- `Broiler.VM.Profile.JavaScript.JsHostRealm.OfferModuleRequest(string, string, JsPromiseObject)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `187BC2`, PENDING
  - Falsified if: a loader's JsHostThrowException unwinds through interpreter frames untranslated, or a request the realm answered can be completed again
- `Broiler.VM.Profile.JavaScript.JsHostRealm.OfferDeletion(IJsHostExoticDeletion, string)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `26F066`, PENDING
  - Falsified if: a handler's JsHostThrowException unwinds through interpreter frames untranslated
- `Broiler.VM.Profile.JavaScript.JsHostRealm.HookRaised(Exception)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `D5C60F`, PENDING
  - Falsified if: a hook's JsHostThrowException or JsHostSurfaceException unwinds through interpreter frames untranslated
- `Broiler.VM.Profile.JavaScript.JsHostRealm.TryEnterHook()` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `012F8F`, PENDING
  - Falsified if: an exotic hook runs without charging HostCalls, outside a step, or after the realm latched an abort
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Raised(JsHostThrowException)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `AFEAEA`, PENDING
  - Falsified if: a host's thrown value that this realm refuses escapes as a JsHostSurfaceException
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Wrap(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `6F73D2`, PENDING
  - Falsified if: two calls over one guest object answer two different JsHostRef instances
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Unwrap(JsHostValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `F7AD59`, PENDING
  - Falsified if: a value minted by another realm resolves rather than being refused
- `Broiler.VM.Profile.JavaScript.JsHostRealm.AdmitBigInt(BigInteger)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `48343F`, PENDING
  - Falsified if: a BigInt wider than JsBigInt.MaximumBits reaches the realm, or one reaches a realm whose composition declined the surface
- `Broiler.VM.Profile.JavaScript.JsHostRealm.UnwrapAtCrossing(JsHostValue)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `6B2764`, PENDING
  - Falsified if: a JsThrow or a JsAbort escapes a public crossing untranslated
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Installing` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `DBCA8A`, PENDING
  - Falsified if: a member the realm installs reaches an exotic handler as an assignment
- `Broiler.VM.Profile.JavaScript.JsHostRealm.BindConstructor(JsHostFunction)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `B00151`, PENDING
  - Falsified if: a nested construction leaves the outer body reading the inner target
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Bind(JsHostFunction)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `9993C3`, PENDING
  - Falsified if: a host body's CLR exception unwinds through interpreter frames uncaught
- `Broiler.VM.Profile.JavaScript.JsHostRealm.HostReturned()` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `9B9DD8`, PENDING
  - Falsified if: a guest goes on after host code that caught the end of the operation has returned to it
- `Broiler.VM.Profile.JavaScript.JsHostRealm.AnnounceCreated(IJsHostSurface)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `F52786`, PENDING
  - Falsified if: a surface's CLR exception unwinds through interpreter frames uncaught, or the surface is told outside the running step
- `Broiler.VM.Profile.JavaScript.JsHostRealm.CloneSerialize(JsHostValue, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `CBF479`, PENDING
  - Falsified if: a serialization runs outside a step, or a refusal reaches host code as anything but a guest throw
- `Broiler.VM.Profile.JavaScript.JsHostRealm.CloneSerializeWithTransfer(JsHostValue, JsHostValue[], long, long)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `4EEA13`, PENDING
  - Falsified if: a refused transfer leaves any listed buffer detached, or a completed one leaves any attached
- `Broiler.VM.Profile.JavaScript.JsHostRealm.CloneDeserialize(JsCloneCarrier)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `174D30`, PENDING
  - Falsified if: a deserialization runs outside a step, or answers an object built on another realm's intrinsics
- `Broiler.VM.Profile.JavaScript.JsHostRealm.DetachClone(JsHostValue, ReadOnlySpan<JsHostValue>)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `6CCF05`, PENDING
  - Falsified if: a carrier is made outside a step, holds an object of this realm, or leaves a listed buffer attached after returning
- `Broiler.VM.Profile.JavaScript.JsHostRealm.AdoptClone(object)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `7A64AF`, PENDING
  - Falsified if: an adoption answers an object on another realm's intrinsics, accepts a foreign carrier, or adopts a single-use carrier twice
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Enter(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `F8DA15`, PENDING
  - Falsified if: a crossing proceeds while the realm is outside a step or on another thread
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Thrown(JsThrow)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `D0263C`, PENDING
  - Falsified if: a guest throw of any value reaches host code as anything but a JsHostThrowException or the latched termination
- `Broiler.VM.Profile.JavaScript.JsHostRealm.Latch(JsAbort)` in `src/Broiler.VM.Profile.JavaScript/JsHostRealm.cs` - Security=High, Spec=none cited, `4367C0`, PENDING
  - Falsified if: an abort reaches host code as anything a catch clause can clear
- `Broiler.VM.Profile.JavaScript.JsHostRef` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `5A4DC0`, PENDING
  - Falsified if: two reads of one guest object answer two instances, or one instance names two guest objects
- `Broiler.VM.Profile.JavaScript.JsHostTerminatedException` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `F24544`, PENDING
  - Falsified if: an operation whose allowance was spent completes normally because host code caught this
- `Broiler.VM.Profile.JavaScript.IJsHostSurface` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `8FEF7F`, PENDING
  - Falsified if: a realm is handed to a surface a composition did not register, or outside a step
- `Broiler.VM.Profile.JavaScript.IJsHostExotic` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `FADADB`, PENDING
  - Falsified if: a handler is consulted for a name the object's own storage already holds
- `Broiler.VM.Profile.JavaScript.IJsHostExoticDeletion` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `7EB180`, PENDING
  - Falsified if: an index key or a symbol reaches the hook, or one deletion offers a name twice
- `Broiler.VM.Profile.JavaScript.JsHostPromiseCapability` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `5E7572`, PENDING
  - Falsified if: a capability settles a promise twice, or settles one outside a step of its own realm
- `Broiler.VM.Profile.JavaScript.JsHostModule` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `E66A7A`, PENDING
  - Falsified if: two handles, or two namespaces, exist for one module key in one realm
- `Broiler.VM.Profile.JavaScript.JsHostModuleRequest` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `F7D8EF`, PENDING
  - Falsified if: a request settles its promise twice, or settles it outside a step of its own realm
- `Broiler.VM.Profile.JavaScript.IJsHostModuleLoader` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `F28A83`, PENDING
  - Falsified if: a deferred import reaches the realm without the artifact provider and the core's verification
- `Broiler.VM.Profile.JavaScript.IJsHostJobContexts` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `82869F`, PENDING
  - Falsified if: a job that calls guest code runs without the embedder having been handed the context its callback was registered in
- `Broiler.VM.Profile.JavaScript.IJsHostJobContexts.RunInJobContext(JsHostRealm, object?, System.Action)` in `src/Broiler.VM.Profile.JavaScript/JsHostValue.cs` - Security=High, Spec=none cited, `09AAC6`, PENDING
  - Falsified if: a job the embedder left out runs, or a job runs twice
- `Broiler.VM.Profile.JavaScript.JsMemory.Collect()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `B5AD1C`, PENDING
  - Falsified if: it is called while a routine holds a cell's word that no root names
- `Broiler.VM.Profile.JavaScript.JsMemory.Frames(byte*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `ACA1D6`, PENDING
  - Falsified if: a frame that stands is not visited, or a cell of one is not
- `Broiler.VM.Profile.JavaScript.JsMemory.Mark(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `37BC24`, PENDING
  - Falsified if: something met is not marked, or a faint block is taken for one the guest reaches
- `Broiler.VM.Profile.JavaScript.JsMemory.Near(object?)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `7E28BE`, PENDING
  - Falsified if: a faint block is marked before it was made firm
- `Broiler.VM.Profile.JavaScript.JsMemory.Heal(JsValueCell*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `DF20D2`, PENDING
  - Falsified if: the cell names another object afterwards, or a block emitted code may not read yet
- `Broiler.VM.Profile.JavaScript.JsMemory.Drain()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `ED764D`, PENDING
  - Falsified if: a reference in a marked block is not followed
- `Broiler.VM.Profile.JavaScript.JsMemory.Constants()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `F2A331`, PENDING
  - Falsified if: the handle of a constant is given back while its program stays
- `Broiler.VM.Profile.JavaScript.JsMemory.Laid(byte*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `7E0C59`, PENDING
  - Falsified if: a value of the object is not followed, or a cell a remembered lookup reads is no root
- `Broiler.VM.Profile.JavaScript.JsMemory.Stored(byte*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `B718F2`, PENDING
  - Falsified if: a block of cells is given back while a laid block names it
- `Broiler.VM.Profile.JavaScript.JsMemory.Hold()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `7C8C17`, PENDING
  - Falsified if: the table goes on holding a stand-in whose block only managed code reaches
- `Broiler.VM.Profile.JavaScript.JsMemory.Enqueue(bool)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `A11501`, PENDING
  - Falsified if: a stand-in somebody holds is left out of both
- `Broiler.VM.Profile.JavaScript.JsMemory.Mirror(bool)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `B27B11`, PENDING
  - Falsified if: it answers true and something a faint block names is held by nobody
- `Broiler.VM.Profile.JavaScript.JsMemory.Loosen()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `4E7278`, PENDING
  - Falsified if: it is called while one of them was not gone through
- `Broiler.VM.Profile.JavaScript.JsMemory.Unhand()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `075BA9`, PENDING
  - Falsified if: it is called while a stand-in was not gone through
- `Broiler.VM.Profile.JavaScript.JsMemory.Unkeep()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `399713`, PENDING
  - Falsified if: a block is taken for one that was kept, or for one that was not, wrongly
- `Broiler.VM.Profile.JavaScript.JsMemory.Inquire(bool)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `F60B75`, PENDING
  - Falsified if: something that could not be made again is let go of while somebody holds a stand-in whose block leads to it
- `Broiler.VM.Profile.JavaScript.JsMemory.Together()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `FBBF9C`, PENDING
  - Falsified if: something the table lets go of is neither in the group nor one that could be made again
- `Broiler.VM.Profile.JavaScript.JsMemory.Answer(WeakReference<object?[]>)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `6EBF27`, PENDING
  - Falsified if: the group is still there and the table, a handle, a layout or a stand-in does not hold what it did
- `Broiler.VM.Profile.JavaScript.JsMemory.Claim(ulong, out byte*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `F4DB8B`, PENDING
  - Falsified if: a block the guest reaches is made faint
- `Broiler.VM.Profile.JavaScript.JsMemory.Keep(JsScriptFunction)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `B0D712`, PENDING
  - Falsified if: something a faint block names is held by nobody
- `Broiler.VM.Profile.JavaScript.JsMemory.Keep(JsEnvironment)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `1C7E97`, PENDING
  - Falsified if: something a faint block names is held by nobody
- `Broiler.VM.Profile.JavaScript.JsMemory.Keep(JsObject)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `EA6BE7`, PENDING
  - Falsified if: something a faint block names is held by nobody
- `Broiler.VM.Profile.JavaScript.JsMemory.Keep(JsValueCell*, object?)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `1FEFD1`, PENDING
  - Falsified if: something a faint block names is held by nobody
- `Broiler.VM.Profile.JavaScript.JsMemory.Firm(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `781AF0`, PENDING
  - Falsified if: a faint block is read while the table does not hold what it names
- `Broiler.VM.Profile.JavaScript.JsMemory.Tables()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `23DF41`, PENDING
  - Falsified if: the rows of a program a frame or a block names are let go of
- `Broiler.VM.Profile.JavaScript.JsMemory.StandInOf(uint)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `DC4B28`, PENDING
  - Falsified if: it is an offset emitted code writes something else to
- `Broiler.VM.Profile.JavaScript.JsMemory.Passing()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `6B0F40`, PENDING
  - Falsified if: a layout keeps an object that nothing else does
- `Broiler.VM.Profile.JavaScript.JsMemory.Layouts()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `7CCE21`, PENDING
  - Falsified if: a number is given out again while a block or an instruction names it
- `Broiler.VM.Profile.JavaScript.JsMemory.Sweep()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `41D13F`, PENDING
  - Falsified if: a marked block is given back
- `Broiler.VM.Profile.JavaScript.JsMemory.Release(byte*, uint, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `399982`, PENDING
  - Falsified if: a generation is used again
- `Broiler.VM.Profile.JavaScript.JsMemory.Handles()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Collector.cs` - Security=High, Spec=none cited, `B10E49`, PENDING
  - Falsified if: a handle that was reached is given back
- `Broiler.VM.Profile.JavaScript.JsLaid` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `CB41F9`, PENDING
  - Falsified if: two objects have one, or an object has the place of a block that was given back
- `Broiler.VM.Profile.JavaScript.JsMemory.layouts` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `7E5AAA`, PENDING
  - Falsified if: a number names another shape than the blocks that carry it were given
- `Broiler.VM.Profile.JavaScript.JsMemory.NumberOf(JsShape)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `159FF7`, PENDING
  - Falsified if: two shapes have one number
- `Broiler.VM.Profile.JavaScript.JsMemory.Open(JsObject)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `4B39E9`, PENDING
  - Falsified if: a cell of a faint block is read
- `Broiler.VM.Profile.JavaScript.JsMemory.ReferenceTo(JsObject)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `CF1684`, PENDING
  - Falsified if: the object is laid as another kind than it is, or a value of its is lost
- `Broiler.VM.Profile.JavaScript.JsMemory.MoveIn(JsObject, JsArray?)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `929A0E`, PENDING
  - Falsified if: a slot or an element is not where the object finds it afterwards
- `Broiler.VM.Profile.JavaScript.JsMemory.TryLay(JsArray, out ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `E8C3A1`, PENDING
  - Falsified if: somebody still holds the array, or it says something its block does not
- `Broiler.VM.Profile.JavaScript.JsMemory.Copied(JsObject, JsArray?)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `01C4D2`, PENDING
  - Falsified if: a slot or an element is not where it was
- `Broiler.VM.Profile.JavaScript.JsMemory.MoveInRaw(JsTypedArray)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `D5097C`, PENDING
  - Falsified if: the block names bytes that are not the array's, or more of them than it has
- `Broiler.VM.Profile.JavaScript.JsMemory.Empty(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `D22418`, PENDING
  - Falsified if: emitted code reads an element of it afterwards
- `Broiler.VM.Profile.JavaScript.JsMemory.IsThere(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `ABD894`, PENDING
  - Falsified if: it says so of a block that was given out again
- `Broiler.VM.Profile.JavaScript.JsMemory.NewListed(JsShape, int, out JsValueCell*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `CC0F5E`, PENDING
  - Falsified if: an element is left unwritten
- `Broiler.VM.Profile.JavaScript.JsMemory.Plain(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `C87D94`, PENDING
  - Falsified if: a field holds what the block held before
- `Broiler.VM.Profile.JavaScript.JsMemory.Listed(int, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `336D6F`, PENDING
  - Falsified if: it has an element nobody wrote
- `Broiler.VM.Profile.JavaScript.JsMemory.Cells(long, out int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `2C339A`, PENDING
  - Falsified if: more cells are said to be there than are
- `Broiler.VM.Profile.JavaScript.JsMemory.Spread(byte*, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `145F79`, PENDING
  - Falsified if: a field is lost, or the block still names its old cells
- `Broiler.VM.Profile.JavaScript.JsMemory.Extend(byte*, long, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `4B7F72`, PENDING
  - Falsified if: an element is lost, or the block still names its old cells
- `Broiler.VM.Profile.JavaScript.JsMemory.ObjectOf(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `F57C37`, PENDING
  - Falsified if: one block has two stand-ins, or its stand-in another prototype or kind than its layout says
- `Broiler.VM.Profile.JavaScript.JsMemory.TryPrototypeOf(ulong, out JsObject?)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `4044AB`, PENDING
  - Falsified if: the object has another prototype
- `Broiler.VM.Profile.JavaScript.JsMemory.Reshape(JsObject, JsShape?)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `940385`, PENDING
  - Falsified if: emitted code may add a field by itself to an object that does not grow alone
- `Broiler.VM.Profile.JavaScript.JsMemory.Rooms(JsObject, byte*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `21B5D5`, PENDING
  - Falsified if: emitted code may add a field or an element to an object that does not take one, or that others inherit from
- `Broiler.VM.Profile.JavaScript.JsMemory.Room(JsObject, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `5E441E`, PENDING
  - Falsified if: a field behind the last is written where there is no space for one
- `Broiler.VM.Profile.JavaScript.JsMemory.ReadField(JsObject, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `7E4A57`, PENDING
  - Falsified if: a field of another object is read
- `Broiler.VM.Profile.JavaScript.JsMemory.WriteField(JsObject, int, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `DA745E`, PENDING
  - Falsified if: a field of another object is written
- `Broiler.VM.Profile.JavaScript.JsMemory.FieldAt(JsObject, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `6070AE`, PENDING
  - Falsified if: the field is another
- `Broiler.VM.Profile.JavaScript.JsMemory.CellOf(JsLexicalBinding)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `1CB420`, PENDING
  - Falsified if: the binding and the cell hold different values afterwards
- `Broiler.VM.Profile.JavaScript.JsMemory.ReadElement(JsArray, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `2EFE79`, PENDING
  - Falsified if: an element past those there are is read
- `Broiler.VM.Profile.JavaScript.JsMemory.WriteElement(JsArray, int, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `A348F6`, PENDING
  - Falsified if: an element past those there are is written
- `Broiler.VM.Profile.JavaScript.JsMemory.ElementOf(byte*, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `731FEE`, PENDING
  - Falsified if: it answers a cell that is no element of the array
- `Broiler.VM.Profile.JavaScript.JsMemory.AddElement(JsArray, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `D8E564`, PENDING
  - Falsified if: the element is not the last afterwards, or an earlier one changed
- `Broiler.VM.Profile.JavaScript.JsMemory.ShiftElements(JsArray, int, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Laid.cs` - Security=High, Spec=none cited, `10DCD9`, PENDING
  - Falsified if: an element that is not in the run's new place changes, or one that is there was never written
- `Broiler.VM.Profile.JavaScript.JsMemory.Ask(JsValueCell*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `73FA56`, PENDING
  - Falsified if: the units laid out are not the text's
- `Broiler.VM.Profile.JavaScript.JsMemory.Join(JsValueCell*, JsValueCell*, string)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `DD50FA`, PENDING
  - Falsified if: a unit of a text that is there already changes, or the new one is not the two behind each other
- `Broiler.VM.Profile.JavaScript.JsMemory.One(char)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `A0FBAB`, PENDING
  - Falsified if: the handle is another text's
- `Broiler.VM.Profile.JavaScript.JsMemory.TypeName(JsType)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `E0AE1D`, PENDING
  - Falsified if: emitted code finds a text under a tag that a value with it need not have
- `Broiler.VM.Profile.JavaScript.JsMemory.Acts(JsNativeFunction)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `3F5CD8`, PENDING
  - Falsified if: another function is found under the act, or one of another realm
- `Broiler.VM.Profile.JavaScript.JsMemory.Lasting()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `6AFC89`, PENDING
  - Falsified if: a handle in one of the tables is given back
- `Broiler.VM.Profile.JavaScript.JsMemory.Note(ulong, JsType, string, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `DCA2C0`, PENDING
  - Falsified if: another owner's note, or another property's, is at the offset
- `Broiler.VM.Profile.JavaScript.JsMemory.Noted()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Texts.cs` - Security=High, Spec=none cited, `3CA7C6`, PENDING
  - Falsified if: a note is read whose value was given back, or a note keeps the object it is about
- `Broiler.VM.Profile.JavaScript.JsMemory` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `E05D48`, PENDING
  - Falsified if: an entry answers for another instruction, layout or epoch than the one it was told for
- `Broiler.VM.Profile.JavaScript.JsMemory.WayAt(byte*, uint)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `54AF61`, PENDING
  - Falsified if: the address is outside the table
- `Broiler.VM.Profile.JavaScript.JsMemory.Tell(byte*, uint, int, int, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `C48180`, PENDING
  - Falsified if: something of what was in the place is left there
- `Broiler.VM.Profile.JavaScript.JsMemory.Tell(byte*, int, int, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `15BAE1`, PENDING
  - Falsified if: a site finds what another was told
- `Broiler.VM.Profile.JavaScript.JsMemory.TellOne(byte*, int, int, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `BA2EF2`, PENDING
  - Falsified if: a site finds what it was told of another value
- `Broiler.VM.Profile.JavaScript.JsMemory.Tell(byte*, JsObject, JsObject, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `1ED7D2`, PENDING
  - Falsified if: the slot is not the one the accessor is in, or the holder has no block
- `Broiler.VM.Profile.JavaScript.JsMemory.Accessors(byte*, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `3AFEBD`, PENDING
  - Falsified if: it answers with the accessor of another property, or one the property does not have any more
- `Broiler.VM.Profile.JavaScript.JsMemory.ForgetWays()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `79FF7B`, PENDING
  - Falsified if: an entry is left
- `Broiler.VM.Profile.JavaScript.JsMemory.ForgetWays(byte[])` in `src/Broiler.VM.Profile.JavaScript/JsMemory.Ways.cs` - Security=High, Spec=none cited, `049D1A`, PENDING
  - Falsified if: an entry is left for a layout whose number is given to another shape
- `Broiler.VM.Profile.JavaScript.JsValueCell.Lies()` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `837C5A`, PENDING
  - Falsified if: it answers true in a process where emitted code would find a cell's number or tag elsewhere
- `Broiler.VM.Profile.JavaScript.JsProgramRows.Forget(byte[])` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `B4CAD9`, PENDING
  - Falsified if: an instruction remembers such a number afterwards
- `Broiler.VM.Profile.JavaScript.JsProgramRows.Lapses(byte*, byte[])` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `2A3614`, PENDING
  - Falsified if: a way is kept that is of such a number, or leads to it
- `Broiler.VM.Profile.JavaScript.JsMemory` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `E05D48`, PENDING
  - Falsified if: a block or a handle something can still reach is given back
- `Broiler.VM.Profile.JavaScript.JsMemory.JsMemory(JsEngine, IVmMeter, bool)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `8B4E8F`, PENDING
  - Falsified if: emitted code finds a free block, a domain or a receiver of another instance's there
- `Broiler.VM.Profile.JavaScript.JsMemory.Aligned(int, bool)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `71481D`, PENDING
  - Falsified if: the address is one the .NET collector may move, or the array can be let go of before the instance is
- `Broiler.VM.Profile.JavaScript.JsMemory.Take(int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `1032F3`, PENDING
  - Falsified if: a block is answered that somebody else has
- `Broiler.VM.Profile.JavaScript.JsMemory.Chunk(int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `822F70`, PENDING
  - Falsified if: memory is taken that neither allowance was asked for, or a block's address does not fit a reference
- `Broiler.VM.Profile.JavaScript.JsMemory.Room(byte*, int, out nint)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `1863D9`, PENDING
  - Falsified if: a frame is placed over one that still stands, or past the end of its segment
- `Broiler.VM.Profile.JavaScript.JsMemory.Enlist(object, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `21345B`, PENDING
  - Falsified if: the handle names an entry that is still another's
- `Broiler.VM.Profile.JavaScript.JsMemory.Read(JsValueCell*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `A460D0`, PENDING
  - Falsified if: a cell is read as another value than was written to it
- `Broiler.VM.Profile.JavaScript.JsMemory.StandIn(int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `B44ACD`, PENDING
  - Falsified if: two stand-ins stand for one block
- `Broiler.VM.Profile.JavaScript.JsMemory.Stand(byte*, int, ulong, object)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `3C7D69`, PENDING
  - Falsified if: two stand-ins stand for one block
- `Broiler.VM.Profile.JavaScript.JsMemory.ReferenceTo(JsScriptFunction)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `8BD016`, PENDING
  - Falsified if: a function or a scope gets a second block, or a faint one is answered
- `Broiler.VM.Profile.JavaScript.JsMemory.TryClosure(JsProgram, int, ulong, JsValueCell*, uint, JsValueCell*)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `0E9DB6`, PENDING
  - Falsified if: a function is made without a managed object that needs more than its block holds
- `Broiler.VM.Profile.JavaScript.JsMemory.FunctionOf(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `AA8AD8`, PENDING
  - Falsified if: managed code is given another object for a block than the one that stands for it
- `Broiler.VM.Profile.JavaScript.JsMemory.ReferenceTo(JsEnvironment)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `FF9E5A`, PENDING
  - Falsified if: a function or a scope gets a second block, or a faint one is answered
- `Broiler.VM.Profile.JavaScript.JsMemory.RecordFrom(int, ulong, JsValueCell*, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `2E6E7F`, PENDING
  - Falsified if: a slot of the new record is left as the block was found
- `Broiler.VM.Profile.JavaScript.JsMemory.SlotOf(ulong, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `B84D31`, PENDING
  - Falsified if: a cell outside the record is answered
- `Broiler.VM.Profile.JavaScript.JsMemory.EnvironmentOf(ulong)` in `src/Broiler.VM.Profile.JavaScript/JsMemory.cs` - Security=High, Spec=none cited, `B866ED`, PENDING
  - Falsified if: managed code is given another object for a record than the one that stands for it
- `Broiler.VM.Profile.JavaScript.JsNativeAbiObservation` in `src/Broiler.VM.Profile.JavaScript/JsNativeAbi.cs` - Security=High, Spec=none cited, `AB829C`, PENDING
  - Falsified if: a field here reports something the trampoline did not record
- `Broiler.VM.Profile.JavaScript.JsNativeAbi` in `src/Broiler.VM.Profile.JavaScript/JsNativeAbi.cs` - Security=Critical, Spec=none cited, `2AA164`, PENDING
  - Falsified if: any product execution path calls this, or a mapping it makes is writable and executable at once
- `Broiler.VM.Profile.JavaScript.JsNativeAbi.Run(ReadOnlySpan<byte>, uint, uint, int, int, double[], long, int)` in `src/Broiler.VM.Profile.JavaScript/JsNativeAbi.cs` - Security=Critical, Spec=none cited, `08BF85`, PENDING
  - Falsified if: this reports a stack pointer the trampoline did not record, or it returns without releasing the mapping
- `Broiler.VM.Profile.JavaScript.JsNativeInstance` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `2874CD`, PENDING
  - Falsified if: anything reachable from this instance holds a managed reference emitted code can dereference
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.OperandSlabSlots` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `A12001`, PENDING
  - Falsified if: an emitted unit can be entered when fewer slots remain than its region needs
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.OutgoingArgumentHeadroom` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `9C90B6`, PENDING
  - Falsified if: a call's argument store reaches past the end of the operand slab's array
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.FuelPerInvocation` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `5FA9CD`, PENDING
  - Falsified if: an invocation runs past this many charged events without the meter being consulted
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.JsNativeInstance(JsProgram, IVmExecutionEnvironment, JsNativePage, double[], double[], double[], long[])` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `361FFF`, PENDING
  - Falsified if: an instance is constructed around a mapping that is not armed
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.Operands` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `489648`, PENDING
  - Falsified if: this slab is not pinned, so the collector can move it while emitted code holds its address
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.Bindings` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `75149F`, PENDING
  - Falsified if: this slab is not pinned, or a slot of it is readable by emitted code before an initialiser stored to it
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.Fuel` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `5C814B`, PENDING
  - Falsified if: this slab is not pinned, so the collector can move it while emitted code is decrementing it
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.TryCreate(JsProgram, IVmExecutionEnvironment)` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `CB5E00`, PENDING
  - Falsified if: an instance is produced whose mapping is not armed
- `Broiler.VM.Profile.JavaScript.JsNativeInstance.Dispose()` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `BBF07B`, PENDING
  - Falsified if: a mapping outlives the instance that owns it, or is released while an invocation is still inside it
- `Broiler.VM.Profile.JavaScript.JsNativeExecution` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `65CC7E`, PENDING
  - Falsified if: the form an invocation runs under differs from the form its handle carried when it was minted
- `Broiler.VM.Profile.JavaScript.JsNativeExecution.CarriesEmittedCode(JsProgram)` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `2492DE`, PENDING
  - Falsified if: this answers true for an artifact emitted for a convention this process does not use
- `Broiler.VM.Profile.JavaScript.JsNativeExecution.HostArchitecture` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `FD13FE`, PENDING
  - Falsified if: this names a convention other than the one this process actually uses
- `Broiler.VM.Profile.JavaScript.JsNativeExecution.Instantiate(JsProgram, IVmExecutionEnvironment)` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `DC113E`, PENDING
  - Falsified if: an artifact emitted for another architecture is instantiated
- `Broiler.VM.Profile.JavaScript.JsNativeExecution.Invoke(VmProfileId, JsNativeInstance, in VmInvocationRequest, Broiler.VM.Ubc.UbcInstructionCounts?)` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=Critical, Spec=none cited, `F1ACFA`, PENDING
  - Falsified if: a value is reported that the emitted code did not leave in the frame's first operand slot
- `Broiler.VM.Profile.JavaScript.JsNativeExecution.TryFindSymbol(JsProgram, uint, out uint)` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `B97A49`, PENDING
  - Falsified if: an offset is returned for a unit the symbol table does not name
- `Broiler.VM.Profile.JavaScript.JsNativeExecution.Render(double)` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `794D31`, PENDING
  - Falsified if: a completion of undefined is reported as a Number, or a Number as undefined
- `Broiler.VM.Profile.JavaScript.JsNativeExecution.TypeOf(double)` in `src/Broiler.VM.Profile.JavaScript/JsNativeExecution.cs` - Security=High, Spec=none cited, `0FC6E8`, PENDING
  - Falsified if: this disagrees with what the interpreter's typeof answers for the same value
- `Broiler.VM.Profile.JavaScript.JsObject.shape` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `0BF1C8`, PENDING
  - Falsified if: it is the shape of an object laid out otherwise, or stays after a change to a table this object owns
- `Broiler.VM.Profile.JavaScript.JsObject.laid` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `045563`, PENDING
  - Falsified if: it is set while a slot of this object still holds a value, or is another object's
- `Broiler.VM.Profile.JavaScript.JsObject.inherited` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `1EF216`, PENDING
  - Falsified if: an object is another's prototype and this is not set
- `Broiler.VM.Profile.JavaScript.JsObject.LayoutKind` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `C46855`, PENDING
  - Falsified if: a type whose own-property members are not this class's answers Plain
- `Broiler.VM.Profile.JavaScript.JsObject.Shape` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `D9AF3F`, PENDING
  - Falsified if: it is a shape the object had before its last change of layout
- `Broiler.VM.Profile.JavaScript.JsObject.Near` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `58055C`, PENDING
  - Falsified if: it is not null for a laid object
- `Broiler.VM.Profile.JavaScript.JsObject.NearSlot(int)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `029537`, PENDING
  - Falsified if: the caller did not find the shape by Near
- `Broiler.VM.Profile.JavaScript.JsObject.GrowsAlone` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `916AAF`, PENDING
  - Falsified if: it says so of a prototype, or of an object that takes no property
- `Broiler.VM.Profile.JavaScript.JsObject.Inherited()` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `8BFD2E`, PENDING
  - Falsified if: an object that has served as a prototype has changed and the epoch stands
- `Broiler.VM.Profile.JavaScript.JsObject.IsReplaceable` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `64C446`, PENDING
  - Falsified if: it says so of an object with a state of its own, or whose identity somebody who does not hold it remembers
- `Broiler.VM.Profile.JavaScript.JsObject.IsAllItSays` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `390984`, PENDING
  - Falsified if: an object made of those alone could be told from this one by somebody who does not hold this one
- `Broiler.VM.Profile.JavaScript.JsObject.Inherit()` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `006CC9`, PENDING
  - Falsified if: emitted code may still add a property to a prototype by itself
- `Broiler.VM.Profile.JavaScript.JsObject.Move(JsLaid)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `29834B`, PENDING
  - Falsified if: a slot was not copied, or a value is still read from here
- `Broiler.VM.Profile.JavaScript.JsObject.Seen()` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `775202`, PENDING
  - Falsified if: the shape answered is another object's of another layout
- `Broiler.VM.Profile.JavaScript.JsObject.Slot(int)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `728A75`, PENDING
  - Falsified if: the slot is not one of the shape the caller compared
- `Broiler.VM.Profile.JavaScript.JsObject.RootUnder(JsObject, JsShapeKind)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `8AC756`, PENDING
  - Falsified if: the shape answered is of another kind or prototype
- `Broiler.VM.Profile.JavaScript.JsObject.Put(int, in JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `BBAA3E`, PENDING
  - Falsified if: the slot is not one of the shape the caller compared
- `Broiler.VM.Profile.JavaScript.JsObject.FindData(string, out bool)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `F9C569`, PENDING
  - Falsified if: it answers a slot for an accessor, or says a read-only property may be written
- `Broiler.VM.Profile.JavaScript.JsObject.Grow(JsShape, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `28622C`, PENDING
  - Falsified if: the object did not have the shape next was reached from, or could not take a property
- `Broiler.VM.Profile.JavaScript.JsObject.Rooted()` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `4C9DC4`, PENDING
  - Falsified if: the shape answered is of another kind or prototype than the object's
- `Broiler.VM.Profile.JavaScript.JsObject.Find(string, out JsPropertyAttributes)` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `3B2443`, PENDING
  - Falsified if: it answers a slot whose key is another, or a slot past the object's own count
- `Broiler.VM.Profile.JavaScript.JsObject.TakeTable()` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `F12A23`, PENDING
  - Falsified if: the table shares an array with the shape the object leaves
- `Broiler.VM.Profile.JavaScript.JsObject.Relaid()` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `5A56FA`, PENDING
  - Falsified if: a remembered lookup still matches the object, or one that inherits from it
- `Broiler.VM.Profile.JavaScript.JsObject.OwnSymbols()` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `426958`, PENDING
  - Falsified if: a Symbol-keyed property set on one object, or deleted from it, changes another's
- `Broiler.VM.Profile.JavaScript.JsMappedArguments` in `src/Broiler.VM.Profile.JavaScript/JsObject.cs` - Security=High, Spec=none cited, `0C7FAE`, PENDING
  - Falsified if: a mapped index answers a value other than its parameter's current binding, or a deleted, accessor-replaced or non-writable index still writes or reads the parameter
- `Broiler.VM.Profile.JavaScript.JsOperandReads` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=Critical, Spec=none cited, `E5301D`, PENDING
  - Falsified if: an instruction reads or pops an operand this does not say
- `Broiler.VM.Profile.JavaScript.JsOperandReads.ReadDepth(byte[], int)` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=Critical, Spec=none cited, `5C2997`, PENDING
  - Falsified if: for some opcode the arm reads a slot deeper than the depth this answers
- `Broiler.VM.Profile.JavaScript.JsOperandReads.Depth(JsOpcode, uint, int)` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=Critical, Spec=none cited, `790494`, PENDING
  - Falsified if: for some opcode the arm reads a slot deeper than the depth this answers
- `Broiler.VM.Profile.JavaScript.JsOperandReads.Pops(byte[], int)` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=High, Spec=none cited, `0FA930`, PENDING
  - Falsified if: it answers other than JsOpcodes.TryDescribe's pops for the instruction and its operand
- `Broiler.VM.Profile.JavaScript.JsOperandReads.FixedPops` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=High, Spec=none cited, `FF9330`, PENDING
  - Falsified if: an entry other than minus one differs from TryDescribe's pops for some operand of that opcode
- `Broiler.VM.Profile.JavaScript.JsOperandReads.FixedReads` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=High, Spec=none cited, `63C412`, PENDING
  - Falsified if: an entry other than minus one differs from the read depth the slow path answers for some operand of that opcode
- `Broiler.VM.Profile.JavaScript.JsOperandReads.BuildFixed(bool)` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=High, Spec=none cited, `D2B3E8`, PENDING
  - Falsified if: an opcode whose count varies with its operand gets an entry other than minus one
- `Broiler.VM.Profile.JavaScript.JsOperandReads.Pops(JsOpcode, uint)` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=High, Spec=none cited, `BA50DF`, PENDING
  - Falsified if: it answers a count for an opcode TryDescribe does not describe
- `Broiler.VM.Profile.JavaScript.JsOperandReads.Operand(byte[], int, JsOpcode)` in `src/Broiler.VM.Profile.JavaScript/JsOperandReads.cs` - Security=High, Spec=none cited, `F7D4AE`, PENDING
  - Falsified if: for some operand shape it answers other than the verifier's decoding of the same bytes
- `Broiler.VM.Profile.JavaScript.JsPattern.Read(RegexProgram, Action?)` in `src/Broiler.VM.Profile.JavaScript/JsPattern.cs` - Security=High, Spec=none cited, `FFACC6`, PENDING
  - Falsified if: a step of the library's program becomes one that matches or costs otherwise
- `Broiler.VM.Profile.JavaScript.JsPattern.Read(RegexStrings)` in `src/Broiler.VM.Profile.JavaScript/JsPattern.cs` - Security=High, Spec=none cited, `75BDCA`, PENDING
  - Falsified if: a step of the library's program becomes one that matches or costs otherwise
- `Broiler.VM.Profile.JavaScript.JsPattern.Ignoring(ReadOnlySpan<int>, bool, bool)` in `src/Broiler.VM.Profile.JavaScript/JsPattern.cs` - Security=High, Spec=none cited, `9E181C`, PENDING
  - Falsified if: a character passes that no character of the set is the same as, or one does not pass that is
- `Broiler.VM.Profile.JavaScript.JsPattern.OfCanonical(ReadOnlySpan<int>, bool)` in `src/Broiler.VM.Profile.JavaScript/JsPattern.cs` - Security=High, Spec=none cited, `E34BC6`, PENDING
  - Falsified if: a character passes whose canonical one is not in the set
- `Broiler.VM.Profile.JavaScript.JsRealm.ArrayShiftRun(JsEngine, JsValue, double, double, double)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Array.cs` - Security=High, Spec=none cited, `E7BB17`, PENDING
  - Falsified if: guest code, a hole or a refusal would have been met by moving them one by one
- `Broiler.VM.Profile.JavaScript.JsRealm.GetAsyncIterator(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.AsyncGenerator.cs` - Security=High, Spec=none cited, `EFF362`, PENDING
  - Falsified if: a `for await` over an object carrying `Symbol.asyncIterator` reaches the synchronous wrapper, or one over an Array of promises answers the promises rather than their values
- `Broiler.VM.Profile.JavaScript.JsRealm.BigIntWrap(JsEngine, JsValue[], bool)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.BigInt.cs` - Security=High, Spec=none cited, `C9DF6D`, PENDING
  - Falsified if: the value is converted before the width, a Number value is accepted, or a result past MaximumBits is answered
- `Broiler.VM.Profile.JavaScript.JsRealm.BinaryResizeBuffer(JsEngine, JsArrayBuffer, int)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Binary.cs` - Security=High, Spec=none cited, `C37D0C`, PENDING
  - Falsified if: a resize the fuel meter, the live-bytes ceiling or the allocator refuses leaves the buffer at a different length or with different bytes
- `Broiler.VM.Profile.JavaScript.JsRealm` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `60DD8D`, PENDING
  - Falsified if: a clone graph carries a reference into the realm that produced it
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneSerialize(JsValue, long, long)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `001FD2`, PENDING
  - Falsified if: a serialization completes for a function, a symbol, a Proxy or an unlisted brand, or its work is not charged
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneSerializeWithTransfer(JsValue, JsValue[], long, long)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `C51724`, PENDING
  - Falsified if: a refused transfer leaves any listed buffer detached, or a completed one leaves any listed buffer attached
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneDeserialize(JsCloneCarrier)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `185FAE`, PENDING
  - Falsified if: a rebuilt object has a prototype that is not this realm's, or two adoptions share a buffer
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneBuffer(JsCloneRecord)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `A67638`, PENDING
  - Falsified if: the destination buffer shares its byte array with the carrier or another adoption
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneView(JsCloneRecord, JsObject?[])` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `02FC0D`, PENDING
  - Falsified if: a view is built over bytes outside its buffer, or two views of one source buffer see two buffers
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneBigInt(JsCloneSlot)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `D53C16`, PENDING
  - Falsified if: a BigInt slot is rebuilt uncharged, or a slot of another kind is read as a BigInt
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `499643`, PENDING
  - Falsified if: one source object produces two records, or a bound is passed without a refusal
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.maxEntries` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `88E752`, PENDING
  - Falsified if: this bound is larger than JsCloneCarrier.MaxEntries
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.maxBytes` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `5AF476`, PENDING
  - Falsified if: this bound is larger than JsCloneCarrier.MaxBytes
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.Run(JsValue, JsValue[])` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `549634`, PENDING
  - Falsified if: getters run in an order other than HTML's recursive depth-first order
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.CheckTransferList(JsValue[])` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `CA502E`, PENDING
  - Falsified if: a transfer list naming a non-ArrayBuffer or one buffer twice is admitted
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.Validate(List<(JsArrayBuffer Buffer, JsCloneRecord Record)>)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `542286`, PENDING
  - Falsified if: a detached buffer or one past the byte bound reaches the commit
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.Slot(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `DF1346`, PENDING
  - Falsified if: a Symbol value serializes rather than being refused
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.Record(JsObject)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `AE1062`, PENDING
  - Falsified if: an object whose brand is not in the matrix is recorded as any kind at all
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.RefuseDetachedView(bool)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `551994`, PENDING
  - Falsified if: a typed array or DataView over a detached buffer serializes, whether or not its buffer was recorded first
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.RefuseResizable(JsArrayBuffer)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `22B2B9`, PENDING
  - Falsified if: a resizable ArrayBuffer, or a typed array or DataView over one, serializes
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.Buffer(JsObject, JsArrayBuffer)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `6E7E72`, PENDING
  - Falsified if: the carrier holds the source buffer's own byte array, or a detached buffer serializes
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.New(JsObject, JsCloneKind, out JsCloneRecord)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `E54E31`, PENDING
  - Falsified if: an object is entered in the memory map after its contents are serialized
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.Count(long)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `CDB11E`, PENDING
  - Falsified if: an entry is added past the bound without a refusal
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.CountText(string)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `2BB13D`, PENDING
  - Falsified if: distinct string text is carried past the byte bound without a refusal
- `Broiler.VM.Profile.JavaScript.JsRealm.CloneWriter.CountBigInt(JsBigInt)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Clone.cs` - Security=High, Spec=none cited, `16F03F`, PENDING
  - Falsified if: a BigInt is carried past the byte bound without a refusal, or carried uncharged
- `Broiler.VM.Profile.JavaScript.JsRealm.DisposeScopeFold(JsEngine, JsDisposeScope, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Disposal.cs` - Security=High, Spec=none cited, `6F7B69`, PENDING
  - Falsified if: a second throw during one scope's disposal replaces the first instead of suppressing it, or a forced return is reported as a thrown value
- `Broiler.VM.Profile.JavaScript.JsRealm.DisposeScopeStep(JsEngine, JsDisposeScope, out JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Disposal.cs` - Security=High, Spec=none cited, `F3F6F6`, PENDING
  - Falsified if: an entry of one scope is called twice, a synchronous entry's result is awaited, or a nullish await using owes more or fewer awaits than DisposeResources performs
- `Broiler.VM.Profile.JavaScript.JsRealm.DisposeScopeEnd(JsEngine, JsDisposeScope, bool)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Disposal.cs` - Security=High, Spec=none cited, `2AD8C7`, PENDING
  - Falsified if: a scope whose disposal threw completes normally, or a scope disposed twice runs any entry twice
- `Broiler.VM.Profile.JavaScript.JsRealm.JsDisposalRun` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Disposal.cs` - Security=High, Spec=none cited, `E99113`, PENDING
  - Falsified if: an entry of one disposeAsync() run is called twice, or the run settles its promise before every entry's awaited result has settled
- `Broiler.VM.Profile.JavaScript.JsRealm.JsDisposalRun.Continue(JsEngine)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Disposal.cs` - Security=High, Spec=none cited, `A97F1B`, PENDING
  - Falsified if: a guest throw from a disposer escapes disposeAsync() synchronously instead of rejecting its promise
- `Broiler.VM.Profile.JavaScript.JsDisposeScope.From(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Disposal.cs` - Security=High, Spec=none cited, `119C32`, PENDING
  - Falsified if: a value that is not a disposal scope is treated as one
- `Broiler.VM.Profile.JavaScript.JsRealm` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Dynamic.cs` - Security=High, Spec=none cited, `60DD8D`, PENDING
  - Falsified if: anything in this file is built into a realm whose composition did not admit broiler.javascript.dynamic
- `Broiler.VM.Profile.JavaScript.JsRealm.EvalIntrinsic` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Dynamic.cs` - Security=High, Spec=none cited, `D093DD`, PENDING
  - Falsified if: this holds a function object the guest can reach under any other name
- `Broiler.VM.Profile.JavaScript.JsRealm.IsEvalIntrinsic(JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Dynamic.cs` - Security=High, Spec=none cited, `B458DE`, PENDING
  - Falsified if: it answers true for a function object this realm did not build as its own eval
- `Broiler.VM.Profile.JavaScript.JsRealm.SetupDynamic()` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Dynamic.cs` - Security=High, Spec=none cited, `9E4BEF`, PENDING
  - Falsified if: it installs a global that turns source into code without going through the mediator
- `Broiler.VM.Profile.JavaScript.JsRealm.FromSourceOrRefuse(JsEngine, JsValue[], string, string)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Dynamic.cs` - Security=High, Spec=none cited, `B996D0`, PENDING
  - Falsified if: it turns source into code in a realm whose composition did not admit broiler.javascript.dynamic
- `Broiler.VM.Profile.JavaScript.JsRealm.FromSource(JsEngine, JsValue[], string)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Dynamic.cs` - Security=High, Spec=none cited, `C97B50`, PENDING
  - Falsified if: the assembled source is evaluated anywhere but the global scope
- `Broiler.VM.Profile.JavaScript.JsRealm.TryStep(JsEngine, JsBuiltinIterator, out JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Iterator.cs` - Security=High, Spec=none cited, `3F265D`, PENDING
  - Falsified if: it charges for a step otherwise than the function does, or leaves the iterator in another state
- `Broiler.VM.Profile.JavaScript.JsRealm.ArrayIteratorsMayReturn()` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Iterator.cs` - Security=High, Spec=none cited, `7A0BA4`, PENDING
  - Falsified if: it answers false while a lookup of the name on an iterator of an array would find something or run guest code
- `Broiler.VM.Profile.JavaScript.JsLexicalBinding.cell` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Lexical.cs` - Security=High, Spec=none cited, `3C5A74`, PENDING
  - Falsified if: the cell is another binding's, or in a block that was given back
- `Broiler.VM.Profile.JavaScript.JsLexicalBinding.Move(JsMemory, void*)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Lexical.cs` - Security=High, Spec=none cited, `C2CD72`, PENDING
  - Falsified if: the cell is written before it holds the value
- `Broiler.VM.Profile.JavaScript.JsRealm.PromiseSchedule(JsEngine, JsPromiseReaction, JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Promise.cs` - Security=High, Spec=none cited, `F05587`, PENDING
  - Falsified if: a promise reaction runs before the synchronous continuation of whatever settled or observed the promise
- `Broiler.VM.Profile.JavaScript.JsRealm.NewHostPromise(JsEngine)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Promise.cs` - Security=High, Spec=none cited, `D45325`, PENDING
  - Falsified if: a host promise is built from a prototype a guest assignment to Promise can replace
- `Broiler.VM.Profile.JavaScript.JsRealm.AwaitOn(JsEngine, JsValue, Action<JsEngine, JsValue, bool>)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Promise.cs` - Security=High, Spec=none cited, `10914B`, PENDING
  - Falsified if: an `await` of a value that is not a promise continues without yielding to the job queue
- `Broiler.VM.Profile.JavaScript.JsRealm.RegExpLook(JsEngine, RegExpProgram, string, int, bool, int[])` in `src/Broiler.VM.Profile.JavaScript/JsRealm.RegExp.Matcher.cs` - Security=High, Spec=none cited, `FD39A9`, PENDING
  - Falsified if: a look in the machine-code form is made by a machine that reads the pattern
- `Broiler.VM.Profile.JavaScript.JsRealm.RegExpWrite(JsEngine, RegExpProgram)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.RegExp.Matcher.cs` - Security=High, Spec=none cited, `DC92B9`, PENDING
  - Falsified if: code is let go of while a look runs in it, or the instance goes on paying for code it let go of
- `Broiler.VM.Profile.JavaScript.JsRealm.RegExpFlagsUntouched()` in `src/Broiler.VM.Profile.JavaScript/JsRealm.RegExp.cs` - Security=High, Spec=none cited, `A25E4D`, PENDING
  - Falsified if: it says so after a program has replaced, deleted or redefined one of them
- `Broiler.VM.Profile.JavaScript.JsRealm` in `src/Broiler.VM.Profile.JavaScript/JsRealm.ShadowRealm.cs` - Security=High, Spec=none cited, `60DD8D`, PENDING
  - Falsified if: a function runs in a ShadowRealm with a host member, or anything but a primitive or a wrapper crosses its boundary
- `Broiler.VM.Profile.JavaScript.JsRealm.SetupShadowRealm()` in `src/Broiler.VM.Profile.JavaScript/JsRealm.ShadowRealm.cs` - Security=High, Spec=none cited, `91450B`, PENDING
  - Falsified if: a realm builds ShadowRealm without the dynamic surface, or its evaluate compiles outside the mediator
- `Broiler.VM.Profile.JavaScript.JsRealm` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Shared.cs` - Security=High, Spec=none cited, `60DD8D`, PENDING
  - Falsified if: a shared buffer is detached, transferred or reachable as an ArrayBuffer, or an Atomics access is not sequentially consistent
- `Broiler.VM.Profile.JavaScript.JsRealm.SetupShared()` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Shared.cs` - Security=High, Spec=none cited, `6FA5A2`, PENDING
  - Falsified if: a realm builds SharedArrayBuffer or Atomics without the binary and shared surfaces, or a shared buffer is reachable as an ArrayBuffer
- `Broiler.VM.Profile.JavaScript.JsRealm.AtomicsDoWait(JsEngine, JsValue[], bool)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.Shared.cs` - Security=High, Spec=none cited, `2373E3`, PENDING
  - Falsified if: Atomics.wait blocks an agent whose host did not say it may block
- `Broiler.VM.Profile.JavaScript.JsRealm.NormalizeText(JsEngine, string, bool, bool)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.String.cs` - Security=High, Spec=none cited, `0BE9D3`, PENDING
  - Falsified if: a guest string makes normalize allocate or loop over an expansion it was not charged for, or answer other than the pinned NormalizationTest.txt vectors
- `Broiler.VM.Profile.JavaScript.JsRealm.ChangeCase(JsEngine, string, bool, CaseLanguage)` in `src/Broiler.VM.Profile.JavaScript/JsRealm.String.cs` - Security=High, Spec=none cited, `58BAEA`, PENDING
  - Falsified if: a case conversion charges a total, or exhausts at a point, other than this profile's own conversion did for the same text before SJL-7.4
- `Broiler.VM.Profile.JavaScript.JsNameTable` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `B75B8F`, PENDING
  - Falsified if: two live entries below one count have one key, or an entry a shape counts is changed while another object has that shape
- `Broiler.VM.Profile.JavaScript.JsNameTable.Find(string, int)` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `70F631`, PENDING
  - Falsified if: it answers a slot whose key is another, or minus one for a key that stands below the limit
- `Broiler.VM.Profile.JavaScript.JsShape` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `E9CC73`, PENDING
  - Falsified if: two objects with one shape differ in kind, in prototype, or in a key, an attribute or a slot
- `Broiler.VM.Profile.JavaScript.JsShape.epoch` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `1C39E5`, PENDING
  - Falsified if: an object that has served as a prototype changes its layout and this does not move before the next lookup on the thread
- `Broiler.VM.Profile.JavaScript.JsShape.Epoch` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `C8CA79`, PENDING
  - Falsified if: it reads a value older than the last change made on this thread
- `Broiler.VM.Profile.JavaScript.JsShape.Advance()` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `5E521E`, PENDING
  - Falsified if: a change made on another thread at the same time is lost
- `Broiler.VM.Profile.JavaScript.JsShape.With(string, JsPropertyAttributes)` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `D66F7D`, PENDING
  - Falsified if: the shape answered has another key or attribute in the new slot, or loses one below it
- `Broiler.VM.Profile.JavaScript.JsEpoch` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `081738`, PENDING
  - Falsified if: JsShape's epoch moves and this one does not, before the thread that moved it reads either
- `Broiler.VM.Profile.JavaScript.JsEpoch.At` in `src/Broiler.VM.Profile.JavaScript/JsShape.cs` - Security=High, Spec=none cited, `11D7B8`, PENDING
  - Falsified if: the array it points into may move or be let go of
- `Broiler.VM.Profile.JavaScript.JsAtomicAccess` in `src/Broiler.VM.Profile.JavaScript/JsShared.cs` - Security=High, Spec=none cited, `501B83`, PENDING
  - Falsified if: an atomic access is not sequentially consistent with another atomic access to the same element, or a four-byte one takes a lock
- `Broiler.VM.Profile.JavaScript.JsAtomicAccess.ReadModifyWrite(byte[], int, int, object, System.Func<long, long, long>, long)` in `src/Broiler.VM.Profile.JavaScript/JsShared.cs` - Security=High, Spec=none cited, `91A202`, PENDING
  - Falsified if: an atomic access is not sequentially consistent with another atomic access to the same element, or a four-byte one takes a lock
- `Broiler.VM.Profile.JavaScript.JsUniversal.TryTranslate(JsArtifactImage, out JsUniversalCode, out string)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `FF8B6D`, PENDING
  - Falsified if: two calls over one image answer different code, or a reachable instruction is left out
- `Broiler.VM.Profile.JavaScript.JsUniversal.TryReach(byte[], int, int, List<JsExceptionRegionRow>, int[], out int, out string)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `A192EA`, PENDING
  - Falsified if: an instruction control can reach keeps no height
- `Broiler.VM.Profile.JavaScript.JsUniversal.Write(byte[], int, List<byte>, List<(int At, int Target)>)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `1DD974`, PENDING
  - Falsified if: an instruction is written with another opcode or operand than the JavaScript instruction at its offset has
- `Broiler.VM.Profile.JavaScript.JsUniversal.TryGetProgram(IVmVerifiedState?, out JsProgram)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `911F12`, PENDING
  - Falsified if: it answers a program for a state this family's hook did not make
- `Broiler.VM.Profile.JavaScript.JsUniversalState.Unit(int)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `838A57`, PENDING
  - Falsified if: two calls for one unit answer different steps
- `Broiler.VM.Profile.JavaScript.JsUniversalState.Cells(int)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `D5BD62`, PENDING
  - Falsified if: two calls for one unit answer different steps
- `Broiler.VM.Profile.JavaScript.JsUniversalState.Lower(int)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `ABAE96`, PENDING
  - Falsified if: two calls for one unit answer different steps
- `Broiler.VM.Profile.JavaScript.JsUniversalProgram.Entry(IUbcUnitRunner)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `BAB820`, PENDING
  - Falsified if: it answers an address of another program's code
- `Broiler.VM.Profile.JavaScript.JsUniversalProgram.AddressOf(IUbcUnitRunner, int, int)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `0AD7C1`, PENDING
  - Falsified if: it is the address of another instruction
- `Broiler.VM.Profile.JavaScript.JsUniversalProgram.Entered` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `C5CA09`, PENDING
  - Falsified if: a unit with a typed body, a generator, an async function or a derived constructor has a flag set
- `Broiler.VM.Profile.JavaScript.JsUniversalProgram.ReadsArguments(JsCodeUnit, byte[])` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `508634`, PENDING
  - Falsified if: it answers false for a unit whose code reads an argument other than from its environment
- `Broiler.VM.Profile.JavaScript.JsUniversalVerifier` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=Critical, Spec=none cited, `86FB9B`, PENDING
  - Falsified if: universal code that is not the translation of the artifact beside it is admitted
- `Broiler.VM.Profile.JavaScript.JsUniversalVerifier.Begin(UbcHookArtifact, out object?)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=Critical, Spec=none cited, `E8FBB3`, PENDING
  - Falsified if: it admits code that differs in one byte from the translation of the JavaScript artifact beside it, or a JavaScript artifact the profile's own verifier refuses
- `Broiler.VM.Profile.JavaScript.JsUniversalVerifier.Same(UbcArtifact, JsUniversalCode)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=Critical, Spec=none cited, `2D094C`, PENDING
  - Falsified if: it answers true for sections that differ from the translation's in any field
- `Broiler.VM.Profile.JavaScript.JsUniversalVerifier.Context` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `051EBB`, PENDING
  - Falsified if: a runtime that registers no module resolver has a module artifact admitted
- `Broiler.VM.Profile.JavaScript.JsFamily` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `307270`, PENDING
  - Falsified if: an instruction is given another meaning than the interpreter's arm for it
- `Broiler.VM.Profile.JavaScript.JsFamily.Handle(ref UbcActivation, byte, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `A82721`, PENDING
  - Falsified if: it answers that control goes on at an instruction other than the one the engine stopped at
- `Broiler.VM.Profile.JavaScript.JsFamily.GoOnOverCells(ref UbcActivation, ulong)` in `src/Broiler.VM.Profile.JavaScript/JsUniversal.cs` - Security=High, Spec=none cited, `F3B59D`, PENDING
  - Falsified if: it runs for a unit whose arguments were not what its words assume and answers anything but the end of that unit
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `233469`, PENDING
  - Falsified if: a word instruction runs on a slot that could hold a value other than a Number, or a binding is read before it is stored without the ReferenceError the language gives
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.allowance` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `B189E1`, PENDING
  - Falsified if: the interpretation of a unit looks at or copies more cells than its allowance
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.widened` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `80B2F7`, PENDING
  - Falsified if: a pass that changed a type or a demand leaves it unset
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.variables` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `270D70`, PENDING
  - Falsified if: an entry is weakened once it was set
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Qualifies(JsArtifactImage, JsFunctionRow, int[])` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `660453`, PENDING
  - Falsified if: a function whose own scope records something outside the activation can reach qualifies
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Admits(JsOpcode)` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `142956`, PENDING
  - Falsified if: an instruction whose arm reads, captures or replaces the activation's scope list is admitted
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Solve()` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `C9B886`, PENDING
  - Falsified if: it answers true while some instruction's state would still change
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Join(int, State)` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `00FD27`, PENDING
  - Falsified if: two paths that disagree about a slot's type or about a binding's having been stored are merged into the stronger claim
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Demand(Cell)` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `E7E4B0`, PENDING
  - Falsified if: a word still reaches an instruction that reads a value there
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Raise(Variable, JsWordType)` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `15177B`, PENDING
  - Falsified if: a binding's type is narrowed after an instruction was typed by it
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.TryVariable(int, int[], out Variable)` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `D7788D`, PENDING
  - Falsified if: a binding of an enclosing function is answered as this one's
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Interpret(int, State, out List<(int Target, State State)>)` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `78E40E`, PENDING
  - Falsified if: a result is given the type Number for some operands that make it anything else
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.DemandWindow(int, Cell[])` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `87F8AA`, PENDING
  - Falsified if: a slot the instruction's arm reads is left a word
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Kind(int, JsOpcode, Cell[])` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `A69EB5`, PENDING
  - Falsified if: two passes over one state are answered differently
- `Broiler.VM.Profile.JavaScript.JsUniversalTyping.Write(List<byte>, List<int>)` in `src/Broiler.VM.Profile.JavaScript/JsUniversalTyping.cs` - Security=High, Spec=none cited, `323B49`, PENDING
  - Falsified if: an instruction is written for other types than the fixed point holds before it
- `Broiler.VM.Profile.JavaScript.JsValue.Accessor(JsAccessorPair)` in `src/Broiler.VM.Profile.JavaScript/JsValue.cs` - Security=High, Spec=none cited, `CF117C`, PENDING
  - Falsified if: one is pushed, stored in a binding or answered by a lookup
- `Broiler.VM.Profile.JavaScript.JsVerifier.ReadManifest(in VmArtifactDescriptor, ref VmBoundedReader, Sections)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `7CFF0B`, PENDING
  - Falsified if: an artifact naming a manifest this build does not accept is admitted, or the descriptor and the payload are allowed to name different ones
- `Broiler.VM.Profile.JavaScript.JsVerifier.ReadBigInt(ref VmBoundedReader, Sections, out JsValue)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `07C246`, PENDING
  - Falsified if: a BigInt constant wider than the format ceiling, or spelled non-canonically, is admitted
- `Broiler.VM.Profile.JavaScript.JsVerifier.PollGranularity` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `ABEA1E`, PENDING
  - Falsified if: this and the longest single read sum to more than the declared bound and one
- `Broiler.VM.Profile.JavaScript.JsVerifier.ReadNativeCode(ref VmBoundedReader, ulong, Sections)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `1CC3CF`, PENDING
  - Falsified if: a declared length that disagrees with the bytes present is accepted, or an architecture value this build cannot name is
- `Broiler.VM.Profile.JavaScript.JsVerifier.ReadNativeSymbols(ref VmBoundedReader, Sections)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `F1C392`, PENDING
  - Falsified if: an offset outside the emitted blob is accepted, or two rows naming one code unit are
- `Broiler.VM.Profile.JavaScript.JsVerifier.ReadEvalScopes(ref VmBoundedReader, JavaScriptReadAdapter, Sections)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `D1DE97`, PENDING
  - Falsified if: a row of a kind, flag or refusal this build does not define is read as one it does
- `Broiler.VM.Profile.JavaScript.JsVerifier.IsEvalCall(byte[], JsCodeUnit, uint, JavaScriptReadAdapter)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `D3432C`, PENDING
  - Falsified if: it answers true for an offset inside an instruction, past the unit, or holding anything but CallEval or CallEvalSpread
- `Broiler.VM.Profile.JavaScript.JsVerifier.LinkEvalScopes(Sections, JsCodeUnit[], JavaScriptReadAdapter, out JsEvalMap?)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `064F77`, PENDING
  - Falsified if: an eval scope map row that names a non-name constant, a unit, an offset or a row it may not name reaches the executor
- `Broiler.VM.Profile.JavaScript.JsVerifier.LinkScriptDeclarations(Sections, JsCodeUnit[], JavaScriptReadAdapter, out System.Collections.Generic.Dictionary<int, JsScriptDeclaration>?)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `A345C7`, PENDING
  - Falsified if: a script-declarations row that names a unit other than a script body, or a constant that is not an interned name, reaches the executor
- `Broiler.VM.Profile.JavaScript.JsVerifier.LinkScriptReferrers(Sections, JsCodeUnit[], JavaScriptReadAdapter, out System.Collections.Generic.Dictionary<int, string>?)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `806351`, PENDING
  - Falsified if: a script-referrers row that names a unit other than a script body, or a constant that is not a non-empty interned name, reaches the executor
- `Broiler.VM.Profile.JavaScript.JsVerifier.ReachesRoot(Sections, JsEvalShape[], JsEvalSiteRow, JsCodeUnit)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `0AFF44`, PENDING
  - Falsified if: it answers true for a chain whose row at the declared depth is not the root kind the unit's flags call for
- `Broiler.VM.Profile.JavaScript.JsVerifier.LinkNative(Sections, JsCodeUnit[], IJsNativeEmitter?)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `1095FC`, PENDING
  - Falsified if: an artifact whose symbol table names fewer units than the function table is admitted, or a symbol offset outside the emitted blob is
- `Broiler.VM.Profile.JavaScript.JsVerifier.NativeImage(Sections)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `FE6CDF`, PENDING
  - Falsified if: the image differs from the artifact's own code, function rows, constant pool, or - for the baseline tier - exception regions in their order, or its tier differs from the one the manifest selects
- `Broiler.VM.Profile.JavaScript.JsVerifier.ReEmit(Sections, byte[], JsNativeSymbolRow[], IJsNativeEmitter?, JsNativeProgramImage)` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `5982A5`, PENDING
  - Falsified if: an artifact whose emitted bytes differ from this image's own emission of its bytecode is admitted while an emitter is present
- `Broiler.VM.Profile.JavaScript.JsVerifier.LinkModules(Sections, JsCodeUnit[], IVmVerificationContext, JavaScriptReadAdapter, out JsModuleRecord[], out JsBinding[])` in `src/Broiler.VM.Profile.JavaScript/JsVerifier.cs` - Security=High, Spec=none cited, `8255D8`, PENDING
  - Falsified if: linking recurses to a depth the payload chooses, or a cyclic export resolution is answered by spending an allowance
- `Broiler.VM.Profile.MachineCode.MachineCodeInstance` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=Critical, Spec=none cited, `1C3E1C`, PENDING
  - Falsified if: a slab is moved, or is shorter than the largest displacement a scan admits past its declared slots
- `Broiler.VM.Profile.MachineCode.MachineCodeInstance.OperandSlots` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=High, Spec=none cited, `9EE135`, PENDING
  - Falsified if: a unit is entered when fewer operand slots remain than its region needs
- `Broiler.VM.Profile.MachineCode.MachineCodeInstance.MachineCodeInstance(MachineCodeProgram, VmNativePage)` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=High, Spec=none cited, `389961`, PENDING
  - Falsified if: a binding slot emitted code tests for initialisation starts out holding another pattern
- `Broiler.VM.Profile.MachineCode.MachineCodeInstance.Slab(int)` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=High, Spec=none cited, `464190`, PENDING
  - Falsified if: a displacement the composed scan admits reaches past the end of the array this returns
- `Broiler.VM.Profile.MachineCode.MachineCodeExecutor` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=Critical, Spec=none cited, `918783`, PENDING
  - Falsified if: code emitted for an architecture or convention this process is not is called
- `Broiler.VM.Profile.MachineCode.MachineCodeExecutor.FuelPerInvocation` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=High, Spec=none cited, `6042B2`, PENDING
  - Falsified if: one call spends more than this without returning
- `Broiler.VM.Profile.MachineCode.MachineCodeExecutor.HostArchitecture` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=High, Spec=none cited, `5C87D8`, PENDING
  - Falsified if: it names an architecture or convention this process cannot call
- `Broiler.VM.Profile.MachineCode.MachineCodeExecutor.Instantiate(VmVerifiedArtifact, CancellationToken)` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=Critical, Spec=none cited, `5E4671`, PENDING
  - Falsified if: an instance is published over a mapping that is not armed, or for another architecture
- `Broiler.VM.Profile.MachineCode.MachineCodeExecutor.Invoke(IVmInstanceState, in VmInvocationRequest, CancellationToken)` in `src/Broiler.VM.Profile.MachineCode/MachineCodeExecutor.cs` - Security=Critical, Spec=none cited, `E0DCFC`, PENDING
  - Falsified if: fuel the counter says was spent is not charged, or a refused charge is followed by a completion
- `Broiler.VM.Profile.MachineCode.MachineCodeFormat.CeilingDisplacementSlots` in `src/Broiler.VM.Profile.MachineCode/MachineCodeFormat.cs` - Security=High, Spec=none cited, `E29AC0`, PENDING
  - Falsified if: the JavaScript scan admits a slab displacement of more slots than this
- `Broiler.VM.Profile.MachineCode.MachineCodeProfile.DescriptorScanningWith(MachineCodeScan)` in `src/Broiler.VM.Profile.MachineCode/MachineCodeProfile.cs` - Security=Critical, Spec=none cited, `EDCB44`, PENDING
  - Falsified if: the descriptor it answers admits code the scan gave a reason to refuse
- `Broiler.VM.Profile.MachineCode.MachineCodeScan` in `src/Broiler.VM.Profile.MachineCode/MachineCodeVerifier.cs` - Security=Critical, Spec=none cited, `60D246`, PENDING
  - Falsified if: a payload this delegate answers a reason for is executed
- `Broiler.VM.Profile.MachineCode.MachineCodeVerifier.Verify(in VmArtifactDescriptor, ReadOnlySpan<byte>, IVmVerificationContext, CancellationToken)` in `src/Broiler.VM.Profile.MachineCode/MachineCodeVerifier.cs` - Security=Critical, Spec=none cited, `9228C2`, PENDING
  - Falsified if: some payload makes this method throw, allocate without a reservation, or admit code no scan accepted
- `Broiler.VM.Profile.MachineCode.MachineCodeVerifier.ReadSymbols(ReadOnlySpan<byte>, int, out MachineCodeSymbol[])` in `src/Broiler.VM.Profile.MachineCode/MachineCodeVerifier.cs` - Security=High, Spec=none cited, `51C6D2`, PENDING
  - Falsified if: a symbol table that leaves a byte of the code outside every unit, or puts one in two, is accepted
- `Broiler.VM.Profile.MachineCode.MachineCodeVerifier.TryCount(ReadOnlySpan<byte>, uint, bool, out int)` in `src/Broiler.VM.Profile.MachineCode/MachineCodeVerifier.cs` - Security=High, Spec=none cited, `A78CD8`, PENDING
  - Falsified if: a count is answered whose rows would not fit in the section's bytes
- `Broiler.VM.Profile.MachineCode.VmNativePage` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `BDA384`, PENDING
  - Falsified if: this half is reached on a system it was not written for
- `Broiler.VM.Profile.MachineCode.VmNativePage.ProtReadWrite` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `A3E0E6`, PENDING
  - Falsified if: this value admits an execute
- `Broiler.VM.Profile.MachineCode.VmNativePage.ProtReadExecute` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `4E4A17`, PENDING
  - Falsified if: a protection value naming both write and execute permission appears in any source file this component compiles, or outside the stored witness inputs rule X1's negative controls are made of
- `Broiler.VM.Profile.MachineCode.VmNativePage.MapPrivateAnonymous` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `913A18`, PENDING
  - Falsified if: this names a shared or a file-backed mapping
- `Broiler.VM.Profile.MachineCode.VmNativePage.MapPrivateAnonymousBsd` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `60B009`, PENDING
  - Falsified if: this names a shared or a file-backed mapping on the systems it is chosen for
- `Broiler.VM.Profile.MachineCode.VmNativePage.MapFailed` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `BAFAB4`, PENDING
  - Falsified if: this differs from the value the platform answers a failed mapping with, so a failure is read as an address
- `Broiler.VM.Profile.MachineCode.VmNativePage.MapUnix(nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `61768A`, PENDING
  - Falsified if: this passes any protection other than the readable-and-writable one
- `Broiler.VM.Profile.MachineCode.VmNativePage.ArmUnix(byte*, nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `C26532`, PENDING
  - Falsified if: this passes any protection that admits a write
- `Broiler.VM.Profile.MachineCode.VmNativePage.NeedsPublishing` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=High, Spec=none cited, `01E530`, PENDING
  - Falsified if: it answers no on a processor that may run what lay at an address before
- `Broiler.VM.Profile.MachineCode.VmNativePage.Publish(byte*, nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=High, Spec=none cited, `DBAC9A`, PENDING
  - Falsified if: a mapping is armed on a processor that keeps instructions in a cache of their own, and neither call was made
- `Broiler.VM.Profile.MachineCode.VmNativePage.ReleaseUnix(byte*, nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `2252AF`, PENDING
  - Falsified if: this unmaps an address or a length the mapping does not own
- `Broiler.VM.Profile.MachineCode.VmNativePage.Map(void*, nuint, int, int, int, nint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `491B84`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage.Protect(void*, nuint, int)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `70F3E8`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage.Unmap(void*, nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Unix.cs` - Security=Critical, Spec=none cited, `5B2FE6`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `BDA384`, PENDING
  - Falsified if: this half is reached on a system it was not written for
- `Broiler.VM.Profile.MachineCode.VmNativePage.MemCommitAndReserve` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `724619`, PENDING
  - Falsified if: this names anything but reserving and committing, or it carries a protection bit
- `Broiler.VM.Profile.MachineCode.VmNativePage.MemRelease` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `95117F`, PENDING
  - Falsified if: this names a free that leaves the reservation standing
- `Broiler.VM.Profile.MachineCode.VmNativePage.PageReadWrite` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `9DE8C2`, PENDING
  - Falsified if: this value admits an execute
- `Broiler.VM.Profile.MachineCode.VmNativePage.PageExecuteRead` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `056695`, PENDING
  - Falsified if: a protection value naming both write and execute permission appears in any source file this component compiles, or outside the stored witness inputs rule X1's negative controls are made of
- `Broiler.VM.Profile.MachineCode.VmNativePage.MapWindows(nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `5C64B1`, PENDING
  - Falsified if: this passes any protection other than the readable-and-writable one
- `Broiler.VM.Profile.MachineCode.VmNativePage.ArmWindows(byte*, nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `733027`, PENDING
  - Falsified if: this passes any protection that admits a write
- `Broiler.VM.Profile.MachineCode.VmNativePage.DescribeWindows(byte*, uint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=High, Spec=none cited, `54F594`, PENDING
  - Falsified if: an entry is registered that does not lie in the region, or outlives it
- `Broiler.VM.Profile.MachineCode.VmNativePage.ForgetWindows(byte*, uint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=High, Spec=none cited, `DA3BC6`, PENDING
  - Falsified if: the system still reads an entry of a region that was released
- `Broiler.VM.Profile.MachineCode.VmNativePage.ReleaseWindows(byte*)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `7E36F0`, PENDING
  - Falsified if: this releases an address the mapping does not own, or releases one twice
- `Broiler.VM.Profile.MachineCode.VmNativePage.VirtualAlloc(void*, nuint, uint, uint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `634738`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage.VirtualProtect(void*, nuint, uint, uint*)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `3BA5CB`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage.VirtualFree(void*, nuint, uint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `65CC8A`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage.FlushInstructionCache(void*, void*, nuint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `030701`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage.GetCurrentProcess()` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=Critical, Spec=none cited, `FCD535`, PENDING
  - Falsified if: this signature differs from the one the platform exports
- `Broiler.VM.Profile.MachineCode.VmNativePage.RtlAddFunctionTable(void*, uint, ulong)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=High, Spec=none cited, `3978CC`, PENDING
  - Falsified if: the declaration differs from the system's
- `Broiler.VM.Profile.MachineCode.VmNativePage.RtlDeleteFunctionTable(void*)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.Windows.cs` - Security=High, Spec=none cited, `6E1245`, PENDING
  - Falsified if: the declaration differs from the system's
- `Broiler.VM.Profile.MachineCode.VmNativePage.Describe(uint)` in `src/Broiler.VM.Profile.MachineCode/VmNativePage.cs` - Security=High, Spec=none cited, `4F33C1`, PENDING
  - Falsified if: a region that is not armed is described, or an entry outside it
- `Broiler.VM.Profile.WebAssembly.WasmDecoder` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=Critical, Spec=none cited, `399155`, PENDING
  - Falsified if: a buffer is sized from a count that has not cleared its ceiling, a ceiling breach is reported as a malformed artifact, or one read charges more work than the read window
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.WasmDecoder(System.ReadOnlySpan<byte>, in VmReadBounds, WasmReadAdapter, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `765C18`, PENDING
  - Falsified if: any field is left uninitialised so a failed decode hands back an array nothing filled, or the reader is built polling at the whole bound rather than at the rest of it after one read window
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecode(out WasmModule?, out VmVerifierOutcome)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=Critical, Spec=none cited, `1F900B`, PENDING
  - Falsified if: a module is returned while any section body did not consume exactly its declared length, or a non-custom section repeated or ran out of canonical order
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadPreamble()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `A74BC2`, PENDING
  - Falsified if: a payload whose first eight bytes are not the magic and version 1 reaches the section loop
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadOneSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=Critical, Spec=none cited, `15EEDF`, PENDING
  - Falsified if: the order and duplicate rules are applied after the section body is decoded rather than before
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadCustomSection(uint)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `3C1FC6`, PENDING
  - Falsified if: a custom section whose name is not well formed under this format's own UTF-8 rule, or whose name runs past the section, is accepted, or a byte after the name is examined
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryAdmitSectionPosition(WasmSectionId, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `DA3A9F`, PENDING
  - Falsified if: it decides order by comparing section identifiers rather than order ranks
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeTypeSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `8D16A4`, PENDING
  - Falsified if: a parameter or result vector is allocated from a count that has not cleared the declared-count ceiling
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeImportSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `87EB93`, PENDING
  - Falsified if: a module declaring an import verifies, the refusal is reported as a malformed artifact for a well-formed module, or a module malformed anywhere is refused as unadmitted
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeTableSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `4FB934`, PENDING
  - Falsified if: a second table is accepted at a format version that defines only one
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeMemorySection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `032266`, PENDING
  - Falsified if: a memory declaring more pages than a 32-bit address space holds is accepted
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeExportSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `54567B`, PENDING
  - Falsified if: a name that is not well formed under this format's own UTF-8 rule is accepted
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeElementSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `07BA66`, PENDING
  - Falsified if: a segment encoding form this format version does not define is decoded as though it were the classic form
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeCodeSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=Critical, Spec=none cited, `C51574`, PENDING
  - Falsified if: a body's byte count is taken from anywhere but its declared size, the expanded local count is not held to the declared-count ceiling, or a body's instruction bytes are read in one charge larger than the read window
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryDecodeDataSection()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `B0C933`, PENDING
  - Falsified if: a segment encoding form this format version does not define is decoded as though it were the classic form, or a segment's contents are read in one charge larger than the read window
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryCheckSectionAgreement()` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `AEF1C9`, PENDING
  - Falsified if: a module whose function and code counts differ is decoded successfully
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadValueTypeVector(out WasmValueType[])` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `D547B9`, PENDING
  - Falsified if: the vector is sized before its count has cleared the declared-count ceiling
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadValueType(out WasmValueType)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `6D564B`, PENDING
  - Falsified if: an unadmitted value type and an undefined byte produce the same diagnostic code
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadLimits(out WasmLimits)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `7D2A96`, PENDING
  - Falsified if: a limits flag other than the two the format defines is accepted, or a limit is refused for the relation between its minimum and maximum
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadName(out byte[])` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `4A96BB`, PENDING
  - Falsified if: the platform's UTF-8 decoder is consulted, the bytes are retained before the rule has admitted them, or the rule is applied to a piece of the name rather than to the whole of it
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadConstantExpression(out WasmConstantExpression)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `A6F684`, PENDING
  - Falsified if: an expression is ended at an end that closes a nested level, an instruction's immediate is read with the wrong width so the next byte is taken for an instruction, or a byte naming no instruction of this format version is read as one
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TrySkipImmediates(byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `B0B414`, PENDING
  - Falsified if: an instruction's immediates are read with a width other than the format's, or a branch table's label count is not held to the declared-count ceiling
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadLocals(out WasmValueType[])` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=Critical, Spec=none cited, `A839E9`, PENDING
  - Falsified if: the expanded array is sized before the accumulated total has cleared the declared-count ceiling
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadPaced(ulong, scoped System.Span<byte>)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=ADR-0007, `7EF4EB`, PENDING
  - Falsified if: one piece charges more work than the read window, a run the payload cannot hold consumes bytes before it is refused, or a byte is copied past the destination
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadFixedWidth(int, out ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `96CDD8`, PENDING
  - Falsified if: the value is assembled other than little-endian, or from bytes the paced read did not consume
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryReadCount(out uint)` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `D4C69D`, PENDING
  - Falsified if: it answers true for a count that has not been both compared and charged
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryAllocateValues<TElement>(uint, out TElement[])` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=High, Spec=none cited, `3E19A9`, PENDING
  - Falsified if: an array is created on a path where the allocator refused
- `Broiler.VM.Profile.WebAssembly.WasmDecoder.TryAllocateReferences<TElement>(uint, out TElement[])` in `src/Broiler.VM.Profile.WebAssembly/WasmDecoder.cs` - Security=Critical, Spec=ADR-0007 s6, `155D19`, PENDING
  - Falsified if: the array is created before the reservation returns true, or the byte-count product is unchecked
- `Broiler.VM.Profile.WebAssembly.WasmEntryPoint` in `src/Broiler.VM.Profile.WebAssembly/WasmEntryPoint.cs` - Security=High, Spec=none cited, `A39A6F`, PENDING
  - Falsified if: two different (name, argument) pairs encode to the same text, or a float literal does not round-trip its exact bit pattern
- `Broiler.VM.Profile.WebAssembly.WasmEntryPoint.TryParse(System.ReadOnlySpan<byte>, System.Span<ulong>, System.Span<WasmValueType>, out int, out int, out int, out WebAssemblyEntryPointProblem)` in `src/Broiler.VM.Profile.WebAssembly/WasmEntryPoint.cs` - Security=High, Spec=none cited, `E6C5D8`, PENDING
  - Falsified if: a byte count is trusted past the end of the text, or a malformed literal is read as a value
- `Broiler.VM.Profile.WebAssembly.WasmEntryPoint.TryReadCount(System.ReadOnlySpan<byte>, ref int, out uint)` in `src/Broiler.VM.Profile.WebAssembly/WasmEntryPoint.cs` - Security=High, Spec=none cited, `7C643C`, PENDING
  - Falsified if: a count is accumulated past what a 32-bit length can hold
- `Broiler.VM.Profile.WebAssembly.WasmEntryPoint.TryReadLiteral(WasmValueType, System.ReadOnlySpan<byte>, out ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmEntryPoint.cs` - Security=High, Spec=none cited, `A1B9E7`, PENDING
  - Falsified if: a float literal of the wrong digit count is accepted, or an integer literal is accepted with a trailing byte
- `Broiler.VM.Profile.WebAssembly.WasmEntryPoint.TryReadInteger(System.ReadOnlySpan<byte>, out ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmEntryPoint.cs` - Security=High, Spec=none cited, `247F89`, PENDING
  - Falsified if: a literal with no digits or with a trailing non-digit is accepted
- `Broiler.VM.Profile.WebAssembly.WasmFamily` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=ADR-0013, `E5586C`, PENDING
  - Falsified if: a handler writes outside its row's effect, a trap is answered with a code of another meaning than the base interpreter's, or an instance the emitter does not answer as instantiated keeps retained bytes
- `Broiler.VM.Profile.WebAssembly.WasmFamily.IUbcFamily.Handle(ref UbcActivation, byte, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=ADR-0013, `6E0F08`, PENDING
  - Falsified if: a row is answered from state it does not own, a trap it raises is answered as another, or a growth a core budget refused lets the guest run on
- `Broiler.VM.Profile.WebAssembly.WasmFamily.IUbcFamily.Region(object, byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=none cited, `8E784C`, PENDING
  - Falsified if: an array is answered that the collector may move, or that a growth has replaced
- `Broiler.VM.Profile.WebAssembly.WasmFamily.IUbcFamily.CreateInstance(UbcInstanceContext)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=ADR-0013, `D6DB06`, PENDING
  - Falsified if: the state answered is not the one the instance's definitions and the environment's meter make
- `Broiler.VM.Profile.WebAssembly.WasmFamily.IUbcFamily.AdmitInstance(object)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=ADR-0013, `B1FE11`, PENDING
  - Falsified if: an instance whose segment trapped or whose charge was refused is answered ready
- `Broiler.VM.Profile.WebAssembly.WasmFamily.IUbcFamily.AbandonInstance(object)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=none cited, `3447A9`, PENDING
  - Falsified if: an abandoned instance keeps any byte reported retained
- `Broiler.VM.Profile.WebAssembly.WasmFamily.IUbcFamily.ResolveEntry(object, UbcVerifiedProgram, System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=ADR-0013, `434777`, PENDING
  - Falsified if: an entry point resolves to a unit whose parameters its arguments do not match, or a refusal carries another problem or argument index than the base executor's
- `Broiler.VM.Profile.WebAssembly.WasmFamily.IUbcFamily.BindParameters(ref UbcActivation, System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=ADR-0013, `0FBD82`, PENDING
  - Falsified if: a local beyond the unit's parameters is written, or an argument is bound to a parameter of another type
- `Broiler.VM.Profile.WebAssembly.WasmFamily.Access(WasmInstanceState, UbcInstructionRow, ulong[], int, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=ADR-0013, `9BE7E2`, PENDING
  - Falsified if: an access reads or writes a byte the region primitive's bounds check refused, or a view of the memory is held past the access
- `Broiler.VM.Profile.WebAssembly.WasmFamily.CallIndirect(ref UbcActivation, WasmInstanceState, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=ADR-0013, `80CC2C`, PENDING
  - Falsified if: an index past the table, a null entry or a callee of another function type is requested rather than trapped, a callee whose function type equals the named one under another index is trapped, or the traps are raised in another order than bounds, null, type
- `Broiler.VM.Profile.WebAssembly.WasmFamily.SameSignature(UbcSignature, UbcSignature)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=none cited, `5DBED5`, PENDING
  - Falsified if: two rows differing in one parameter or result, or in their counts, are answered equal
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=ADR-0013, `6E21EB`, PENDING
  - Falsified if: an array is allocated before its allocation and retention charges return true, a segment is applied in part, more fuel than the uncharged-work bound is charged between two polls, or a state the emitter does not answer as instantiated keeps a byte reported retained
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState.Create(UbcInstanceContext)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=ADR-0013, `013B1D`, PENDING
  - Falsified if: a store is allocated before its charges, a segment is applied past a refused charge or poll, a minimum above a profile ceiling is allocated, or an exception leaves the making with a byte reported retained
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState.Make(WasmInstanceState, WasmDefinitions, IVmMeter)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=ADR-0013, `596338`, PENDING
  - Falsified if: a store is allocated before its charges, a segment is applied past a refused charge or poll, or a minimum above a profile ceiling is allocated
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState.Release()` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=none cited, `5D7247`, PENDING
  - Falsified if: a byte is reported released twice, or one reported retained is never released on a path the emitter does not answer as instantiated
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState.TryChargePaced(WasmPacing, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=none cited, `6D280A`, PENDING
  - Falsified if: a piece larger than the uncharged-work bound is charged, the pieces add up to anything but the cost, or a refused piece is answered as charged
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState.AllocateMemory(IVmMeter)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=none cited, `6B3988`, PENDING
  - Falsified if: the array exists before the allocation and retention charges returned true, a minimum above the page ceiling is allocated, or an allocation that throws leaves its retention reported
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState.AllocateTable(IVmMeter)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=Critical, Spec=none cited, `5F54E8`, PENDING
  - Falsified if: the array exists before the allocation and retention charges returned true, a minimum above the entry ceiling is allocated, or an allocation that throws leaves its retention reported
- `Broiler.VM.Profile.WebAssembly.WasmInstanceState.RefuseByProfileCeiling(IVmMeter)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamily.cs` - Security=High, Spec=none cited, `801282`, PENDING
  - Falsified if: the refusal leaves the meter unlatched, or retained bytes behind it
- `Broiler.VM.Profile.WebAssembly.WasmDefinitions` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=ADR-0013, `3DE38C`, PENDING
  - Falsified if: a member here can change after the hook has answered it, or an export found by name is not the one of exactly that name
- `Broiler.VM.Profile.WebAssembly.WasmDefinitions.TryFindExport(System.ReadOnlySpan<byte>, out WasmExportDefinition)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `8B6C8F`, PENDING
  - Falsified if: a name no export carries answers an export, or a name one carries answers false
- `Broiler.VM.Profile.WebAssembly.WasmPositionIndex.TryBuild(ImmutableArray<UbcPosition>, WasmHookMeter, out WasmPositionIndex)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `A08ADD`, PENDING
  - Falsified if: rows out of order or stated twice are indexed, or the key array is allocated before its bytes are reserved
- `Broiler.VM.Profile.WebAssembly.WasmHookMeter` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `FA12FE`, PENDING
  - Falsified if: a charge made through this adapter reaches a dimension other than the one named, or a refusal is answered as an exhaustion of another dimension
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=Critical, Spec=ADR-0013, `4EE470`, PENDING
  - Falsified if: a section the layout does not describe is read as definitions, a count is trusted past the bytes that remain, an array is allocated before its bytes are reserved, or a written section reads back as other definitions
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.TryRead(System.ReadOnlyMemory<byte>, WasmHookMeter, out WasmDefinitions?)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=Critical, Spec=ADR-0013, `E3BDF6`, PENDING
  - Falsified if: a body the layout does not describe exactly is admitted, a count is used before it is bounded by the remaining bytes and charged, or a read runs past the body
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.ReadLimits(ref Cursor, bool, out bool, out WasmLimits)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `E4BA58`, PENDING
  - Falsified if: a presence or maximum flag other than zero or one is read as a flag, a minimum above its maximum passes, or a memory's limits pass above the format's page maximum
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.ReadGlobals(ref Cursor, WasmHookMeter, out ImmutableArray<WasmGlobalDefinition>)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `ED6CF0`, PENDING
  - Falsified if: a type byte outside the four, a mutability byte other than zero or one, or a thirty-two-bit global's initial bits above its width is read as a global
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.ReadElements(ref Cursor, WasmHookMeter, bool, out ImmutableArray<WasmElementDefinition>)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `1261CA`, PENDING
  - Falsified if: a segment is read when no table is declared, or a function list is read before its count is bounded and charged
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.ReadData(ref Cursor, WasmHookMeter, bool, out ImmutableArray<WasmDataDefinition>)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `360308`, PENDING
  - Falsified if: a segment is read when no memory is declared, or its bytes are taken past the end of the section
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.ReadExports(ref Cursor, WasmHookMeter, bool, bool, int, out ImmutableArray<WasmExportDefinition>, out ImmutableArray<int>)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `ABE35E`, PENDING
  - Falsified if: a name that is not well-formed UTF-8, a kind byte outside the four, an index of a table, memory or global the definitions do not declare, or a name stated twice is admitted, or the sort runs before its charge
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.ReadCount(ref Cursor, WasmHookMeter, ulong, ulong, out int)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=Critical, Spec=none cited, `F23076`, PENDING
  - Falsified if: a count the remaining bytes cannot hold is answered, or one is answered before it is charged and its array reserved
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.Cursor` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=Critical, Spec=none cited, `ABC8AF`, PENDING
  - Falsified if: a read answers bytes past the end of the section, or a window it takes is longer than what remains
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.Cursor.TryU8(out byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `1831FB`, PENDING
  - Falsified if: a byte past the end of the section is answered
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.Cursor.TryU32(out uint)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `2C9FAC`, PENDING
  - Falsified if: a field running past the end of the section is answered, or its bytes are read in another order than little-endian
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.Cursor.TryU64(out ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `DABF2D`, PENDING
  - Falsified if: a field running past the end of the section is answered, or its bytes are read in another order than little-endian
- `Broiler.VM.Profile.WebAssembly.WasmFamilyData.Cursor.TryTake(uint, out System.ReadOnlyMemory<byte>)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyData.cs` - Security=High, Spec=none cited, `60146D`, PENDING
  - Falsified if: a window longer than the bytes that remain is answered
- `Broiler.VM.Profile.WebAssembly.WasmFamilyTable` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyTable.cs` - Security=High, Spec=ADR-0013, `E00481`, PENDING
  - Falsified if: a numeric row names a primitive of another operation than its W3C byte's, or a row maps a trap its primitive cannot raise
- `Broiler.VM.Profile.WebAssembly.WasmFamilyTable.FamilyCodeOf(UbcTrapCode)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyTable.cs` - Security=High, Spec=none cited, `70B886`, PENDING
  - Falsified if: a universal trap maps to a kind of another meaning, so a payload names the wrong trap
- `Broiler.VM.Profile.WebAssembly.WasmFamilyTable.Primitives` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyTable.cs` - Security=High, Spec=none cited, `2C03D0`, PENDING
  - Falsified if: a byte is paired with a primitive whose operation is not the W3C instruction of that byte
- `Broiler.VM.Profile.WebAssembly.WasmFamilyTable.Table` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyTable.cs` - Security=High, Spec=none cited, `76C1E4`, PENDING
  - Falsified if: a table the schema refused is answered rather than thrown
- `Broiler.VM.Profile.WebAssembly.WasmFamilyTable.Build()` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyTable.cs` - Security=High, Spec=ADR-0013, `34C382`, PENDING
  - Falsified if: a row reaches the table without passing the constructor's schema checks, or a numeric row's trap mappings are not the primitive's own trap set
- `Broiler.VM.Profile.WebAssembly.WasmFamilyTable.TrapsFor(UbcPrimitive)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyTable.cs` - Security=High, Spec=none cited, `658D26`, PENDING
  - Falsified if: a trap the primitive can raise is left unmapped, or one it cannot raise is mapped
- `Broiler.VM.Profile.WebAssembly.WasmFamilyVerifier` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyVerifier.cs` - Security=Critical, Spec=ADR-0013, `0B3876`, PENDING
  - Falsified if: any input makes a member of this type throw, or an artifact whose definitions or family rows break a check listed here is admitted
- `Broiler.VM.Profile.WebAssembly.WasmFamilyVerifier.Begin(UbcHookArtifact, out object?)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyVerifier.cs` - Security=Critical, Spec=none cited, `D7C76C`, PENDING
  - Falsified if: an exception escapes this member, or a family state is answered alongside a refusal
- `Broiler.VM.Profile.WebAssembly.WasmFamilyVerifier.CheckInstruction(object?, in UbcHookInstruction)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyVerifier.cs` - Security=Critical, Spec=none cited, `C5BC7C`, PENDING
  - Falsified if: an exception escapes this member, or an instruction breaking a check listed on the type is admitted
- `Broiler.VM.Profile.WebAssembly.WasmFamilyVerifier.BeginCore(UbcHookArtifact, out WasmDefinitions?)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyVerifier.cs` - Security=Critical, Spec=ADR-0013, `BE194D`, PENDING
  - Falsified if: definitions are answered from an artifact without the section of family slot one, or before every check against the artifact has passed
- `Broiler.VM.Profile.WebAssembly.WasmFamilyVerifier.CheckAgainstArtifact(UbcArtifact, WasmDefinitions, WasmHookMeter)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyVerifier.cs` - Security=Critical, Spec=ADR-0013, `1370ED`, PENDING
  - Falsified if: a value slot, an element or export naming no unit, an exported function without the entry flag, or a start unit that takes or gives anything is admitted
- `Broiler.VM.Profile.WebAssembly.WasmFamilyVerifier.CheckInstructionCore(WasmDefinitions, byte, ulong, UbcInstructionRow)` in `src/Broiler.VM.Profile.WebAssembly/WasmFamilyVerifier.cs` - Security=Critical, Spec=ADR-0013, `293B18`, PENDING
  - Falsified if: a memory row with no memory, a nonzero reserved byte, an alignment above natural, a global row naming no global, a global of another type or an immutable one it sets, or an indirect call with no table is admitted
- `Broiler.VM.Profile.WebAssembly.WasmFormat` in `src/Broiler.VM.Profile.WebAssembly/WasmFormat.cs` - Security=High, Spec=none cited, `ABAE0A`, PENDING
  - Falsified if: section order is decided anywhere in this assembly by comparing identifier values rather than by this table
- `Broiler.VM.Profile.WebAssembly.WasmFormat.OrderRankOf(WasmSectionId)` in `src/Broiler.VM.Profile.WebAssembly/WasmFormat.cs` - Security=High, Spec=none cited, `0C2C57`, PENDING
  - Falsified if: the tag section does not rank between memory and global, or the data count section does not rank before code
- `Broiler.VM.Profile.WebAssembly.WasmLeb128` in `src/Broiler.VM.Profile.WebAssembly/WasmLeb128.cs` - Security=High, Spec=none cited, `839507`, PENDING
  - Falsified if: any member here calls one of the core's canonical variable-length readers, or a padded encoding inside its byte budget is refused
- `Broiler.VM.Profile.WebAssembly.WasmLeb128.TryReadVarU32(ref VmBoundedReader, out uint, out WasmVarIntStatus)` in `src/Broiler.VM.Profile.WebAssembly/WasmLeb128.cs` - Security=High, Spec=none cited, `D83660`, PENDING
  - Falsified if: a five-byte encoding whose terminal byte is zero is refused, or a terminal byte above 0x0F is accepted
- `Broiler.VM.Profile.WebAssembly.WasmLeb128.TryReadVarS32(ref VmBoundedReader, out int, out WasmVarIntStatus)` in `src/Broiler.VM.Profile.WebAssembly/WasmLeb128.cs` - Security=High, Spec=none cited, `8D4328`, PENDING
  - Falsified if: a terminal byte that is not a sign extension of the value's top bit is accepted
- `Broiler.VM.Profile.WebAssembly.WasmLeb128.TryReadBoundedCount(ref VmBoundedReader, WasmReadAdapter, out uint, out WasmVarIntStatus)` in `src/Broiler.VM.Profile.WebAssembly/WasmLeb128.cs` - Security=Critical, Spec=ADR-0007 s6, `A89DDB`, PENDING
  - Falsified if: a count is returned before both the ceiling comparison and the charge have succeeded
- `Broiler.VM.Profile.WebAssembly.WasmLeb128.TryReadUnsigned(ref VmBoundedReader, int, int, out ulong, out WasmVarIntStatus)` in `src/Broiler.VM.Profile.WebAssembly/WasmLeb128.cs` - Security=Critical, Spec=none cited, `650D29`, PENDING
  - Falsified if: two encodings inside the budget decode to different values, or the shift reaches 64 and wraps
- `Broiler.VM.Profile.WebAssembly.WasmLeb128.TryReadSigned(ref VmBoundedReader, int, int, out long, out WasmVarIntStatus)` in `src/Broiler.VM.Profile.WebAssembly/WasmLeb128.cs` - Security=Critical, Spec=none cited, `31C498`, PENDING
  - Falsified if: a sign extension that disagrees with the value's top bit is accepted, or a short encoding is not sign-extended
- `Broiler.VM.Profile.WebAssembly.WasmLowering` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `FB896C`, PENDING
  - Falsified if: an artifact is written whose walk refuses it for a module the validator admitted, whose execution answers differently from the bare-module interpreter's other than for the float comparisons, whose walk compares two different stacks at one instruction, or two translations of one module differ in a byte
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Lower(WasmModule, ulong, System.Threading.CancellationToken)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `3BE11D`, PENDING
  - Falsified if: a translation is answered when a body was refused, or the answered artifact exceeds the byte limit
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Run()` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=ADR-0013, `926133`, PENDING
  - Falsified if: the sections are written in another order than the container's, a unit is written out of function-index order, or the artifact is answered past the byte limit
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Definitions()` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=ADR-0013, `433FE8`, PENDING
  - Falsified if: a definition is written with another value than the bare-module executor evaluated for the same module, or an export's order moves
- `Broiler.VM.Profile.WebAssembly.WasmLowering.LowerBody(int, bool)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `FC0786`, PENDING
  - Falsified if: a unit declares a height other than the greatest its code reaches, locals other than the body's followed by its scratch locals, a code offset other than where its code begins, or a jump table or position that is not absolute
- `Broiler.VM.Profile.WebAssembly.WasmLowering.LowerCode(System.ReadOnlySpan<byte>, WasmFuncType)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `CA09CF`, PENDING
  - Falsified if: an instruction after a terminal one is emitted before a label another instruction reaches, a body is left with a frame open, an immediate is read with a reader other than this profile's padding-tolerant one, or the code and the trampolines it has asked for pass the byte limit without a refusal
- `Broiler.VM.Profile.WebAssembly.WasmLowering.SkipToFrameEdge(ref VmBoundedReader)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `712B25`, PENDING
  - Falsified if: the step lands anywhere but the enclosing frame's else or end, or moves backwards
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Step(ref VmBoundedReader, byte, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `00A8BE`, PENDING
  - Falsified if: an instruction lowers to rows whose effect on the stack differs from the instruction's, a slot the walk makes anew keeps its old identity, or a row that can trap is emitted without its position
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Open(ref VmBoundedReader, WasmOpcode, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `16EF88`, PENDING
  - Falsified if: a loop's label is marked anywhere but where its body begins, a conditional's test jumps anywhere but its alternative or its end, or a frame's entry height is taken before a conditional's test is popped
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Else(int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `9088C2`, PENDING
  - Falsified if: a consequent that falls into the else is not given a jump to the end, the jump arrives with any stack but the conditional's entry stack, or the alternative begins with any stack but that one
- `Broiler.VM.Profile.WebAssembly.WasmLowering.End()` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `E8EABD`, PENDING
  - Falsified if: code after an end is emitted when nothing falls into the end and nothing branches to it, an edge into a label arrives with any stack but the frame's entry stack, or a reachable end leaves any stack but the frame's entry and its results
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Branch(uint, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `0890AF`, PENDING
  - Falsified if: a branch arrives at its label with any stack but the frame's entry stack, or a branch to the function's own label is anything but a return
- `Broiler.VM.Profile.WebAssembly.WasmLowering.BranchIf(uint, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `5AE77B`, PENDING
  - Falsified if: the branch jumps straight to a label while slots must be dropped or values stored, or to a trampoline another site reaches with another stack
- `Broiler.VM.Profile.WebAssembly.WasmLowering.BranchTable(ref VmBoundedReader, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `057521`, PENDING
  - Falsified if: a table's rows are in another order than the vector's with the default last, a table is named by an index its sixteen-bit operand cannot hold, the drop reaches below a target's entry, or a row's target is reached with any stack but the one the table leaves
- `Broiler.VM.Profile.WebAssembly.WasmLowering.SplitTable(Frame[], int[], int, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `D7BD92`, PENDING
  - Falsified if: a selector value reaches another target through the two tables than through the vector, the second table's rows are reached with any stack but the shared slot's, or the drop reaches below a deeper row's entry
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Selector(int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `A43D34`, PENDING
  - Falsified if: the selector is given an index a unit cannot declare or its sixteen-bit operand cannot hold
- `Broiler.VM.Profile.WebAssembly.WasmLowering.BranchTarget(Frame, int, out int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `BCF375`, PENDING
  - Falsified if: a branch to the function's own label is anything but a return, or a branch that carries a value jumps anywhere its value is not stored first
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Exit(Frame, int[], int, out int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `A80BE9`, PENDING
  - Falsified if: two sites with different stacks share a trampoline, one that stores and one that does not share one, or a site jumps straight to a label it reaches with slots to drop or values to store
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Return(int[])` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `060383`, PENDING
  - Falsified if: two stacks of different identities share a return trampoline, or one that loads and one that does not share one
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Descend(Frame, int, int, out Route)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `9B1AD5`, PENDING
  - Falsified if: a step drops more slots than one squash states or below the target's entry, pushes the selector above a height the stack already reached, or leads anywhere but the target's label once its entry is reached
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Chain(Floor, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `3347C1`, PENDING
  - Falsified if: two stacks of different identities share a step, a step drops below the floor's entry, or a step is made again for a floor and an identity that already have one
- `Broiler.VM.Profile.WebAssembly.WasmLowering.FloorOf(int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `D1C0ED`, PENDING
  - Falsified if: the floor answered is not the innermost open frame whose entry lies below the height
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Code(Floor, Frame, int, out int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=Critical, Spec=ADR-0013, `3BC26E`, PENDING
  - Falsified if: two targets at one floor share a code, a code leads anywhere but towards its own target, a code's step arrives at the next floor with any stack but that floor's entry stack, or the selector is given an index a unit cannot declare
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Follow(Route)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `6FEE6F`, PENDING
  - Falsified if: the selector is set before the drop, or a route with a code is emitted without it
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Scratch(Frame, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=ADR-0013, `1AE868`, PENDING
  - Falsified if: a scratch local is given an index a unit cannot declare or its sixteen-bit operand cannot hold, a local of another type than the carried value's, or one of the body's own locals
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Local(ref VmBoundedReader, WasmOpcode, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `06BBA8`, PENDING
  - Falsified if: an index is written past its sixteen-bit field, or a tee changes the stack's identity where the walk keeps it
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Global(ref VmBoundedReader, WasmOpcode, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `F81D13`, PENDING
  - Falsified if: a global is read or written through the row of another type than its own
- `Broiler.VM.Profile.WebAssembly.WasmLowering.FamilyRowAt(byte, ulong, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=ADR-0013, `B8E56F`, PENDING
  - Falsified if: a row that maps a trap is emitted without a position, or the stack moves otherwise than the row's effect
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Push(int, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=ADR-0013, `647489`, PENDING
  - Falsified if: a height above the format's greatest is admitted, the unit's declared height is lower than a height its code reaches, or a pushed slot shares an identity with another
- `Broiler.VM.Profile.WebAssembly.WasmLowering.Frame.LabelArity` in `src/Broiler.VM.Profile.WebAssembly/WasmLowering.cs` - Security=High, Spec=none cited, `45F18E`, PENDING
  - Falsified if: a branch to a loop is said to carry a value, or a branch to a block fewer than its results
- `Broiler.VM.Profile.WebAssembly.WasmMemoryInstance` in `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` - Security=Critical, Spec=none cited, `985077`, PENDING
  - Falsified if: an access reaches a byte outside the current size, or a growth refused by the profile maximum spends a core allowance, or a growth allocates before its charge is taken
- `Broiler.VM.Profile.WebAssembly.WasmMemoryInstance.ProfileMaximumPages` in `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` - Security=High, Spec=none cited, `F9C3B1`, PENDING
  - Falsified if: this bound is derived from a limit vector rather than declared here, or refusing against it charges anything
- `Broiler.VM.Profile.WebAssembly.WasmMemoryInstance.Allocate(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` - Security=High, Spec=ADR-0013, `35BEEF`, PENDING
  - Falsified if: a memory's array is allocated anywhere but the pinned object heap, or allocated before its charge
- `Broiler.VM.Profile.WebAssembly.WasmMemoryInstance.Bytes` in `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` - Security=Critical, Spec=ADR-0013, `CB7CA1`, PENDING
  - Falsified if: a span taken here is held across a growth, or covers bytes outside the current array
- `Broiler.VM.Profile.WebAssembly.WasmMemoryInstance.Held` in `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` - Security=High, Spec=none cited, `56FFE7`, PENDING
  - Falsified if: the array is not pinned, or is one a growth has replaced
- `Broiler.VM.Profile.WebAssembly.WasmMemoryInstance.TryInitialise(ulong, System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` - Security=High, Spec=none cited, `FA5507`, PENDING
  - Falsified if: a prefix of a segment that does not fit is written, or a segment that does fit is refused
- `Broiler.VM.Profile.WebAssembly.WasmMemoryInstance.Grow(uint, IVmMeter, out bool)` in `src/Broiler.VM.Profile.WebAssembly/WasmMemory.cs` - Security=Critical, Spec=none cited, `C5B8BA`, PENDING
  - Falsified if: an array is allocated before the allocation and retention charges return true, a refusal against the profile ceiling reaches the meter or is answered as refused by a budget, a refused charge is answered as a refusal against the ceiling, or an allocation that throws leaves the added retention reported
- `Broiler.VM.Profile.WebAssembly.WasmJumpTarget` in `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` - Security=High, Spec=none cited, `4D9BAD`, PENDING
  - Falsified if: an offset here is assigned from a value read out of the payload rather than from a position validation reached
- `Broiler.VM.Profile.WebAssembly.WasmFunctionBody` in `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` - Security=Critical, Spec=none cited, `7D49AB`, PENDING
  - Falsified if: either bound is assigned from a number the payload carried, or a body is sealed twice, or a buffer is sized from a bound while it reads the sentinel
- `Broiler.VM.Profile.WebAssembly.WasmFunctionBody.TrySeal(int, int, WasmJumpTarget[])` in `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` - Security=Critical, Spec=none cited, `0C343E`, PENDING
  - Falsified if: a second call changes any field, or a caller reaches these fields by any other route
- `Broiler.VM.Profile.WebAssembly.WasmFunctionBody.TryFindJumpTarget(int, out WasmJumpTarget)` in `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` - Security=High, Spec=none cited, `3EE527`, PENDING
  - Falsified if: the table is searched as though sorted while validation appends out of offset order
- `Broiler.VM.Profile.WebAssembly.WasmModule` in `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` - Security=Critical, Spec=none cited, `4DF8A9`, PENDING
  - Falsified if: anything reachable from this module can be mutated after validation returns, or a caller reads one of these fields as though a validation pass had run
- `Broiler.VM.Profile.WebAssembly.WasmModule.ExecutionBoundsComputed` in `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` - Security=High, Spec=none cited, `A79497`, PENDING
  - Falsified if: it reports true while any body still carries the not-computed sentinel
- `Broiler.VM.Profile.WebAssembly.WasmModule.TryCopyExportName(int, System.Span<byte>, out int)` in `src/Broiler.VM.Profile.WebAssembly/WasmModule.cs` - Security=High, Spec=none cited, `82B42B`, PENDING
  - Falsified if: it writes past the destination, or hands back a view onto the array the module keeps
- `Broiler.VM.Profile.WebAssembly.WasmName` in `src/Broiler.VM.Profile.WebAssembly/WasmName.cs` - Security=High, Spec=none cited, `88A0F6`, PENDING
  - Falsified if: an overlong form, a surrogate code point, or a value above U+10FFFF is reported well formed
- `Broiler.VM.Profile.WebAssembly.WasmName.IsWellFormed(System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Profile.WebAssembly/WasmName.cs` - Security=High, Spec=none cited, `FB583B`, PENDING
  - Falsified if: a sequence this method accepts decodes to a different scalar value than the specification assigns it
- `Broiler.VM.Profile.WebAssembly.WasmPacing` in `src/Broiler.VM.Profile.WebAssembly/WasmPacing.cs` - Security=High, Spec=none cited, `A58F73`, PENDING
  - Falsified if: fuel charged between two polls can exceed the declared uncharged-work bound
- `Broiler.VM.Profile.WebAssembly.WasmPacing.TryCharge(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmPacing.cs` - Security=High, Spec=none cited, `4F6409`, PENDING
  - Falsified if: a charge is committed without the poll that its size demanded
- `Broiler.VM.Profile.WebAssembly.WasmPacing.Observe(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmPacing.cs` - Security=High, Spec=none cited, `6ABDC7`, PENDING
  - Falsified if: a charge made elsewhere never reaches this counter
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=none cited, `7779B6`, PENDING
  - Falsified if: a charge made through this adapter reaches a dimension other than the one named, or a released byte count is charged rather than released
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter.Ceilings` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=none cited, `1BB2CD`, PENDING
  - Falsified if: a reader is built from ceilings other than these, so two passes over one artifact run under different bounds
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter.WasmReadAdapter(IVmMeter, VmLimitVector)` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=none cited, `035C43`, PENDING
  - Falsified if: a payload byte is read before this constructor has run
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter.ReadWindow(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=ADR-0007, `DDB92D`, PENDING
  - Falsified if: the window and the reader's poll granularity sum to more than the bound and one, so the work between two polls can pass the bound
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter.ReaderPollGranularity(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=ADR-0007, `C3E5E8`, PENDING
  - Falsified if: a reader built with this granularity can begin a read of one window with more than the bound less one window unpolled
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter.TryChargeDeclaredCount(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=none cited, `1A2D6D`, PENDING
  - Falsified if: a declared count is charged anywhere but through this member, or its refusal is reported as a malformed artifact
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter.TryChargeStructuralDepth(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=none cited, `1D9970`, PENDING
  - Falsified if: a level charged here is not released when it closes, so nesting is counted as a running total
- `Broiler.VM.Profile.WebAssembly.WasmReadAdapter.ReleaseStructuralDepth(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReadAdapter.cs` - Security=High, Spec=none cited, `0E44B7`, PENDING
  - Falsified if: it releases more levels than were charged, so a ceiling admits a nesting it should refuse
- `Broiler.VM.Profile.WebAssembly.WasmReferenceMemory` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceMemory.cs` - Security=High, Spec=ADR-0013, `494A15`, PENDING
  - Falsified if: an arm here answers differently from the retired interpreter arm it was moved from, or the effective address is summed in thirty-two-bit arithmetic
- `Broiler.VM.Profile.WebAssembly.WasmReferenceMemory.TryEvaluate(byte, System.Span<byte>, uint, uint, ulong, out ulong, out WasmTrapKind)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceMemory.cs` - Security=High, Spec=ADR-0013, `ABA14E`, PENDING
  - Falsified if: an answer is given for a byte that is no region row, or a trapping store writes any byte
- `Broiler.VM.Profile.WebAssembly.WasmReferenceMemory.MemoryAccess(byte, System.Span<byte>, uint, uint, ulong, out ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceMemory.cs` - Security=Critical, Spec=none cited, `FFD238`, PENDING
  - Falsified if: an effective address is computed in 32-bit arithmetic, or a width here disagrees with the one validation typed
- `Broiler.VM.Profile.WebAssembly.WasmReferenceMemory.TryLoad(System.Span<byte>, ulong, int, out ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceMemory.cs` - Security=Critical, Spec=none cited, `7E104D`, PENDING
  - Falsified if: it reads a byte at or past the current size, or the range check is performed in 32-bit arithmetic
- `Broiler.VM.Profile.WebAssembly.WasmReferenceMemory.TryStore(System.Span<byte>, ulong, int, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceMemory.cs` - Security=Critical, Spec=none cited, `47D921`, PENDING
  - Falsified if: it writes a byte at or past the current size, or the range check is performed in 32-bit arithmetic
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=ADR-0013, `8A1B77`, PENDING
  - Falsified if: an arm here answers differently from the interpreter arm it was moved from, or the reference evaluation reads an operand the row does not pop
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.TryEvaluate(byte, ulong, ulong, out ulong, out WasmTrapKind)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=ADR-0013, `39575B`, PENDING
  - Falsified if: an answer is given for a byte that is no numeric row, or a row's arm is run over more operands than its effect pops
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.TryNumeric(byte, Operand[], ref int, out WasmTrapKind?)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=none cited, `7C9357`, PENDING
  - Falsified if: an opcode inside these ranges answers false, or one outside them answers true
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.Integer(byte, Operand[], ref int, ref WasmTrapKind?)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=Critical, Spec=none cited, `FAE92E`, PENDING
  - Falsified if: a signed remainder by minus one traps, or a shift count is used unmasked
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.Float(byte, Operand[], ref int)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=none cited, `C68981`, PENDING
  - Falsified if: a float operation here raises a trap, or a minimum of a negative and a positive zero answers the positive one
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.FloatComparison(byte, Operand[], ref int)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=none cited, `C96B85`, PENDING
  - Falsified if: a comparison against a NaN answers anything but false, or an inequality against a NaN answers false
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.Convert(byte, Operand[], ref int, ref WasmTrapKind?)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=Critical, Spec=none cited, `4151D6`, PENDING
  - Falsified if: a value exactly on a bound is refused, or a value one unit past it is accepted
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.Operand` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=none cited, `0C4906`, PENDING
  - Falsified if: a member answers other bits than the retired slot's member of the same name, or a stored NaN reads back with a different payload than it was written with
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.Operand.FromF32(float)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=none cited, `733B09`, PENDING
  - Falsified if: a stored NaN reads back with a different payload than it was written with
- `Broiler.VM.Profile.WebAssembly.WasmReferenceNumerics.Operand.FromF64(double)` in `src/Broiler.VM.Profile.WebAssembly/WasmReferenceNumerics.cs` - Security=High, Spec=none cited, `3A46B3`, PENDING
  - Falsified if: a stored NaN reads back with a different payload than it was written with
- `Broiler.VM.Profile.WebAssembly.WasmTableInstance` in `src/Broiler.VM.Profile.WebAssembly/WasmTable.cs` - Security=High, Spec=none cited, `6C840E`, PENDING
  - Falsified if: a slot is read without its index being compared against the entry count first
- `Broiler.VM.Profile.WebAssembly.WasmTableInstance.ProfileMaximumTableEntries` in `src/Broiler.VM.Profile.WebAssembly/WasmTable.cs` - Security=High, Spec=none cited, `0F97A2`, PENDING
  - Falsified if: this bound is derived from a limit vector rather than declared here
- `Broiler.VM.Profile.WebAssembly.WasmTableInstance.Held` in `src/Broiler.VM.Profile.WebAssembly/WasmTable.cs` - Security=High, Spec=none cited, `3E07C3`, PENDING
  - Falsified if: the array is not pinned
- `Broiler.VM.Profile.WebAssembly.WasmTableInstance.TryRead(uint, out int)` in `src/Broiler.VM.Profile.WebAssembly/WasmTable.cs` - Security=High, Spec=none cited, `895FB1`, PENDING
  - Falsified if: an index at or past the entry count is read rather than refused
- `Broiler.VM.Profile.WebAssembly.WasmTableInstance.TryInitialise(ulong, System.ReadOnlySpan<uint>)` in `src/Broiler.VM.Profile.WebAssembly/WasmTable.cs` - Security=High, Spec=none cited, `C8FAE1`, PENDING
  - Falsified if: a prefix of a segment that does not fit is written
- `Broiler.VM.Profile.WebAssembly.WasmTranslator` in `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` - Security=Critical, Spec=ADR-0013, `20A4EC`, PENDING
  - Falsified if: a module the bare-module verifier refused translates, or is refused with another outcome, reason, code, dimension, scope or position; a module it admitted is refused other than for a bound the universal bytecode format sets or an artifact above the artifact-bytes ceiling; or any input makes a member throw
- `Broiler.VM.Profile.WebAssembly.WasmTranslator.Translate(System.ReadOnlySpan<byte>, VmLimitVector, System.Threading.CancellationToken)` in `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` - Security=Critical, Spec=ADR-0013, `58A078`, PENDING
  - Falsified if: an exception escapes, a cancellation is answered as anything but a cancellation, or an escape other than a cancellation is answered as anything but the reserved defect code
- `Broiler.VM.Profile.WebAssembly.WasmTranslator.TranslateCore(System.ReadOnlySpan<byte>, VmLimitVector, System.Threading.CancellationToken)` in `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` - Security=Critical, Spec=ADR-0013, `83EE6C`, PENDING
  - Falsified if: a byte of the module is read before the artifact-bytes ceiling is compared, validation runs over a module the decoder refused, or lowering runs over a module validation refused
- `Broiler.VM.Profile.WebAssembly.WasmTranslator.Refused(VmVerifierOutcome, WasmTranslationMeter)` in `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` - Security=High, Spec=ADR-0013, `5D34C4`, PENDING
  - Falsified if: an exhaustion the meter latched is reported with the reader's own attribution, an exhaustion it did not latch is reported with the meter's, or an observed cancellation is answered as an exhaustion
- `Broiler.VM.Profile.WebAssembly.WasmTranslationMeter` in `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` - Security=High, Spec=ADR-0007, `EC23D4`, PENDING
  - Falsified if: a charge beyond a ceiling is admitted, an allowance is refunded by a release, a ceiling-class release frees more than was consumed, or a cancelled token lets a poll pass
- `Broiler.VM.Profile.WebAssembly.WasmTranslationMeter.TryCharge(VmBudgetDimension, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` - Security=High, Spec=ADR-0007, `15E58B`, PENDING
  - Falsified if: a charge the remaining ceiling cannot cover is admitted or committed, or a refused charge leaves no latch naming its dimension
- `Broiler.VM.Profile.WebAssembly.WasmTranslationMeter.Poll()` in `src/Broiler.VM.Profile.WebAssembly/WasmTranslator.cs` - Security=High, Spec=ADR-0007, `70BF59`, PENDING
  - Falsified if: a poll passes while the token is cancelled, or while more work than the bound was charged since the last poll
- `Broiler.VM.Profile.WebAssembly.WasmTrapKind` in `src/Broiler.VM.Profile.WebAssembly/WasmTrapKind.cs` - Security=High, Spec=none cited, `FD59E7`, PENDING
  - Falsified if: a member here is raised by throwing, or a resource exhaustion is reported as one of these
- `Broiler.VM.Profile.WebAssembly.WasmFuncType` in `src/Broiler.VM.Profile.WebAssembly/WasmTypes.cs` - Security=High, Spec=none cited, `33E22E`, PENDING
  - Falsified if: either array reaches a caller, so a module two threads read can be mutated through it
- `Broiler.VM.Profile.WebAssembly.WasmControlFrame` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `E68A6D`, PENDING
  - Falsified if: a frame's recorded height is taken after its start types were pushed rather than before
- `Broiler.VM.Profile.WebAssembly.WasmValidator` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `566927`, PENDING
  - Falsified if: a pop at a frame's own height answers the bottom type while the frame is not unreachable, or a module reaches the translator with an index, an opcode, a block or an operand stack this pass did not check
- `Broiler.VM.Profile.WebAssembly.WasmValidator.BottomType` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `B6F1EE`, PENDING
  - Falsified if: the binary format assigns this byte to a value type, so a payload can name the bottom type
- `Broiler.VM.Profile.WebAssembly.WasmValidator.InstructionsBetweenPolls` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `154EC0`, PENDING
  - Falsified if: the work accumulated between two polls can exceed the uncharged-work bound the descriptor declares
- `Broiler.VM.Profile.WebAssembly.WasmValidator.WasmValidator(WasmModule, WasmReadAdapter, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `3AA443`, PENDING
  - Falsified if: any field is left uninitialised, so a failed validation reads a buffer nothing filled, or a body's reader is built polling at the whole bound rather than at the rest of it after one read window
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidate(out VmVerifierOutcome)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `E081FE`, PENDING
  - Falsified if: a scratch reservation or a charged level of nesting survives this call on any path
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateModule()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `383331`, PENDING
  - Falsified if: a function body is walked before the type indices it reads have been held to the type space
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateLimits()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `C54BC4`, PENDING
  - Falsified if: a table or memory whose minimum is above its maximum, or a memory whose minimum or maximum is above 65,536 pages, reaches the body walk
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateFunctionTypes()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `52A978`, PENDING
  - Falsified if: a function whose type index addresses no type reaches the body walk
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateStartFunction()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `3E5D87`, PENDING
  - Falsified if: a start function that takes a parameter or returns a result is accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateExports()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `18FD2F`, PENDING
  - Falsified if: two exports publishing one name are accepted, or the check is quadratic in a guest-chosen count
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateGlobals()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `4F956A`, PENDING
  - Falsified if: an initializer whose type differs from the global it initialises is accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateElementSegments()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `4ECC1D`, PENDING
  - Falsified if: a segment writing a function index that addresses no function is accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateDataSegments()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `55202D`, PENDING
  - Falsified if: a segment naming a memory the module does not declare is accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryConstantExpressionType(WasmConstantExpression, out WasmValueType)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `1B6978`, PENDING
  - Falsified if: a constant expression reading a module's own global, holding an instruction that is not constant, or holding other than one instruction is admitted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryValidateBody(int)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `074C19`, PENDING
  - Falsified if: a body is sealed while the control stack is not empty, or bytes past the closing end are accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.OpenReaderOver(System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `0947DE`, PENDING
  - Falsified if: the reader it builds outlives the ceilings value it was built from
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TrySealBody(WasmFunctionBody)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `29B0E7`, PENDING
  - Falsified if: a body is handed a jump table longer than the entries this walk resolved
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryStep()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `B028D1`, PENDING
  - Falsified if: an opcode byte reaches a typing rule that is not the one the specification gives it
- `Broiler.VM.Profile.WebAssembly.WasmValidator.RefuseOpcode(byte, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `EFA3C4`, PENDING
  - Falsified if: an unadmitted instruction and a byte naming no instruction produce the same diagnostic code
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryOpenBlock(byte, ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `89CB8B`, PENDING
  - Falsified if: a loop's label offset is anywhere but the first instruction of its own body
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryElse(ulong)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `DDE1A2`, PENDING
  - Falsified if: an else where no if is open is accepted, or the if's else offset is not the first byte of this arm
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryEnd()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `005AC3`, PENDING
  - Falsified if: a conditional with a result and no alternative arm is accepted, or an end resolves an entry it did not close
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryBranch(bool)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `398466`, PENDING
  - Falsified if: an unconditional branch does not make the rest of its frame unreachable, or a conditional one does
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryBranchTable()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `A59028`, PENDING
  - Falsified if: two labels of one table are admitted with different arities, or the label vector is read before its count cleared its ceiling
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryReturn()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `4E2268`, PENDING
  - Falsified if: it pops anything but the function's own result types
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryCall()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `25372F`, PENDING
  - Falsified if: a call whose index addresses no function is accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryCallIndirect()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `35A3F9`, PENDING
  - Falsified if: an indirect call is admitted in a module that declares no table
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryLocal(byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `46392A`, PENDING
  - Falsified if: an index past the parameters and locals together is accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryGlobal(byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `55CCEC`, PENDING
  - Falsified if: a write to a global the module declared immutable is accepted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryMemoryQuery(byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `378D70`, PENDING
  - Falsified if: either is admitted in a module that declares no memory
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryMemoryAccess(byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `3B8775`, PENDING
  - Falsified if: an alignment above the natural alignment of the access reaches the translator, or a store pops its address before its value
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryNumeric(byte)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `632427`, PENDING
  - Falsified if: an opcode inside one of these runs is given a signature the specification does not give it
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryNumericSignature(byte, out WasmValueType, out int, out WasmValueType)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `1801B1`, PENDING
  - Falsified if: a run's boundary here differs from the specification's own opcode table
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TrySelect()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `7A8CBE`, PENDING
  - Falsified if: the two candidates are compared as concrete types inside unreachable code
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PushOperand(WasmValueType)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `5EFE15`, PENDING
  - Falsified if: the recorded maximum is below a height the stack actually reached
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PopOperand(WebAssemblyDiagnosticCode, out WasmValueType)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `6991A4`, PENDING
  - Falsified if: a pop at the frame's own height answers the bottom type while the frame is reachable, or answers an error while it is not
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PopOperand(WasmValueType, WebAssemblyDiagnosticCode, WebAssemblyDiagnosticCode, out WasmValueType)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `886224`, PENDING
  - Falsified if: a concrete type is admitted where a different concrete type was expected
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PopOperands(WasmTypeVector)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `7A7064`, PENDING
  - Falsified if: the run is popped in declaration order rather than in reverse
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PopOperandSpan(System.ReadOnlySpan<WasmValueType>)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `410518`, PENDING
  - Falsified if: the run is popped in declaration order rather than in reverse
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PopThenPush(WasmTypeVector)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `199BCD`, PENDING
  - Falsified if: it pushes back the expected types rather than the ones the pops answered
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PushControl(byte, WasmTypeVector, WasmTypeVector, int, int)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `22C66A`, PENDING
  - Falsified if: the frame's height is recorded after its start types were pushed, or a level is opened without being charged
- `Broiler.VM.Profile.WebAssembly.WasmValidator.PopControl(out WasmControlFrame)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `9EA35D`, PENDING
  - Falsified if: a frame closes while operands remain above the height it was entered at, or a closed level is not released
- `Broiler.VM.Profile.WebAssembly.WasmValidator.LabelTypes(in WasmControlFrame)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `69C68C`, PENDING
  - Falsified if: a loop's label types are its end types, or any other frame's are its start types
- `Broiler.VM.Profile.WebAssembly.WasmValidator.MarkUnreachable()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=none cited, `C0EE44`, PENDING
  - Falsified if: it truncates to anything but the frame's own recorded height
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryReadBlockType(out WasmTypeVector)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `308BB4`, PENDING
  - Falsified if: a padded encoding of a one-byte block type is refused, or a type index is decoded as a value type
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryReadReservedZero()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `B0F2F9`, PENDING
  - Falsified if: a non-zero reserved byte is accepted, so a later revision's meaning is decoded as this one's
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryReadCount(out uint)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `2F7DBE`, PENDING
  - Falsified if: it answers true for a count that has not been both compared and charged
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryReserveScratch()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `D26998`, PENDING
  - Falsified if: a buffer is sized from a count that has not cleared the declared-count ceiling
- `Broiler.VM.Profile.WebAssembly.WasmValidator.ReleaseScratch()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `1AEC57`, PENDING
  - Falsified if: a reservation this pass took survives it, or more levels are released than were charged
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryGrow<TElement>(ref TElement[], ref ulong, int, ulong, VmBudgetDimension)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=Critical, Spec=ADR-0007 s6, `A11BA9`, PENDING
  - Falsified if: a buffer grows past the ceiling named for it, or a reservation is released before its replacement is taken
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryAppendJump(int, int, int, int, out int)` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=none cited, `C3C9D8`, PENDING
  - Falsified if: an entry is appended at an offset below the one before it, so the table is not sorted
- `Broiler.VM.Profile.WebAssembly.WasmValidator.TryPoll()` in `src/Broiler.VM.Profile.WebAssembly/WasmValidator.cs` - Security=High, Spec=ADR-0007, `BB7926`, PENDING
  - Falsified if: the work accumulated between two calls of this member can exceed the uncharged-work bound the descriptor declares
- `Broiler.VM.Profile.WebAssembly.WasmRefusal` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyDiagnostics.cs` - Security=High, Spec=ADR-0005, `686934`, PENDING
  - Falsified if: a ceiling breach is mapped onto an invalid artifact, or a framing failure onto a resource exhaustion
- `Broiler.VM.Profile.WebAssembly.WasmRefusal.FromReader(VmBoundedReadStatus, VmSourcePosition)` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyDiagnostics.cs` - Security=High, Spec=ADR-0005, `A30C39`, PENDING
  - Falsified if: a ceiling breach is mapped onto an invalid artifact, or a framing failure onto a resource exhaustion
- `Broiler.VM.Profile.WebAssembly.WasmRefusal.FromVarInt(WasmVarIntStatus, VmBoundedReadStatus, VmSourcePosition)` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyDiagnostics.cs` - Security=High, Spec=none cited, `F268C0`, PENDING
  - Falsified if: two of the three integer malformations report the same diagnostic code
- `Broiler.VM.Profile.WebAssembly.WebAssemblyValue` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyPayloads.cs` - Security=High, Spec=none cited, `378F47`, PENDING
  - Falsified if: a value crossing this type is quieted, rounded or re-encoded
- `Broiler.VM.Profile.WebAssembly.WebAssemblyTrap` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyPayloads.cs` - Security=High, Spec=none cited, `211660`, PENDING
  - Falsified if: a trap reaches a caller as a CLR exception rather than as one of these
- `Broiler.VM.Profile.WebAssembly.WebAssemblyProfile.MaxUnchargedWork` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyProfile.cs` - Security=High, Spec=none cited, `D58353`, PENDING
  - Falsified if: the declaration's uncharged-work row and this constant disagree
- `Broiler.VM.Profile.WebAssembly.WebAssemblyProfile.Registration` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyProfile.cs` - Security=High, Spec=ADR-0013, `E2B258`, PENDING
  - Falsified if: the registration carries a table of another identity or manifest, or a contract version other than the one the family was written for
- `Broiler.VM.Profile.WebAssembly.WebAssemblyProfile.Declaration` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyProfile.cs` - Security=High, Spec=ADR-0013, `B55BAA`, PENDING
  - Falsified if: a row here differs from the same row of the retired bare-module descriptor, other than the revision
- `Broiler.VM.Profile.WebAssembly.WebAssemblyProfile.Declare()` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyProfile.cs` - Security=High, Spec=ADR-0013, `1B63C5`, PENDING
  - Falsified if: a row here states a capability, a guest load, a manifest or a limit this assembly does not implement without the surrounding text saying so
- `Broiler.VM.Profile.WebAssembly.WebAssemblyProfile.Defaults()` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyProfile.cs` - Security=High, Spec=none cited, `00D0CA`, PENDING
  - Falsified if: a default here is zero on a dimension this profile declares inapplicable, or any default exceeds its maximum
- `Broiler.VM.Profile.WebAssembly.WebAssemblyProfile.Matrix()` in `src/Broiler.VM.Profile.WebAssembly/WebAssemblyProfile.cs` - Security=High, Spec=none cited, `18E0B0`, PENDING
  - Falsified if: a row says charged for a dimension no code path in this assembly charges or polls against, or a dimension this assembly charges is declared inapplicable
- `Broiler.VM.VmInstanceImplementation.TryCompleteInstantiation(IVmInstanceState)` in `src/Broiler.VM.Runtime/VmInstanceImplementation.cs` - Security=High, Spec=ADR-0009, `626AB2`, PENDING
  - Falsified if: an instance that was not awaiting its instantiated state has its state replaced, or one is replaced twice
- `Broiler.VM.VmInstanceImplementation.Dispose(System.TimeSpan)` in `src/Broiler.VM.Runtime/VmInstanceImplementation.cs` - Security=High, Spec=ADR-0004, `3B4D81`, PENDING
  - Falsified if: disposal returns while stepsInFlight is above zero and still releases the lease
- `Broiler.VM.VmInstanceImplementation.LeaveStep()` in `src/Broiler.VM.Runtime/VmInstanceImplementation.cs` - Security=High, Spec=ADR-0004, `E8A45C`, PENDING
  - Falsified if: a step returns without decrementing, so a later disposal waits its whole budget
- `Broiler.VM.VmLimitPrecedence.TryApply(VmBudgetScope, ulong[], VmLimitOverrides, out ulong[], out VmBudgetDimension, out VmReason)` in `src/Broiler.VM.Runtime/VmLimitPrecedence.cs` - Security=High, Spec=ADR-0007, `C06726`, PENDING
  - Falsified if: a refused set leaves one dimension of the caller's inherited array changed
- `Broiler.VM.VmRuntime` in `src/Broiler.VM.Runtime/VmRuntime.cs` - Security=High, Spec=none cited, `C1CA36`, PENDING
  - Falsified if: a second member verifies bytes into a handle, or a member here returns a task or awaitable
- `Broiler.VM.VmRuntime.Verify(in VmArtifactDescriptor, System.ReadOnlySpan<byte>, System.Threading.CancellationToken)` in `src/Broiler.VM.Runtime/VmRuntime.cs` - Security=High, Spec=none cited, `D50EA5`, PENDING
  - Falsified if: a call from inside a bound non-reentrant capability is refused, though the record permits it
- `Broiler.VM.VmRuntime` in `src/Broiler.VM.Runtime/VmVerification.cs` - Security=High, Spec=none cited, `910045`, PENDING
  - Falsified if: a guest-initiated load is admitted while a profile verifier frame is on the stack
- `Broiler.VM.VmRuntime.VerifyCore(in VmArtifactDescriptor, System.ReadOnlySpan<byte>, System.Threading.CancellationToken, VmDiagnostics, VmArtifactOrigin, VmMeter?)` in `src/Broiler.VM.Runtime/VmVerification.cs` - Security=High, Spec=none cited, `4166AF`, PENDING
  - Falsified if: cancellation is decided after an input is examined, or an unknown profile answers InvalidArtifact
- `Broiler.VM.VmRuntime.RunVerifier(VmProfileDescriptor, in VmArtifactDescriptor, System.ReadOnlySpan<byte>, System.Threading.CancellationToken, VmDiagnostics, VmArtifactOrigin, VmMeter?)` in `src/Broiler.VM.Runtime/VmVerification.cs` - Security=High, Spec=none cited, `D433B9`, PENDING
  - Falsified if: an escaping verifier exception is answered as a category, or both effective ceilings are one vector, or a cancelled or poll-bound-violating verification is answered as resource exhaustion
- `Broiler.VM.Ubc.UbcArtifactReader` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=Critical, Spec=ADR-0013, `F628F2`, PENDING
  - Falsified if: an input makes the reader throw, allocate before the count that sizes the allocation has passed its bound, or answer an artifact whose sections were not each consumed exactly
- `Broiler.VM.Ubc.UbcArtifactReader.TryRead(System.ReadOnlySpan<byte>, in VmReadBounds, IVmBoundedAllocationMeter, ulong, uint?, out UbcArtifact?, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=Critical, Spec=ADR-0013, `F515AE`, PENDING
  - Falsified if: a payload with trailing bytes, an out-of-order or repeated section, a section not consumed exactly, or a count past its bound yields an artifact
- `Broiler.VM.Ubc.UbcArtifactReader.FromReader(ref VmBoundedReader, VmSourcePosition)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=ADR-0011, `06EC41`, PENDING
  - Falsified if: a ceiling status is answered as an invalid artifact, or a status is mapped to another status's dimension
- `Broiler.VM.Ubc.UbcArtifactReader.TryReadSection(ref VmBoundedReader, Context, ref uint, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=Critical, Spec=none cited, `95F3E4`, PENDING
  - Falsified if: a section kind is admitted before its order and uniqueness are checked, or a body that under-reads or over-reads its declared length is accepted
- `Broiler.VM.Ubc.UbcArtifactReader.ReadFamilies(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `F719B9`, PENDING
  - Falsified if: a slot outside one to fourteen, or a slot not above its predecessor, is read into a row
- `Broiler.VM.Ubc.UbcArtifactReader.ReadTypes(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `215619`, PENDING
  - Falsified if: a slot-type byte outside the closed set is read into a signature
- `Broiler.VM.Ubc.UbcArtifactReader.ReadUnits(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `E6E487`, PENDING
  - Falsified if: a unit row with a family slot above fourteen, flags above sixteen bits, or a local-run type outside the closed set is read
- `Broiler.VM.Ubc.UbcArtifactReader.ReadCode(ref VmBoundedReader, Context, Sections, ulong, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `E757D0`, PENDING
  - Falsified if: the code bytes are allocated before their length is reserved, or read in one charge larger than the poll granularity
- `Broiler.VM.Ubc.UbcArtifactReader.ReadJumpTables(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `00759D`, PENDING
  - Falsified if: a jump table row is read whose target count was not bounded before its targets were reserved
- `Broiler.VM.Ubc.UbcArtifactReader.ReadRegions(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `0218EE`, PENDING
  - Falsified if: a region row is read from bytes past the section's declared length
- `Broiler.VM.Ubc.UbcArtifactReader.ReadEntries(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `79128F`, PENDING
  - Falsified if: an entry name longer than the format admits, or not valid UTF-8, is read into a row
- `Broiler.VM.Ubc.UbcArtifactReader.ReadPositions(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `5F05CB`, PENDING
  - Falsified if: a coordinate above the core's signed range is read into a row
- `Broiler.VM.Ubc.UbcArtifactReader.ReadFamilyData(ref VmBoundedReader, Context, Sections, byte, ulong, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `5A79FC`, PENDING
  - Falsified if: a family's section body is allocated before its length passes the artifact bound and the allowance
- `Broiler.VM.Ubc.UbcArtifactReader.ReadEmission(ref VmBoundedReader, Context, Sections, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `28CBC5`, PENDING
  - Falsified if: an emission whose stated code length is not the bytes that follow is read into a section
- `Broiler.VM.Ubc.UbcArtifactReader.TryReadCount(ref VmBoundedReader, Context, UbcSectionKind, ulong, out uint, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `844D25`, PENDING
  - Falsified if: a count is returned, or reserved against, before the declared-count ceiling has passed it
- `Broiler.VM.Ubc.UbcArtifactReader.TryReadSlotTypes(ref VmBoundedReader, Context, UbcSectionKind, out ImmutableArray<UbcSlotType>, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `AC0F90`, PENDING
  - Falsified if: a slot list is read whose count was not bounded, or a byte outside the closed set of slot types is answered as a type
- `Broiler.VM.Ubc.UbcArtifactReader.TryReadOffsets(ref VmBoundedReader, Context, UbcSectionKind, out ImmutableArray<uint>, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `641226`, PENDING
  - Falsified if: an offset list is reserved or read before its count passed the declared-count ceiling
- `Broiler.VM.Ubc.UbcArtifactReader.TryReadIdentity(ref VmBoundedReader, Context, int, out string, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `93F04B`, PENDING
  - Falsified if: an empty identity, one longer than the format admits, or one holding a byte outside its character set is answered as a string
- `Broiler.VM.Ubc.UbcArtifactReader.TryReadRun(ref VmBoundedReader, Context, UbcSectionKind, ulong, out ImmutableArray<byte>, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `B66BB1`, PENDING
  - Falsified if: the run is allocated before its length passes the artifact bound and the allowance, or one read charges more work than the read window
- `Broiler.VM.Ubc.UbcArtifactReader.ReadWindow(ulong)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=ADR-0007, `F48D31`, PENDING
  - Falsified if: the window and the bounded reader's poll granularity sum to more than the bound and one, so the work between two polls can pass the bound
- `Broiler.VM.Ubc.UbcArtifactReader.TryReadExact(ref VmBoundedReader, Context, scoped System.Span<byte>)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `D1349E`, PENDING
  - Falsified if: one piece charges more work than the read window, or a truncated field consumes bytes before it is refused
- `Broiler.VM.Ubc.UbcArtifactReader.Capacity(uint, ref VmBoundedReader)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `5E5286`, PENDING
  - Falsified if: a count above the payload's remaining bytes, or above the largest array length, becomes an array capacity
- `Broiler.VM.Ubc.UbcArtifactReader.Context` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `ED3A85`, PENDING
  - Falsified if: a reservation larger than the artifact bound reaches the meter, or a refused reservation is answered as anything but an allocation exhaustion
- `Broiler.VM.Ubc.UbcArtifactReader.Context.TryReserve(ulong, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `98778E`, PENDING
  - Falsified if: a byte count past the artifact bound is charged, or a refusal is not answered as an allocation exhaustion
- `Broiler.VM.Ubc.UbcArtifactReader.Context.TryReserveEstimate(ulong, out UbcRefusal)` in `src/Broiler.VM.Ubc/UbcArtifactReader.cs` - Security=High, Spec=none cited, `ADE972`, PENDING
  - Falsified if: an estimate is compared with the artifact's length, or a refused estimate is answered as anything but an allocation exhaustion
- `Broiler.VM.Ubc.UbcCellLayout` in `src/Broiler.VM.Ubc/UbcCells.cs` - Security=Critical, Spec=none cited, `1289D1`, PENDING
  - Falsified if: the number and the tag of a cell are not where it says, or a cell copied whole means something else than the one it was copied from
- `Broiler.VM.Ubc.UbcCellFront` in `src/Broiler.VM.Ubc/UbcCells.cs` - Security=High, Spec=none cited, `AA2738`, PENDING
  - Falsified if: a cell of the frame is read before anything was written to it
- `Broiler.VM.Ubc.UbcCellContext` in `src/Broiler.VM.Ubc/UbcCells.cs` - Security=High, Spec=none cited, `C2797D`, PENDING
  - Falsified if: an index is another's
- `Broiler.VM.Ubc.UbcBlock` in `src/Broiler.VM.Ubc/UbcCells.cs` - Security=Critical, Spec=none cited, `2D4C45`, PENDING
  - Falsified if: a reference is made of an address that is no multiple of sixteen or does not fit, or a stale one compares equal to a block's generation
- `Broiler.VM.Ubc.UbcBlock.SizeOf(int)` in `src/Broiler.VM.Ubc/UbcCells.cs` - Security=High, Spec=none cited, `2D5B83`, PENDING
  - Falsified if: the size it names is smaller than what was asked for
- `Broiler.VM.Ubc.UbcSite` in `src/Broiler.VM.Ubc/UbcCells.cs` - Security=High, Spec=none cited, `FADFAE`, PENDING
  - Falsified if: two of the offsets overlap, or one lies past the site
- `Broiler.VM.Ubc.UbcFamilyRegistration` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=ADR-0013, `47FF0D`, PENDING
  - Falsified if: a registration holds two tables for one manifest, or a table of another family's identity
- `Broiler.VM.Ubc.UbcFamilyRegistration.UbcFamilyRegistration(string, System.Collections.Generic.IEnumerable<UbcInstructionTable>, IUbcFamilyVerifier, int, int)` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=none cited, `BBC790`, PENDING
  - Falsified if: a table whose family identity is not the registration's, or a second table for one manifest, is accepted
- `Broiler.VM.Ubc.IUbcExecutorFactory` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=ADR-0013, `A9D5B1`, PENDING
  - Falsified if: an executor is made for a family by any path but this member, or with a type argument other than the registration's
- `Broiler.VM.Ubc.IUbcExecutorFactory.Create<TFamily>(UbcFamilyRegistration<TFamily>, UbcFamilyDeclaration, IVmExecutionEnvironment)` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=none cited, `BB6186`, PENDING
  - Falsified if: an executor is returned that runs a program with a family other than the type argument's
- `Broiler.VM.Ubc.UbcForm.FormVerifier` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=Critical, Spec=none cited, `20901E`, PENDING
  - Falsified if: a native form is composed with none
- `Broiler.VM.Ubc.IUbcFormVerifier` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=Critical, Spec=none cited, `369024`, PENDING
  - Falsified if: an emission this answers false for reaches an executor
- `Broiler.VM.Ubc.IUbcFormVerifier.TryAdmit(UbcVerifiedProgram, UbcEmission, IVmMeter, out object?, out VmBudgetDimension?)` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=Critical, Spec=none cited, `BAE5A5`, PENDING
  - Falsified if: it admits a byte its own emitter would not have written for the program
- `Broiler.VM.Ubc.UbcEmitterSet` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=ADR-0013, `CD3796`, PENDING
  - Falsified if: a set is created empty, with one identity twice, or with a form this contract version cannot verify
- `Broiler.VM.Ubc.UbcEmitterSet.Create(params UbcForm[])` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=ADR-0013, `62EF19`, PENDING
  - Falsified if: a native form identity is admitted into a set
- `Broiler.VM.Ubc.UbcDescriptors` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=ADR-0013, `221939`, PENDING
  - Falsified if: a descriptor is built for a family of another universal bytecode contract version, or a row the declaration owns differs from the declaration's
- `Broiler.VM.Ubc.UbcDescriptors.Build<TFamily>(UbcFamilyRegistration<TFamily>, UbcFamilyDeclaration, UbcEmitterSet)` in `src/Broiler.VM.Ubc/UbcComposition.cs` - Security=High, Spec=ADR-0013, `E42AF9`, PENDING
  - Falsified if: a family or an emitter of a mismatched contract version, or a mismatched identity, yields a descriptor rather than an exception
- `Broiler.VM.Ubc.UbcDiagnosticCode` in `src/Broiler.VM.Ubc/UbcDiagnostics.cs` - Security=High, Spec=ADR-0013, `579B97`, PENDING
  - Falsified if: a member is emitted with two different core reasons, or a refusal of the walk carries no member of this vocabulary
- `Broiler.VM.Ubc.UbcEffect` in `src/Broiler.VM.Ubc/UbcEffects.cs` - Security=High, Spec=ADR-0013, `5F03D0`, PENDING
  - Falsified if: an effect can be constructed whose pops or pushes name a slot type outside the closed set
- `Broiler.VM.Ubc.UbcEffect.Signature(ImmutableArray<UbcSlotType>)` in `src/Broiler.VM.Ubc/UbcEffects.cs` - Security=High, Spec=ADR-0013, `D74D19`, PENDING
  - Falsified if: a trailing list naming an undefined slot type is accepted, or the effect built here carries pushes of its own
- `Broiler.VM.Ubc.UbcEffect.TryGetPopCount(ulong, out int)` in `src/Broiler.VM.Ubc/UbcEffects.cs` - Security=High, Spec=none cited, `2982F8`, PENDING
  - Falsified if: an operand large enough to overflow the product yields a small count instead of false, or a signature effect answers a count
- `Broiler.VM.Ubc.IUbcFamily` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=ADR-0013, `CA8AC4`, PENDING
  - Falsified if: a member here lets a family move a plane's top, push a frame, or read a value of another family
- `Broiler.VM.Ubc.IUbcFamily.Handle(ref UbcActivation, byte, ulong)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `A2D95E`, PENDING
  - Falsified if: a handler is reached for a row whose effect the walk did not apply, or its answer moves a plane's top
- `Broiler.VM.Ubc.IUbcFamily.Region(object, byte)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `E421D4`, PENDING
  - Falsified if: a family answers an array the collector may move, or one the instance has let go
- `Broiler.VM.Ubc.IUbcFamily.AdmitInstance(object)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=ADR-0013, `B96FB4`, PENDING
  - Falsified if: the default answers anything but ready, so a family that declares no admission has its instances refused
- `Broiler.VM.Ubc.IUbcFamily.ResolveEntry(object, UbcVerifiedProgram, System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=ADR-0013, `803D49`, PENDING
  - Falsified if: the default answers a unit for a name no entry of the artifact carries, or no unit for a name one carries
- `Broiler.VM.Ubc.UbcEntryAnswer` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=ADR-0013, `22A419`, PENDING
  - Falsified if: a default value answers found, or a refusal is built without the fault it carries
- `Broiler.VM.Ubc.UbcInstanceAnswer` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=ADR-0013, `AF0376`, PENDING
  - Falsified if: a default value answers ready, or a fault is built without the payload it carries
- `Broiler.VM.Ubc.IUbcUnitRunner` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `7A176D`, PENDING
  - Falsified if: two nested runs share a word plane, a frame or an end
- `Broiler.VM.Ubc.IUbcUnitRunner.Meter` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `48E8D5`, PENDING
  - Falsified if: fuel charged through it is not counted toward the runner's next poll
- `Broiler.VM.Ubc.IUbcUnitRunner.Run(UbcVerifiedProgram, int, int, object, IUbcValuePlane)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `7DC5C8`, PENDING
  - Falsified if: an instruction is executed without its row's cost being charged first
- `Broiler.VM.Ubc.IUbcUnitRunner.Prepare(UbcVerifiedProgram)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `431282`, PENDING
  - Falsified if: it answers true and a run of the program then finds no code to enter
- `Broiler.VM.Ubc.IUbcUnitRunner.CellAddress(UbcVerifiedProgram, int, int)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `0640DD`, PENDING
  - Falsified if: an address is answered that relies on what the step before it left
- `Broiler.VM.Ubc.IUbcUnitRunner.RunCells(long[], nint)` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=Critical, Spec=none cited, `6E582F`, PENDING
  - Falsified if: it returns while emitted code still stands, or runs an address of code that is no longer mapped
- `Broiler.VM.Ubc.UbcCallRequest` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=none cited, `D9C29E`, PENDING
  - Falsified if: a request naming a program of another family, or a unit outside the named program, can be performed
- `Broiler.VM.Ubc.UbcActivation` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=ADR-0013, `BAFCB2`, PENDING
  - Falsified if: a handler reaches a value of another frame or another family through this structure, or the loop reads an output a handler did not answer the status for
- `Broiler.VM.Ubc.IUbcFamilyVerifier` in `src/Broiler.VM.Ubc/UbcFamilyContracts.cs` - Security=High, Spec=ADR-0013, `4939EC`, PENDING
  - Falsified if: an answer of this hook can turn a refusal of the walk into an admission
- `Broiler.VM.Ubc.UbcInstructionRow` in `src/Broiler.VM.Ubc/UbcInstructionTable.cs` - Security=High, Spec=ADR-0013, `9D85CA`, PENDING
  - Falsified if: a row constructed here escapes the table's constructor checks, so an inconsistent row reaches the walk
- `Broiler.VM.Ubc.UbcInstructionTable` in `src/Broiler.VM.Ubc/UbcInstructionTable.cs` - Security=High, Spec=ADR-0013, `42AD9F`, PENDING
  - Falsified if: a table is created whose row violates the schema - a primitive whose signature is not the row's effect, a target on a non-U32 operand, a trap code outside the vocabulary, a signature effect on a row that is not a call
- `Broiler.VM.Ubc.UbcInstructionTable.TryGetRow(byte, out UbcInstructionRow)` in `src/Broiler.VM.Ubc/UbcInstructionTable.cs` - Security=High, Spec=none cited, `61E7DC`, PENDING
  - Falsified if: an opcode the table does not define answers true
- `Broiler.VM.Ubc.UbcInstructionTable.TryCreate(string, uint, VmFeatureManifestId, System.Collections.Generic.IEnumerable<UbcInstructionRow>, System.Collections.Generic.IEnumerable<UbcRegionKindRow>, System.Collections.Generic.IEnumerable<UbcRegionDeclaration>, System.Collections.Generic.IEnumerable<UbcFamilyTrap>, bool, out UbcInstructionTable?, out string?)` in `src/Broiler.VM.Ubc/UbcInstructionTable.cs` - Security=High, Spec=ADR-0013, `98D375`, PENDING
  - Falsified if: a row that breaks one of the rules listed in the method body is accepted, or a missing list or element throws rather than answering a defect
- `Broiler.VM.Ubc.UbcInstructionTable.CheckRow(UbcInstructionRow, System.Collections.Generic.HashSet<ushort>, UbcRegionDeclaration[])` in `src/Broiler.VM.Ubc/UbcInstructionTable.cs` - Security=High, Spec=none cited, `74D058`, PENDING
  - Falsified if: a primitive row's effect differs from its primitive's signature and the row is admitted, a non-primitive row carries a primitive or a trap mapping, or a signature effect is admitted on a row that is not a call or whose operand is not a U16 or U32
- `Broiler.VM.Ubc.UbcInstructionTable.CheckInline(UbcInstructionRow, UbcInline, System.Collections.Generic.HashSet<ushort>, UbcRegionDeclaration[])` in `src/Broiler.VM.Ubc/UbcInstructionTable.cs` - Security=High, Spec=none cited, `714ED4`, PENDING
  - Falsified if: a row is admitted whose stated work moves other slots than its effect says, or addresses a region the table does not declare with that element size
- `Broiler.VM.Ubc.UbcInstructionTable.CheckPrimitive(UbcInstructionRow, System.Collections.Generic.HashSet<ushort>, UbcRegionDeclaration[])` in `src/Broiler.VM.Ubc/UbcInstructionTable.cs` - Security=High, Spec=none cited, `CEC8DC`, PENDING
  - Falsified if: a primitive row is admitted without a mapping for a trap its primitive can raise, or with a region the table does not declare
- `Broiler.VM.Ubc.UbcMachine` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `D26131`, PENDING
  - Falsified if: Execute gives an instruction another effect than the loop gives it
- `Broiler.VM.Ubc.UbcMachine.Frames` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `4CD34D`, PENDING
  - Falsified if: emitted code is handed the frames where the collector may move them
- `Broiler.VM.Ubc.UbcMachine.PaidDepth` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `A743A4`, PENDING
  - Falsified if: a frame below it was refused, or never charged
- `Broiler.VM.Ubc.UbcMachine.Region(byte)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `8899CC`, PENDING
  - Falsified if: the array is not the one the family's handlers use at that moment
- `Broiler.VM.Ubc.UbcMachine.Settle(ulong, ulong)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `82360B`, PENDING
  - Falsified if: a refused charge or a false poll lets the operation go on
- `Broiler.VM.Ubc.UbcMachine.Call(int, int)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `86E6EC`, PENDING
  - Falsified if: a frame stands whose depth, fuel or room was refused
- `Broiler.VM.Ubc.UbcMachine.Return(int)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `A57B98`, PENDING
  - Falsified if: the operation goes on after its bottom frame returned
- `Broiler.VM.Ubc.UbcMachine.Trap(int, byte, ushort)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `320403`, PENDING
  - Falsified if: the operation goes on after it, or its payload names another position
- `Broiler.VM.Ubc.UbcMachine.Routine(int)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `843133`, PENDING
  - Falsified if: the operation goes on after a routine that did not answer next
- `Broiler.VM.Ubc.UbcFrameRecord` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `BCB6AC`, PENDING
  - Falsified if: a field moves, or one that is a reference is added
- `Broiler.VM.Ubc.UbcCodeRunner` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=Critical, Spec=none cited, `A54CCE`, PENDING
  - Falsified if: Run returns while the operation still goes on, or executes code no form verifier admitted
- `Broiler.VM.Ubc.UbcCodeRunner.Run(UbcMachine)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=Critical, Spec=none cited, `D6B3BC`, PENDING
  - Falsified if: it returns while the operation still goes on
- `Broiler.VM.Ubc.UbcCodeRunner.Prepare(UbcVerifiedProgram)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `55D3E6`, PENDING
  - Falsified if: it answers true for a program whose code this process cannot call into
- `Broiler.VM.Ubc.UbcCodeRunner.CellAddress(UbcVerifiedProgram, int, int)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `9A09D7`, PENDING
  - Falsified if: an address is answered that relies on what the step before it left
- `Broiler.VM.Ubc.UbcCodeRunner.RunCells(long[], nint)` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=Critical, Spec=none cited, `4A5A1F`, PENDING
  - Falsified if: it returns while emitted code still stands
- `Broiler.VM.Ubc.UbcNativeCode` in `src/Broiler.VM.Ubc/UbcNativeCode.cs` - Security=High, Spec=none cited, `40ACD8`, PENDING
  - Falsified if: the version it carries is not the one its emitter was compiled against
- `Broiler.VM.Ubc.UbcOpcodes` in `src/Broiler.VM.Ubc/UbcOpcodes.cs` - Security=High, Spec=ADR-0013, `944BD6`, PENDING
  - Falsified if: a common row's width or effect is stated anywhere in this assembly outside this table
- `Broiler.VM.Ubc.UbcOpcodes.TryDescribe(byte, out UbcCommonRow)` in `src/Broiler.VM.Ubc/UbcOpcodes.cs` - Security=High, Spec=none cited, `3E1C8B`, PENDING
  - Falsified if: a byte in the prefix range or an undefined byte answers true
- `Broiler.VM.Ubc.UbcPattern.Wrong()` in `src/Broiler.VM.Ubc/UbcPatterns.cs` - Security=High, Spec=none cited, `F911BC`, PENDING
  - Falsified if: a step whose operand lies outside the pattern is let through
- `Broiler.VM.Ubc.UbcPatternCode.Look(ReadOnlySpan<char>, int, bool, Span<int>, ulong, UbcPatternRoom)` in `src/Broiler.VM.Ubc/UbcPatterns.cs` - Security=High, Spec=none cited, `B75D20`, PENDING
  - Falsified if: it answers a match where there is none, or passes a ceiling
- `Broiler.VM.Ubc.UbcPrimitives` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=ADR-0013, `523F94`, PENDING
  - Falsified if: an entry answers a result bit pattern IEEE-754 or two's complement does not give for some input, or fails to trap where the entry's trap set says it must
- `Broiler.VM.Ubc.UbcPrimitives.TrapsOf(UbcPrimitive)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `00EC9F`, PENDING
  - Falsified if: an entry whose evaluation can trap answers a set that omits that trap
- `Broiler.VM.Ubc.UbcPrimitives.TryGetSignature(UbcPrimitive, out ImmutableArray<UbcSlotType>, out ImmutableArray<UbcSlotType>)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `AB80AF`, PENDING
  - Falsified if: an entry's signature disagrees with the types its evaluation reads and writes
- `Broiler.VM.Ubc.UbcPrimitives.AccessWidth(UbcPrimitive)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `CE2261`, PENDING
  - Falsified if: an access answers a width other than the bytes it moves, so the bounds check admits a read past the region
- `Broiler.VM.Ubc.UbcPrimitives.Evaluate(UbcPrimitive, ulong, ulong, bool)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `800EA6`, PENDING
  - Falsified if: some input yields a result that differs, in any bit, from the entry's statement in Appendix D under the NaN flag given
- `Broiler.VM.Ubc.UbcPrimitives.EvaluateRegion(UbcPrimitive, System.Span<byte>, uint, uint, ulong, uint)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=Critical, Spec=none cited, `CB4415`, PENDING
  - Falsified if: an access whose effective address plus width exceeds the region's length reads or writes instead of trapping, including through overflow of the sum
- `Broiler.VM.Ubc.UbcPrimitives.EvaluateCore(UbcPrimitive, ulong, ulong)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `D6AA6A`, PENDING
  - Falsified if: an integer entry's result keeps bits above its width, or a shift or rotation uses an unmasked count
- `Broiler.VM.Ubc.UbcPrimitives.EvaluateFloat(UbcPrimitive, ulong, ulong)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `819B5A`, PENDING
  - Falsified if: a floating-point entry's result differs in any bit from IEEE-754 round-to-nearest-even, or min and max do not order the zeros and propagate NaN
- `Broiler.VM.Ubc.UbcPrimitives.TruncToI32(double, bool)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `499157`, PENDING
  - Falsified if: a value whose truncation lies outside the target range converts or traps as anything but an integer overflow, or NaN converts or traps as anything but an invalid conversion
- `Broiler.VM.Ubc.UbcPrimitives.TruncToI64(double, bool)` in `src/Broiler.VM.Ubc/UbcPrimitives.cs` - Security=High, Spec=none cited, `4073DD`, PENDING
  - Falsified if: a value whose truncation lies outside the sixty-four-bit range, the bound itself included, converts or traps as anything but an integer overflow, or NaN traps as anything but an invalid conversion
- `Broiler.VM.Ubc.UbcReadAdapter` in `src/Broiler.VM.Ubc/UbcRefusal.cs` - Security=High, Spec=ADR-0011, `A570A8`, PENDING
  - Falsified if: a member charges a dimension other than the one ADR 0011's projection names for it
- `Broiler.VM.Ubc.UbcReadAdapter.ToReadBounds(VmLimitVector)` in `src/Broiler.VM.Ubc/UbcRefusal.cs` - Security=High, Spec=ADR-0011, `A50120`, PENDING
  - Falsified if: a ceiling is read from a dimension other than its own
- `Broiler.VM.Ubc.UbcReadAdapter.TryReserve(ulong)` in `src/Broiler.VM.Ubc/UbcRefusal.cs` - Security=High, Spec=none cited, `FFFA26`, PENDING
  - Falsified if: a reservation is charged to a dimension other than allocated bytes
- `Broiler.VM.Ubc.UbcReadAdapter.TryChargeWork(ulong)` in `src/Broiler.VM.Ubc/UbcRefusal.cs` - Security=High, Spec=none cited, `4E1E45`, PENDING
  - Falsified if: verifier work is charged to a dimension other than verifier work
- `Broiler.VM.Ubc.UbcOperandShapes.Read(System.ReadOnlySpan<byte>)` in `src/Broiler.VM.Ubc/UbcSlotTypes.cs` - Security=High, Spec=none cited, `739347`, PENDING
  - Falsified if: a byte beyond the shape's width contributes to the value, or the byte order is not little-endian
- `Broiler.VM.Ubc.UbcVerifiedProgram` in `src/Broiler.VM.Ubc/UbcVerifiedProgram.cs` - Security=High, Spec=ADR-0013, `B1A0C5`, PENDING
  - Falsified if: a member here can be changed after verification returns, or answers a fact the walk did not prove
- `Broiler.VM.Ubc.UbcVerifiedProgram.FormState` in `src/Broiler.VM.Ubc/UbcVerifiedProgram.cs` - Security=High, Spec=none cited, `8CF691`, PENDING
  - Falsified if: it is written after the walk answered the program
- `Broiler.VM.Ubc.UbcUnitCode` in `src/Broiler.VM.Ubc/UbcVerifiedProgram.cs` - Security=High, Spec=ADR-0013, `A3975A`, PENDING
  - Falsified if: a local count, parameter count or result count here differs from the unit's signature and local runs
- `Broiler.VM.Ubc.UbcUnitCode.UbcUnitCode(int, UbcUnit, UbcSignature, int, int, int, int, int, int, ImmutableArray<UbcInstruction>, ImmutableArray<UbcDecodedRegion>)` in `src/Broiler.VM.Ubc/UbcVerifiedProgram.cs` - Security=High, Spec=ADR-0007, `E385CE`, PENDING
  - Falsified if: a unit's frame fuel is other than one unit for every LocalsPerFrameFuel of its declared locals, rounded down
- `Broiler.VM.Ubc.UbcInstruction` in `src/Broiler.VM.Ubc/UbcVerifiedProgram.cs` - Security=High, Spec=ADR-0013, `411334`, PENDING
  - Falsified if: a count here differs from the effect the walk applied to the typed stack at this instruction
- `Broiler.VM.Ubc.UbcVerifier` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=ADR-0013, `D5418D`, PENDING
  - Falsified if: an artifact whose walk would leave a stack unbalanced, a target off a boundary, a join unequal or a height above its declaration is admitted, or a work charge is performed after the work it pays for
- `Broiler.VM.Ubc.UbcVerifier.Verify(in VmArtifactDescriptor, System.ReadOnlySpan<byte>, IVmVerificationContext, System.Threading.CancellationToken)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=ADR-0013, `127CF5`, PENDING
  - Falsified if: a refusal of the reader or the walk is answered as anything but its one outcome, or a stop for cancellation is answered as an exhaustion
- `Broiler.VM.Ubc.UbcWalk` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=ADR-0013, `E1BDC7`, PENDING
  - Falsified if: a stage runs after an earlier stage refused, an instruction is admitted without its effect applied to the typed stack, or work is performed without being charged first
- `Broiler.VM.Ubc.UbcWalk.Run(out UbcVerifiedProgram?)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=ADR-0013, `64938B`, PENDING
  - Falsified if: the stages run in another order than the concept's, or a program is answered after any stage refused
- `Broiler.VM.Ubc.UbcWalk.CheckHeader()` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `07A0F7`, PENDING
  - Falsified if: a header naming another profile, another manifest or a form the image does not compose passes
- `Broiler.VM.Ubc.UbcWalk.CheckFamilies()` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `CF7046`, PENDING
  - Falsified if: an artifact declaring a family the image does not compose, a family twice, or FamilyData for an undeclared slot passes
- `Broiler.VM.Ubc.UbcWalk.CheckTypesAndUnits()` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `B5AE0C`, PENDING
  - Falsified if: a unit naming a missing signature or an undeclared family, setting a reserved flag, declaring more locals or height than the format admits, or leaving a gap in the code is admitted
- `Broiler.VM.Ubc.UbcWalk.CheckJumpTables()` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `F2B8DD`, PENDING
  - Falsified if: a jump table of a missing unit, with no target, or beyond the count an operand can name is admitted
- `Broiler.VM.Ubc.UbcWalk.CheckRegionRows()` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `D98742`, PENDING
  - Falsified if: a region of a missing unit, with an empty or out-of-unit range, of a unit without a family, or of a kind the table does not define is admitted
- `Broiler.VM.Ubc.UbcWalk.CheckEntries(out ImmutableArray<int>)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `03DE23`, PENDING
  - Falsified if: two entries with one name, or an entry of a missing unit or of a unit not flagged as an entry, pass
- `Broiler.VM.Ubc.UbcWalk.WalkUnit(int, int[], int[], ImmutableArray<int>[])` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=ADR-0013, `37237D`, PENDING
  - Falsified if: a unit is answered while an instruction in it is unreachable, a landing is missing or extra, or a region's prefix differs between two covered instructions
- `Broiler.VM.Ubc.UbcWalk.Decode(int, UbcUnit, out Raw[])` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=none cited, `0A6973`, PENDING
  - Falsified if: an undefined opcode, the reserved prefixes, another slot's prefix or an operand running past the unit is decoded as an instruction
- `Broiler.VM.Ubc.UbcWalk.ResolveRegions(int, UbcUnit, int[], Raw[], out ImmutableArray<UbcDecodedRegion>, out int[], out int[])` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=none cited, `D42F2E`, PENDING
  - Falsified if: two regions that overlap without nesting, or an enclosing region listed before one it encloses, are admitted, or a search runs before it is charged
- `Broiler.VM.Ubc.UbcWalk.Arrive(WalkState, int, UbcStackNode?, int, UbcUnit, Raw[])` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=none cited, `8BCDD6`, PENDING
  - Falsified if: a second arrival with a different typed stack is accepted, or an arrival above the unit's declared heights is admitted
- `Broiler.VM.Ubc.UbcWalk.EnterRegions(WalkState, int, int[], int[], ImmutableArray<UbcDecodedRegion>, int, UbcUnit, Raw[])` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `E1C58D`, PENDING
  - Falsified if: a handler is reached with a state other than the region's prefix and its kind's landing pushes
- `Broiler.VM.Ubc.UbcWalk.CheckRegionPrefixes(WalkState, ImmutableArray<UbcDecodedRegion>, int, Raw[])` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `53792D`, PENDING
  - Falsified if: a covered instruction whose bottom slots differ from its region's prefix passes
- `Broiler.VM.Ubc.UbcWalk.Prefix(UbcStackNode?, UbcDecodedRegion, out UbcStackNode?)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `B7F7A2`, PENDING
  - Falsified if: a prefix is answered whose words or values differ from the region's entry heights
- `Broiler.VM.Ubc.UbcWalk.CheckLandings(int, UbcUnit, Raw[], ImmutableArray<UbcDecodedRegion>)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `6DABBD`, PENDING
  - Falsified if: a unit whose landings omit a resume point or a handler, or name any other offset, passes, or a search runs before it is charged
- `Broiler.VM.Ubc.UbcWalk.Require(ImmutableArray<uint>, bool[], ulong, uint, int)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `A88DBE`, PENDING
  - Falsified if: an offset the landings do not list is marked, or the search runs before it is charged
- `Broiler.VM.Ubc.UbcWalk.Step(WalkState, int, int, UbcUnit, UbcSignature, LocalLayout, Raw[], UbcInstruction[], ImmutableArray<int>[])` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=ADR-0013, `0AD4AD`, PENDING
  - Falsified if: an instruction reaches a successor with a stack other than its effect applied, or is recorded with counts that differ from that effect
- `Broiler.VM.Ubc.UbcWalk.StepFamily(WalkState, int, int, UbcUnit, Raw[], UbcInstruction[], UbcInstructionRow, UbcStackNode?, VmSourcePosition, int)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=ADR-0013, `C2A025`, PENDING
  - Falsified if: a family row is applied with other pops than its effect names for its operand, a signature row with other pops or pushes than the Types row its operand names, a suspending row passes outside a suspendable unit, or a branch's taken edge carries the fall-through's pushes when the row names its own
- `Broiler.VM.Ubc.UbcWalk.Pop(UbcStackNode?, ImmutableArray<UbcSlotType>, VmSourcePosition, out UbcStackNode?)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=none cited, `8BD449`, PENDING
  - Falsified if: a slot of another type than the list names is popped, or a pop past the bottom answers true
- `Broiler.VM.Ubc.UbcWalk.Repeat(UbcStackNode?, UbcSlotType, int, VmSourcePosition, out UbcStackNode?)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `FE337A`, PENDING
  - Falsified if: a run holding a slot of another type is popped
- `Broiler.VM.Ubc.UbcWalk.Take(UbcStackNode?, int, VmSourcePosition, out ImmutableArray<UbcSlotType>, out UbcStackNode?)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `C8FF1A`, PENDING
  - Falsified if: the slots answered are not the stack's top slots bottom to top, or a take past the bottom answers true
- `Broiler.VM.Ubc.UbcWalk.Push(UbcStackNode?, ImmutableArray<UbcSlotType>, UbcUnit, VmSourcePosition, out UbcStackNode?)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `96C9B4`, PENDING
  - Falsified if: the slots are counted before that pass is charged, a slot is created before its work and bytes are charged, or a push past a declared height builds a stack or reserves its bytes
- `Broiler.VM.Ubc.UbcWalk.Same(UbcStackNode?, UbcStackNode?)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=Critical, Spec=none cited, `0D6F45`, PENDING
  - Falsified if: two stacks differing in any slot's type or in height compare equal
- `Broiler.VM.Ubc.UbcWalk.Target(Raw[], ulong, VmSourcePosition, out int)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `60AF70`, PENDING
  - Falsified if: a target outside the unit or between two boundaries resolves to an instruction, or the search runs before it is charged
- `Broiler.VM.Ubc.UbcWalk.LocalLayout` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `2C752C`, PENDING
  - Falsified if: a local is answered with a type or a plane index other than its signature's or its run's
- `Broiler.VM.Ubc.UbcWalk.LocalLayout.LocalLayout(UbcSignature, UbcUnit)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `8D469A`, PENDING
  - Falsified if: a local is placed at a plane index another local of the same plane already has
- `Broiler.VM.Ubc.UbcWalk.LocalLayout.TryGet(ulong, out UbcSlotType, out int)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `F52618`, PENDING
  - Falsified if: an index at or past the local count answers a type
- `Broiler.VM.Ubc.UbcWalk.Hook(UbcHookAnswer, VmSourcePosition)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=ADR-0013, `44F6D0`, PENDING
  - Falsified if: a refusal of the hook is answered as an admission, or a hook code in the universal range reaches the outcome as the hook's
- `Broiler.VM.Ubc.UbcWalk.HookMeter` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `922DD1`, PENDING
  - Falsified if: a charge of work the hook makes reaches the meter without passing the walk's count of work since the last poll
- `Broiler.VM.Ubc.UbcWalk.HookMeter.TryCharge(VmBudgetDimension, ulong)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `F8C5E1`, PENDING
  - Falsified if: verifier work or fuel the hook charges escapes the walk's count of work since the last poll, its refusal names another dimension, or a refused charge of any dimension leaves the walk able to admit
- `Broiler.VM.Ubc.UbcWalk.Work(ulong, VmBudgetDimension)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=ADR-0007, `392571`, PENDING
  - Falsified if: work since the last poll can exceed the family's uncharged-work bound, or a refused charge is answered as success or as an exhaustion of another dimension
- `Broiler.VM.Ubc.UbcWalk.Reserve(ulong)` in `src/Broiler.VM.Ubc/UbcVerifier.cs` - Security=High, Spec=none cited, `6BCE88`, PENDING
  - Falsified if: an allocation the walk keeps is made before its bytes are charged

## 10. What This Record Does Not Say

It is not an approval of the component, and a full table above would not be one either. It
records which declarations somebody stated a decision about, and against which version of
each. It does not record what they read, how long they spent, or whether they were right.

Broiler.VM has one person in every role: architecture owner, core-contract owner, security
owner and reader are the same individual, so **no second pair of eyes has seen this work.**
That is a property of the project's size rather than a defect in this component, and it is why
the tables above have room for as many aliases as the tree names rather than one signature
line.

A fingerprint is six hex characters of SHA-256 over a declaration's token texts. It answers
whether a unit changed since a decision was recorded against it. It is not a collision-free
identifier across units and it is not a cryptographic commitment, so it detects a change and
does not resist a forger with commit access.

The assessments the decisions are recorded beside are machine-written and unread: an
assessment is a comment, so downgrading one moves no fingerprint anywhere, which exclusions
EX-65 and EX-76 record.

That is not a figure of speech. 6903 of the 7042 assessed units declare
`Origin=AI`, and the records this component implements were drafted the same way. An
adversarial pass over the work confirmed findings and they were corrected, which is a check
on it and not an independent judgement of it. Reading a declaration is the only thing that
makes it read.
