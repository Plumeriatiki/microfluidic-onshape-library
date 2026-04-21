# Flow-Focusing Droplet Generator

A microfluidic mold for generating monodisperse droplets via the canonical flow-focusing geometry. A central dispersed-phase channel meets two perpendicular continuous-phase channels at a constricted orifice; droplets pinch off at the orifice and flow into a wider outlet channel.

**File:** [`featurescript/flowFocusingDropletGenerator.fs`](../../featurescript/flowFocusingDropletGenerator.fs)
**Fabrication target:** Flexdym hot embossing on Formlabs-printed molds (see [`fabrication-methods/flexdym.md`](../fabrication-methods/flexdym.md))
**Status:** Working, validated geometry, STL export tested

## Layout

```
              continuous in
                   |
                   v
                +-----+
                |     |
   dispersed →  |  X  | ────> outlet (with droplets)
   (left)       |     |
                +-----+
                   ^
                   |
              continuous in
```

Plan view, looking down on the mold:
- Dispersed-phase channel enters from the left along +X
- Continuous-phase channels enter from above (+Y) and below (-Y)
- All three streams meet at a narrowed orifice ("X" in the diagram)
- The combined stream exits to the right through a wider outlet channel
- Droplet formation happens at the orifice; droplet size is controlled by flow rate ratio and orifice geometry

## Parameters

### Channel dimensions

| Parameter | Default | Notes |
|---|---|---|
| Dispersed channel width | 200 µm | Width of the central inlet carrying the disperse phase |
| Continuous channel width | 200 µm | Width of each perpendicular continuous-phase inlet |
| Orifice width | 100 µm | The narrow throat where droplets form. Must be less than both feeders. |
| Orifice length | 500 µm | Length of the narrowed throat region |
| Outlet channel width | 400 µm | Width of the channel carrying droplets away from the orifice |
| Channel height (Z) | 150 µm | Depth of all channels |

### Channel lengths

| Parameter | Default | Notes |
|---|---|---|
| Dispersed inlet length | 5 mm | Length of dispersed-phase inlet from port pad to orifice |
| Continuous inlet length | 5 mm | Length of each continuous-phase inlet |
| Outlet length | 8 mm | Length of outlet channel from orifice to outlet port pad |

### Port pads, fabrication

See the [Flexdym fabrication method](../fabrication-methods/flexdym.md) and [design conventions](../design-conventions.md) for these standard parameters.

## Physical/biological context

Flow-focusing is one of the two canonical microfluidic methods for monodisperse droplet generation (the other being T-junction geometry). The hydrodynamic focusing of the dispersed phase by the continuous phase produces droplets with size CV typically below 5%. Compared to T-junction geometry, flow focusing produces smaller droplets at higher rates with better monodispersity, but with somewhat more sensitivity to flow-rate ratios.

The geometry traces back to [Anna, Bontoux, & Stone (2003)](https://doi.org/10.1063/1.1537519). The specific dimensional choices in the defaults here (200 µm feeders, 100 µm orifice, 400 µm outlet) target the dripping regime for typical aqueous-in-oil emulsions at flow rates of 0.1–10 µL/min in each phase.

## Design constraints enforced

The primitive will refuse to generate geometry if:
- Orifice width ≥ dispersed channel width
- Orifice width ≥ continuous channel width
- Orifice length ≤ 0
- Continuous channel width ≥ orifice length (this version's polyline trace requires this — for chips with very wide continuous inlets, future variants will support a different topology)

## Use cases

- Emulsion generation for protein dope formulation studies
- Droplet-based assays
- Single-cell encapsulation
- Microreactor screening
- Calibration runs for new pumps or flow controllers

## References

- Anna, S. L., Bontoux, N., & Stone, H. A. (2003). Formation of dispersions using "flow focusing" in microchannels. *Applied Physics Letters*, 82(3), 364–366. [https://doi.org/10.1063/1.1537519](https://doi.org/10.1063/1.1537519)
- Garstecki, P., Stone, H. A., & Whitesides, G. M. (2005). Mechanism for flow-rate controlled breakup in confined geometries: A route to monodisperse emulsions. *Physical Review Letters*, 94(16), 164501.
