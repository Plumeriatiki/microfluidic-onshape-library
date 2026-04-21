# Fabrication Method: Pulled Glass Capillary Fixturing

Status: **Stub — to be populated**

## Overview (placeholder)

This method produces microfluidic devices around pulled glass capillaries — the channel itself is the bore of the capillary, and what we design in Onshape is the holder, alignment fixture, and connection system that positions capillaries in space and seals them to the rest of the fluidic network.

This is fundamentally different from the other methods in the library: with Flexdym or machined slides, the CAD-to-fabrication pipeline produces the channels themselves. With glass capillaries, **the capillary is the channel** and the CAD output is **fixturing**.

## Why this is documented as a stub

The library has not yet been used to produce primitives for this method. The architecture supports it, and we expect to populate this skill when active capillary-fixture design work begins. This is the canonical method for true 3D coaxial geometries (Utada/Weitz devices), where cylindrical channel cross-sections and concentric flow are essential.

## Topics this document will cover when populated

- The fundamental difference from channel-network methods (capillary IS the channel; CAD output is fixturing)
- Standard capillary specifications (1.0 mm OD / 0.58 mm ID borosilicate, 1.5 mm OD variants, theta capillaries, square capillaries)
- Pulled tip dimensions (1 µm – 100 µm, depending on pull program)
- Concentric alignment strategies (precision-bored holders, compliant grippers, epoxy-anchored)
- Sealing approaches (epoxy bonding, O-ring compression, heat-shrink)
- 3D coaxial geometry — the unique strength of capillary methods
- Optical access considerations
- Code patterns: capillary holder block, coaxial alignment fixture, T-junction adapter, capillary cutting jig

## Related literature

- Utada, A. S., et al. (2005). Monodisperse double emulsions generated from a microcapillary device. *Science*, 308, 537–541.
- Shum, H. C., et al. (2008). Multicompartment polymersomes from double emulsions. *Angewandte Chemie*, 120(45), 8975–8978.

## See also

- LLM skill version: [`skills/microfluidic-fab-glass-capillary.md`](../../skills/microfluidic-fab-glass-capillary.md) — also a stub
