# Microfluidic Fabrication: Pulled Glass Capillary Fixturing

## When to use this skill

Use this skill alongside `microfluidic-design-onshape-base.md` when designing fixturing or assembly aids for microfluidic devices built around pulled glass capillaries. Load this skill if the user mentions: glass capillary, pulled capillary, Utada, Weitz, co-axial capillary device, capillary microfluidics, or true 3D coaxial geometry.

## Status

**STUB** — to be populated when actual design work begins for this method.

## Fundamental difference from the other methods

The other two methods (Flexdym, machined slides) produce the channels themselves through the CAD-to-fabrication pipeline. With glass capillaries, **the capillary is the channel** — what we design in Onshape is the **holder, alignment fixture, and connection system** that positions capillaries in space and seals them to the rest of the fluidic network.

This means the primitives in this skill have a fundamentally different output: **assemblies and fixtures**, not channel networks.

## Workflow placeholder

1. Pull glass capillaries to target ID/OD using a pipette puller (Sutter P-1000 or similar)
2. Optionally polish or score capillary tips
3. Insert capillaries into a CAD-designed holder/fixture (printed in resin or machined)
4. Seal capillary-to-fixture interface with epoxy or O-rings
5. Connect external fluidics to the fixture

## Key differences from the other workflows

Topics to cover when populating:

- **Standard capillary specifications** that designs reference: 1.0 mm OD / 0.58 mm ID (standard borosilicate), 1.5 mm OD variants, theta capillaries (dual-bore), square capillaries
- **Pulled tip dimensions**: tip ID can range from 1 µm – 100 µm depending on pull program; user-specifiable
- **Concentric alignment**: the canonical Utada/Weitz device requires inner and outer capillaries to be concentric to within microns. This is HARD geometry to achieve and the holder design dominates success
- **Fixturing strategies**: precision-bored holders vs. compliant grippers vs. epoxy-anchored
- **Sealing**: epoxy bonding (permanent), O-ring compression (reusable), heat-shrink (semi-permanent)
- **3D coaxial geometry**: this is the unique strength of capillary methods — true cylindrical channels, true concentric flow, possible only with this method
- **Optical access**: glass is intrinsically transparent and chemically robust; great for high-NA microscopy, harsh chemistry

## Code patterns to develop

When we do this work, primitives might include:

- **Capillary holder block**: precision through-holes for capillary OD with tolerance compensation, port pads on the back face for external tubing
- **Coaxial alignment fixture**: nested cylindrical features for inner capillary inside outer capillary, with adjustment mechanism
- **T-junction adapter**: fixture combining two perpendicular capillaries with a sealed junction
- **Capillary cutting/scoring jig**: mechanical aid for reproducibly cutting capillaries to length

These primitives have very different parameter sets than channel-network primitives. Expect parameters like:
- Capillary OD (input), capillary OD tolerance
- Hole bore method (drilled vs. printed-and-reamed)
- Wall thickness around capillaries
- Sealing approach
- Optical access requirements

## Items to research before populating

- User's pulled capillary specifications (which puller, which programs, which target ID/ODs)
- Standard external tubing they connect to
- Whether they need reusable fixtures (favor compression sealing) or single-use (favor epoxy)
- Whether they're building toward published Utada/Weitz architectures or developing new geometries

## When to load this skill

Once populated, load whenever the user wants to design devices using pulled capillaries. This is most relevant for true co-axial flow geometries, double emulsions, single-cell encapsulation work, or any application where cylindrical channel cross-sections are essential.

## Cross-reference

The base skill applies (FeatureScript syntax, Onshape conventions). The Flexdym skill does NOT apply (different fabrication paradigm). The machined slides skill partially applies (similar precision-machining mindset) but the geometry output is fundamentally different.
