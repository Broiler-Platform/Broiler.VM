// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
function* g(){ yield 1; throw new RangeError("late"); } for (var x of g()) console.log(x);
