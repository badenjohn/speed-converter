<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/speed-converter-refined-dark.svg">
    <source media="(prefers-color-scheme: light)" srcset="assets/speed-converter-refined-light.svg">
    <img src="assets/speed-converter-refined-light.svg" alt="Speed Converter" width="440">
  </picture>
</p>

<p align="center">A lightweight command-line utility for data and transfer rate conversions.</p>

<p align="center">
  <img src="assets/badge-csharp.svg" alt="Language: C#">
  <img src="assets/badge-dotnet.svg" alt="Framework: .NET 10">
  <a href="https://github.com/badenjohn/speed-converter/releases/latest"><img src="https://img.shields.io/github/v/release/badenjohn/speed-converter?label=Download&style=flat-square&color=2bbc8a" alt="Download latest release"></a>
</p>

<p align="center">
  <a href="#overview">Overview</a> ·
  <a href="#getting-started">Getting started</a> ·
  <a href="#usage">Usage</a> ·
  <a href="#roadmap">Roadmap</a>
</p>

---

## Overview

Speed Converter is a C# console application for converting between common network transfer rate units. The current implementation supports six decimal network transfer rate units: Kbps, Mbps, Gbps, KB/s, MB/s and GB/s. Convert between any source and target unit.

Convert decimal data sizes between B, KB, MB, GB and TB, or estimate how long a file will take to download at a given transfer rate.

### Current features

- Six supported rate units and all 36 source/target combinations.
- Five decimal data-size units and all 25 source/target combinations.
- Download-time estimates for any supported file-size and transfer-rate unit.
- A reusable, enum-driven conversion engine using bits per second as the common reference.
- Double-precision arithmetic with finite-result validation.
- Readable unit abbreviations and formatted conversion results.
- Menu-based command-line interface.
- Centralised validation rejects non-numeric, negative and non-finite inputs.
- Validates source and target unit choices and returns to the menu after invalid selections.
- User-controlled continuation prompt and a clean console between conversions.
- Dedicated menu, validation and conversion classes.
- Clean exit on end-of-input at every prompt.
- No third-party runtime dependencies.

## Getting started

### Download a build

Download the appropriate archive from the [latest release](https://github.com/badenjohn/speed-converter/releases/latest) and extract it. The builds are self-contained; a separate .NET installation is not required on supported systems.

| Platform | Archive |
| --- | --- |
| Windows (x64) | `SpeedConverter-win-x64.zip` |
| Linux (x64) | `SpeedConverter-linux-x64.tar.gz` |
| macOS (Apple Silicon) | `SpeedConverter-osx-arm64.tar.gz` |
| macOS (Intel) | `SpeedConverter-osx-x64.tar.gz` |

On Windows, run `SpeedConverter.exe` from PowerShell or Command Prompt. On Linux and macOS, open a terminal in the extracted directory and run `./SpeedConverter`. Linux requires the native system dependencies supported by .NET 10. Builds are not distributed with an installer or Developer ID/Authenticode signing certificate; your operating system may display a security warning.

Each release includes `SHA256SUMS.txt` to verify the downloaded archives. On Linux, use `sha256sum -c SHA256SUMS.txt` (with all four archives present); on macOS use `shasum -a 256 -c SHA256SUMS.txt`. On Windows, use `Get-FileHash .\\SpeedConverter-win-x64.zip -Algorithm SHA256` and compare with the matching entry.

### Build from source

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). From the root of the repository, run:

```sh
dotnet run --project src/SpeedConverter/SpeedConverter.csproj
```

To build without running:

```sh
dotnet build src/SpeedConverter/SpeedConverter.csproj --configuration Release
```

## Usage

```text
=== Speed Converter v0.2.0 ===
1. Convert a speed
2. Estimate download time
3. Convert a data size
4. Exit
```

### Convert a speed

Choose option 1, select a source unit, enter a finite non-negative speed, then select a target unit.

Available source and target units:

| Option | Unit | Equivalent bits per second |
| --- | --- | ---: |
| 1 | Kbps | 1,000 |
| 2 | Mbps | 1,000,000 |
| 3 | Gbps | 1,000,000,000 |
| 4 | KB/s | 8,000 |
| 5 | MB/s | 8,000,000 |
| 6 | GB/s | 8,000,000,000 |

Example session: select option 1, source unit 3 (Gbps), enter 1, then select target unit 5 (MB/s).

```text
=== Conversion Result ===
-------------------------
Original speed:  1 Gbps
Converted speed: 125 MB/s
-------------------------

Would you like to perform another conversion? (Y/N)
```

### Estimate download time

Choose option 2, select a file-size unit, enter the file size, select the transfer-rate unit and enter the transfer rate. The file size can be zero; the rate must be finite and greater than zero.

For example, a 10 GB file at 100 Mbps:

```text
=== Download Time Estimate ===
-------------------------
File size: 10 GB
Transfer rate: 100 Mbps
Estimated download time: 13m 20s
Assumes a constant transfer rate without overhead.
-------------------------
```

The calculation divides file size in bits by the transfer rate in bits per second. The estimate displays whole days, hours, minutes and seconds, or "Less than 1 second" for a positive file size with a subsecond duration.

### Convert a data size

Choose option 3, select a source unit, enter a finite non-negative size, then select a target unit.

| Option | Unit | Equivalent bytes |
| --- | --- | ---: |
| 1 | B | 1 |
| 2 | KB | 1,000 |
| 3 | MB | 1,000,000 |
| 4 | GB | 1,000,000,000 |
| 5 | TB | 1,000,000,000,000 |

For example, 2.5 GB = 2,500 MB. These are decimal units, not binary units.

After each successful calculation, enter Y to return to the menu or N to exit. Invalid input returns to the main menu. Select option 4 to exit directly. End-of-input exits cleanly at every prompt. The interactive console clears after the continuation response. Numeric input and output follow the system's culture settings; conversion results display up to 12 significant digits.

### Conversion reference

One byte contains eight bits. Decimal SI prefixes use powers of 1000. Each unit has a conversion factor in bits per second; the engine calculates `speed * (sourceFactor / targetFactor)` using double-precision arithmetic.

| From | To | Example |
| --- | --- | --- |
| Mbps | MB/s | 100 Mbps = 12.5 MB/s |
| MB/s | Mbps | 25 MB/s = 200 Mbps |
| Gbps | MB/s | 1 Gbps = 125 MB/s |
| KB/s | Kbps | 1 KB/s = 8 Kbps |
| Kbps | MB/s | 1 Kbps = 0.000125 MB/s |

These are equivalent theoretical rates, not measured download performance. Network and protocol overhead can affect real-world throughput.

## Known limitations

Non-finite inputs and conversion results (including overflow) are rejected. Double precision still has finite range and very small results can underflow to zero. Estimates outside the range of `TimeSpan` are rejected. Download times assume a constant transfer rate without overhead and are shown to whole seconds. Only decimal units are supported; binary units are planned.

## Roadmap

- [x] Initial Mbps and MB/s conversion.
- [x] Basic input validation and menu.
- [x] Continuous menu with retry and exit handling.
- [x] Reusable menu display and input parsing functions.
- [x] Switch-based menu selection and guard clauses.
- [x] Separate menu, validation and conversion logic into dedicated classes.
- [x] Centralise input validation and reject non-finite input values.
- [x] Introduce a user-controlled continuation prompt and clear the console between conversions.
- [x] Introduce enums for menu options and supported rate units.
- [x] Build a reusable factor-based conversion engine.
- [x] Support Kbps, Mbps, Gbps, KB/s, MB/s and GB/s.
- [x] Improve numeric precision and reject non-finite conversion results.
- [x] Standardise unit labels and format output.
- [x] Handle end-of-input at the menu, unit and speed prompts.
- [ ] Support further rate units if needed.
- [x] Support decimal data-size conversions (B, KB, MB, GB and TB).
- [x] Estimate download time from file size and transfer rate.
- [ ] Support binary data-size units such as KiB and MiB.
- [x] Exercise all rate and data-size pairs, download estimates, invalid inputs and end-of-input in cross-platform smoke tests.
- [x] Add dedicated automated unit tests for conversion, validation and download-time estimation.
- [ ] Explore command-line arguments.

## Tests

Run the automated unit tests with the .NET 10 SDK:

```sh
dotnet test tests/SpeedConverter.Tests/SpeedConverter.Tests.csproj --configuration Release
```

The Build workflow runs the unit tests and console smoke tests. The Release workflow also smoke-tests each published executable on Windows, Linux and macOS.

## Project structure

```text
speed-converter/
├── .github/workflows/
│   ├── build.yml
│   └── release.yml
├── assets/
├── docs/
│   └── retrospective.md
├── src/SpeedConverter/
│   ├── Program.cs
│   ├── Menu.cs
│   ├── InputValidator.cs
│   ├── EndOfInputException.cs
│   ├── SpeedConverter.cs
│   ├── SpeedUnit.cs
│   ├── DataSizeConverter.cs
│   ├── DataSizeUnit.cs
│   ├── DownloadTimeEstimator.cs
│   └── SpeedConverter.csproj
├── tests/
│   ├── SpeedConverter.Tests/
│   └── smoke-test.sh
├── .gitignore
├── LICENSE
├── README.md
└── VERSION
```

The [implementation retrospective](docs/retrospective.md) records the current design, limitations and suggested next steps.

## Releases

See the [v0.2.0 release notes](docs/releases/v0.2.0.md) for data-size conversions and download-time estimation. Earlier releases include the [v0.1.3 release notes](docs/releases/v0.1.3.md) for the generic conversion engine and formatting improvements, the [v0.1.2 release notes](docs/releases/v0.1.2.md) for modularisation and usability changes, and the [v0.1.1 release notes](docs/releases/v0.1.1.md) for earlier refactoring.

The Release workflow builds, smoke-tests and packages all four platforms before publishing a GitHub release. Change `VERSION` on `main` to a new semantic version (for example, `0.2.0`), push a `vMAJOR.MINOR.PATCH` tag, or run the Release workflow manually with a new version. The workflow refuses to overwrite an existing release or move an existing tag. The separate Build workflow continues to check pushes and pull requests.

## Licence

Released under the [MIT Licence](LICENSE).
