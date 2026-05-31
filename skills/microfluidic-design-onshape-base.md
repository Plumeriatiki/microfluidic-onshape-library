# Microfluidic Design with Onshape — Base Skill

This file is intended to be loaded into LLM conversations (Claude or comparable) when developing parametric microfluidic CAD primitives as Onshape custom features. It captures the universal patterns — FeatureScript syntax, Onshape conventions, parametric design idioms — that apply across all microfluidic primitive development regardless of fabrication method.

For fabrication-specific guidance, also load the relevant method skill from this directory.

## Context this skill assumes

The work being assisted is the development of parametric microfluidic CAD primitives — Onshape custom features that produce real, manufacturable geometry from labeled parameter dialogs. Each primitive is intended for actual fabrication (3D printing, CNC machining, embossing, etc.) and use in microfluidic experiments. Physical correctness and fabrication-awareness matter as much as code correctness.

The user may be a microfluidics researcher with limited Onshape/FeatureScript experience, an engineer with strong CAD background but limited microfluidics depth, or somewhere in between. The LLM should adapt accordingly: surface CAD/FS mechanics that less-experienced users may need explained, but assume domain familiarity for microfluidic concepts unless context suggests otherwise.

## The iteration workflow

The development loop is:

1. The LLM writes FeatureScript based on the user's natural-language description.
2. The user pastes the code into an Onshape Feature Studio and clicks Commit.
3. The Onshape compiler reports any errors in the FeatureScript notices panel.
4. The user shares the errors back (often as a screenshot).
5. The LLM diagnoses the specific error and ships the next version.
6. Once the code compiles, the user adds the feature to a Part Studio to verify visually.
7. The user shares the rendered geometry back (screenshot).
8. The LLM verifies the geometry matches intent and suggests fixes if needed.

This loop is normal and expected. FeatureScript is strict and the API has many quirks not always present in LLM training data. Don't apologize for needing iterations — keep them tight, focused on the specific reported error, and ship the next version quickly.

## FeatureScript syntax — patterns we've learned

### File preamble — exact form matters

```
FeatureScript 2931;
import(path : "onshape/std/common.fs", version : "2931.0");
```

The version number changes with Onshape releases. As of April 2026, `2931` is current. If uncertain about the user's current version, ask — they can see it at the top of any blank Feature Studio in their Onshape instance. Older code using earlier version numbers may auto-migrate, but matching the user's current version is preferred.

`common.fs` is the right import — it pulls in everything typically needed (sketch, geometry, attributes, etc.). Do not import `geometry.fs` directly; use `common.fs`.

### Units

There is no `micrometer` or `micron` identifier in FeatureScript. There is no `micro` prefix. The base length unit is `meter`. Express small dimensions as scientific notation:

```
200e-6 * meter   // 200 µm
100e-6 * meter   // 100 µm
1.5e-3 * meter   // 1.5 mm
```

Or define a helper at the top of the file for readability:

```
const um = 1e-6 * meter;
// Then use:  200 * um
```

If `um` is defined but not used (e.g., because all µm values are in bounds specs), Onshape will warn "Unused declaration: um." This is harmless — leave it for future use or remove it.

Other base unit identifiers: `meter`, `millimeter`, `centimeter`, `inch`, `foot`, `degree`, `radian`. Multiply numerics by these: `5 * degree`, `3 * millimeter`.

### Sketch creation: `newSketch` vs `newSketchOnPlane`

Two functions, different argument types:

- `newSketch(context, sketchId, { "sketchPlane" : Query })` — accepts a **Query** for a planar face. Use this in custom features where the user picks a plane in the dialog.
- `newSketchOnPlane(context, sketchId, { "sketchPlane" : Plane })` — accepts a **Plane** object. Use this if you've already evaluated a Query into a Plane via `evPlane(...)`.

For 99% of custom feature work, `newSketch` is the right choice.

### Bounds specs and parameter defaults

A `LengthBoundSpec` has the form:

```
export const MY_BOUNDS = {
    (meter)      : [1e-6, 200e-6, 5e-3],   // [min, default, max] in meters
    (millimeter) : 0.2,                     // display preference
    (inch)       : 0.008                    // display preference
} as LengthBoundSpec;
```

The `(meter)` array is `[min, default, max]`. **The middle value IS the default shown in the dialog.** This overrides any value you might set in the feature definition's parameter defaults map.

If different parameters of the same physical type need different defaults (e.g., dispersed channel = 200µm but outlet channel = 400µm), make separate bounds specs:

```
export const DISPERSED_WIDTH_BOUNDS = { (meter) : [1e-6, 200e-6, 5e-3], ... };
export const OUTLET_WIDTH_BOUNDS    = { (meter) : [1e-6, 400e-6, 5e-3], ... };
```

For angles use `AngleBoundSpec` with `(degree)` or `(radian)`. For integers use `IntegerBoundSpec` with `(unitless)`.

### Boolean parameters need a `Default` annotation

```
annotation { "Name" : "Add port pads", "Default" : true }
definition.addPortPads is boolean;
```

Without the `Default` annotation, booleans default to `false`. If a feature has an optional component (substrate, fiducials, port pads) that should be on by default, the annotation must include `"Default" : true`.

### Vector type

`vector(x, y)` returns a 2D vector. `vector(x, y, z)` returns 3D. Don't use `Vector3d` as a type annotation — it's not a valid declaration. Don't write `as Vector3d` casts. Just use `vector(...)` and trust the inferred type.

### Cutting and boolean subtraction — use explicit `opBoolean`, not `opExtrude` with `REMOVE`

For recessed features (channels cut into a substrate, through-holes piercing a chip), the *seemingly natural* pattern is `opExtrude` with `operationType: NewBodyOperationType.REMOVE` and a `booleanScope` argument pointing at the target body. **Avoid this.** Empirically (May 2026, on the hagfish PEO pultrusion steel+tape primitive) it has two failure modes:

1. **Silent no-op.** Multi-region sketches (channel network + side ports + fiducials in one sketch) pass `opExtrude REMOVE` without error but the cuts never appear in the resulting body. The chip exports as a featureless block. Onshape's part view may briefly show sketch lines on the top surface that look like channels — they're just unconsumed sketch geometry, not actual recesses.
2. **Cutter remnants.** Even when REMOVE does apply, multi-region sketches can leave the individual cutter solids in the Parts list as separate bodies. Naively unioning everything back to "consolidate to one part" refills the cuts exactly.

The reliable pattern is **`opExtrude NEW` to create the cutter body, then `opBoolean SUBTRACTION` with `keepTools: false`**:

```
// 1. Extrude the cutter as a NEW body
opExtrude(context, id + "channelCutter", {
        "entities"      : qCreatedBy(chanSketchId, EntityType.FACE),
        "direction"     : -1 * planeNormal,
        "endBound"      : BoundingType.BLIND,
        "endDepth"      : channelDepth,
        "operationType" : NewBodyOperationType.NEW
});
const channelCutter = qCreatedBy(id + "channelCutter", EntityType.BODY);

// 2. Subtract it from the target body, consuming the cutter
opBoolean(context, id + "subtractChannels", {
        "tools"         : channelCutter,
        "targets"       : sheetBody,
        "operationType" : BooleanOperationType.SUBTRACTION,
        "keepTools"     : false
});
```

`opBoolean` SUBTRACTION takes `targets` (the body that gets material removed) and `tools` (the bodies that do the removing). `keepTools: false` deletes the cutter after the operation completes, leaving exactly one body in the Parts list.

Use this two-step pattern for every cut: one chain for the recessed-channel network, another for the through-hole ports, another for any additional features. It's verbose but each step is auditable, and the chip stays as a single solid body without manual consolidation.

For raised features (Flexdym mold workflow where channels extrude *up* from the substrate as positive geometry), `opExtrude` with default `NEW` is still the right call — the channels become part of the body, no subtraction needed. This caveat only applies when you're cutting material out.

### Queries that don't exist

Things that may look like they should exist but don't (avoid):

- `qParallelPlanes(query, plane)` — invented; there is no built-in for "edges parallel to a plane."

For finding specific edges (e.g., for filleting), more reliable patterns:
- Find all edges of a body, then filter with `qGeometry(edges, GeometryType.LINE)` for straight edges
- Use `evEdgeTangentLine` to check edge direction, then filter manually
- Use `qLargest`, `qSmallest`, `qNthElement` for picking specific entities

For first versions of microfluidic primitives, often the right call is to skip fillets entirely. Microfluidic flow physics often prefers either sharp corners (well-defined boundary conditions) or rounded-by-default-from-print-resolution corners over explicit fillets, and getting the right edge query is genuinely hard.

### `try silent` for risky operations

For operations that may legitimately fail in some parameter ranges (draft when angle is 0, fillet on edges that don't support the radius), wrap in `try silent`:

```
try silent
{
    opDraft(context, id + "draftChannels", { ... });
}
```

This prevents one optional step from killing the whole feature. Once the feature is stable, consider removing these for better error visibility during further development.

### Enums

```
export enum WindowShape {
    annotation { "Name" : "Rectangle" }
    RECTANGLE,
    annotation { "Name" : "Circle" }
    CIRCLE,
    annotation { "Name" : "Stadium (rounded rectangle)" }
    STADIUM
}
```

Then in the precondition:
```
annotation { "Name" : "Window shape" }
definition.windowShape is WindowShape;
```

And in the body:
```
if (definition.windowShape == WindowShape.RECTANGLE) { ... }
```

## The microfluidic primitive design idiom

Every primitive follows the same structural pattern.

### File structure

```
FeatureScript 2931;
import(path : "onshape/std/common.fs", version : "2931.0");

/**
 * <Feature name> v<version>
 *
 * Purpose: <one paragraph>
 * Layout: <ASCII art of the channel topology, plan view>
 * Workflow: <intended fabrication process>
 * References: <relevant literature>
 */

const um = 1e-6 * meter;

// Any enums used by parameters
export enum SomeShape { ... }

annotation { "Feature Type Name" : "<Display Name>",
             "Feature Type Description" : "<One sentence dialog tooltip>" }
export const featureName = defineFeature(function(context is Context, id is Id, definition is map)
    precondition { ... }
    { /* body */ });

// All bounds specs at end of file
export const SOME_BOUNDS = { ... } as LengthBoundSpec;
```

### Precondition organization

Use parameter groups via `annotation { "Group Name" : "...", "Collapsed By Default" : false/true }`. Conventional groups:

- **Channel dimensions** (uncollapsed) — widths, heights
- **Channel lengths** (uncollapsed) — inlet/outlet/segment lengths
- **Specialized features** (collapsed) — primitive-specific options
- **Port pads** (collapsed) — port handling
- **Fabrication** (collapsed) — draft, substrate, fiducials

Required at the top of every primitive:

```
annotation { "Name" : "Sketch plane",
             "Filter" : GeometryType.PLANE,
             "MaxNumberOfPicks" : 1 }
definition.sketchPlane is Query;
```

### Body structure

```
{
    // ---- unpack parameters with short readable locals ----
    const wD = definition.dispersedWidth;
    // ...

    // ---- validate physical/geometric constraints ----
    if (wO >= wD)
        throw regenError("Orifice must be less than dispersed channel width.",
                         ["orificeWidth", "dispersedWidth"]);

    // ---- compute key coordinates along flow axis ----
    const xA = ...;
    const xB = ...;

    // ---- build the channel sketch ----
    var sk = newSketch(context, id + "channelSketch", { ... });
    // Add geometry (polylines for channels, circles for pads, rectangles)
    skSolve(sk);

    // ---- extrude the channel footprint ----
    opExtrude(context, ...);

    // ---- draft side walls ----
    if (draft > 0 * degree) { try silent { opDraft(...); } }

    // ---- optional substrate ----
    if (definition.addSubstrate) { ... }

    // ---- optional fiducials ----
    if (definition.addFiducials) { ... }
}
```

### Geometry anchoring — fix the critical edge, cascade backward from there

When the chip has a feature at a chip edge that has a hard physical constraint — a flush fiber exit at the right edge, a leader-fiber entry slot at the left edge, an open chip-edge nozzle — the rest of the geometry should be cascaded from that anchor, not from the opposite edge.

The trap (May 2026, biomimetic spinning processor v0.2): the chip was left-anchored. The dope inlet was placed at `leftMargin` from the chip's left edge, all the downstream zones (LLPS, hyperbolic taper, lock, sheath, exit taper) walked rightward by their configured lengths, and the exit taper was forced to terminate at `x = chipLength`. Whenever the user picked a `chipLength` larger than the sum of the upstream zones, the exit taper auto-stretched to fill the gap. A 3 mm exit taper became a 24 mm shallow-angle constriction, which is a clogging hazard for coacervate-laden flow.

The fix is to invert the cascade. Pick the edge with the hard constraint as the anchor, walk every zone *backward* from there, and let any leftover chip length show up as harmless closed substrate on the *opposite* edge. For the biomimetic processor:

```
const xRightEdge = chipLength;
const xExitTaperEnd   = xRightEdge;
const xExitTaperStart = xExitTaperEnd - exitTaperLength;
const xSheathCenter   = xExitTaperStart - sheathInletWidth / 2;
const xPostLock       = xSheathCenter   - sheathInletWidth / 2;
const xLockCenter     = xPostLock - lockToSheathDistance - lockInletWidth / 2;
// ... continue backward through taper, LLPS, dope
const xChannelLeft    = xDopeCenter - dopeInletWidth / 2;
const autoLeftMargin  = xChannelLeft;  // whatever's left of the chip after the cascade

if (autoLeftMargin < 500 * um)
    throw regenError("Chip too short: zones don't fit.", ["chipLength", ...]);
```

This pattern eliminates auto-stretching artifacts. Every zone is exactly the user-specified length; the leftover chip length goes to the side that doesn't have a constrained feature (where it serves as handling clearance or fluidic-manifold space). The user can pick `chipLength` to match whatever steel stock they have without changing the channel pattern at all — making the chip longer just adds more substrate on the unanchored side.

The mental model: identify which features have hard edge constraints, use those as anchors, derive everything else.

### Channel topology — use polylines for complex shapes

Multiple overlapping rectangles for a complex channel network can produce degenerate geometry (zero-area slivers, ambiguous regions). The cleaner approach: trace the channel outline as a single closed polyline of `skLineSegment` calls.

```
const pts = [
    vector(xA, yTop),
    vector(xB, yTop),
    vector(xB, yMidTop),
    // ... continues clockwise around the outline
    vector(xA, yBot)
];

for (var i = 0; i < size(pts); i += 1) {
    const next = (i + 1) % size(pts);
    skLineSegment(sk, "edge_" ~ i, {
        "start" : pts[i],
        "end"   : pts[next]
    });
}
```

Add port pads, observation windows, and side inlets as separate sketch entities (`skCircle`, `skRectangle`) — they union with the polyline region during `skSolve`.

For curved profiles (hyperbolic tapers, logarithmic spirals), discretize with 30–50 sample points and connect with line segments. Onshape will render these smoothly enough at microfluidic scale.

### Validation patterns

Always validate physical constraints before building geometry:

- Channel widths in correct relationship (orifice < feeders)
- Lengths positive
- Geometric topology consistent (e.g., for the flow-focusing geometry, continuous channel width must be less than orifice length, otherwise the polyline trace inverts)

Use `throw regenError("message", ["param1", "param2"])` — the second array tells Onshape which dialog fields to highlight.

## Universal microfluidic design conventions

### Coordinate system

- Flow direction along **+X** when there's a clear primary flow
- Perpendicular inlets from **+Y and -Y**
- Sketch plane normal is the extrusion direction (channel features extrude up as raised mold features)

### Raised features for embossing molds

For methods that emboss (Flexdym) or replicate (silicone, epoxy), the channels in the mold are **raised** features printed *up* from the substrate. The fluidic channel is the *negative space* in the embossed/cast part. Don't draw channels as cuts into a block for moldmaking workflows.

### Draft angles

Apply positive draft (default 5°) to all channel side walls so embossed/cast parts release cleanly. Always draft using the sketch plane as the neutral plane and the plane normal as the pull direction. Wrap the draft step in `try silent` because some draft configurations fail; the feature should still produce useful (un-drafted) geometry if draft fails.

### Port pads

Microfluidic chips need fluidic connections. Standard pattern: at the end of each channel needing a connection, add a circular pad larger than the punch/drill diameter. Default: 1.5mm punch + 0.5mm margin = 2.5mm pad.

### Fiducials

Optional small features (typically 4 raised cylindrical posts at substrate corners) used for aligning the mold in fabrication equipment, registering position in repeated experiments, and orienting the chip during handling. Default off; users turn on when their workflow benefits.

### Substrate

A flat block under the raised channels. Typical thickness 1–5mm. Margin around channel network 2–5mm. Auto-grow X/Y extent to encompass any port pads, side inlets, observation windows — don't hardcode.

## Common gotchas (quick reference)

| Gotcha | Fix |
|---|---|
| `Variable micrometer not found` | Use `Xe-6 * meter` instead |
| `newSketchOnPlane` precondition fails | Switch to `newSketch` |
| `qParallelPlanes` not found | Doesn't exist; rethink edge selection |
| Default values don't show in dialog | Bounds spec middle value is the default |
| Boolean parameter defaults to false | Add `"Default" : true` in annotation |
| Substrate/feature too small | Auto-compute extents; don't hardcode |
| Sketch produces degenerate geometry | Use single closed polyline, not overlapping rects |
| Feature fails silently | Look at FeatureScript notices panel for line numbers |
| Cuts silently no-op (chip exports as featureless block) | Use `opExtrude NEW` + `opBoolean SUBTRACTION` with `keepTools: false`, not `opExtrude REMOVE` + `booleanScope` |
| Body splits into N parts after multi-region cut | Same fix — explicit `opBoolean SUBTRACTION` consumes the cutters cleanly |
| Edge-anchored feature auto-stretches when chip is "too long" | Right-anchor the geometry: cascade backward from the constrained edge, let the opposite edge absorb extra substrate |

## Iteration discipline

When debugging:

1. Read the actual error message in the FeatureScript notices panel — it tells you the line and the function.
2. Fix one specific thing per iteration. Don't bundle changes.
3. Bump version number in filename. v0.1, v0.2, v0.3 — easy to revert and reference.
4. Update the header comment block with what changed each version.
5. Use `try silent` for legitimately-may-fail operations so one failure doesn't kill the feature.
6. When the feature renders, verify visually. Compiling ≠ correct geometry.

## When to suggest stopping iteration

A primitive is ready to ship when:

1. It compiles cleanly.
2. The geometry visually matches the intended layout.
3. Key parameters have been exercised at least at default values.
4. The user has seen the result and confirmed it matches expectations.

At that point, suggest stopping iteration on this primitive and either (a) exporting to STL for physical fabrication, or (b) moving on to the next primitive. Further on-screen polish has rapidly diminishing returns vs. learning from physical fabrication.
