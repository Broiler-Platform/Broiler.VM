// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0

using Broiler.VM.Abstractions;
using Broiler.VM.Emitter.Bytecode;
using Broiler.VM.Profile.JavaScript;

namespace Broiler.VM.Composition.JavaScript.ExecutionOnly;

/// <summary>The part of the hosts that links the bytecode emitter: this root's alone, and not the Android head's.</summary>
internal static partial class Hosts
{
    static partial void Compose(ref VmProfileDescriptor? descriptor) =>
        descriptor = JavaScriptProfile.DescriptorOverUniversalBytecode(UbcBytecodeEmitter.Form);
}
