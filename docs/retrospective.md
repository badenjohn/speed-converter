# Implementation retrospective

The original assessment below describes v0.1.3. See the v0.2.0 update at the end for changes to the implementation and known limitations.

## Current implementation

The v0.1.3 implementation retains the separation of concerns established in v0.1.2. `Program.cs` coordinates `Menu`, `InputValidator`, and `SpeedConv`; `SpeedUnit.cs` defines the six available units. The user's source unit, speed and target unit are passed to a single conversion method. The main menu has two choices (convert and exit), and successful conversions retain the Y/N continuation prompt.

## What works well

- Enums provide meaningful names for supported units and menu choices.
- A private helper maps each speed unit to a common base factor in bits per second. The conversion uses `speed * (sourceFactor / targetFactor)`, rather than a method per pair.
- The engine supports 36 source/target combinations with only six factors.
- `double.TryParse`, `double.IsFinite` and `Enum.IsDefined` reject invalid user input; the program also rejects non-finite results.
- The menu obtains units from the enum; `GetUnitLabel()` provides readable abbreviations shared by the options and the result display.
- The release workflow exercises all source/target combinations and representative invalid inputs, rather than relying solely on manual checks.

## Known limitations

| Area | Current behavior | Proposed improvement |
| --- | --- | --- |
| Control flow | End-of-input outside the continuation prompt can cause repeated prompts. | Handle end-of-input explicitly throughout. |
| Precision | Double precision is not exact; sufficiently small results can underflow. | Add boundary and round-trip unit tests; assess decimal or range requirements. |
| Formatting | Results use up to 12 significant digits; parsing and output follow the current culture. | Keep the display policy documented and test locale and boundary cases. |
| Unit scope | Six decimal transfer rate units are supported. | Model data sizes separately; distinguish decimal and binary prefixes. |
| Verification | Cross-platform smoke tests cover all pairs and representative invalid values. Dedicated unit tests are not yet implemented. | Add conversion, validation and boundary unit tests. |

## Manual verification checklist

Expected behavior by inspection of the source (not recorded test results). Decimal examples assume a culture using `.` as the decimal separator.

| Source | Speed | Target | Expected result |
| --- | ---: | --- | --- |
| Gbps | 1 | MB/s | 125 MB/s |
| Mbps | 100 | MB/s | 12.5 MB/s |
| MB/s | 25 | Mbps | 200 Mbps |
| Kbps | 1 | MB/s | 0.000125 MB/s |
| KB/s | 1 | Kbps | 8 Kbps |
| Mbps | 0 | GB/s | 0 GB/s |
| Gbps | 1 | Gbps | 1 Gbps |
| Mbps | -1 | — | Invalid speed |
| GB/s | 1e308 | Kbps | Invalid conversion result |

Also verify invalid source and target choices, incorrect Y/N responses, direct exit (option 2), and returning to the menu after successful conversion.

## Suggested development order

1. Finish end-of-input handling and add automated unit tests for conversion, validation and boundary cases.
2. Model data size and transfer rate separately; distinguish decimal and binary units.
3. Add data-size conversions and then consider download-time estimation (size divided by rate in consistent units).
4. Explore command-line arguments or a richer interface only if useful.

The goal is incremental development rather than replacing a small working program with unnecessary complexity.

## v0.2.0 update

End-of-input handling was fixed in v0.1.4. The new menu supports three operations: speed conversion, download-time estimation and data-size conversion; option 4 exits.

Data sizes use a separate enum and a byte-based factor table. Transfer rates retain the bit-per-second factors. The download-time estimator uses both tables to calculate a theoretical duration without duplicating factors. The console validates finite non-negative sizes and strictly positive rates, and rejects durations outside the supported `TimeSpan` range.

The automated unit tests cover all 36 speed pairs, all 25 data-size pairs, representative download times and input validation. Console smoke tests exercise both new operations, invalid inputs and end-of-input at every prompt.

Next steps: binary units, additional boundary and locale tests, and command-line arguments if useful. The API remains a future option.
