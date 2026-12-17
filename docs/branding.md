# Speed Converter — Switchback identity

The Switchback symbol is built from two separate angular bands that read as an S and suggest conversion in either direction. The identity is intentionally interface-neutral: it works for the existing command-line utility and can be reused for future interfaces without promising features that have not been implemented.

The public-facing name is **Speed Converter**. Use `SpeedConverter` for the existing C# project identifier.

## Logo files

| Use | File |
|---|---|
| GitHub README, light theme | [Light banner](../assets/speed-converter-refined-light.svg) |
| GitHub README, dark theme | [Dark banner](../assets/speed-converter-refined-dark.svg) |
| General-purpose icon | [Icon](../assets/speed-converter-refined-icon.svg) |
| Alternate layouts | [Stacked light](../assets/branding/stacked-light.svg) / [stacked dark](../assets/branding/stacked-dark.svg) |
| Wordmark only | [Light](../assets/branding/wordmark-light.svg) / [dark](../assets/branding/wordmark-dark.svg) |
| Single-colour horizontal | [Ink](../assets/branding/horizontal-ink.svg), [black](../assets/branding/horizontal-black.svg), [white](../assets/branding/horizontal-white.svg), [mint](../assets/branding/horizontal-mint.svg) |
| Standalone symbols | [Ink](../assets/branding/symbol-ink.svg), [black](../assets/branding/symbol-black.svg), [white](../assets/branding/symbol-white.svg), [mint](../assets/branding/symbol-mint.svg), [colour for dark backgrounds](../assets/branding/symbol-colour.svg) |
| App icon | [SVG](../assets/branding/app-icon.svg), [512 px PNG](../assets/branding/app-icon-512.png), [1024 px PNG](../assets/branding/app-icon-1024.png) |
| Browser tab | [Favicon SVG](../assets/branding/favicon.svg), [ICO](../assets/branding/favicon.ico), [16 px](../assets/branding/favicon-16.png), [32 px](../assets/branding/favicon-32.png), [48 px](../assets/branding/favicon-48.png) |

Use SVG as the master for digital artwork. All logo lettering is outlined; no installed font is required to display it. The compact favicon has a simplified central junction for pixel clarity. The logo kit is a set of reusable assets, not a change to the CLI or a deployed API.

## Clear space and sizing

Keep a clear zone around the logo at least the width of one ribbon (about 40 units within the 256-unit standalone symbol). Maintain the proportions of each lockup. At smaller screen sizes, switch to the standalone icon instead of shrinking the entire name.

| Format | Recommended minimum |
|---|---:|
| Horizontal banner | 220 px wide |
| Stacked logo | 180 px wide |
| Standalone symbol | 24 px |
| Favicon, simplified | 16 px |

## Colour

The existing brand colours are retained without gradients.

| Colour | HEX | RGB | Approximate CMYK* |
|---|---|---|---|
| Ink / navy | `#111C25` | 17, 28, 37 | 54, 24, 0, 85 |
| Mint | `#70E1BD` | 112, 225, 189 | 50, 0, 16, 12 |
| Off-white | `#F1F5F4` | 241, 245, 244 | 2, 0, 0, 4 |

*Digital conversions only; print colour and spot/Pantone equivalents need a physical proof. Mint on white is low contrast, so the full-colour mark uses a navy tile. Use the navy or black single-colour mark on light backgrounds and white or mint on dark backgrounds.

## Typography

The outlined wordmark is based on **Space Grotesk**, with custom spacing and chamfered terminals on the capital S and C to echo the symbol. The bold Speed and regular Converter preserve the approved visual hierarchy. Space Grotesk is licensed under the SIL Open Font License 1.1 ([upstream font project](https://github.com/floriankarsten/space-grotesk)); use the supplied outlines rather than retyping the wordmark.

Do not stretch, rotate, recolour individual bands outside the palette, add shadows, outline the mark, or rearrange a lockup. Place the logo on uncluttered backgrounds.

## Verification and future use

The vector artwork was audited for closed filled outlines, flat colours and clean geometry and inspected on light and dark backgrounds. Standalone and simplified marks were rendered at 16, 32 and 48 px. The README lockups retain their existing dimensions and filenames.

Trademark clearance and physical print proofs have not been undertaken. The app and favicon assets are ready for future integration; the repository does not claim an API or web application has been released.

The [web manifest](../assets/branding/site.webmanifest), [Apple touch icon](../assets/branding/apple-touch-icon.png), [192 px icon](../assets/branding/icon-192.png) and [maskable icon](../assets/branding/maskable-icon-512.png) are supplied for future web integration. Update the paths to match the chosen hosting structure.

[View the final identity preview](../assets/branding/switchback-preview.png).
