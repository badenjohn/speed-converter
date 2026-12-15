# Implementation retrospective

## Current implementation

The original program is retained in `src/SpeedConverter/Program.cs`. It uses top-level statements, a menu, `TryParse`, a guard clause for invalid menu input, and conditional branches for the two conversions and exit option. The project file wraps this source as a runnable .NET console application.

## What works well

- `int.TryParse` and `float.TryParse` prevent ordinary malformed input from throwing parsing exceptions.
- The factor of eight is correct for equivalent decimal bit and byte rate units.
- Comments explain the intent of each stage and make the control flow easy to follow.
- The code is self-contained and appropriate for a first version of a small utility.

## Known limitations

| Area | Current behavior | Proposed improvement |
| --- | --- | --- |
| Control flow | One operation per run; invalid input ends the program. | Loop over the menu and allow retries, handling end-of-input explicitly. |
| Architecture | Conversion arithmetic and UI are coupled. | Extract pure conversion methods before adding more units. |
| Precision | `float` has limited precision. | Consider `double` or `decimal` based on required range and precision. |
| Non-finite input | Positive infinity may parse successfully and pass the non-negative check; multiplication may overflow. | Validate finite inputs and finite results. |
| Formatting | Parsing and formatting follow the current culture; branch messages differ. | Define a consistent input and display policy. |
| Unit scope | Only Mbps and MB/s are supported. | Model data sizes and rates separately; distinguish decimal and binary prefixes. |
| Verification | No automated unit tests yet. | Add tests for valid, invalid, boundary and round-trip cases. |

## Manual verification checklist

Expected behavior by inspection of the current source; these are not recorded test results. Decimal examples assume an English-language culture with `.` as decimal separator.

| Menu choice | Value | Expected behavior |
| --- | --- | --- |
| 1 | 100 | 12.5 MB/s |
| 2 | 25 | 200 Mbps |
| 1 | 0 | 0 MB/s |
| 2 | 1.5 | 12 Mbps |
| 1 | -10 | Input is invalid |
| 2 | abc | Input is invalid |
| abc | — | Invalid menu input. |
| 9 | — | Invalid menu option. |
| 3 | — | Exiting program... |

## Suggested development order

1. Add a loop and consistent validation without changing the existing arithmetic.
2. Extract the conversion logic into reusable methods and add automated tests.
3. Introduce separate models for data size and transfer rate. Use a canonical unit internally (for example, bits and bits per second respectively), and convert using explicit factors. Decimal prefixes use powers of 1000; binary prefixes use powers of 1024.
4. Add more units, then consider download-time estimation (data size divided by transfer rate, with consistent units).
5. Add command-line arguments or a richer interface only if useful.

The goal is incremental development rather than replacing the initial program with a more complex implementation prematurely.
