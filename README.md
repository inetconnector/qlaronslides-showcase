<p align="right">
  <strong>🇺🇸 English</strong> · <a href="./README.de.md">🇩🇪 Deutsch</a>
</p>

# VrelonSlides (`v1.0.0`) — Official Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/vrelonslides/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/vrelonslides/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/vrelonslides-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Rust Presentation, Deck-Merge & Accessible PDF/UA-1 SDK (PPTX, ODP 1.4, PPT Import)**
>
> 🌐 **Product Page:** https://renderlabels.com/vrelonslides/ · 📖 **Manual:** https://renderlabels.com/vrelonslides/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/vrelonslides/#playground

![VrelonSlides Preview](./samples/previews/preview.svg)

## Overview & Core Capabilities

- Pure-Rust PPTX, ODP, and legacy .ppt (import-only) processing and deck automation
- 2D slide layout engine exporting PDF/UA-1 Slides, Notes, 4-up Handouts, and PDF/A-3b
- Zero PowerPoint/LibreOffice runtime dependency; runs natively and in WebAssembly

- **Supported Platforms:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32`
- **Language Bindings:** `C, C++, C#/.NET, Go, Python, Node.js/WASM, PHP, Java, Rust`
- **Offline Licensing:** RFC 8032 Ed25519 (`VRELONSLIDES1.0-1....`) — zero phone-home, zero telemetry, 100% air-gap ready.

## Industry Use Cases & Enterprise Scenarios

| Industry / Use Case | Typical Production Workflow |
|---|---|
| **Executive Board Decks** | Automated quarterly PPTX/ODP generation from live ERP/BI datasets |
| **Accessible Handouts** | veraPDF-verified PDF/UA-1 Slides, Speaker Notes & 4-Up Handout exports |
| **Sales Pitch Assembly** | Programmatic multi-deck merge without PowerPoint or LibreOffice processes |
| **Air-Gapped Slide Rendering** | Deterministic SVG/PNG thumbnails & offline WASM slide previews |

## 60-Second Quickstart

```bash
# 1. Clone this showcase repository
git clone https://github.com/renderlabels/vrelonslides-showcase.git
cd vrelonslides-showcase

# 2. Download the official multi-architecture SDK archive from renderlabels.com
#    https://renderlabels.com/vrelonslides/vrelonslides-sdk-1.0.0.zip

# 3. Run the Python quickstart
python examples/python/quickstart.py

# 4. Run the enterprise scenario demo
python examples/scenarios/enterprise_scenario.py
```

## Integration Architecture

```mermaid
flowchart LR
  In["Synthetic Input<br/>samples/inputs/board_deck.json"] --> App["Host Application<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stable C-ABI / WASM-ABI<br/>VrelonSlides v1.0.0"]
  ABI --> Out["Deterministic Output<br/>SVG / PDF / JSON / Validation"]
```

See [docs/ARCHITECTURE.md](./docs/ARCHITECTURE.md) for integration details.

## Verified Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Interface | p50 | p95 | Throughput |
|---|---|---:|---:|---:|
| 11 pure-Rust crates, 60-slide PDF/UA-1 & PDF/A-3b export | `vrelonslides_ffi / WASM` | — | — | **verified** |

## Standards, Conformance & Scope Boundaries

| Standard / Specification | Status |
|---|---|
| `OOXML PresentationML (.pptx)` | Implemented / Profile Verified |
| `OpenDocument Presentation (.odp)` | Implemented / Profile Verified |
| `ISO 14289-1 (PDF/UA-1)` | Implemented / Profile Verified |
| `ISO 19005-3 (PDF/A-3b)` | Implemented / Profile Verified |
| `BSI TR-03183-2 CycloneDX 1.6 / SPDX 3.0.1` | Implemented / Profile Verified |

**Transparent Scope Boundaries:**
- Legacy MS-PPT (.ppt) is import-only (slide text, outline, speaker notes; export fails closed).
- Slide transitions/animations are preserved in the model and rendered statically.
- VBA macros and ppaction://program/macro/ole are never executed.
- No macOS .dylib binary shipped.

## Licensing, 14-Day Trial Key & Official Links

- **Showcase Demo Code in this Repo:** MIT License ([LICENSE](./LICENSE))
- **Commercial SDK Binaries & 14-Day Trial Key:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/vrelonslides-1.0.0.cdx.json
- **Umbrella Suite Hub (All 12 SDKs):** https://github.com/renderlabels/renderlabels-suite-showcase
