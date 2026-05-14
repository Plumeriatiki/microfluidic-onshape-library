# Tools

Companion tools for the Microfluidic Onshape Library. Use them once you've designed a primitive in Onshape and exported its STL.

## `stl2layers.html`

Browser-only tool that converts a primitive's exported STL into a stack of per-depth-layer bitmap PNGs. Each PNG is the part's silhouette at one Z threshold — black where material exists at that depth or above, white elsewhere. The bitmap's first row is rendered at 50% grey as a positional fiducial for the laser pipeline.

Designed to drive multi-pass fiber-laser ablation programs: layer 0 is the topmost slice (shallow features only), the last layer is the full silhouette. Run each PNG through your laser controller in sequence at calibrated fluence/depth settings.

**Usage:**

1. Open `stl2layers.html` in any modern browser (double-click in Finder, no server needed).
2. Set orientation, resolution, depth-layer count, origin-row mode, and polarity in the form.
3. Drop an STL into the file picker.
4. Wait for parsing + per-layer rendering (5–30 seconds for typical chip STLs at 2048-px resolution).
5. Click **Download Layer Stack (.zip)** to get all per-layer PNGs in one zip.

**Dependencies:** Loads [JSZip](https://stuk.github.io/jszip/) from cdnjs.cloudflare.com to bundle the output zip. Requires internet access on first load; the browser caches it after that.

**Defaults chosen for typical chip workflows:**

- Resolution: **2048 px** along the longest dimension (~20 µm/pixel on a 40 mm chip)
- Depth offset: **50%** — skips the bulk substrate so layer thresholds concentrate on the cut features
- Layer count: **10** — a starting point; increase to match your laser's depth-per-pass calibration
- Origin row: **Top row (Y=0)** at **128 (50% grey)**

**License:** GPL-3.0, inherited from the upstream [FenrusCNCtools/stl2png](https://github.com/fenrus75/FenrusCNCtools) (Arjan van de Ven). The per-depth-layer output and origin-row fiducial modifications are released under the same license. The rest of the library is MIT — only this tool and its derivatives are GPL-3.0.

## `verify_layers.js`

Node-based smoke test for the slicer algorithm in `stl2layers.html`. Builds a synthetic stepped-pyramid STL with known step heights and asserts properties of the layer output: heightmap correctness, layer monotonicity, origin-row fiducial behavior, polarity inversion.

**Usage:** `node verify_layers.js` from this folder. Requires Node 18+ (uses `Buffer.writeFloatLE` and modern JavaScript).

Useful if you modify the slicer logic in `stl2layers.html` and want to verify changes headlessly before testing in the browser. The synthetic pyramid is a good fixture because every threshold's expected pixel count is computable analytically — fail messages are specific enough to point at the regression.

## Related

- The companion FeatureScript primitive `featurescript/layerStack.fs` emits per-Z-slice **sketches** inside Onshape, which export cleanly as DXF for vector-input lasers. Use this instead of `stl2layers.html` if your laser controller accepts DXF and you'd rather skip the bitmap roundtrip.
