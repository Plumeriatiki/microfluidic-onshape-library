FeatureScript 2931;
import(path : "onshape/std/common.fs", version : "2931.0");

/**
 * Flow-Focusing Droplet Generator  v0.8
 *
 * Purpose:
 *   Parametric FeatureScript custom feature that generates a mold for a
 *   microfluidic flow-focusing droplet generator, intended for the following
 *   fabrication workflow:
 *
 *     1. Print this mold in Formlabs High Temp Resin (HDT 238°C)
 *        on a Form 3/3B/4 with the channel-side facing UP in PreForm.
 *     2. Wash in IPA, UV-cure thoroughly, dry.
 *     3. Hot emboss a Flexdym sheet against the mold using a Sublym or
 *        equivalent (approx. 100°C, 1 bar, ~2 min cycle).
 *     4. Peel the embossed Flexdym from the mold (draft angles help release).
 *     5. Use Eden's port puncher to punch inlet/outlet holes through the
 *        Flexdym at the circular port pads.
 *     6. Bond the embossed Flexdym to a flat counter-piece (Flexdym, glass,
 *        COC, PS, PMMA) via conformal contact at room temperature.
 *     7. Connect fluidic lines via luer or olive connectors with O-ring
 *        stickers (Eden Microfluidics).
 *
 * Layout (plan view, looking down on the mold's top surface):
 *
 *                       (o)  port pad
 *                        |
 *                    +---+--+       ^  +Y  (continuous phase inlet 2)
 *                    |      |
 *       (o)----------+      +-----+------(o)
 *       port         |      |     |     port
 *       pad          +------+-----+      pad
 *                    |      |
 *                    +---+--+       v  -Y  (continuous phase inlet 1)
 *                        |
 *                       (o)  port pad
 *
 * Geometry convention:
 *   - Dispersed phase enters from the LEFT along +X
 *   - Continuous phase enters from TOP and BOTTOM (+Y and -Y)
 *   - Outlet exits to the RIGHT along +X through the orifice
 *   - All channels and pads are RAISED features above the substrate
 *   - Positive draft on all side walls for Flexdym release
 */

// Convenience: micrometer as a value-with-units
const um = 1e-6 * meter;

annotation { "Feature Type Name" : "Flow-Focusing Droplet Generator (Flexdym)",
             "Feature Type Description" : "Mold for a flow-focusing microfluidic droplet generator. Designed for Formlabs High Temp resin printing + Flexdym hot embossing workflow." }
export const flowFocusingDropletGenerator = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Sketch plane",
                     "Filter" : GeometryType.PLANE,
                     "MaxNumberOfPicks" : 1 }
        definition.sketchPlane is Query;

        annotation { "Group Name" : "Channel dimensions", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Dispersed channel width" }
            isLength(definition.dispersedWidth, DISPERSED_WIDTH_BOUNDS);

            annotation { "Name" : "Continuous channel width" }
            isLength(definition.continuousWidth, CONTINUOUS_WIDTH_BOUNDS);

            annotation { "Name" : "Orifice width" }
            isLength(definition.orificeWidth, ORIFICE_WIDTH_BOUNDS);

            annotation { "Name" : "Orifice length" }
            isLength(definition.orificeLength, ORIFICE_LENGTH_BOUNDS);

            annotation { "Name" : "Outlet channel width" }
            isLength(definition.outletWidth, OUTLET_WIDTH_BOUNDS);

            annotation { "Name" : "Channel height (Z)" }
            isLength(definition.channelHeight, CHANNEL_HEIGHT_BOUNDS);
        }

        annotation { "Group Name" : "Channel lengths", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Dispersed inlet length" }
            isLength(definition.dispersedInletLength, INLET_LENGTH_BOUNDS);

            annotation { "Name" : "Continuous inlet length" }
            isLength(definition.continuousInletLength, INLET_LENGTH_BOUNDS);

            annotation { "Name" : "Outlet length" }
            isLength(definition.outletLength, OUTLET_LENGTH_BOUNDS);
        }

        annotation { "Group Name" : "Port pads", "Collapsed By Default" : false }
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
        const wD   = definition.dispersedWidth;
        const wC   = definition.continuousWidth;
        const wO   = definition.orificeWidth;
        const lO   = definition.orificeLength;
        const wOut = definition.outletWidth;
        const h    = definition.channelHeight;

        const lDin = definition.dispersedInletLength;
        const lCin = definition.continuousInletLength;
        const lOut = definition.outletLength;

        const draft = definition.draftAngle;

        // ---- validate ----
        if (wO >= wD)
            throw regenError("Orifice width must be less than dispersed channel width.", ["orificeWidth", "dispersedWidth"]);
        if (wO >= wC)
            throw regenError("Orifice width must be less than continuous channel width.", ["orificeWidth", "continuousWidth"]);
        if (lO <= 0 * meter)
            throw regenError("Orifice length must be greater than zero.", ["orificeLength"]);
        if (wC >= lO)
            throw regenError("Continuous channel width must be less than orifice length in this geometry variant.",
                             ["continuousWidth", "orificeLength"]);

        // ---- key coordinates ----
        const xA = -lDin - lO / 2;
        const xB = -lO / 2;
        const xC = -wC / 2;
        const xD =  wC / 2;
        const xE =  lO / 2;
        const xF =  lO / 2 + lOut;

        const yDtop    =  wD / 2;
        const yDbot    = -wD / 2;
        const yOtop    =  wO / 2;
        const yObot    = -wO / 2;
        const yCtop    =  wO / 2 + lCin;
        const yCbot    = -wO / 2 - lCin;
        const yOuttop  =  wOut / 2;
        const yOutbot  = -wOut / 2;

        // ---- port pad centers (used later if port pads enabled) ----
        // Placed so the pad's INNER edge meets the channel's OUTER edge.
        // That way the channel smoothly transitions into the circular pad.
        var padRadius = 0 * meter;
        if (definition.addPortPads)
        {
            padRadius = definition.punchDiameter / 2 + definition.padMargin;
        }

        // Port pad center coordinates (offset by padRadius beyond channel end)
        const padDispCenter = vector(xA - padRadius,       0 * meter);
        const padOutCenter  = vector(xF + padRadius,       0 * meter);
        const padCtop       = vector(0 * meter,            yCtop + padRadius);
        const padCbot       = vector(0 * meter,            yCbot - padRadius);

        // =================================================================
        // STEP 1: sketch and extrude the channel footprint
        // =================================================================
        const sketchId = id + "channelSketch";
        var sk is Sketch = newSketch(context, sketchId, {
                "sketchPlane" : definition.sketchPlane
        });

        // Closed polyline tracing the channel outline (clockwise from top-left)
        const pts = [
            vector(xA, yDtop),
            vector(xB, yDtop),
            vector(xB, yOtop),
            vector(xC, yOtop),
            vector(xC, yCtop),
            vector(xD, yCtop),
            vector(xD, yOtop),
            vector(xE, yOtop),
            vector(xE, yOuttop),
            vector(xF, yOuttop),
            vector(xF, yOutbot),
            vector(xE, yOutbot),
            vector(xE, yObot),
            vector(xD, yObot),
            vector(xD, yCbot),
            vector(xC, yCbot),
            vector(xC, yObot),
            vector(xB, yObot),
            vector(xB, yDbot),
            vector(xA, yDbot)
        ];

        for (var i = 0; i < size(pts); i += 1)
        {
            const next = (i + 1) % size(pts);
            skLineSegment(sk, "edge_" ~ i, {
                    "start" : pts[i],
                    "end"   : pts[next]
            });
        }

        // Add port pad circles into the same sketch so they unite with channels
        if (definition.addPortPads)
        {
            skCircle(sk, "padDispersed", {
                    "center" : padDispCenter,
                    "radius" : padRadius
            });
            skCircle(sk, "padOutlet", {
                    "center" : padOutCenter,
                    "radius" : padRadius
            });
            skCircle(sk, "padContTop", {
                    "center" : padCtop,
                    "radius" : padRadius
            });
            skCircle(sk, "padContBot", {
                    "center" : padCbot,
                    "radius" : padRadius
            });
        }

        skSolve(sk);

        // Extrude entire footprint upward by channel height
        const channelRegion is Query = qCreatedBy(sketchId, EntityType.FACE);
        const planeNormal = evPlane(context, { "face" : definition.sketchPlane }).normal;

        opExtrude(context, id + "extrudeChannels", {
                "entities"  : channelRegion,
                "direction" : planeNormal,
                "endBound"  : BoundingType.BLIND,
                "endDepth"  : h
        });

        // =================================================================
        // STEP 2: draft the channel + pad side walls for release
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
        // STEP 3: optional substrate block
        // =================================================================
        if (definition.addSubstrate == true)
        {
            const sMargin = definition.substrateMargin;
            const sThick  = definition.substrateThickness;

            // Substrate must encompass all channel AND pad geometry
            var subXL = xA;
            var subXR = xF;
            var subYB = yCbot;
            var subYT = yCtop;

            if (definition.addPortPads)
            {
                subXL = xA - 2 * padRadius;
                subXR = xF + 2 * padRadius;
                subYB = yCbot - 2 * padRadius;
                subYT = yCtop + 2 * padRadius;
            }

            subXL = subXL - sMargin;
            subXR = subXR + sMargin;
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

            // =============================================================
            // STEP 4: optional alignment fiducials on the substrate corners
            // =============================================================
            // Placed near the four corners of the substrate, inset by
            // 2x the fiducial diameter so they don't crowd the edge.
            if (definition.addFiducials)
            {
                const fD = definition.fiducialDiameter;
                const fH = definition.fiducialHeight;
                const inset = fD * 2;

                const fidSketchId = id + "fiducialSketch";
                var fidSk is Sketch = newSketch(context, fidSketchId, {
                        "sketchPlane" : definition.sketchPlane
                });

                // Four corner fiducials, inset from substrate edges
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

export const DISPERSED_WIDTH_BOUNDS =
{
    (meter)      : [1e-6, 200e-6, 5e-3],
    (millimeter) : 0.2,
    (inch)       : 0.008
} as LengthBoundSpec;

export const CONTINUOUS_WIDTH_BOUNDS =
{
    (meter)      : [1e-6, 200e-6, 5e-3],
    (millimeter) : 0.2,
    (inch)       : 0.008
} as LengthBoundSpec;

export const ORIFICE_WIDTH_BOUNDS =
{
    (meter)      : [1e-6, 100e-6, 2e-3],
    (millimeter) : 0.1,
    (inch)       : 0.004
} as LengthBoundSpec;

export const ORIFICE_LENGTH_BOUNDS =
{
    (meter)      : [1e-6, 500e-6, 5e-3],
    (millimeter) : 0.5,
    (inch)       : 0.02
} as LengthBoundSpec;

export const OUTLET_WIDTH_BOUNDS =
{
    (meter)      : [1e-6, 400e-6, 5e-3],
    (millimeter) : 0.4,
    (inch)       : 0.016
} as LengthBoundSpec;

export const CHANNEL_HEIGHT_BOUNDS =
{
    (meter)      : [1e-6, 150e-6, 5e-3],
    (millimeter) : 0.15,
    (inch)       : 0.006
} as LengthBoundSpec;

export const INLET_LENGTH_BOUNDS =
{
    (meter)      : [100e-6, 5e-3, 0.1],
    (millimeter) : 5.0,
    (inch)       : 0.2
} as LengthBoundSpec;

export const OUTLET_LENGTH_BOUNDS =
{
    (meter)      : [100e-6, 8e-3, 0.1],
    (millimeter) : 8.0,
    (inch)       : 0.32
} as LengthBoundSpec;

export const PUNCH_DIAMETER_BOUNDS =
{
    (meter)      : [500e-6, 1.5e-3, 5e-3],      // 0.5mm .. 1.5mm default .. 5mm
    (millimeter) : 1.5,
    (inch)       : 0.06
} as LengthBoundSpec;

export const PAD_MARGIN_BOUNDS =
{
    (meter)      : [100e-6, 500e-6, 2e-3],      // 0.1mm .. 0.5mm default .. 2mm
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
    (meter)      : [500e-6, 3e-3, 20e-3],       // 0.5mm .. 3mm default .. 20mm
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
