# RimBridgeServer test results

The isolated game ran RimWorld 1.7.5014 rev1195 with Harmony and RimBridgeServer. The port compiled against RimWorld 1.7.5028.

- `incident-regressions.json` records the three incident fixes and the settings smoke test from the local port before it was imported into the fork.
- `initial-options.json` records individual patch registration, the first nine behavior comparisons and the targeted disturbing-vision retest. Its general fixture sweep includes setup failures and inconclusive trials. The dedicated vision result records the corrected behavior.
- `remaining-options.json` records the other 17 behavior comparisons. The three XML entries record the off, on and off startup sequence for pregnancy thoughts.

The tests use a disposable colony, direct calls to game methods and controlled inputs where needed. In particular, the ritual sorting check exercised candidate order and the rescue check supplied a candidate that would otherwise trigger the vanilla alert. Disabled controls removed the optional patches. The pregnancy XML ran through normal startup in all three configurations.
