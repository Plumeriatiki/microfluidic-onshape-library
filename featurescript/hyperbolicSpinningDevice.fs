FeatureScript 2931;
import(path : "onshape/std/common.fs", version : "2931.0");

/**
 * Hyperbolic-Taper Wet-Spinning Device (Pulltrusion)  v0.2
 *
 * Changes in v0.2:
 *   - Added optional observation window parameter group
 *   - Window can be placed anywhere along the channel (offset parameter)
 *   - Three window shapes supported: rectangle, circle, or stadium
 *   - Window width/length fully parameterized
 *
 * Purpose:
 *   Microfluidic mold for biomimetic protein fiber wet-spinning via the
 *   "artificial spinning duct" approach: spinning dope enters a hyperbolic
 *   contraction for flow alignment (constant extensional strain rate, as
 *   in the spider major ampullate duct), then acid is introduced through
 *   symmetric side inlets to trigger pH-induced coagulation, and the
 *   nascent fiber exits the nozzle horizontally for pulltrusion.
 *
 *   Designed for Formlabs High Temp Resin printing + Flexdym hot embossing,
 *   matching the workflow of the flow-focusing droplet generator primitive.
 *
 * Flow layout (plan view, looking down):
 *
 *     DOPE IN                                                FIBER OUT
 *        |                                                       |
 *        v                                                       v
 *     (pad)===[HYPERBOLIC TAPER]===[MIX]====[NOZZLE]===[EXIT]===> chip edge
 *                                    ^
 *                                    |  (+ symmetric pairs)
 *                                 (pad)
 *                                  ACID
 *                                  (pad)
 *                                    |
 *                                    v
 *
 *   The dope channel runs along +X. Acid inlets come in from +Y and -Y
 *   in symmetric pairs upstream of the nozzle, so acid mixes into the
 *   dope stream during the mix region before final exit.
 *
 * References (for the geometry convention):
 *   - Kojic et al. 2006, "The flow of silk dope through the spider
 *     major ampullate duct"
 *   - Rising & Johansson 2015, "Toward spinning artificial spider silk"
 *   - Oberpenning et al. biomimetic silk spinning work
 *   - James/Shaqfeh hyperbolic contraction rheometry
 */

const um = 1e-6 * meter;

// Observation window shape options
export enum WindowShape
{
    annotation { "Name" : "Rectangle" }
    RECTANGLE,
    annotation { "Name" : "Circle" }
    CIRCLE,
    annotation { "Name" : "Stadium (rounded rectangle)" }
    STADIUM
}

annotation { "Feature Type Name" : "Hyperbolic Wet-Spinning Device",
             "Feature Type Description" : "Biomimetic wet-spinning microfluidic mold: hyperbolic taper for flow alignment, pH-triggered coagulation via side acid inlets, horizontal nozzle exit for pulltrusion. For Formlabs High Temp + Flexdym hot embossing." }
export const hyperbolicSpinningDevice = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Sketch plane",
                     "Filter" : GeometryType.PLANE,
                     "MaxNumberOfPicks" : 1 }
        definition.sketchPlane is Query;

        annotation { "Group Name" : "Dope channel & taper", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Dope inlet width (w0)" }
            isLength(definition.dopeInletWidth, DOPE_INLET_WIDTH_BOUNDS);

            annotation { "Name" : "Dope inlet length" }
            isLength(definition.dopeInletLength, INLET_LENGTH_BOUNDS);

            annotation { "Name" : "Taper final width (w1)" }
            isLength(definition.taperFinalWidth, TAPER_FINAL_WIDTH_BOUNDS);

            annotation { "Name" : "Taper length (L)" }
            isLength(definition.taperLength, TAPER_LENGTH_BOUNDS);

            annotation { "Name" : "Taper sample points" }
            isInteger(definition.taperSamples, TAPER_SAMPLE_BOUNDS);
        }

        annotation { "Group Name" : "Acid inlets & mixing", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Acid inlet pairs" }
            isInteger(definition.acidPairCount, ACID_PAIR_BOUNDS);

            annotation { "Name" : "Acid inlet width" }
            isLength(definition.acidInletWidth, ACID_INLET_WIDTH_BOUNDS);

            annotation { "Name" : "Acid inlet length" }
            isLength(definition.acidInletLength, INLET_LENGTH_BOUNDS);

            annotation { "Name" : "Distance from taper exit to first acid pair" }
            isLength(definition.acidUpstreamOffset, MIX_LENGTH_BOUNDS);

            annotation { "Name" : "Spacing between acid pairs" }
            isLength(definition.acidPairSpacing, MIX_LENGTH_BOUNDS);

            annotation { "Name" : "Mixing length (last acid pair to nozzle start)" }
            isLength(definition.mixingLength, MIX_LENGTH_BOUNDS);
        }

        annotation { "Group Name" : "Nozzle & exit", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Nozzle width" }
            isLength(definition.nozzleWidth, NOZZLE_WIDTH_BOUNDS);

            annotation { "Name" : "Nozzle throat length" }
            isLength(definition.nozzleLength, NOZZLE_LENGTH_BOUNDS);

            annotation { "Name" : "Exit channel length (nozzle to chip edge)" }
            isLength(definition.exitLength, EXIT_LENGTH_BOUNDS);

            annotation { "Name" : "Exit channel width" }
            isLength(definition.exitWidth, EXIT_WIDTH_BOUNDS);

            annotation { "Name" : "Channel height (Z)" }
            isLength(definition.channelHeight, CHANNEL_HEIGHT_BOUNDS);
        }

        annotation { "Group Name" : "Observation window", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Add observation window", "Default" : false }
            definition.addWindow is boolean;

            if (definition.addWindow)
            {
                annotation { "Name" : "Window shape" }
                definition.windowShape is WindowShape;

                annotation { "Name" : "Window width (perpendicular to flow)" }
                isLength(definition.windowWidth, WINDOW_WIDTH_BOUNDS);

                annotation { "Name" : "Window length (along flow)" }
                isLength(definition.windowLength, WINDOW_LENGTH_BOUNDS);

                annotation { "Name" : "Window center offset from nozzle entry" }
                isLength(definition.windowOffset, WINDOW_OFFSET_BOUNDS);
            }
        }

        annotation { "Group Name" : "Port pads", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Include port pads", "Default" : true }
            definition.addPortPads is boolean;

            if (definition.addPortPads)
            {
                annotation { "Name" : "Port punch diameter" }
                isLength(definition.punchDiameter, PUNCH_DIAMETER_BOUNDS);

                annotation { "Name" : "Pad margin around punch" }
                isLength(definition.padMargin, PAD_MARGIN_BOUNDS);
            }
        }

        annotation { "Group Name" : "Fabrication", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Draft angle (per side)" }
            isAngle(definition.draftAngle, DRAFT_BOUNDS);

            annotation { "Name" : "Add substrate block", "Default" : true }
            definition.addSubstrate is boolean;

            if (definition.addSubstrate)
            {
                annotation { "Name" : "Substrate margin" }
                isLength(definition.substrateMargin, SUBSTRATE_MARGIN_BOUNDS);

                annotation { "Name" : "Substrate thickness" }
                isLength(definition.substrateThickness, SUBSTRATE_THICKNESS_BOUNDS);
            }

            annotation { "Name" : "Add alignment fiducials", "Default" : false }
            definition.addFiducials is boolean;

            if (definition.addFiducials)
            {
                annotation { "Name" : "Fiducial diameter" }
                isLength(definition.fiducialDiameter, FIDUCIAL_DIAMETER_BOUNDS);

                annotation { "Name" : "Fiducial height" }
                isLength(definition.fiducialHeight, FIDUCIAL_HEIGHT_BOUNDS);
            }
        }
    }
    //============================== BODY ==============================
    {
        // ---- unpack ----
        const w0 = definition.dopeInletWidth;
        const wT = definition.taperFinalWidth;
        const L  = definition.taperLength;
        const nSamples = definition.taperSamples;

        const lDope = definition.dopeInletLength;

        const nPairs  = definition.acidPairCount;
        const wAcid   = definition.acidInletWidth;
        const lAcid   = definition.acidInletLength;
        const aOffset = definition.acidUpstreamOffset;
        const aSpacing = definition.acidPairSpacing;
        const lMix    = definition.mixingLength;

        const wN = definition.nozzleWidth;
        const lN = definition.nozzleLength;
        const wE = definition.exitWidth;
        const lE = definition.exitLength;
        const h  = definition.channelHeight;

        const draft = definition.draftAngle;

        // ---- validate ----
        if (wT >= w0)
            throw regenError("Taper final width must be less than dope inlet width.",
                             ["taperFinalWidth", "dopeInletWidth"]);
        if (wN > wT)
            throw regenError("Nozzle width should be ≤ taper final width.",
                             ["nozzleWidth", "taperFinalWidth"]);
        if (wE < wN)
            throw regenError("Exit channel width must be ≥ nozzle width.",
                             ["exitWidth", "nozzleWidth"]);

        // =================================================================
        // Build key axial coordinates along the flow direction (+X)
        // =================================================================
        // x=0 is the START of the dope inlet (leftmost point of channel)
        const xDopeStart   = 0 * meter;
        const xTaperStart  = xDopeStart + lDope;
        const xTaperEnd    = xTaperStart + L;
        // Acid inlet pair centers downstream of taper exit
        // First pair at xTaperEnd + aOffset, subsequent pairs spaced by aSpacing
        const xMixEnd      = xTaperEnd + aOffset + (nPairs - 1) * aSpacing + lMix;
        const xNozzleStart = xMixEnd;
        const xNozzleEnd   = xNozzleStart + lN;
        const xExitEnd     = xNozzleEnd + lE;

        // =================================================================
        // Build the centerline-top and centerline-bottom y profiles
        // for the MAIN DOPE CHANNEL (walks clockwise around half-outline)
        // =================================================================
        // We'll build the top half profile (y >= 0) as a list of points,
        // then mirror for the bottom.

        var topPts = [];

        // Start at the upstream end of the dope inlet, top-left corner
        topPts = append(topPts, vector(xDopeStart, w0 / 2));
        // Along top of dope inlet until taper start
        topPts = append(topPts, vector(xTaperStart, w0 / 2));

        // HYPERBOLIC TAPER top profile
        // Formula: w(s) = w0 * wT / ((wT - w0) * s / L + w0) * ... no wait
        // The simplest formula for constant extensional strain rate in a
        // hyperbolic taper is:
        //     w(s) = w0 / (1 + (w0/wT - 1) * s/L)
        // where s goes from 0 (taper start) to L (taper end).
        // At s=0:  w = w0.  At s=L:  w = wT.
        // We discretize with nSamples points.
        for (var i = 1; i <= nSamples; i += 1)
        {
            const s = L * i / nSamples;         // position along taper
            const sFrac = i / nSamples;         // 0..1
            const w_at_s = w0 / (1.0 + (w0 / wT - 1.0) * sFrac);
            const xCoord = xTaperStart + s;
            topPts = append(topPts, vector(xCoord, w_at_s / 2));
        }

        // Mix region at wT wide until the nozzle starts.
        // But the acid inlet junctions will notch into this region;
        // we'll handle those separately by adding them to the sketch as
        // extra polyline spurs. For the main dope channel top outline,
        // we just carry wT/2 across until nozzle start.
        topPts = append(topPts, vector(xNozzleStart, wT / 2));
        // Step down (or same) to nozzle throat
        topPts = append(topPts, vector(xNozzleStart, wN / 2));
        topPts = append(topPts, vector(xNozzleEnd, wN / 2));
        // Step up (or same) to exit channel
        topPts = append(topPts, vector(xNozzleEnd, wE / 2));
        topPts = append(topPts, vector(xExitEnd, wE / 2));

        // =================================================================
        // Build the full closed polyline: go along top, down right edge,
        // back along bottom (mirrored), up left edge.
        // =================================================================
        var pts = [];
        // Append all top points
        for (var i = 0; i < size(topPts); i += 1)
        {
            pts = append(pts, topPts[i]);
        }
        // Right edge: from top-right corner down to bottom-right corner
        pts = append(pts, vector(xExitEnd, -wE / 2));
        // Mirror the top profile in reverse order (with negated y)
        // Skip the first and last points to avoid duplicates at corners
        for (var i = size(topPts) - 1; i >= 0; i -= 1)
        {
            const p = topPts[i];
            // The first iteration would duplicate (xExitEnd, wE/2)'s mirror,
            // which we just added. Skip i == size-1.
            if (i == size(topPts) - 1)
                continue;
            pts = append(pts, vector(p[0], -p[1]));
        }
        // Left edge closes automatically when polyline returns to start

        // =================================================================
        // Sketch the dope channel polyline
        // =================================================================
        const sketchId = id + "channelSketch";
        var sk is Sketch = newSketch(context, sketchId, {
                "sketchPlane" : definition.sketchPlane
        });

        for (var i = 0; i < size(pts); i += 1)
        {
            const nextIdx = (i + 1) % size(pts);
            skLineSegment(sk, "edge_" ~ i, {
                    "start" : pts[i],
                    "end"   : pts[nextIdx]
            });
        }

        // =================================================================
        // Add acid inlet rectangles (symmetric pairs, perpendicular to flow)
        // =================================================================
        // Each acid inlet pair = one rectangle above the dope channel,
        // one below. Each rectangle: width = wAcid (along X),
        // length = lAcid (along Y), connecting from the dope wall outward.
        //
        // Pair i is centered at xAcid_i = xTaperEnd + aOffset + i * aSpacing
        // Top rectangle spans Y from wT/2 up to wT/2 + lAcid
        // Bottom rectangle spans Y from -wT/2 down to -wT/2 - lAcid
        // X spans xAcid_i - wAcid/2 to xAcid_i + wAcid/2

        for (var i = 0; i < nPairs; i += 1)
        {
            const xAcid = xTaperEnd + aOffset + i * aSpacing;

            // Top acid inlet rectangle
            skRectangle(sk, "acidTop_" ~ i, {
                    "firstCorner"  : vector(xAcid - wAcid / 2, wT / 2),
                    "secondCorner" : vector(xAcid + wAcid / 2, wT / 2 + lAcid)
            });

            // Bottom acid inlet rectangle
            skRectangle(sk, "acidBot_" ~ i, {
                    "firstCorner"  : vector(xAcid - wAcid / 2, -wT / 2 - lAcid),
                    "secondCorner" : vector(xAcid + wAcid / 2, -wT / 2)
            });
        }

        // =================================================================
        // Port pad centers & circles
        // =================================================================
        var padRadius = 0 * meter;
        if (definition.addPortPads)
        {
            padRadius = definition.punchDiameter / 2 + definition.padMargin;

            // Dope inlet pad: to the left of xDopeStart, along dope axis
            const dopePadCenter = vector(xDopeStart - padRadius, 0 * meter);

            // Acid inlet pads: beyond the ends of each acid inlet rectangle
            for (var i = 0; i < nPairs; i += 1)
            {
                const xAcid = xTaperEnd + aOffset + i * aSpacing;
                const acidTopPadCenter = vector(xAcid, wT / 2 + lAcid + padRadius);
                const acidBotPadCenter = vector(xAcid, -wT / 2 - lAcid - padRadius);

                skCircle(sk, "padAcidTop_" ~ i, {
                        "center" : acidTopPadCenter,
                        "radius" : padRadius
                });
                skCircle(sk, "padAcidBot_" ~ i, {
                        "center" : acidBotPadCenter,
                        "radius" : padRadius
                });
            }

            // Dope pad
            skCircle(sk, "padDope", {
                    "center" : dopePadCenter,
                    "radius" : padRadius
            });

            // NOTE: no pad on the fiber exit end — fiber comes straight out
            // of the chip edge, no need to punch a port hole there.
        }

        // =================================================================
        // Optional observation window
        // =================================================================
        // Window center is at xNozzleStart + windowOffset (0 = nozzle entry).
        // The window unions with the main channel because they share the
        // same sketch region.
        if (definition.addWindow)
        {
            const winW = definition.windowWidth;
            const winL = definition.windowLength;
            const winCenterX = xNozzleStart + definition.windowOffset;

            if (definition.windowShape == WindowShape.RECTANGLE)
            {
                skRectangle(sk, "obsWindow", {
                        "firstCorner"  : vector(winCenterX - winL / 2, -winW / 2),
                        "secondCorner" : vector(winCenterX + winL / 2,  winW / 2)
                });
            }
            else if (definition.windowShape == WindowShape.CIRCLE)
            {
                // Use the longer of width/length to set circle diameter
                const rWin = max(winW, winL) / 2;
                skCircle(sk, "obsWindow", {
                        "center" : vector(winCenterX, 0 * meter),
                        "radius" : rWin
                });
            }
            else if (definition.windowShape == WindowShape.STADIUM)
            {
                // Stadium = rectangle with two semicircular end caps.
                // Rectangle width = winW (Y extent), central length = winL - winW.
                // End caps have radius = winW/2.
                const rCap = winW / 2;
                const rectL = winL - winW;  // length of rectangular part

                if (rectL > 0 * meter)
                {
                    // Central rectangle
                    skRectangle(sk, "obsWindowRect", {
                            "firstCorner"  : vector(winCenterX - rectL / 2, -rCap),
                            "secondCorner" : vector(winCenterX + rectL / 2,  rCap)
                    });
                    // Two end caps as circles (union with rect in sketch solve)
                    skCircle(sk, "obsWindowCapL", {
                            "center" : vector(winCenterX - rectL / 2, 0 * meter),
                            "radius" : rCap
                    });
                    skCircle(sk, "obsWindowCapR", {
                            "center" : vector(winCenterX + rectL / 2, 0 * meter),
                            "radius" : rCap
                    });
                }
                else
                {
                    // Degenerate stadium (winL <= winW) is just a circle
                    skCircle(sk, "obsWindow", {
                            "center" : vector(winCenterX, 0 * meter),
                            "radius" : rCap
                    });
                }
            }
        }

        skSolve(sk);

        // =================================================================
        // Extrude the entire footprint
        // =================================================================
        const channelRegion is Query = qCreatedBy(sketchId, EntityType.FACE);
        const planeNormal = evPlane(context, { "face" : definition.sketchPlane }).normal;

        opExtrude(context, id + "extrudeChannels", {
                "entities"  : channelRegion,
                "direction" : planeNormal,
                "endBound"  : BoundingType.BLIND,
                "endDepth"  : h
        });

        // =================================================================
        // Draft side walls
        // =================================================================
        if (draft > 0 * degree)
        {
            const sideFaces is Query = qSubtraction(
                qCreatedBy(id + "extrudeChannels", EntityType.FACE),
                qUnion([
                    qCapEntity(id + "extrudeChannels", CapType.START, EntityType.FACE),
                    qCapEntity(id + "extrudeChannels", CapType.END,   EntityType.FACE)
                ])
            );

            try silent
            {
                opDraft(context, id + "draftChannels", {
                        "neutralPlane"    : definition.sketchPlane,
                        "pullVec"         : planeNormal,
                        "draftFaces"      : sideFaces,
                        "angle"           : draft,
                        "propagateTangent": true
                });
            }
        }

        // =================================================================
        // Optional substrate
        // =================================================================
        if (definition.addSubstrate == true)
        {
            const sMargin = definition.substrateMargin;
            const sThick  = definition.substrateThickness;

            // Substrate must encompass ALL channel + pad + acid inlet geometry
            var subXL = xDopeStart;
            var subXR = xExitEnd;
            // Maximum Y extent from acid inlets + optional pads
            var subYT = wT / 2;
            if (nPairs > 0)
                subYT = wT / 2 + lAcid;
            if (definition.addPortPads && nPairs > 0)
                subYT = wT / 2 + lAcid + 2 * padRadius;

            // Observation window may extend Y beyond acid inlets in rare cases
            if (definition.addWindow)
            {
                const winHalfY = definition.windowWidth / 2;
                if (winHalfY > subYT)
                    subYT = winHalfY;
            }

            var subYB = -subYT;

            if (definition.addPortPads)
            {
                subXL = xDopeStart - 2 * padRadius;
                // Right edge is the chip edge — fiber exits here, so no pad
                // on the right; just let the substrate end at xExitEnd
                // + sMargin OR extend slightly past to avoid knife-edge.
            }

            subXL = subXL - sMargin;
            subXR = subXR + 0 * meter;   // chip edge = fiber exit, no margin
            subYB = subYB - sMargin;
            subYT = subYT + sMargin;

            const subSketchId = id + "substrateSketch";
            var subSk is Sketch = newSketch(context, subSketchId, {
                    "sketchPlane" : definition.sketchPlane
            });

            skRectangle(subSk, "substrate", {
                    "firstCorner"  : vector(subXL, subYB),
                    "secondCorner" : vector(subXR, subYT)
            });

            skSolve(subSk);

            opExtrude(context, id + "extrudeSubstrate", {
                    "entities"  : qCreatedBy(subSketchId, EntityType.FACE),
                    "direction" : -1 * planeNormal,
                    "endBound"  : BoundingType.BLIND,
                    "endDepth"  : sThick
            });

            // ---- fiducials ----
            if (definition.addFiducials)
            {
                const fD = definition.fiducialDiameter;
                const fH = definition.fiducialHeight;
                const inset = fD * 2;

                const fidSketchId = id + "fiducialSketch";
                var fidSk is Sketch = newSketch(context, fidSketchId, {
                        "sketchPlane" : definition.sketchPlane
                });

                const fidCenters = [
                    vector(subXL + inset, subYB + inset),
                    vector(subXR - inset, subYB + inset),
                    vector(subXL + inset, subYT - inset),
                    vector(subXR - inset, subYT - inset)
                ];

                for (var i = 0; i < size(fidCenters); i += 1)
                {
                    skCircle(fidSk, "fiducial_" ~ i, {
                            "center" : fidCenters[i],
                            "radius" : fD / 2
                    });
                }

                skSolve(fidSk);

                opExtrude(context, id + "extrudeFiducials", {
                        "entities"  : qCreatedBy(fidSketchId, EntityType.FACE),
                        "direction" : planeNormal,
                        "endBound"  : BoundingType.BLIND,
                        "endDepth"  : fH
                });
            }
        }
    });


//============================== BOUNDS ==============================

export const DOPE_INLET_WIDTH_BOUNDS =
{
    (meter)      : [50e-6, 800e-6, 5e-3],       // 50µm .. 800µm default
    (millimeter) : 0.8,
    (inch)       : 0.03
} as LengthBoundSpec;

export const TAPER_FINAL_WIDTH_BOUNDS =
{
    (meter)      : [10e-6, 150e-6, 2e-3],       // 10µm .. 150µm default
    (millimeter) : 0.15,
    (inch)       : 0.006
} as LengthBoundSpec;

export const TAPER_LENGTH_BOUNDS =
{
    (meter)      : [500e-6, 10e-3, 50e-3],      // 0.5mm .. 10mm default
    (millimeter) : 10.0,
    (inch)       : 0.4
} as LengthBoundSpec;

export const TAPER_SAMPLE_BOUNDS =
{
    (unitless) : [10, 40, 200]
} as IntegerBoundSpec;

export const ACID_PAIR_BOUNDS =
{
    (unitless) : [1, 2, 6]
} as IntegerBoundSpec;

export const ACID_INLET_WIDTH_BOUNDS =
{
    (meter)      : [50e-6, 200e-6, 2e-3],
    (millimeter) : 0.2,
    (inch)       : 0.008
} as LengthBoundSpec;

export const NOZZLE_WIDTH_BOUNDS =
{
    (meter)      : [10e-6, 100e-6, 1e-3],
    (millimeter) : 0.1,
    (inch)       : 0.004
} as LengthBoundSpec;

export const NOZZLE_LENGTH_BOUNDS =
{
    (meter)      : [50e-6, 500e-6, 5e-3],
    (millimeter) : 0.5,
    (inch)       : 0.02
} as LengthBoundSpec;

export const EXIT_WIDTH_BOUNDS =
{
    (meter)      : [50e-6, 300e-6, 2e-3],
    (millimeter) : 0.3,
    (inch)       : 0.012
} as LengthBoundSpec;

export const EXIT_LENGTH_BOUNDS =
{
    (meter)      : [500e-6, 3e-3, 20e-3],
    (millimeter) : 3.0,
    (inch)       : 0.12
} as LengthBoundSpec;

export const MIX_LENGTH_BOUNDS =
{
    (meter)      : [100e-6, 3e-3, 20e-3],
    (millimeter) : 3.0,
    (inch)       : 0.12
} as LengthBoundSpec;

export const INLET_LENGTH_BOUNDS =
{
    (meter)      : [500e-6, 4e-3, 30e-3],
    (millimeter) : 4.0,
    (inch)       : 0.16
} as LengthBoundSpec;

export const CHANNEL_HEIGHT_BOUNDS =
{
    (meter)      : [10e-6, 200e-6, 5e-3],
    (millimeter) : 0.2,
    (inch)       : 0.008
} as LengthBoundSpec;

export const PUNCH_DIAMETER_BOUNDS =
{
    (meter)      : [500e-6, 1.5e-3, 5e-3],
    (millimeter) : 1.5,
    (inch)       : 0.06
} as LengthBoundSpec;

export const PAD_MARGIN_BOUNDS =
{
    (meter)      : [100e-6, 500e-6, 2e-3],
    (millimeter) : 0.5,
    (inch)       : 0.02
} as LengthBoundSpec;

export const SUBSTRATE_MARGIN_BOUNDS =
{
    (meter)      : [0.0, 3e-3, 50e-3],
    (millimeter) : 3.0,
    (inch)       : 0.12
} as LengthBoundSpec;

export const SUBSTRATE_THICKNESS_BOUNDS =
{
    (meter)      : [500e-6, 3e-3, 20e-3],
    (millimeter) : 3.0,
    (inch)       : 0.12
} as LengthBoundSpec;

export const FIDUCIAL_DIAMETER_BOUNDS =
{
    (meter)      : [500e-6, 2e-3, 10e-3],
    (millimeter) : 2.0,
    (inch)       : 0.08
} as LengthBoundSpec;

export const FIDUCIAL_HEIGHT_BOUNDS =
{
    (meter)      : [100e-6, 500e-6, 5e-3],
    (millimeter) : 0.5,
    (inch)       : 0.02
} as LengthBoundSpec;

export const DRAFT_BOUNDS =
{
    (degree) : [0.0, 5.0, 30.0]
} as AngleBoundSpec;

export const WINDOW_WIDTH_BOUNDS =
{
    (meter)      : [100e-6, 500e-6, 5e-3],
    (millimeter) : 0.5,
    (inch)       : 0.02
} as LengthBoundSpec;

export const WINDOW_LENGTH_BOUNDS =
{
    (meter)      : [100e-6, 1e-3, 10e-3],
    (millimeter) : 1.0,
    (inch)       : 0.04
} as LengthBoundSpec;

export const WINDOW_OFFSET_BOUNDS =
{
    (meter)      : [-20e-3, 0.0, 20e-3],    // negative = upstream, positive = downstream
    (millimeter) : 0.0,
    (inch)       : 0.0
} as LengthBoundSpec;
