# Getting Started

This guide walks you from "I just discovered this library" to "I've generated and exported my first chip" in about 15 minutes.

## What you need

- An Onshape account ([free hobbyist accounts available](https://www.onshape.com/))
- A web browser (Onshape runs in-browser)
- For physical fabrication, the equipment appropriate to your chosen fabrication method (a Formlabs SLA printer for the Flexdym workflow, etc.) — but you don't need this just to use the CAD library

No software installation is required. FeatureScript runs entirely inside Onshape.

## Step 1: Create an Onshape document

1. Sign in to [onshape.com](https://www.onshape.com/)
2. Click **Create** → **Document**
3. Name it whatever you like (e.g., "Microfluidic Library Test")

Your new document opens with a single Part Studio tab.

## Step 2: Add a Feature Studio

A Feature Studio is where FeatureScript code lives.

1. Click the **+** button at the bottom of the screen (next to your Part Studio tab)
2. Select **Feature Studio**
3. A new tab appears containing a default empty Feature Studio

## Step 3: Paste in a primitive

1. From this repository, open a `.fs` file in [`featurescript/`](../featurescript/) — for example, `flowFocusingDropletGenerator.fs`
2. Copy the entire file contents
3. In Onshape, select all the existing text in your Feature Studio (Ctrl+A or Cmd+A) and paste in the FeatureScript code (replacing the default content)
4. Click the **Commit** button (top of the Feature Studio)

The code compiles. If there are no errors, you'll see "Result: Regeneration complete" in the FeatureScript notices panel. If there are errors, the Onshape FS version may have changed since the file was last tested — see the troubleshooting section below.

## Step 4: Add the custom feature in a Part Studio

1. Switch to your Part Studio tab
2. In the feature toolbar (top of the Part Studio), find the custom features icon — it looks like a puzzle piece or a wrench. Click it.
3. Your newly committed feature appears in the dropdown list (e.g., "Flow-Focusing Droplet Generator")
4. Click it. A dialog opens with all the parameters.

## Step 5: Configure the chip

1. The first parameter is "Sketch plane" — click in your viewport and select the **Top plane** (one of the default planes in any Onshape document, visible as a translucent rectangle through the origin)
2. The other parameters have defaults that produce a sensible chip. Look through them — every dimension is editable.
3. Adjust any parameters you want to change
4. Click the green **✓** to accept

The 3D geometry is generated. It may appear small at default zoom — press **F** to fit-view, or use the named view cube (top-right) to set an isometric or top-down view.

## Step 6: Export to STL

1. In the Part Studio, find the **Parts** list (bottom-left panel — should show 1 part)
2. Right-click the part → **Export**
3. Settings:
   - Format: **STL**
   - STL Format: **Binary**
   - Units: **Millimeter** (critical — exporting in meters will produce a 1000× too-large STL)
   - Resolution: **Fine** (microfluidic features need fine tessellation)
4. Click **OK**

The STL downloads to your browser's default download folder. It's ready to send to a 3D printer or to whatever other fabrication path your chosen primitive targets.

## Step 7 (optional): Print and use the chip

This depends on the fabrication method the primitive targets. See the relevant guide:

- [Flexdym hot embossing on Formlabs](fabrication-methods/flexdym.md)
- (Other methods to be added)

## Troubleshooting

### "Variable XYZ not found" on commit

Means the FS file expects an Onshape standard library identifier that isn't available in your current Onshape version. Most often this is a version mismatch. Check the first line of the `.fs` file — it should read something like `FeatureScript 2931;`. Compare to what Onshape inserts in a fresh blank Feature Studio. If they differ, update the file's version line to match yours and retry.

If that doesn't fix it, the standard library API may have changed. Open an issue with the specific error message and your Onshape version.

### "Precondition of newSketchOnPlane failed"

This is a known historical issue. The current files in this repo should use `newSketch` (which accepts a Query) rather than `newSketchOnPlane` (which accepts a Plane). If you're seeing this error in a recent file, it's a regression — please file an issue.

### Geometry doesn't appear

The most common reason: microfluidic features are small, and the default Onshape view zoom may make them invisible. Press **F** to fit-view. If you still don't see anything, check the FeatureScript notices panel for errors.

### Parameter dialog has wrong default values

Bounds specs in FeatureScript control defaults via the middle value of the `[min, default, max]` array. If you want to change defaults, edit the relevant `*_BOUNDS` constant near the bottom of the FS file.

### The custom feature isn't in the dropdown

Make sure you committed the Feature Studio (clicking Commit, not just typing). The custom feature only becomes available to Part Studios after the FS code has been committed without errors.

## Next steps

- Browse the [primitives documentation](primitives/) to see what other geometries are available
- Read the [design conventions](design-conventions.md) to understand the patterns shared across primitives
- Try the [LLM-assisted development workflow](llm-assisted-development.md) to build new primitives for your own needs
- If you want to contribute, see [CONTRIBUTING.md](../CONTRIBUTING.md)
