# Microfluidic Onshape Library

A growing library of parametric microfluidic CAD primitives for [Onshape](https://www.onshape.com/), implemented as custom features in FeatureScript. Designed to make microfluidic chip design fast, reproducible, and fabrication-aware — across multiple fabrication routes from Flexdym embossing to direct SLA print to fiber-laser-ablated stainless steel.

> **Status:** Early release. Two primitives currently published (flow-focusing droplet generator, hyperbolic wet-spinning device). Several additional primitives — including encapsulated-dope pultrusion variants for SLA-printed and laser-ablated steel chips — are in active prototype development and will be contributed back as they stabilize.

## Why this library exists

Microfluidic chip design has a great deal of repetitive geometry: flow-focusing junctions, hyperbolic tapers, serpentine mixers, port pads, alignment features, draft angles. Drawing each of these from scratch in CAD is slow, error-prone, and produces non-parametric files that resist iteration.

This library provides those geometries as Onshape custom features. Each primitive is:

- **Parametric** — every dimension exposed as a labeled dialog input
- **Validated** — physical constraints enforced (e.g., orifice cannot be wider than the channel feeding it)
- **Fabrication-aware** — draft angles, port pads, substrate sizing, and feature minimums chosen for the target manufacturing method
- **Composable** — primitives follow shared coordinate and unit conventions so they can be combined

A working chip can be configured in seconds, modified by changing a single number, and exported to STL for fabrication.

## Primitives currently included

### Flow-Focusing Droplet Generator
The canonical flow-focusing geometry — a dispersed-phase channel meets two perpendicular continuous-phase channels at an orifice, producing droplets at a controllable size. Designed for Flexdym hot embossing on Formlabs-printed molds.

### Hyperbolic Wet-Spinning Device
A biomimetic protein fiber spinning chip. A hyperbolic taper aligns dope chains via constant extensional strain rate (mimicking the spider major ampullate spinning duct, after [Kojic et al. 2006](https://doi.org/10.1242/jeb.02466) and related work). Side-acid inlets trigger pH-driven coagulation in a parameterized mixing region. The nascent fiber emerges from a nozzle at the chip edge for pultrusion. Optional observation window for in-process microscopy.

See [`docs/primitives/`](docs/primitives/) for full parameter documentation of each primitive.

## Quick start

### Using the existing primitives

1. Open Onshape (free hobbyist accounts are available at [onshape.com](https://www.onshape.com/))
2. Create a new document
3. Add a **Feature Studio** tab
4. Copy the contents of any `.fs` file from [`featurescript/`](featurescript/) into the Feature Studio
5. Click **Commit**
6. Add a **Part Studio** tab
7. In the feature toolbar, click the custom features icon — your new primitive appears in the dropdown
8. Click the primitive, fill out the dialog, accept
9. Right-click the resulting part → Export → STL → millimeters → Fine resolution

The output STL is ready for the fabrication path the primitive targets.

### Designing a new primitive with LLM assistance

This library was built using LLM-assisted FeatureScript development — Claude (or a similar model) writes the FeatureScript, the user iterates against the Onshape compiler. The methodology is documented in [`docs/llm-assisted-development.md`](docs/llm-assisted-development.md), and reusable "skill" files for the LLM are provided in [`skills/`](skills/).

To use the methodology:

1. Open a conversation with Claude (or your preferred LLM with file attachment support)
2. Attach the relevant skill files from [`skills/`](skills/) — typically the base skill plus the relevant fabrication method skill
3. Describe the chip you want in plain English, with as much physical / biological context as you can provide
4. Iterate: paste generated code into Onshape, send compile errors and rendering screenshots back, refine until the geometry is correct

Typical primitive development time using this approach: 1–3 hours including iteration. Convergence to a clean-compile + valid-geometry primitive usually takes 4–8 iterations.

## Fabrication methods

Each primitive is designed for a specific fabrication workflow. Method-specific design constraints (minimum feature sizes, draft angles, materials, port handling) are documented separately:

| Method | Status | Best for |
|---|---|---|
| [Flexdym hot embossing](docs/fabrication-methods/flexdym.md) | Documented | Rapid prototyping with frequent design iteration, biology-compatible chemistries, optical clarity |
| Direct Formlabs SLA print (single-piece or two-piece + cover) | Prototype | Channels ≥ ~150 µm, single-step fabrication with no embossing, chemistries compatible with Clear / HT / BioMed Clear resins |
| Fiber-laser ablation of stainless steel + PSA tape lamination | Prototype | Rigid, reusable chips; harsh chemistries (formic acid, HFIP, strong acid / base); features down to ~100 µm on ultrafast fiber laser systems |
| [Machined glass / aluminum slides](docs/fabrication-methods/machined-slides.md) | Stub | High-pressure work, harsh chemistries, reusable fixtures via subtractive machining |
| [Pulled glass capillary fixturing](docs/fabrication-methods/glass-capillary.md) | Stub | True 3D coaxial geometries (Utada-Weitz devices) |

The two prototype methods are in active lab use but not yet written up in `docs/fabrication-methods/`. Skill files and worked-example primitives will land when those workflows stabilize.

### STL → per-depth-layer bitmap pipeline (for laser workflows)

For the fiber-laser ablation path, a companion browser tool [`tools/stl2layers.html`](tools/stl2layers.html) converts a primitive's exported STL into a stack of per-depth-layer bitmap PNGs. Each bitmap drives one raster pass of the laser at a calibrated fluence and depth, with the bitmap's first row rendered at 50% grey as a positional fiducial for the laser pipeline. The slicer is a fork of [FenrusCNCtools/stl2png](https://github.com/fenrus75/FenrusCNCtools) adapted for the multi-depth raster workflow; the underlying slicing algorithm is preserved unchanged from the original GPL-3.0 release. See [`tools/README.md`](tools/README.md) for full usage notes.

For vector-input lasers, the companion FeatureScript primitive [`featurescript/layerStack.fs`](featurescript/layerStack.fs) emits per-Z-slice sketches inside Onshape that can be exported as DXF directly.

## Repository structure

```
microfluidic-onshape-library/
├── README.md                          ← you are here
├── LICENSE                            ← MIT
├── CITATION.cff                       ← academic citation metadata
├── CONTRIBUTING.md                    ← how to contribute primitives or methods
├── docs/
│   ├── getting-started.md             ← longer-form quickstart
│   ├── design-conventions.md          ← cross-primitive standards
│   ├── llm-assisted-development.md    ← the AI-assisted workflow
│   ├── primitives/                    ← per-primitive documentation
│   └── fabrication-methods/           ← per-method documentation
├── skills/                            ← LLM context files
│   ├── microfluidic-design-onshape-base.md
│   ├── microfluidic-fab-flexdym.md
│   ├── microfluidic-fab-machined-slides.md
│   └── microfluidic-fab-glass-capillary.md
├── featurescript/                     ← the FeatureScript source files
│   ├── flowFocusingDropletGenerator.fs
│   ├── hyperbolicSpinningDevice.fs
│   └── layerStack.fs                  ← Z-slice sketch emitter for DXF laser workflows
├── tools/                             ← companion tools for the fab pipeline
│   ├── stl2layers.html                ← STL → per-depth-layer bitmap stack (laser raster)
│   ├── verify_layers.js               ← Node smoke test for the slicer
│   └── README.md
├── examples/                          ← reference STL exports of generated chips
└── images/                            ← screenshots and diagrams for docs
```

## Methodology — LLM-assisted CAD primitive development

The development of this library uses a tight iteration loop between an LLM (Anthropic's Claude) and the Onshape FeatureScript compiler. The model writes FeatureScript code; the user pastes it into Onshape and forwards back any compile errors or rendering issues; the model corrects and ships the next version. Typical convergence to a working primitive takes 4–8 iterations.

The "skill" files in [`skills/`](skills/) capture lessons learned from this process — FeatureScript syntax patterns, common pitfalls, microfluidic design conventions — in a format that can be loaded into a new LLM conversation to bootstrap a productive design session. The base skill in particular accumulates hard-won learnings about FeatureScript gotchas; recent additions include the explicit `opBoolean SUBTRACTION` pattern for cutting recessed features (opExtrude with `operationType: REMOVE` can silently no-op on multi-region sketches, leading to chips that export as featureless blocks).

Future contributors using Claude or any comparably capable LLM with file attachments can extend the library without retracing the same learning curve. See [`docs/llm-assisted-development.md`](docs/llm-assisted-development.md) for the full workflow.

## Citing this work

If you use this library in your research, please cite it via the [`CITATION.cff`](CITATION.cff) file. GitHub will render a "Cite this repository" button in the sidebar that produces APA, BibTeX, and other formats.

## Contributing

Contributions are welcome — additional primitives, new fabrication method documentation, bug reports, suggested improvements. See [`CONTRIBUTING.md`](CONTRIBUTING.md) for guidelines.

The library is intentionally extensible: each primitive is a self-contained FeatureScript file following the conventions documented in [`docs/design-conventions.md`](docs/design-conventions.md), and each fabrication method is a self-contained markdown file in [`docs/fabrication-methods/`](docs/fabrication-methods/) with a parallel skill file in [`skills/`](skills/).

## License

MIT for the bulk of the library — see [`LICENSE`](LICENSE). The STL slicer in [`tools/stl2layers.html`](tools/stl2layers.html) is forked from [FenrusCNCtools](https://github.com/fenrus75/FenrusCNCtools) and retains its original GPL-3.0 license; the multi-depth-layer and fiducial-row modifications are released under the same terms. The `tools/verify_layers.js` test suite is GPL-3.0 by association.

## Acknowledgments

This work was developed within the [Impossible Fibers](https://impossiblefibers.com) program, an [Astera Institute](https://astera.org) residency focused on biomimetic protein fiber manufacturing. The Astera Institute supports open-source scientific tooling as part of its mission, and this library is released in that spirit.

We additionally acknowledge:

- [Onshape](https://www.onshape.com/) for making FeatureScript a powerful, open extensibility layer for parametric CAD
- [Eden Microfluidics](https://www.edenmicrofluidics.com/) for the Flexdym hot embossing system that informs our primary fabrication workflow
- [Formlabs](https://formlabs.com/) for the SLA printers and resin chemistries that enable our direct-print workflow
- [FenrusCNCtools](https://github.com/fenrus75/FenrusCNCtools) for the open-source STL-to-PNG slicer that the laser-pipeline tooling is built on
- The broader microfluidics community whose published work — particularly that of the Whitesides, Quake, Stone, Weitz, and Rising groups — provides the geometric and physical basis for the primitives included here

## Selected references

The primitives in this library are informed by the following work:

- Whitesides, G. M. (2006). The origins and the future of microfluidics. *Nature*, 442, 368–373.
- Anna, S. L., Bontoux, N., & Stone, H. A. (2003). Formation of dispersions using "flow focusing" in microchannels. *Applied Physics Letters*, 82(3), 364–366.
- Utada, A. S., et al. (2005). Monodisperse double emulsions generated from a microcapillary device. *Science*, 308, 537–541.
- Kojic, N., Kojic, M., Gudlavalleti, S., & McKinley, G. (2004). Solvent removal during synthetic and Nephila fiber spinning. *Biomacromolecules*, 5(5), 1698–1707.
- Rising, A., & Johansson, J. (2015). Toward spinning artificial spider silk. *Nature Chemical Biology*, 11(5), 309–315.
- Andersson, M., et al. (2017). Biomimetic spinning of artificial spider silk from a chimeric minispidroin. *Nature Chemical Biology*, 13, 262–264.
- Stroock, A. D., et al. (2002). Chaotic mixer for microchannels. *Science*, 295, 647–651.

Each primitive's documentation in [`docs/primitives/`](docs/primitives/) cites the specific literature most relevant to its design.
