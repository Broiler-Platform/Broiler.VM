# The System V native floor's run

**Taken 2026-12-27**, by the owner's decision of that day (answer 245a, the shared JavaScript libraries programme's decision 6). It sets
[`test262-wide-native-sysv.floor`](../../../src/tests/conformance/floors/test262-wide-native-sysv.floor) and judges nothing else.

One whole run of the pinned suite in the baseline native form, under `broiler.javascript.wide`, in the convention `x86-64-sysv`: Broiler.VM `de1abf94`, Release, on linux-x64 with 4 processors.

```sh
python3 eng/run-test262.py --suite <the pinned checkout> --form native --jobs 4 --shards 8 --floor <new file> --admit-floor
```

- **Allowances:** 100,000,000 units of fuel and 5,000 ms per variant, as the win64 floor's.
- **The merged report** is [`test262.report.gz`](test262.report.gz), SHA-256 `cd859c9d34f01125a0a593c0ded541866bc965fa431c8754d1f0115a166459f2` before compression. The run may be retained: it is pinned and whole, and its verdicts account for it.
- **Among the failures** are the tests that need proper tail calls, which the native form does not have.
- **The exhaustions depend on the machine**, and the floor does not hold them. A slower machine exhausts more variants, so it can fall below the floor's `passed` row with no change of the engine. A crossing is read against
  its exhaustions first.
