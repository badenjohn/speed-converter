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

Speed Converter is a C# console application for converting between common network transfer rate units. The current implementation converts megabits per second (Mbps) to megabytes per second (MB/s), and vice versa.

The project is an evolving foundation for a more general data and transfer rate converter. Support for additional units, improved input handling and a reusable conversion engine is planned.

### Current features

- Bidirectional conversion between Mbps and MB/s.
- Menu-based command-line interface.
- Centralised validation rejects non-numeric, negative and non-finite inputs.
- Returns to the menu after invalid selections.
- User-controlled continuation prompt and a clean console between conversions.
- Dedicated menu, validation and conversion classes.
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

Choose a conversion from the menu, then enter a non-negative numeric value.

```text
=== Speed Converter v0.1.2 ===
------------------------
1. Convert Mbps to MB/s
2. Convert MB/s to Mbps
3. Exit
```

Example session:

```text
Select an option:
1
SELECTED: Convert Mbps to MB/s
Enter your internet speed in Mbps:
100
Internet speed: 100 Mbps
Download speed: 12.5 MB/s

Would you like to perform another conversion? (Y/N)
```

After each successful conversion, enter Y to return to the menu or N to exit. Invalid menu selections and speeds return to the menu. Select option 3 to exit directly. The interactive console clears after the continuation response. Numeric input and output follow the system's culture settings.

### Conversion reference

One byte contains eight bits. Using decimal SI prefixes, converting between megabits and megabytes changes the unit, not the underlying transfer rate.

| From | To | Calculation | Example |
| --- | --- | --- | --- |
| Mbps | MB/s | Divide by 8 | 100 Mbps = 12.5 MB/s |
| MB/s | Mbps | Multiply by 8 | 25 MB/s = 200 Mbps |

These results represent equivalent theoretical rates, not measured download performance. Network and protocol overhead can affect real-world throughput.

## Known limitations

Non-finite speed inputs are rejected, but sufficiently large finite speeds may still overflow during multiplication. End-of-input at the menu or speed prompt may cause repeated prompts; the continuation prompt handles end-of-input as an exit. These issues are planned for a future update.

## Roadmap

- [x] Initial Mbps and MB/s conversion.
- [x] Basic input validation and menu.
- [x] Continuous menu with retry and exit handling.
- [x] Reusable menu display and input parsing functions.
- [x] Switch-based menu selection and guard clauses.
- [x] Separate menu, validation and conversion logic into dedicated classes.
- [x] Centralise input validation and reject non-finite input values.
- [x] Introduce a user-controlled continuation prompt and clear the console between conversions.
- [ ] Handle end-of-input at the menu and speed prompts.
- [ ] Support additional rate units (Kbps, KB/s, Gbps, GB/s and beyond).
- [ ] Support data size conversions (B, KB, MB, GB, TB and binary units such as KiB and MiB).
- [ ] Improve numeric precision and reject non-finite conversion results.
- [ ] Add automated tests for conversion and validation.
- [ ] Explore download-time estimation and command-line arguments.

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
│   ├── SpeedConverter.cs
│   └── SpeedConverter.csproj
├── .gitignore
├── LICENSE
├── README.md
└── VERSION
```

The [implementation retrospective](docs/retrospective.md) records the current design, limitations and suggested next steps.

## Releases

See the [v0.1.2 release notes](docs/releases/v0.1.2.md) for modularisation and usability changes, and the [v0.1.1 release notes](docs/releases/v0.1.1.md) for earlier refactoring.

The Release workflow builds, smoke-tests and packages all four platforms before publishing a GitHub release. Change `VERSION` on `main` to a new semantic version (for example, `0.2.0`), push a `vMAJOR.MINOR.PATCH` tag, or run the Release workflow manually with a new version. The workflow refuses to overwrite an existing release or move an existing tag. The separate Build workflow continues to check pushes and pull requests.

## Licence

Released under the [MIT Licence](LICENSE).
