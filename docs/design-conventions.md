# Design Conventions

These conventions apply across all primitives in the library. Following them ensures primitives compose cleanly and behave predictably.

## Coordinate system and orientation

- **Flow direction is +X** for primitives with a clear primary flow axis.
- **Perpendicular inlets** come from +Y and -Y (typically symmetric pairs).
- **Sketch plane normal is the extrusion direction (+Z)** — channels extrude UP from the substrate as raised features.
- **Origin is at the geometric center** of the primary feature (e.g., orifice for a flow-focusing device, taper start for a hyperbolic device — primitive-specific, but documented in each primitive's header).

This convention means that placing two primitives at known offsets in a chip layout is straightforward: each primitive's natural origin is the obvious anchor point.

## Units

- Internal computations use **meters** (FeatureScript's base length unit) throughout.
- Bounds specs typically expose **µm** and **mm** as display units in the dialog.
- Channel-scale dimensions (widths, heights) default to micrometers; chip-scale dimensions (substrate, inlet lengths) default to millimeters.
- A `const um = 1e-6 * meter;` helper at the top of each file aids readability.

## Geometry conventions for embossing/casting molds

Primitives targeting embossing or casting fabrication methods (Flexdym, PDMS, epoxy) produce **molds with raised channel features**. The channel network you see in plan view is the *footprint* that gets extruded upward — what was raised on the mold becomes the channel (negative space) in the final chip.

- **Draft angle** is applied to all channel side walls. Default 5° per side.
- **Substrate** is a flat block underneath the raised channels. Auto-sized to encompass all features with margin (default 3mm).
- **Port pads** are circular widened areas at channel termini, sized for post-fabrication punching.

Primitives targeting subtractive fabrication methods (CNC machining) instead produce **substrates with cut channels**. Different conventions apply — see [`fabrication-methods/machined-slides.md`](fabrication-methods/machined-slides.md) when populated.

## Parameter dialog organization

Standard parameter groups, in order of appearance:

1. **Sketch plane** (always first, ungrouped) — the user picks where the primitive sits
2. **Channel dimensions** — widths, heights of the actual flow channels
3. **Channel lengths** — inlet, outlet, and segment lengths
4. **Specialized features** — primitive-specific options (observation windows, multi-strand parameters, etc.)
5. **Port pads** — port handling (collapsed by default; most users accept defaults)
6. **Fabrication** — draft, substrate, fiducials (collapsed by default)

Use the standard naming conventions for parameter labels so users moving between primitives don't have to relearn terminology.

## Validation patterns

Every primitive should validate physical and geometric constraints before building geometry. Throw `regenError("message", ["paramName1", "paramName2"])` for any invalid combination — this highlights the offending dialog fields.

Common validations:
- Width relationships (orifice narrower than feeders, exit wider than nozzle, etc.)
- Positive lengths
- Topological consistency (e.g., for the flow-focusing primitive, continuous channel width must be less than orifice length to keep the polyline trace valid)

## Channel topology

For primitives with non-trivial channel networks, the recommended approach is to **trace the channel outline as a single closed polyline of `skLineSegment` calls**, rather than overlapping multiple rectangles. The polyline approach avoids degenerate geometry (zero-area slivers, ambiguous regions) that can cause silent geometry failures.

For curved profiles (hyperbolic tapers, spirals), discretize the curve with 30–50 sample points and connect with line segments. This is smooth enough at microfluidic scale.

Add port pads, observation windows, and side inlets as separate sketch entities (`skCircle`, `skRectangle`) — they will union with the polyline region during sketch solve.

## File structure

Each primitive lives in a single self-contained `.fs` file:

```
FeatureScript 2931;
import(path : "onshape/std/common.fs", version : "2931.0");

/**
 * <Primitive Name> v<version>
 *
 * Purpose: <one paragraph>
 * Layout: <ASCII art of the channel topology>
 * Workflow: <intended fabrication process>
 * References: <papers, design specs, biological inspiration>
 */

const um = 1e-6 * meter;

// Any enums used by parameters
export enum SomeShape { ... }

annotation { "Feature Type Name" : "...",
             "Feature Type Description" : "..." }
export const featureName = defineFeature(function(context, id, definition)
    precondition { ... }
    { /* body */ });

// All bounds specs at end of file
export const SOME_BOUNDS = { ... } as LengthBoundSpec;
```

## Versioning

- Use explicit version numbers in filenames during development (`primitive_v0.1.fs`, `v0.2.fs`, etc.)
- Once a primitive ships in the library, drop the version suffix from the filename. The header comment retains the version history.
- Bump the major version (v1.0 → v2.0) for breaking changes that change parameter names or geometry interpretation. Bump minor versions (v1.0 → v1.1) for additive changes.
- The `CITATION.cff` version reflects the library version, not individual primitive versions.

## Naming

- Feature type names (the dialog title) are human-readable: "Flow-Focusing Droplet Generator", not "FFDG"
- File names match the function name in lowerCamelCase: `flowFocusingDropletGenerator.fs`
- Parameter names in the precondition use lowerCamelCase: `dispersedWidth`, not `dispersed_width`
- Bounds specs use SCREAMING_SNAKE_CASE: `DISPERSED_WIDTH_BOUNDS`
- Display names in annotations are human-readable: `"Dispersed channel width"`, with units implied by the input field

## Documentation

Each primitive should be accompanied by a markdown file in `docs/primitives/` covering:

- What the primitive builds and the physical/biological motivation
- Layout diagram (ASCII art or image)
- All parameters with units, default values, and physical meaning
- The intended fabrication method
- References to relevant literature
- Example use cases

The header comment in the FS file should include a condensed version of the same information so that looking at the source alone provides enough context.
