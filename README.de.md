<p align="right">
  <a href="./README.md">🇺🇸 English</a> · <strong>🇩🇪 Deutsch</strong>
</p>

# VrelonSlides (`v1.0.0`) — Offizielles Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/de/vrelonslides/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/de/vrelonslides/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/vrelonslides-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Rust Präsentations-, Deck-Merge- & barrierefreies PDF/UA-1 SDK (PPTX, ODP 1.4)**
>
> 🌐 **Produktseite (DE):** https://renderlabels.com/de/vrelonslides/ · 📖 **Handbuch:** https://renderlabels.com/vrelonslides/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/vrelonslides/#playground

![VrelonSlides Preview](./samples/previews/preview.svg)

## Überblick & Kernfunktionen

- Pure-Rust PPTX, ODP, and legacy .ppt (import-only) processing and deck automation
- 2D slide layout engine exporting PDF/UA-1 Slides, Notes, 4-up Handouts, and PDF/A-3b
- Zero PowerPoint/LibreOffice runtime dependency; runs natively and in WebAssembly

- **Unterstützte Plattformen:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32`
- **Sprach-Bindings:** `C, C++, C#/.NET, Go, Python, Node.js/WASM, PHP, Java, Rust`
- **Offline-Lizenzierung:** RFC 8032 Ed25519 (`VRELONSLIDES1.0-1....`) — kein Phone-Home, keine Telemetrie, 100 % Air-Gap-fähig.

## Branchen- & Einsatzszenarien

| Branche / Anwendungsfall | Typischer Produktions-Workflow |
|---|---|
| **Vorstands- & Management-Decks** | Automatisierte Quartals-PPTX/ODP direkt aus ERP-/BI-Daten |
| **Barrierefreie Handouts** | veraPDF-geprüfte PDF/UA-1 Folien, Notizen & 4-Folien-Handouts |
| **Sales-Deck-Zusammenführung** | Programmatisches Multi-Deck-Merge ohne PowerPoint- oder LibreOffice-Server |
| **Air-Gap-Folienrendering** | Deterministische SVG/PNG-Thumbnails & Offline-WASM-Vorschau |

## 60-Sekunden-Schnellstart

```bash
# 1. Showcase-Repository klonen
git clone https://github.com/renderlabels/vrelonslides-showcase.git
cd vrelonslides-showcase

# 2. Offizielles Multi-Architektur-SDK von renderlabels.com laden
#    https://renderlabels.com/vrelonslides/vrelonslides-sdk-1.0.0.zip

# 3. Python-Schnellstart ausführen
python examples/python/quickstart.py

# 4. Branchen-Szenario ausführen
python examples/scenarios/enterprise_scenario.py
```

## Integrationsarchitektur

```mermaid
flowchart LR
  In["Synthetischer Input<br/>samples/inputs/board_deck.json"] --> App["Host-App<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stabile C-ABI / WASM-ABI<br/>VrelonSlides v1.0.0"]
  ABI --> Out["Deterministischer Output<br/>SVG / PDF / JSON / Validierung"]
```

Siehe [docs/ARCHITECTURE.de.md](./docs/ARCHITECTURE.de.md) für Details.

## Verifizierte Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Schnittstelle | p50 | p95 | Durchsatz |
|---|---|---:|---:|---:|
| 11 pure-Rust crates, 60-slide PDF/UA-1 & PDF/A-3b export | `vrelonslides_ffi / WASM` | — | — | **verified** |

## Standards, Konformität & Transparente Grenzen

| Standard / Spezifikation | Status |
|---|---|
| `OOXML PresentationML (.pptx)` | Implemented / Profile Verified |
| `OpenDocument Presentation (.odp)` | Implemented / Profile Verified |
| `ISO 14289-1 (PDF/UA-1)` | Implemented / Profile Verified |
| `ISO 19005-3 (PDF/A-3b)` | Implemented / Profile Verified |
| `BSI TR-03183-2 CycloneDX 1.6 / SPDX 3.0.1` | Implemented / Profile Verified |

**Transparente Leistungsgrenzen:**
- Legacy MS-PPT (.ppt) is import-only (slide text, outline, speaker notes; export fails closed).
- Slide transitions/animations are preserved in the model and rendered statically.
- VBA macros and ppaction://program/macro/ole are never executed.
- No macOS .dylib binary shipped.

## Lizenzierung, 14-Tage-Testkey & Offizielle Links

- **Showcase-Code in diesem Repo:** MIT-Lizenz ([LICENSE](./LICENSE))
- **Kommerzielle SDK-Binärdateien & 14-Tage-Testkey:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/vrelonslides-1.0.0.cdx.json
- **Umbrella Suite Hub (alle 12 SDKs):** https://github.com/renderlabels/renderlabels-suite-showcase
