# Fabrication Method: CNC-Machined Glass and Aluminum Slides

Status: **Stub — to be populated**

## Overview (placeholder)

This method produces robust, reusable microfluidic chips by directly machining channels into glass or aluminum slides. Channels are cut features (negative geometry), opposite of the embossing methods in this library. The chip is sealed by bonding a cover plate or by compression in a holder.

## Why this is documented as a stub

The library has not yet been used to produce primitives for this method. The architecture of the library supports it, and we expect to populate this skill when active machined-slide design work begins. Contributors who use machined-slide fabrication and want to add primitives are warmly invited — see [`CONTRIBUTING.md`](../../CONTRIBUTING.md).

## Topics this document will cover when populated

- The fundamental difference: cut channels vs. raised features (different from embossing methods)
- Tool radius constraints — every internal corner needs a fillet ≥ tool radius
- Material choices: glass (borosilicate, fused silica, soda-lime) vs. aluminum (6061, 7075)
- Machining strategies: end mill vs. ultrasonic vs. laser
- Sealing strategies: cover plate bonding (anodic for glass, threaded for aluminum), gasket seals
- Port handling: threaded ports, compression fittings — no punching
- Surface finish considerations for optical access
- Minimum reliable feature sizes (typically 250 µm – 1 mm depending on tool selection)

## See also

- LLM skill version: [`skills/microfluidic-fab-machined-slides.md`](../../skills/microfluidic-fab-machined-slides.md) — also a stub
