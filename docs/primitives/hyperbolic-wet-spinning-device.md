# Hyperbolic Wet-Spinning Device

A microfluidic mold for biomimetic protein fiber wet-spinning. Combines a hyperbolic taper (for flow alignment via constant extensional strain rate, mimicking the spider major ampullate spinning duct) with parameterized side-acid inlets (for pH-driven coagulation) and a nozzle that exits at the chip edge for fiber pulltrusion.

**File:** [`featurescript/hyperbolicSpinningDevice.fs`](../../featurescript/hyperbolicSpinningDevice.fs)
**Fabrication target:** Flexdym hot embossing on Formlabs-printed molds (see [`fabrication-methods/flexdym.md`](../fabrication-methods/flexdym.md))
**Status:** Working geometry, optional observation window, STL export tested

## Layout

```
DOPE IN                                                FIBER OUT
   |                                                       |
   v                                                       v
(pad)===[HYPERBOLIC TAPER]===[MIX]====[NOZZLE]===[EXIT]===> chip edge
                               ^
                               |  (+ symmetric pairs of acid inlets)
                            (pad)
                             ACID
                             (pad)
                               |
                               v
```

Plan view, looking down on the mold:
- Spinning dope enters from the left, port pad on the chip
- Hyperbolic taper contracts the channel from `w0` to `wT` over length `L`, providing constant extensional strain rate
- Mix region of constant width `wT` follows the taper
- One or more pairs of acid inlets (perpendicular to flow) introduce coagulant during the mix region
- Nozzle further narrows to width `wN` over length `lN`
- Exit channel of width `wE` runs to the chip edge, where the fiber emerges
- No port pad at the exit — fiber comes directly out of the substrate edge

## Parameters

### Dope channel and taper

| Parameter | Default | Notes |
|---|---|---|
| Dope inlet width (w0) | 800 µm | Initial channel width at the dope port pad |
| Dope inlet length | 4 mm | Length of constant-width inlet before the taper begins |
| Taper final width (w1) | 150 µm | Channel width at the end of the hyperbolic taper |
| Taper length (L) | 10 mm | Length over which the contraction occurs |
| Taper sample points | 40 | Number of points used to discretize the hyperbolic profile |

### Acid inlets and mixing

| Parameter | Default | Notes |
|---|---|---|
| Acid inlet pairs | 2 | Number of symmetric pairs of acid inlets (1–6) |
| Acid inlet width | 200 µm | Width of each acid inlet channel |
| Acid inlet length | 4 mm | Length from junction to port pad |
| Distance from taper exit to first acid pair | 3 mm | Sets where coagulation begins |
| Spacing between acid pairs | 3 mm | Distance between consecutive pairs along the flow axis |
| Mixing length (last pair to nozzle) | 3 mm | Residence time before fiber leaves the chip |

### Nozzle and exit

| Parameter | Default | Notes |
|---|---|---|
| Nozzle width | 100 µm | Final channel width before exit; sets fiber width |
| Nozzle throat length | 500 µm | Length of the constricted nozzle region |
| Exit channel width | 300 µm | Width of channel from nozzle to chip edge |
| Exit channel length | 3 mm | Distance fiber travels in chip after nozzle |
| Channel height (Z) | 200 µm | Channel depth (also sets fiber height before drawing) |

### Observation window (optional)

| Parameter | Default | Notes |
|---|---|---|
| Add observation window | off | Toggle to enable |
| Window shape | Stadium | Rectangle, circle, or stadium (rounded rectangle) |
| Window width | 500 µm | Perpendicular to flow |
| Window length | 1 mm | Along flow |
| Window center offset from nozzle entry | 0 | Negative = upstream, positive = downstream |

### Port pads, fabrication

See the [Flexdym fabrication method](../fabrication-methods/flexdym.md) and [design conventions](../design-conventions.md).

## Physical/biological context

Wet-spinning of protein fibers is the foundational process for synthetic and regenerated silk, recombinant spider silk, and other engineered protein fibers. The natural spider silk spinning process — particularly the major ampullate gland of orb-weavers — has been studied extensively as a biomimetic template ([Vollrath & Knight 2001](https://doi.org/10.1038/35069000); [Kojic et al. 2006](https://doi.org/10.1242/jeb.02466)). Three features of the natural duct stand out:

1. **Hyperbolic geometry** — produces approximately constant extensional strain rate, which aligns the flexible spidroin chains efficiently without breaking them
2. **pH gradient** — acidification along the duct (from ~7 to ~5) triggers controlled assembly of the silk proteins into a solid fiber
3. **Pull-spinning** — the spider uses its hind leg to draw the fiber, providing draw-down ratio that further aligns and crystallizes the fiber

This primitive captures (1) and (2) in a planar microfluidic format, with (3) provided by an external pulltrusion mechanism. The hyperbolic profile uses the formula:

```
w(s) = w0 / (1 + (w0/wT - 1) · s/L)
```

which produces constant `dε/dt` for incompressible flow at constant volumetric flow rate.

The acid inlet count and spacing are parametric so users can tune the coagulation profile — single-pair geometries give a sharp pH transition; multi-pair geometries give a gradient that more closely mimics natural gland chemistry.

## Design constraints enforced

The primitive validates that:
- Taper final width is less than dope inlet width (geometry must contract)
- Nozzle width is less than or equal to taper final width
- Exit channel width is greater than or equal to nozzle width

## Use cases

- Recombinant spider silk fiber spinning research
- Biomimetic silk and silk-like material development
- Process parameter studies (taper geometry vs. fiber properties)
- Coagulation chemistry development (testing different acids, gradients, salts)
- Educational demonstrations of biomimetic engineering principles

## Notes on use

- The fiber exit edge is the chip edge. After bonding the chip, you may need to cleanly cut the assembled chip flush at the exit so the fiber emerges into open air.
- The cross-section of the produced fiber matches the nozzle dimensions (width × channel height). For typical defaults this is a 100 µm × 200 µm ribbon. For closer to circular cross-section, set channel height equal to nozzle width, or use a separate post-nozzle taper (not currently a feature of this primitive).
- The mixing length parameter has a real impact: too short and the acid hasn't reached the center of the dope stream before exit; too long and coagulation completes inside the chip, risking nozzle clogging. Sarah-style sanity check: for default 150 µm channel and aqueous diffusion (D ~ 10⁻⁹ m²/s), diffusion across the channel takes ~5 ms; at typical flow rates of 1 µL/min in a 150×200 µm channel, residence time per mm of channel is ~2 s. So even 1 mm of mix region gives orders of magnitude more diffusion time than needed. Defaults are conservative — feel free to shorten.

## References

- Vollrath, F., & Knight, D. P. (2001). Liquid crystalline spinning of spider silk. *Nature*, 410, 541–548.
- Kojic, N., Kojic, M., Gudlavalleti, S., & McKinley, G. (2004). Solvent removal during synthetic and Nephila fiber spinning. *Biomacromolecules*, 5(5), 1698–1707.
- Kojic, N., Bico, J., Clasen, C., & McKinley, G. H. (2006). Ex vivo rheology of spider silk. *Journal of Experimental Biology*, 209, 4355–4362.
- Rising, A., & Johansson, J. (2015). Toward spinning artificial spider silk. *Nature Chemical Biology*, 11(5), 309–315.
- Andersson, M., et al. (2017). Biomimetic spinning of artificial spider silk from a chimeric minispidroin. *Nature Chemical Biology*, 13, 262–264.
- James, D. F. (1991). Flow in a converging channel at moderate Reynolds numbers. *AIChE Journal*, 37(1), 59–64. (Source of the constant-strain-rate hyperbolic profile.)
