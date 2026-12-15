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
</p>

<p align="center">
  <a href="#overview">Overview</a> ·
  <a href="#getting-started">Getting started</a> ·
  <a href="#usage">Usage</a> ·
  <a href="#roadmap">Roadmap</a>
</p>

---

## Overview

Speed Converter is a C# console application for converting between common network transfer rate units. The initial implementation converts megabits per second (Mbps) to megabytes per second (MB/s), and vice versa.

The project is an evolving foundation for a more general data and transfer rate converter. Support for additional units, improved input handling and a reusable conversion engine is planned.

### Current features

- Bidirectional conversion between Mbps and MB/s.
- Menu-based command-line interface.
- Basic validation for non-numeric and negative inputs.
- No third-party runtime dependencies.

## Getting started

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
=== Speed Converter ===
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
Input is valid

Internet speed: 100 Mbps
Download speed: 12.5 MB/s
```

The current application performs one conversion per run and then exits. To convert another value, run the application again. Numeric input and output follow the system's culture settings.

### Conversion reference

One byte contains eight bits. Using decimal SI prefixes, converting between megabits and megabytes changes the unit, not the underlying transfer rate.

| From | To | Calculation | Example |
| --- | --- | --- | --- |
| Mbps | MB/s | Divide by 8 | 100 Mbps = 12.5 MB/s |
| MB/s | Mbps | Multiply by 8 | 25 MB/s = 200 Mbps |

These results represent equivalent theoretical rates, not measured download performance. Network and protocol overhead can affect real-world throughput.

## Roadmap

- [x] Initial Mbps and MB/s conversion.
- [x] Basic input validation and menu.
- [ ] Continuous menu with retry and exit handling.
- [ ] Separate conversion logic from console input/output.
- [ ] Support additional rate units (Kbps, KB/s, Gbps, GB/s and beyond).
- [ ] Support data size conversions (B, KB, MB, GB, TB and binary units such as KiB and MiB).
- [ ] Improve numeric precision and reject non-finite values.
- [ ] Add automated tests for conversion and validation.
- [ ] Explore download-time estimation and command-line arguments.

## Project structure

```text
speed-converter/
├── .github/workflows/build.yml
├── assets/
├── docs/
│   └── retrospective.md
├── src/SpeedConverter/
│   ├── Program.cs
│   └── SpeedConverter.csproj
├── .gitignore
├── LICENSE
└── README.md
```

The [implementation retrospective](docs/retrospective.md) records the current design, limitations and suggested next steps.

## Licence

Released under the [MIT Licence](LICENSE).
