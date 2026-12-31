# Testing report

## Executed

- Baseline MSBuild Debug and Release builds succeeded with the local .NET Framework 4.7.2 toolchain.
- After the inventory model extraction, a Debug build succeeded.
- After the grid refactor, a Release build succeeded.
- tests/RunStockItemTests.ps1 compiled and ran six stock status cases covering unknown, zero, low, boundary and in-stock quantities.
- Read-only SQL metadata and aggregate queries completed against the local SQL Express database. No application records were changed.
- The duplicate cart event binding was confirmed by inspecting the form and designer before removing the code-side binding.

## Not executed

No authentication tests, interactive end-to-end order or payment tests, printer tests, migration rehearsal, or full UI navigation and DPI tests were performed. The proposed SQL script has not been executed. Builds do not establish runtime correctness.

## Reproduce

Run `MSBuild PMS.sln /t:Build /p:Configuration=Debug` and repeat with Release. Run `./tests/RunStockItemTests.ps1` from PowerShell on Windows with the .NET Framework compiler installed. The tests do not connect to SQL Server.

The department form affected-row checks were compiled in the final Release build. No department records were changed during testing. Final Debug and Release builds were rerun after the refactor.

## Offer extension

The catalog offers migration ran twice on the local database. It produced 103 presentation rows and 30 active offers, with zero missing product references. The second run inserted no presentation rows. Eleven stock and offer pricing unit cases passed. Final Debug and Release builds succeeded. Interactive checkout and offer editing were not tested against live records.
