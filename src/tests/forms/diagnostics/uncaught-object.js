// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
function f(n){ return n ? f(n-1) : (function(){ throw {a:1}; })(); } f(4);
