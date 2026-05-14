/*
 * verify_layers.js
 *
 * Headless smoke-test of the slicing algorithm used in stl2layers.html.
 * Builds a synthetic stepped-pyramid STL with known heights, runs the
 * heightmap + per-layer thresholding + grey-origin-row pipeline, and
 * asserts properties of the output.
 *
 * Run: node verify_layers.js
 */

const fs = require('fs');
const path = require('path');

// ---- Build a synthetic binary STL: stepped pyramid ----
// Three concentric square steps:
//   z=3 over the inner 20x20 mm square (centered at origin)
//   z=2 over the 60x60 mm square
//   z=1 over the 100x100 mm square
//
// Each step's top face is two triangles. Side walls and bottom are
// included so the height-test (which uses topmost intersected Z) gives
// the right answer at every (X,Y) inside the footprint.

function buildSteppedPyramidSTL() {
    const triangles = [];
    function addQuad(p1, p2, p3, p4, n) {
        triangles.push({ n, v: [p1, p2, p3] });
        triangles.push({ n, v: [p1, p3, p4] });
    }
    function addTopAndWalls(halfX, halfY, z, zBelow) {
        // top face at z
        addQuad([-halfX, -halfY, z], [halfX, -halfY, z],
                [halfX,  halfY, z], [-halfX, halfY, z], [0,0,1]);
        // four side walls down to zBelow
        addQuad([-halfX, -halfY, zBelow], [halfX, -halfY, zBelow],
                [halfX,  -halfY, z], [-halfX, -halfY, z], [0,-1,0]);
        addQuad([halfX, -halfY, zBelow], [halfX, halfY, zBelow],
                [halfX, halfY, z], [halfX, -halfY, z], [1,0,0]);
        addQuad([halfX, halfY, zBelow], [-halfX, halfY, zBelow],
                [-halfX, halfY, z], [halfX, halfY, z], [0,1,0]);
        addQuad([-halfX, halfY, zBelow], [-halfX, -halfY, zBelow],
                [-halfX, -halfY, z], [-halfX, halfY, z], [-1,0,0]);
    }

    // Three steps.
    // Outer 100x100 ring contributes its top face only at z=1
    // (we'll punch the middle out by just adding the inner step on top)
    // For a heightmap test we just need the topmost z to be right —
    // so we add the OUTER step's top as the full 100x100 at z=1, then
    // overlay 60x60 at z=2, then 20x20 at z=3. This is fine even though
    // it's not solid CAD; get_height returns the max.

    addTopAndWalls(50, 50, 1, 0);
    addTopAndWalls(30, 30, 2, 1);
    addTopAndWalls(10, 10, 3, 2);
    // bottom face at z=0
    addQuad([-50, -50, 0], [50, -50, 0],
            [50,   50, 0], [-50, 50, 0], [0,0,-1]);

    // Encode as binary STL.
    const buf = Buffer.alloc(84 + triangles.length * 50);
    buf.write("synthetic stepped pyramid".padEnd(80), 0, 80);
    buf.writeUInt32LE(triangles.length, 80);
    let off = 84;
    for (const t of triangles) {
        buf.writeFloatLE(t.n[0], off); off += 4;
        buf.writeFloatLE(t.n[1], off); off += 4;
        buf.writeFloatLE(t.n[2], off); off += 4;
        for (const v of t.v) {
            buf.writeFloatLE(v[0], off); off += 4;
            buf.writeFloatLE(v[1], off); off += 4;
            buf.writeFloatLE(v[2], off); off += 4;
        }
        buf.writeUInt16LE(0, off); off += 2; // attribute byte count
    }
    return buf;
}

// ---- Inline the slicer logic from stl2layers.html (with file-level globals) ----

let desired_resolution = 200;
let orientation = 0;
let global_minX, global_minY, global_minZ, global_maxX, global_maxY, global_maxZ;
function reset_globals() {
    global_minX = global_minY = global_minZ = 6e8;
    global_maxX = global_maxY = global_maxZ = -6e8;
}

function reorient(v) { /* orientation==0: identity */ }

function makeTri(verts) {
    const t = { vertex: verts.map(v => v.slice()), status: 0 };
    for (const vv of t.vertex) { vv[1] = -vv[1]; reorient(vv); }
    t.minX = Math.min(t.vertex[0][0], t.vertex[1][0], t.vertex[2][0]);
    t.minY = Math.min(t.vertex[0][1], t.vertex[1][1], t.vertex[2][1]);
    t.minZ = Math.min(t.vertex[0][2], t.vertex[1][2], t.vertex[2][2]);
    t.maxX = Math.max(t.vertex[0][0], t.vertex[1][0], t.vertex[2][0]);
    t.maxY = Math.max(t.vertex[0][1], t.vertex[1][1], t.vertex[2][1]);
    t.maxZ = Math.max(t.vertex[0][2], t.vertex[1][2], t.vertex[2][2]);
    global_minX = Math.min(global_minX, t.minX);
    global_minY = Math.min(global_minY, t.minY);
    global_minZ = Math.min(global_minZ, t.minZ);
    global_maxX = Math.max(global_maxX, t.maxX);
    global_maxY = Math.max(global_maxY, t.maxY);
    global_maxZ = Math.max(global_maxZ, t.maxZ);
    return t;
}

function parseBinarySTL(buf) {
    const total = buf.readUInt32LE(80);
    const triangles = [];
    for (let i = 0; i < total; i++) {
        const off = 84 + i * 50;
        const v = [];
        for (let k = 0; k < 3; k++) {
            v.push([
                buf.readFloatLE(off + 12 + k*12),
                buf.readFloatLE(off + 16 + k*12),
                buf.readFloatLE(off + 20 + k*12)
            ]);
        }
        triangles.push(makeTri(v));
    }
    return triangles;
}

let triangles, buckets, l2buckets;

function normalize_design_to_zero() {
    for (const t of triangles) {
        for (let i = 0; i < 3; i++) {
            t.vertex[i][0] -= global_minX;
            t.vertex[i][1] -= global_minY;
            t.vertex[i][2] -= global_minZ;
        }
        t.minX -= global_minX; t.maxX -= global_minX;
        t.minY -= global_minY; t.maxY -= global_minY;
        t.minZ -= global_minZ; t.maxZ -= global_minZ;
    }
    global_maxX -= global_minX;
    global_maxY -= global_minY;
    global_maxZ -= global_minZ;
    global_minX = global_minY = global_minZ = 0;
}

function scale_design(newsize) {
    normalize_design_to_zero();
    const factor = Math.min(newsize / global_maxX, newsize / global_maxY);
    for (const t of triangles) {
        for (let i = 0; i < 3; i++) {
            t.vertex[i][0] *= factor;
            t.vertex[i][1] *= factor;
            t.vertex[i][2] *= factor;
        }
        t.minX *= factor; t.maxX *= factor;
        t.minY *= factor; t.maxY *= factor;
        t.minZ *= factor; t.maxZ *= factor;
    }
    global_maxX *= factor;
    global_maxY *= factor;
    global_maxZ *= factor;
}

function point_to_the_left(X, Y, AX, AY, BX, BY) {
    return (BX-AX)*(Y-AY) - (BY-AY)*(X-AX);
}
function within_triangle(X, Y, t) {
    const d1 = point_to_the_left(X, Y, t.vertex[0][0], t.vertex[0][1], t.vertex[1][0], t.vertex[1][1]);
    const d2 = point_to_the_left(X, Y, t.vertex[1][0], t.vertex[1][1], t.vertex[2][0], t.vertex[2][1]);
    const d3 = point_to_the_left(X, Y, t.vertex[2][0], t.vertex[2][1], t.vertex[0][0], t.vertex[0][1]);
    const has_neg = (d1 < 0) || (d2 < 0) || (d3 < 0);
    const has_pos = (d1 > 0) || (d2 > 0) || (d3 > 0);
    return !(has_neg && has_pos);
}
function calc_Z(X, Y, t) {
    const det = (t.vertex[1][1] - t.vertex[2][1]) * (t.vertex[0][0] - t.vertex[2][0]) +
                (t.vertex[2][0] - t.vertex[1][0]) * (t.vertex[0][1] - t.vertex[2][1]);
    const l1 = ((t.vertex[1][1] - t.vertex[2][1]) * (X - t.vertex[2][0]) +
                (t.vertex[2][0] - t.vertex[1][0]) * (Y - t.vertex[2][1])) / det;
    const l2 = ((t.vertex[2][1] - t.vertex[0][1]) * (X - t.vertex[2][0]) +
                (t.vertex[0][0] - t.vertex[2][0]) * (Y - t.vertex[2][1])) / det;
    const l3 = 1.0 - l1 - l2;
    return l1 * t.vertex[0][2] + l2 * t.vertex[1][2] + l3 * t.vertex[2][2];
}

function get_height_brute(X, Y) {
    let v = 0;
    for (const t of triangles) {
        if (t.minX > X || t.minY > Y || t.maxX < X || t.maxY < Y) continue;
        if (!within_triangle(X, Y, t)) continue;
        const z = calc_Z(X, Y, t);
        if (z > v) v = z;
    }
    return v;
}

function compute_heightmap(W, H) {
    const heights = new Float32Array(W*H);
    for (let Y = 0; Y < H; Y++)
        for (let X = 0; X < W; X++)
            heights[X + Y*W] = get_height_brute(X, Y);
    return heights;
}

function render_layer(heights, W, H, threshold, opts) {
    const px = new Uint8Array(W * H); // grayscale only for testing
    const black = opts.invert ? 255 : 0;
    const white = opts.invert ? 0 : 255;
    for (let i = 0; i < W*H; i++) {
        const isMaterial = heights[i] >= threshold && heights[i] > 1e-6;
        px[i] = isMaterial ? black : white;
    }
    if (opts.originRow !== 'none') {
        const rowY = (opts.originRow === 'top') ? 0 : (H - 1);
        for (let X = 0; X < W; X++) {
            const i = X + rowY * W;
            if (px[i] === black) px[i] = opts.greyLevel;
        }
    }
    return px;
}

// ---- Run test ----

reset_globals();
const stlBuf = buildSteppedPyramidSTL();
fs.writeFileSync(path.join(__dirname, 'test_pyramid.stl'), stlBuf);
triangles = parseBinarySTL(stlBuf);
console.log(`Built test STL: ${triangles.length} triangles`);
console.log(`Raw bounds: X[${global_minX},${global_maxX}] Y[${global_minY},${global_maxY}] Z[${global_minZ},${global_maxZ}]`);

scale_design(desired_resolution);
const W = Math.ceil(global_maxX);
const H = Math.ceil(global_maxY);
console.log(`Scaled: ${W} x ${H} px, Z=${global_maxZ.toFixed(3)}`);
console.log(`Expected: pyramid was 100x100 footprint with z up to 3, so Z should scale to 3*(200/100)=6`);

const heights = compute_heightmap(W, H);

// Sanity checks:
//  - Center pixel should have height ≈ global_maxZ (top of inner 20x20 step)
//  - A pixel near edge but inside footprint should have height ≈ 1/3 of global_maxZ
//    (top of outer 100x100 step at z=1, scaled).
//  - A pixel outside footprint should have height 0.
function check(label, cond) {
    console.log((cond ? 'PASS' : 'FAIL') + ' — ' + label);
    if (!cond) process.exitCode = 1;
}

const cx = Math.floor(W / 2), cy = Math.floor(H / 2);
const hCenter = heights[cx + cy * W];
const hEdge = heights[5 + cy * W];          // near left edge, inside footprint
const hOutside = heights[0 + 0 * W];        // top-left corner — was outside in original coords
console.log(`heights: center=${hCenter.toFixed(2)} edge=${hEdge.toFixed(2)} corner=${hOutside.toFixed(2)} maxZ=${global_maxZ.toFixed(2)}`);

check('center pixel near peak height',
      Math.abs(hCenter - global_maxZ) < 0.5);
check('edge-of-footprint pixel ≈ 1/3 of maxZ (outer step at z=1)',
      Math.abs(hEdge - global_maxZ/3) < 0.5);

// Layer rendering tests
const numLayers = 3;
const dz = global_maxZ / numLayers;
const opts = { originRow: 'top', greyLevel: 128, invert: false };

const layers = [];
for (let k = 0; k < numLayers; k++) {
    const threshold = Math.max(global_maxZ - (k+1)*dz, 1e-6);
    layers.push({ k, threshold, px: render_layer(heights, W, H, threshold, opts) });
}

function blackCount(px) {
    let c = 0;
    for (let i = 0; i < px.length; i++) if (px[i] === 0) c++;
    return c;
}
function greyCount(px) {
    let c = 0;
    for (let i = 0; i < px.length; i++) if (px[i] === 128) c++;
    return c;
}

const b0 = blackCount(layers[0].px);
const b1 = blackCount(layers[1].px);
const b2 = blackCount(layers[2].px);
console.log(`black-pixel counts: layer0=${b0} layer1=${b1} layer2=${b2}`);

check('layer 0 has strictly fewer black pixels than layer 1 (peaks ⊂ middle)',
      b0 < b1);
// Note: with this synthetic STL the outer step fills the entire image exactly,
// so layer 1 (threshold=middle step height) and layer 2 (threshold ≈ 0) are
// identical. Allow ≤ here, then test monotonicity with a stronger probe below.
check('layer 1 has ≤ black pixels than layer 2 (cumulative stack is monotonic)',
      b1 <= b2);
check('layer 2 black pixels > 0 (material exists somewhere)',
      b2 > 0);

// Stronger monotonicity: pick thresholds strictly between step heights.
// Steps are at scaled z = 2, 4, 6 (outer / middle / inner).
//   threshold=5  → only inner step (≈ 40×40 px)
//   threshold=3  → inner + middle    (≈ 120×120 px)
//   threshold=1  → all three steps   (= 200×200 px)
const probeThresholds = [5.0, 3.0, 1.0];
const probeBlacks = probeThresholds.map(thr => {
    const px = render_layer(heights, W, H, thr,
        { originRow: 'none', greyLevel: 128, invert: false });
    return blackCount(px);
});
console.log(`probe black counts at thresholds ${probeThresholds.map(t=>t.toFixed(2)).join(', ')}: ${probeBlacks.join(', ')}`);
check('strict monotonic increase: peaks ⊂ middle ⊂ full silhouette',
      probeBlacks[0] < probeBlacks[1] && probeBlacks[1] < probeBlacks[2]);
// Sanity: roughly 40², 120², 200² (with a few px of triangle-edge slop)
check('layer at z>5 captures only inner step (≈ 1600 ± a few hundred px)',
      Math.abs(probeBlacks[0] - 1600) < 300);
check('layer at z>3 captures inner+middle (≈ 14400 ± a few hundred px)',
      Math.abs(probeBlacks[1] - 14400) < 600);
check('layer at z>1 captures full footprint (= 40000 px)',
      probeBlacks[2] === 40000);

// Origin row check: where layer would be black at Y=0, the row pixels should be 128.
// In our pyramid Y=0 (top of bitmap) is at the edge of the footprint — top edge of
// outer 100x100. The top row should have a stripe of black pixels (now grey) where
// the part footprint exists at that Y row, and white elsewhere.
const topRow = layers[2].px.slice(0, W);
const greyInTopRow = topRow.filter(v => v === 128).length;
const blackInTopRow = topRow.filter(v => v === 0).length;
console.log(`layer 2 top row: grey=${greyInTopRow} black=${blackInTopRow}`);
check('layer 2 top row has NO pure-black pixels (origin fiducial replaces them)',
      blackInTopRow === 0);
check('layer 2 top row HAS grey pixels where part exists',
      greyInTopRow > 0);

// And the row Y=1 (just below origin) should still have plain black pixels.
const row1 = layers[2].px.slice(W, 2*W);
const blackInRow1 = row1.filter(v => v === 0).length;
const greyInRow1 = row1.filter(v => v === 128).length;
console.log(`layer 2 Y=1 row:   grey=${greyInRow1} black=${blackInRow1}`);
check('Y=1 row contains plain black pixels (fiducial only on origin row)',
      blackInRow1 > 0);
check('Y=1 row contains NO grey pixels',
      greyInRow1 === 0);

// Inversion test: re-render layer 2 WITHOUT origin override for both polarities
// so the only difference is the invert flag.
const refOpts = { originRow: 'none', greyLevel: 128, invert: false };
const invOpts = { originRow: 'none', greyLevel: 128, invert: true };
const refLayer = render_layer(heights, W, H, layers[2].threshold, refOpts);
const invLayer = render_layer(heights, W, H, layers[2].threshold, invOpts);
const refBlack = blackCount(refLayer);                              // material count
const invBlack = blackCount(invLayer);                              // = 0 count = non-material
const invWhite = invLayer.filter(v => v === 255).length;            // = material count
console.log(`reference layer 2 (no origin row): black=${refBlack}`);
console.log(`inverted layer 2 (no origin row):  '0'=${invBlack} '255'=${invWhite}`);
check('invert: pixels valued 0 in inverted = pixels valued 255 in reference',
      invBlack === (W*H - refBlack));
check('invert: pixels valued 255 in inverted = pixels valued 0 in reference',
      invWhite === refBlack);

console.log(process.exitCode ? '\nFAILED' : '\nALL CHECKS PASSED');
