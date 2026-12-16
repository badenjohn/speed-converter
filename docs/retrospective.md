# Implementation retrospective

## Current implementation

The v0.1.2 implementation uses top-level statements in `Program.cs` to coordinate three dedicated static classes: `Menu`, `InputValidator` and `SpeedConv`. Each successful conversion offers a continuation prompt; Y returns to the menu and N exits. Invalid menu selections return to the menu; option 3 exits the application directly. Conversion arithmetic remains unchanged for ordinary valid inputs.

## What works well

- `int.TryParse` and `float.TryParse` prevent ordinary malformed input from throwing parsing exceptions.
- The factor of eight is correct for equivalent decimal bit and byte rate units.
- Comments explain the intent of each stage and make the control flow easy to follow.
- The code is self-contained, with reusable parsing, pure conversion methods and flatter control flow.

## Known limitations

| Area | Current behavior | Proposed improvement |
| --- | --- | --- |
| Control flow | The menu repeats after invalid input; Y/N controls continuation after valid conversions. End-of-input outside the continuation prompt can cause repeated prompts. | Handle end-of-input throughout. |
| Architecture | Dedicated static classes separate the UI, validation and conversion arithmetic. | Add tests and refine boundaries when the project grows. |
| Precision | `float` has limited precision. | Consider `double` or `decimal` based on required range and precision. |
| Non-finite input | Non-finite inputs are rejected; multiplication may still overflow. | Validate finite results. |
| Formatting | Parsing and formatting follow the current culture; branch messages differ. | Define a consistent input and display policy. |
| Unit scope | Only Mbps and MB/s are supported. | Model data sizes and rates separately; distinguish decimal and binary prefixes. |
| Verification | Cross-platform release smoke tests are configured; no automated unit tests yet. | Add tests for valid, invalid, boundary and round-trip cases. |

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
| abc | — | Invalid menu input; return to menu. |
| 9 | — | Invalid menu option. |
| 3 | — | Exiting program... |

## Suggested development order

1. Finish end-of-input handling, improve precision and reject non-finite results.
2. Add automated unit tests for conversion, validation and boundary cases.
3. Introduce separate models for data size and transfer rate. Use a canonical unit internally (for example, bits and bits per second respectively), and convert using explicit factors. Decimal prefixes use powers of 1000; binary prefixes use powers of 1024.
4. Add more units, then consider download-time estimation (data size divided by transfer rate, with consistent units).
5. Add command-line arguments or a richer interface only if useful.

The goal is incremental development rather than replacing the initial program with a more complex implementation prematurely.
