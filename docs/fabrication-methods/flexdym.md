# Fabrication Method: Flexdym Hot Embossing on Formlabs-Printed Molds

Status: **Documented and validated** — primary fabrication method for the library's current primitives.

## Overview

This method produces flexible elastomer microfluidic chips by hot embossing a Flexdym sheet against a 3D-printed mold. It combines the rapid iteration of SLA 3D printing with the established benefits of soft elastomer microfluidic chips (optical clarity, biocompatibility, conformal sealing).

The mold is designed in Onshape (using primitives from this library), printed in a heat-tolerant resin on a Formlabs SLA printer, and used to emboss Flexdym sheets that are then bonded to a counterpiece to form sealed channels. Inlet/outlet ports are punched through the elastomer after embossing.

## Workflow

1. **Design the mold** in Onshape with raised channel features on a flat substrate. Use a primitive from this library or build a new one following the [design conventions](../design-conventions.md).
2. **Print the mold** in Formlabs **High Temp Resin** (HDT 238°C) on a Form 3, 3B, or 4:
   - Channel-side facing **UP** in PreForm — gives smoothest top surface, no support marks on critical features
   - Layer height **25 µm** — required for sub-100 µm channel detail
   - Supports touch only the bottom of the substrate, never the channel features
3. **Wash and cure** — Form Wash (IPA, 15 min minimum), Form Cure (80°C, 120 min for High Temp; verify against current Formlabs datasheet).
4. **Hot emboss** a Flexdym sheet against the mold using a Sublym ([Eden Microfluidics](https://www.edenmicrofluidics.com/)) or equivalent press:
   - ~100°C, 1 bar pressure, ~2 min cycle
   - Flexdym takes the negative impression — what was raised on the mold becomes a recessed channel in the Flexdym
5. **Peel** the embossed Flexdym from the mold (5° draft helps release).
6. **Punch ports** through the embossed Flexdym at the circular port pads using Eden's port puncher.
7. **Bond** the embossed Flexdym to a flat counterpiece (Flexdym, glass, COC, PS, PMMA) via room-temperature conformal contact.
8. **Connect tubing** via Luer or olive connectors with O-ring stickers.

## Material requirements — critical

**Use only Formlabs High Temp Resin or Rigid 10K for the mold.** Standard, Clear, Grey, Tough, and most other Formlabs resins have HDT in the 50–80°C range and will deform at Flexdym embossing temperatures, ruining your channel geometry.

If only standard resins are available: print the standard-resin mold, then replicate via Epoxym (Eden's epoxy replication system) into an epoxy mold that survives the heat. This adds a fabrication step but preserves access to standard resins.

## Design constraints

### Minimum feature sizes

| Feature | Practical minimum (Form 3/4 + High Temp) | Comfortable design size |
|---|---|---|
| Channel width | 100 µm | 200 µm |
| Channel height | 50 µm | 100–200 µm |
| Orifice/throat | 100 µm | 100–150 µm |
| Wall thickness between adjacent channels | 200 µm | 500 µm |
| Port pad diameter | 1.5 mm | 2.5 mm |

Below the practical minimum, channels develop rough walls (resin step artifacts), risk clogging during print resin flushing, and emboss unreliably.

### Draft angles

5° per side is the recommended default. This gives clean release from Flexdym without significantly distorting channel cross-sections. For deeper channels (>200 µm), consider 7–10°.

### Channel cross-section

Channels print as **trapezoidal** (wider at base, narrower at top because of draft). The Flexdym replica is the inverse: wider at top, narrower at bottom. For flow calculations, use the average width or the hydraulic diameter for the trapezoid.

### Port pads

Add circular raised pads at every channel terminus that needs a fluidic connection. Default sizing: `padRadius = punchDiameter/2 + padMargin`, with `punchDiameter` = 1.5 mm and `padMargin` = 0.5 mm. Don't add a port pad at fiber-exit edges in spinning devices — the channel terminates at the chip edge.

### Substrate

- Thickness: 3 mm default for hot embossing rigidity
- Margin around channels/pads: 3 mm default
- Top surface flat and smooth — this IS the embossing surface

### Alignment fiducials

Optional. Four small raised cylindrical posts (default 2 mm diameter, 0.5 mm tall) at the substrate corners, inset by ~4 mm from the edges. Useful for aligning the embossed chip to a bonding counterpiece, registering position in repeated experiments, and verifying orientation during handling.

## Print orientation in PreForm

This is critical for surface quality:

1. **Channel-side UP.** The top of the mold (where the raised channels poke up) must be the highest surface in the PreForm orientation. SLA prints have better resolution and smoother surfaces on upward-facing planes; downward-facing planes get support marks.
2. **Slight tilt is OK** if it helps with resin draining (~10–20° from horizontal), but keep the channel-side as the high side.
3. **Auto-orient may put the channel-side down** to minimize supports. **Override this.** Manually orient channel-up, accept slightly more support material on the substrate bottom.
4. **Supports on substrate bottom only.** Verify in PreForm that no supports are touching the channel tops.

## Post-processing for High Temp Resin

This resin needs careful handling:

1. **Wash thoroughly** — uncured resin in narrow channels causes problems. Form Wash for 15 minutes minimum. For chips with very narrow channels (<150 µm), a follow-up manual flush with fresh IPA via syringe through the punch points (after punching) may help.
2. **Long UV cure** — High Temp's full mechanical and thermal properties only develop after the long thermal cure. **80°C for 120 min** in Form Cure (verify current datasheet). Skipping this gives brittle parts that will shatter under embossing pressure.
3. **Inspect channels before embossing** — under a light microscope, look for resin residue, partial cure artifacts, or geometry defects.
4. **Test embossing** — for a new mold design, do a single test emboss on a small Flexdym piece in a non-critical area before committing to a full embossing cycle.

## Failure modes and their causes

| Symptom | Likely cause |
|---|---|
| Flexdym sticks to mold, tears on release | Insufficient draft, mold not fully cured, resin residue on channel walls |
| Channels deformed in Flexdym | Mold deformed under embossing temperature (wrong resin) |
| Embossing depth uneven | Mold surface not flat (warped substrate, supports on top side) |
| Channels missing entirely in Flexdym | Channel feature too small (<50 µm) or didn't print fully |
| Bonding fails (Flexdym doesn't adhere to counterpiece) | Surface contamination, dust between layers, insufficient pressure |
| Acid attack on punched ports | If using HCl or other strong acids, consider O-ring connectors not silicone tubing direct |

## Compatible counterpieces for bonding

Flexdym bonds via room-temperature conformal contact (no chemicals or thermal treatment) to:
- Another Flexdym sheet (most common)
- Glass slides (microscope-quality preferred — best optical access)
- COC (Topas) sheet
- PS (polystyrene) sheet
- PMMA (acrylic) sheet

## When this method is and isn't the right choice

**Good fit:**
- Rapid prototyping with frequent design iterations
- Channels in the 100 µm – few mm range
- Aqueous chemistry, mild acids/bases, protein/biological work
- Need for optical clarity (Flexdym is transparent)
- Disposable or single-use chips
- Soft/conformal interface with biological samples

**Poor fit:**
- High-pressure operation (>~3 bar) — Flexdym deforms
- Strong organic solvents — material compatibility issues
- Channels below 50 µm — fabrication reliability drops
- Truly cylindrical channels — Flexdym embossing produces rectangular cross-sections only
- Reusable chips for production — Flexdym wears with repeated use
- Very fine 3D structures (overhanging features, multi-level channels) — needs different process

For poor-fit cases, see [machined slides](machined-slides.md) or [glass capillary fixturing](glass-capillary.md).

## See also

- LLM skill version: [`skills/microfluidic-fab-flexdym.md`](../../skills/microfluidic-fab-flexdym.md) — same content in a format optimized for loading into LLM conversations
- [Eden Microfluidics](https://www.edenmicrofluidics.com/) — supplier of Flexdym, Sublym, Epoxym, port punches, and connectors
- [Formlabs](https://formlabs.com) — SLA printers and High Temp Resin
