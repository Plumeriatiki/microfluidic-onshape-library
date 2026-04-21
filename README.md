# Microfluidic Onshape Library

A growing library of parametric microfluidic CAD primitives for [Onshape](https://www.onshape.com/), implemented as custom features in FeatureScript. Designed to make microfluidic chip design fast, reproducible, and fabrication-aware.

> **Status:** Early release. Two primitives currently published (flow-focusing droplet generator, hyperbolic wet-spinning device), both targeting the Flexdym hot embossing workflow. Additional primitives and fabrication methods in active development.

## Why this library exists

Microfluidic chip design has a great deal of repetitive geometry: flow-focusing junctions, hyperbolic tapers, serpentine mixers, port pads, alignment features, draft angles. Drawing each of these from scratch in CAD is slow, error-prone, and produces non-parametric files that resist iteration.

This library provides those geometries as Onshape custom features. Each primitive is:

- **Parametric** — every dimension exposed as a labeled dialog input
- **Validated** — physical constraints enforced (e.g., orifice cannot be wider than the channel feeding it)
- **Fabrication-aware** — draft angles, port pads, and substrate sizing built in for the target manufacturing method
- **Composable** — primitives follow shared coordinate and unit conventions so they can be combined

A working chip can be configured in seconds, modified by changing a single number, and exported to STL for fabrication.

## Primitives currently included

### Flow-Focusing Droplet Generator
The canonical flow-focusing geometry — a dispersed-phase channel meets two perpendicular continuous-phase channels at an orifice, producing droplets at a controllable size. Designed for Flexdym hot embossing on Formlabs-printed molds.

### Hyperbolic Wet-Spinning Device
A biomimetic protein fiber spinning chip. A hyperbolic taper aligns dope chains via constant extensional strain rate (mimicking the spider major ampullate spinning duct, after [Kojic et al. 2006](https://doi.org/10.1242/jeb.02466) and related work). Side-acid inlets trigger pH-driven coagulation in a parameterized mixing region. The nascent fiber emerges from a nozzle at the chip edge for pulltrusion. Optional observation window for in-process microscopy.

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

The output STL is ready for 3D printing (or whatever fabrication path the primitive targets).

### Designing a new primitive with LLM assistance

This library was built using LLM-assisted FeatureScript development — Claude (or a similar model) writes the FeatureScript, the user iterates against the Onshape compiler. The methodology is documented in [`docs/llm-assisted-development.md`](docs/llm-assisted-development.md), and reusable "skill" files for the LLM are provided in [`skills/`](skills/).

To use the methodology:

1. Open a conversation with Claude (or your preferred LLM with file attachment support)
2. Attach the relevant skill files from [`skills/`](skills/) — typically the base skill plus the relevant fabrication method skill
3. Describe the chip you want in plain English, with as much physical/biological context as you can provide
4. Iterate: paste generated code into Onshape, send compile errors back, refine until the geometry is correct

Typical primitive development time using this approach: 1–3 hours including iteration.

## Fabrication methods

Each primitive is designed for a specific fabrication workflow. Method-specific design constraints (minimum feature sizes, draft angles, materials, port handling) are documented separately:

| Method | Status | Best for |
|---|---|---|
| [Flexdym hot embossing](docs/fabrication-methods/flexdym.md) | Documented | Rapid prototyping, biology-compatible work, optical clarity |
| [Machined glass/aluminum slides](docs/fabrication-methods/machined-slides.md) | Stub | High-pressure work, harsh chemistries, reusable fixtures |
| [Pulled glass capillary fixturing](docs/fabrication-methods/glass-capillary.md) | Stub | True 3D coaxial geometries (Utada-Weitz devices) |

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
├── examples/                          ← reference STL exports of generated chips
└── images/                            ← screenshots and diagrams for docs
```

## Methodology — LLM-assisted CAD primitive development

The development of this library used a tight iteration loop between an LLM (Anthropic's Claude) and the Onshape FeatureScript compiler. The model writes FeatureScript code; the user pastes it into Onshape and forwards back any compile errors or rendering issues; the model corrects and ships the next version. Typical convergence to a working primitive takes 4–8 iterations.

The "skill" files in [`skills/`](skills/) capture the lessons learned from this process — FeatureScript syntax patterns, common pitfalls, microfluidic design conventions — in a format that can be loaded into a new LLM conversation to bootstrap a productive design session. This means future contributors (using Claude or any comparably capable LLM with file attachments) can extend the library without retracing the same learning curve.

If you want to use this methodology to build new primitives, see [`docs/llm-assisted-development.md`](docs/llm-assisted-development.md).

## Citing this work

If you use this library in your research, please cite it via the [`CITATION.cff`](CITATION.cff) file. GitHub will render a "Cite this repository" button in the sidebar that produces APA, BibTeX, and other formats.

## Contributing

Contributions are welcome — additional primitives, new fabrication method documentation, bug reports, suggested improvements. See [`CONTRIBUTING.md`](CONTRIBUTING.md) for guidelines.

The library is intentionally extensible: each primitive is a self-contained FeatureScript file following the conventions documented in [`docs/design-conventions.md`](docs/design-conventions.md), and each fabrication method is a self-contained markdown file in [`docs/fabrication-methods/`](docs/fabrication-methods/) with a parallel skill file in [`skills/`](skills/).

## License

MIT — see [`LICENSE`](LICENSE).

## Acknowledgments

This work was developed within the [Impossible Fibers](https://impossiblefibers.com) program, an [Astera Institute](https://astera.org) residency focused on biomimetic protein fiber manufacturing. The Astera Institute supports open-source scientific tooling as part of its mission, and this library is released in that spirit.

We additionally acknowledge:

- [Onshape](https://www.onshape.com/) for making FeatureScript a powerful, open extensibility layer for parametric CAD
- [Eden Microfluidics](https://www.edenmicrofluidics.com/) for the Flexdym hot embossing system that informs our primary fabrication workflow
- The broader microfluidics community whose published work — particularly that of the Whitesides, Quake, Stone, Weitz, and Rising groups — provides the geometric and physical basis for the primitives included here

## Selected references

The primitives in this library are informed by the following work:

- Whitesides, G. M. (2006). The origins and the future of microfluidics. *Nature*, 442, 368–373.
- Anna, S. L., Bontoux, N., & Stone, H. A. (2003). Formation of dispersions using "flow focusing" in microchannels. *Applied Physics Letters*, 82(3), 364–366.
- Utada, A. S., et al. (2005). Monodisperse double emulsions generated from a microcapillary device. *Science*, 308, 537–541.
- Kojic, N., Kojic, M., Gudlavalleti, S., & McKinley, G. (2004). Solvent removal during synthetic and Nephila fiber spinning. *Biomacromolecules*, 5(5), 1698–1707.
- Rising, A., & Johansson, J. (2015). Toward spinning artificial spider silk. *Nature Chemical Biology*, 11(5), 309–315.
- Andersson, M., et al. (2017). Biomimetic spinning of artificial spider silk from a chimeric minispidroin. *Nature Chemical Biology*, 13, 262–264.

Each primitive's documentation in [`docs/primitives/`](docs/primitives/) cites the specific literature most relevant to its design.
