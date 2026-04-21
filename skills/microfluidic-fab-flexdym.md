# Microfluidic Fabrication: Flexdym Hot Embossing on Formlabs-Printed Molds

## When to use this skill

Use this skill alongside `microfluidic-design-onshape-base.md` when designing microfluidic chips intended for the Flexdym + Formlabs workflow. Load this skill if the user mentions: Flexdym, hot embossing, Eden Microfluidics, Formlabs molds for microfluidics, or biocompatible flexible chips for biology/protein work.

## The fabrication workflow

1. **Design the mold** in Onshape with raised channel features on a flat substrate
2. **Print the mold** in Formlabs **High Temp Resin** (HDT 238°C) on a Form 3/3B/4
   - Channel-side facing **UP** in PreForm — gives smoothest top surface, no support marks on critical features
   - Layer height **25 µm** — required for sub-100µm channel detail
   - Supports touch only the bottom of the substrate, never the channel features
3. **Wash and cure** — Form Wash (IPA, 15 min), Form Cure (80°C, 120 min for High Temp; check current Formlabs datasheet)
4. **Hot emboss Flexdym** against the mold using a Sublym (Eden) or equivalent
   - ~100°C, 1 bar pressure, ~2 min cycle
   - Flexdym takes the negative impression — what was raised on the mold becomes a recessed channel in the Flexdym
5. **Peel** the embossed Flexdym from the mold (5° draft helps release)
6. **Punch ports** through the embossed Flexdym at the circular port pads using Eden's port puncher
7. **Bond** the embossed Flexdym to a flat counterpiece (Flexdym, glass, COC, PS, PMMA) via room-temperature conformal contact
8. **Connect tubing** via Luer or olive connectors with O-ring stickers (Eden Microfluidics)

## Material constraints — this is critical

**Use only Formlabs High Temp Resin or Rigid 10K for the mold.** Standard, Clear, Grey, Tough, and most other Formlabs resins have HDT in the 50-80°C range and will deform at Flexdym embossing temperatures, ruining your channel geometry.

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

Going below the practical minimum produces channels with rough walls (resin step artifacts), risk of clogging during print resin flushing, and unreliable embossing.

### Draft angles

**5° per side is the recommended default.** This gives clean release from Flexdym without significantly distorting channel cross-sections. For deeper channels (>200 µm), consider 7-10°.

Apply draft via `opDraft` with the sketch plane as neutral plane. Wrap in `try silent` so it doesn't kill the feature if it fails.

### Channel cross-section

Channels print as **trapezoidal** (wider at base, narrower at top because of draft). The Flexdym replica is the inverse: wider at top, narrower at bottom. For flow calculations, use the average width or the hydraulic diameter for the trapezoid.

### Port pads

Add circular raised pads at every channel terminus that needs a fluidic connection. Default pad sizing:

```
padRadius = punchDiameter / 2 + padMargin
```

With:
- `punchDiameter` = 1.5 mm (Eden standard)
- `padMargin` = 0.5 mm

Pad center is offset from the channel terminus by `padRadius` so the pad's inner edge meets the channel outer edge cleanly.

**Don't add a port pad at the fiber exit edge of a wet-spinning device** — the channel terminates at the chip edge, and the fiber emerges at that cut edge. The substrate ends flush with the channel exit; you cut the printed mold to length here or use the natural chip boundary.

### Substrate

- **Thickness**: 3 mm default for hot embossing rigidity. Thinner risks warping under the embossing press; thicker wastes resin.
- **Margin around channels/pads**: 3 mm default. Provides handling area and support margin for the embossing press.
- **Top surface flat and smooth**: this IS the embossing surface. Don't put anything on the top surface that isn't a channel/pad/fiducial feature.

### Alignment fiducials

Optional but useful. Add 4 small raised cylindrical posts (default 2 mm diameter, 0.5 mm tall) at the substrate corners, inset by ~4 mm from the edges. These leave matching dimples in the embossed Flexdym, useful for:

- Aligning the embossed chip to the bonding counterpiece
- Visual verification of "which side is up" during fabrication
- Registering position in repeated experiments

Default the fiducials parameter to **off** because not every workflow needs them; turn on for chips that will be assembled in a multi-step bonding process.

## Print orientation in PreForm

This is critical for surface quality:

1. **Channel-side UP.** The top of the mold (where the raised channels poke up) must be the highest surface in the PreForm orientation. SLA prints have better resolution and smoother surfaces on upward-facing planes; downward-facing planes get support marks.
2. **Slight tilt is OK** if it helps with resin draining (~10–20° from horizontal), but keep the channel-side as the high side.
3. **Auto-orient may put the channel-side down** to minimize supports. **Override this.** Manually orient channel-up, accept slightly more support material on the substrate bottom.
4. **Supports on substrate bottom only.** Verify in PreForm that no supports are touching the channel tops. If they are, adjust orientation or manually edit support placement.

## Post-processing for High Temp Resin

This resin needs careful handling:

1. **Wash thoroughly** — uncured resin in narrow channels causes problems. Form Wash for 15 minutes minimum. For chips with very narrow channels (<150 µm), a follow-up manual flush with fresh IPA via syringe through the punch points (after punching) may help.
2. **Long UV cure** — High Temp's full mechanical and thermal properties only develop after the long thermal cure. **80°C for 120 min** in Form Cure (check current datasheet). Skipping this gives brittle parts that will shatter under embossing pressure.
3. **Inspect channels before embossing** — under a light microscope, look for resin residue, partial cure artifacts, or geometry defects. Better to discard a bad print than waste Flexdym.
4. **Test embossing** — for a new mold design, do a single test emboss on a small Flexdym piece in a non-critical area before committing to a full embossing cycle. Validates release behavior.

## Failure modes and their causes

| Symptom | Likely cause |
|---|---|
| Flexdym sticks to mold, tears on release | Insufficient draft, mold not fully cured, resin residue on channel walls |
| Channels deformed in Flexdym | Mold deformed under embossing temperature (wrong resin) |
| Embossing depth uneven | Mold surface not flat (warped substrate, supports on top side) |
| Channels missing entirely in Flexdym | Channel feature too small (<50 µm) or didn't print fully |
| Bonding fails (Flexdym doesn't adhere to counterpiece) | Surface contamination, dust between layers, insufficient pressure during conformal contact |
| Acid attack on punched ports | If using HCl or other strong acids, consider O-ring connectors not silicone tubing direct |

## Compatible counterpieces for bonding

Flexdym bonds via room-temperature conformal contact (no chemicals or thermal treatment) to:
- Another Flexdym sheet (most common)
- Glass slides (microscope-quality preferred)
- COC (Topas) sheet
- PS (polystyrene) sheet
- PMMA (acrylic) sheet

Glass gives the best optical access for microscopy; same-Flexdym bonding gives the best chemical compatibility and seal reliability.

## Chemical compatibility

Flexdym is a thermoplastic elastomer (specific composition proprietary to Eden). General chemistry compatibility (verify with Eden datasheet for specific solvents):

- **Aqueous solutions** — fully compatible
- **Mild acids** (acetic, citric, dilute HCl) — compatible
- **Mild bases** (dilute NaOH, KOH) — compatible
- **Organic solvents** — variable; methanol/ethanol/IPA OK, avoid chlorinated solvents and strong organics like THF
- **Oils** — compatible for most light hydrocarbons, mineral oils

For protein dope work specifically: Flexdym has been used with HFIP for silk dopes (with some swelling — acceptable for short experiments, problematic for long-term use). Aqueous protein solutions, low-pH buffers, and divalent cation coagulation baths are all fine.

## Working tooling — Eden Microfluidics product references

The user is set up with the Eden ecosystem. Relevant products:

- **Sublym** — hot embossing press
- **Flexdym** — the elastomer sheet material
- **Epoxym** — epoxy replication system (for using standard resin molds)
- **Port punches** — 1.0, 1.2, 1.5 mm standard sizes
- **Olive and Luer connectors** — with O-ring stickers, attach to punched ports

When recommending dimensions, default to compatibility with Eden's standard tooling unless the user specifies otherwise.

## Code patterns specific to this method

### Standard Flexdym defaults for primitives

```
"channelHeight"        : 150e-6 * meter,    // 150 µm
"draftAngle"           : 5 * degree,
"punchDiameter"        : 1.5e-3 * meter,    // 1.5 mm
"padMargin"            : 500e-6 * meter,    // 0.5 mm  
"substrateThickness"   : 3e-3 * meter,      // 3 mm
"substrateMargin"      : 3e-3 * meter,      // 3 mm
"fiducialDiameter"     : 2e-3 * meter,      // 2 mm
"fiducialHeight"       : 500e-6 * meter,    // 0.5 mm
```

### Header comment for any Flexdym primitive

Document the workflow in the file header so anyone using the feature knows the intended fabrication path:

```
/**
 * Designed for the Flexdym workflow:
 *   1. Print mold in Formlabs High Temp Resin (HDT 238°C)
 *      on a Form 3/3B/4 with channel-side UP in PreForm.
 *   2. Wash in IPA, UV-cure thoroughly, dry.
 *   3. Hot emboss a Flexdym sheet (~100°C, 1 bar, ~2 min cycle).
 *   4. Peel the embossed Flexdym from the mold.
 *   5. Punch inlet/outlet holes through Flexdym at port pads.
 *   6. Bond to flat counterpiece via conformal contact.
 *   7. Connect fluidic lines via luer/olive connectors with O-rings.
 */
```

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
- Very fine 3D structures (e.g., overhanging features, multi-level channels) — needs different process

For poor-fit cases, consider machined glass/aluminum slides or pulled glass capillary methods (separate skills).
