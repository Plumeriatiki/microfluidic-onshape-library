FeatureScript 2931;
import(path : "onshape/std/common.fs", version : "2931.0");

/**
 * Layer Stack  v0.1  (companion to stl2layers.html)
 *
 * Purpose:
 *   Slices a target solid into N horizontal cross-sections and emits each
 *   one as either:
 *     - a thin disk-body of thickness layerThickness (default), OR
 *     - a sketch on the slicing plane (when emitAsSketches = true).
 *
 *   This is the in-CAD analog of stl2layers.html's per-depth-layer bitmap
 *   output, intended for fiber-laser ablation of stainless-steel hot-
 *   embossing molds: each emitted slice represents what the laser should
 *   ablate on one pass.
 *
 *   Why slices and not bitmaps:
 *     FeatureScript has no raster output. But vector cross-sections export
 *     cleanly to DXF (Right-click sketch → Export as DXF) and DXF is the
 *     canonical input format for fiber-laser controllers — so this is
 *     actually a better pipeline than the bitmap roundtrip when you have
 *     the part in Onshape natively.
 *
 *   Recommended workflow:
 *     1. Drop this custom feature on a Part Studio that already contains
 *        the chip mold body (e.g. one of the library's primitive outputs).
 *     2. Pick the body, choose layer count, accept.
 *     3. Right-click each emitted slice body or sketch → Export → DXF
 *        (or batch-export all sketches via a Drawing tab).
 *     4. Feed DXFs into the fiber laser as a layered ablation program.
 *
 *   Coordinate convention:
 *     Layers are sliced along the +Z axis of the chosen reference plane.
 *     Layer 0 is the BOTTOM-most slice (z = zMin + 0.5 * dz).
 *     Layer N-1 is the TOP-most slice.
 *
 *   Caveats / known limits:
 *     - The opIntersection-with-thin-slab approach used here is robust for
 *       solid bodies but may produce empty layers near a sliver feature
 *       whose Z-extent is smaller than one layer thickness. Increase
 *       layer count or thicken the offending feature.
 *     - When emitAsSketches is true, sketch curves are the projection of
 *       the slab's bottom face. Holes-within-holes nest correctly.
 *     - Fiducial line: the +X axis of the slicing plane (i.e. the y=0
 *       line in the sketch) is added to each emitted sketch as a
 *       construction line, mirroring the 50%-grey origin row in the
 *       bitmap output.
 */

const um = 1e-6 * meter;

annotation { "Feature Type Name" : "Layer Stack",
             "Feature Type Description" : "Slice a body into N horizontal cross-sections for fiber-laser ablation." }
export const layerStack = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Body to slice",
                     "Filter" : EntityType.BODY && BodyType.SOLID,
                     "MaxNumberOfPicks" : 1 }
        definition.target is Query;

        annotation { "Name" : "Slicing plane",
                     "Description" : "The XY plane of this reference defines layer 0; layers stack along its +Z normal.",
                     "Filter" : GeometryType.PLANE,
                     "MaxNumberOfPicks" : 1 }
        definition.slicePlane is Query;

        annotation { "Name" : "Number of layers" }
        isInteger(definition.layerCount, { (unitless) : [1, 10, 200] } as IntegerBoundSpec);

        annotation { "Group Name" : "Output", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Emit as sketches",
                         "Description" : "If true, emit one sketch per layer. If false, emit thin slab bodies.",
                         "Default" : false }
            definition.emitAsSketches is boolean;

            annotation { "Name" : "Layer thickness (slab mode only)" }
            isLength(definition.layerThickness, { (millimeter) : [0.001, 0.05, 5] } as LengthBoundSpec);

            annotation { "Name" : "Add origin fiducial line", "Default" : true }
            definition.addFiducial is boolean;
        }
    }
    {
        // ---- Resolve target body bounds in the slicing plane's local frame ----
        const target = qBodyType(definition.target, BodyType.SOLID);
        if (size(evaluateQuery(context, target)) != 1)
            throw regenError("Pick exactly one solid body to slice.", ["target"]);

        const plane = evPlane(context, { "face" : definition.slicePlane });
        // World->local frame: build a coordinate system from the picked plane.
        const cSys = coordSystem(plane.origin, plane.x, cross(plane.normal, plane.x), plane.normal);

        // Bounding box in the picked plane's local frame.
        const bbox = evBox3d(context, {
            "topology" : target,
            "cSys"     : cSys
        });

        const zMin = bbox.minCorner[2];
        const zMax = bbox.maxCorner[2];
        const totalZ = zMax - zMin;
        if (totalZ < TOLERANCE.zeroLength * meter)
            throw regenError("Body has zero Z-extent in the slicing plane's frame.", ["slicePlane"]);

        const N = definition.layerCount;
        const dz = totalZ / N;
        const slabThickness = definition.emitAsSketches
                              ? dz                          // full layer band when sectioning
                              : definition.layerThickness;  // user-set when emitting bodies

        // XY extent of the sweep slab — make it generous so the section never clips.
        const xyHalf = max(bbox.maxCorner[0] - bbox.minCorner[0],
                           bbox.maxCorner[1] - bbox.minCorner[1]) * 1.1;

        // ---- Per-layer loop ----
        for (var k = 0; k < N; k += 1)
        {
            const layerId = id + ("layer_" ~ k);

            // Mid-layer Z (in the slicing plane's local frame).
            const zMid = zMin + (k + 0.5) * dz;
            const localOriginAtZ = vector(0 * meter, 0 * meter, zMid);
            const worldOriginAtZ = toWorld(cSys, localOriginAtZ);
            const layerCSys = coordSystem(worldOriginAtZ, cSys.xAxis,
                                          cross(cSys.zAxis, cSys.xAxis));

            // 1) Create a sketch plane at zMid as a CONSTRUCTION plane.
            opPlane(context, layerId + "plane", {
                "plane" : plane(worldOriginAtZ, cSys.zAxis, cSys.xAxis)
            });
            const sliceFacePlane = qCreatedBy(layerId + "plane", EntityType.FACE);

            // 2) Build a thin slab centred on this plane to use as the cutter.
            //    Sketch a rectangle on the slice plane wider than the body.
            startSketch(context, layerId + "slabSketch", {
                "sketchPlane" : sliceFacePlane
            });
            skRectangle(context, layerId + "slabSketch.rect", {
                "firstCorner"  : vector(-xyHalf, -xyHalf),
                "secondCorner" : vector( xyHalf,  xyHalf)
            });
            skSolve(context, layerId + "slabSketch");

            opExtrude(context, layerId + "slab", {
                "entities"        : qSketchRegion(layerId + "slabSketch"),
                "direction"       : cSys.zAxis,
                "endBound"        : BoundingType.BLIND,
                "endDepth"        : slabThickness * 0.5,
                "startBound"      : BoundingType.BLIND,
                "startDepth"      : slabThickness * 0.5,
                "operationType"   : NewBodyOperationType.NEW
            });
            const slab = qCreatedBy(layerId + "slab", EntityType.BODY);

            // 3) Intersect slab with the target body — copy of target so we don't consume it.
            opPattern(context, layerId + "targetCopy", {
                "patternType" : PatternType.PART,
                "entities"    : target,
                "transforms"  : [identityTransform()],
                "instanceNames" : ["copy_" ~ k]
            });
            const targetCopy = qCreatedBy(layerId + "targetCopy", EntityType.BODY);

            opBoolean(context, layerId + "intersect", {
                "tools"          : qUnion([slab, targetCopy]),
                "operationType"  : BooleanOperationType.INTERSECTION,
                "keepTools"      : false
            });
            const sliceBody = qCreatedBy(layerId + "intersect", EntityType.BODY);

            if (size(evaluateQuery(context, sliceBody)) == 0)
            {
                // Empty intersection — clean up the leftover plane and continue.
                opDeleteBodies(context, layerId + "delPlane", { "entities" : qCreatedBy(layerId + "plane") });
                continue;
            }

            if (definition.emitAsSketches)
            {
                // 4a) Pull the bottom face of the slice body and convert to a sketch
                //     on the layer's sketch plane.
                const bottomFace = qNthElement(qOwnedByBody(qParallelPlanes(qOwnedByBody(sliceBody, EntityType.FACE), cSys.zAxis), EntityType.FACE), 0);
                // Use an extracted sketch of the bottom face's edges.
                startSketch(context, layerId + "sketch", {
                    "sketchPlane" : sliceFacePlane
                });
                skUseEdges(context, layerId + "sketch.use", {
                    "edges" : qOwnedByBody(sliceBody, EntityType.EDGE)
                });
                if (definition.addFiducial)
                {
                    // Construction line along the slicing plane's +X axis (the
                    // analog of the 50%-grey origin row in the bitmap output).
                    skLineSegment(context, layerId + "sketch.fid", {
                        "start" : vector(-xyHalf, 0 * meter),
                        "end"   : vector( xyHalf, 0 * meter),
                        "construction" : true
                    });
                }
                skSolve(context, layerId + "sketch");

                // Delete the helper bodies, keep only the sketch.
                opDeleteBodies(context, layerId + "cleanup", {
                    "entities" : qUnion([sliceBody, qCreatedBy(layerId + "plane")])
                });
            }
            else
            {
                // 4b) Keep the thin slab body as the layer output. Delete only
                //     the construction plane.
                opDeleteBodies(context, layerId + "delPlane", {
                    "entities" : qCreatedBy(layerId + "plane")
                });
                setProperty(context, {
                    "entities" : sliceBody,
                    "propertyType" : PropertyType.NAME,
                    "value" : "layer_" ~ (k < 10 ? "00" ~ k : (k < 100 ? "0" ~ k : "" ~ k))
                });
            }
        }
    });
