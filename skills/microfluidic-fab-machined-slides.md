# Microfluidic Fabrication: CNC-Machined Glass and Aluminum Slides

## When to use this skill

Use this skill alongside `microfluidic-design-onshape-base.md` when designing microfluidic chips intended for direct machining into glass or aluminum slides. Load this skill if the user mentions: machined glass, machined aluminum, CNC microfluidic, ultrasonic glass machining, end mill microfluidic, or robust reusable chips.

## Status

**STUB** — to be populated when actual design work begins for this method.

## Workflow placeholder

1. Design channel network as a **cut into** the slide (negative geometry, opposite of embossing molds)
2. CNC machine the slide to depth
3. Bond a cover plate or use compression-sealing in a holder
4. Connect fluidics via threaded ports or compression fittings

## Key differences from the Flexdym workflow

This will be the substantive content of the skill. Topics to cover when populating:

- **Negative vs. positive geometry**: channels are CUT INTO the substrate, not raised features. The custom feature should produce a slide with cut channels, not a mold with raised features.
- **Larger minimum feature sizes**: tool diameter sets the minimum channel width (typically 250 µm – 1 mm depending on tool selection).
- **Tool radius constraints**: every internal corner must have a fillet ≥ tool radius. This is a hard fabrication constraint, not a design preference.
- **Different draft handling**: depending on machining strategy, may not need draft at all, or may need walls perpendicular to the bottom surface.
- **Materials**: glass (borosilicate, fused silica, soda-lime) vs. aluminum (6061, 7075). Different chemical compatibilities, different machining strategies.
- **Sealing**: cover plate bonding (anodic bonding for glass, threaded compression for aluminum, gasket seals for both).
- **Port handling**: threaded ports, compression fittings, no punching.
- **Surface finish**: ultrasonic vs. end mill machining gives very different roughness; matters for optical access and flow physics.

## Code patterns to develop

When we do this work:

- A primitive should produce a slide with cut channels, with a corresponding cover plate option
- Tool radius needs to be a parameter that auto-fillets all internal corners
- Channel cross-section should be configurable (square vs. semi-circular bottom for end mill vs. ball end mill)
- Port locations should be marked on the cover plate, not the channel substrate

## Items to research before populating

- User's specific machining capability (which CNC, which tools, which materials)
- Standard slide sizes they want to design for
- Bonding/sealing strategy preferences
- Standard port fittings

## When to load this skill

Once the skill is populated, load it whenever the user wants chips designed for machining rather than embossing. The base skill plus this skill should give Claude enough context to produce working primitives for this method.
