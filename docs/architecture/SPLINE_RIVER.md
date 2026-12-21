# Spline River

This is a custom, reusable tool that lets designers adjust a river to match level geometry without re-exporting a static surface mesh whenever the route changes. The [C# component](../../source-examples/Environment-Tools/Spline-River/SplineRiver.cs) generates the surface. Unity Splines supplies the knot data, Bezier curves and position evaluation. Unity Mesh recalculates normals, tangents and bounds from the generated data.

```mermaid
flowchart LR
  K["Unity SplineContainer: open paths and knots"] --> C["Estimate subdivisions from control polygon"]
  C --> S["Evaluate positions and smooth knot widths"]
  S --> E["Project tangent, compute side vector, limit bend width"]
  E --> M["Build vertices, triangles and distance-based UVs"]
  M --> B["Bake mesh in Editor or generate on enable"]
  B --> R["MeshFilter and URP renderer"]
  A["Shared material or per-river overrides"] --> R
```

The code estimates subdivisions from control-polygon length divided by target sample spacing, with limits of 2 to 512 subdivisions per curve. It rejects duplicate adjacent positions and skips closed or insufficiently populated paths. Each sample produces a horizontal cross-section. The projected tangent sets the lateral axis, and a radius estimate limits inside-bend overlap. Two triangles link each adjacent pair of cross-sections. Independent splines have separate strips with no connecting triangles. U crosses the width and V accumulates world distance in metres, so the shader can scroll along bends and slopes. The generator caps combined sampling at 8,192 cross-sections.

The private Editor tooling debounces preview regeneration and can bake a mesh asset for the player to reuse. An unbaked river can generate on enable. Appearance can use a shared material or a per-renderer property block. The game shader can request camera depth for intersection foam; this adds a rendering dependency to affected cameras. Baked or runtime surface generation does not generate riverbanks or collision. Sanctuary dam logic changes a separate gameplay water volume and raft; the visible river mesh performs no fluid simulation.

Earlier Unity checks exercised rebuild, knot movement, multi-spline strips, Undo, bake/reopen and separate mesh copies for duplicates. The retained demo bake loaded in Play Mode. These checks did not establish final mobile performance or complete two-camera rendering acceptance. The shader, vendor-derived normal textures, materials and Editor tooling are omitted from this source example.

| <img src="../../media/environments/spline-river-control-points.png" alt="Spline River control points in the Unity editor" width="280"> | <img src="../../media/environments/spline-river-generated-mesh.png" alt="Generated Spline River mesh in the Unity editor" width="280"> | <img src="../../media/environments/spline-river-output.png" alt="Rendered Spline River output in Unity" width="280"> |
| --- | --- | --- |
| River path and surface outline | Spline knots and generated river mesh | Rendered water surface in the Unity editor |

| <img src="../../media/environments/spline-river-in-game-1.png" alt="Spline River in Night Forest gameplay view 1" width="420"> | <img src="../../media/environments/spline-river-in-game-2.png" alt="Spline River in Night Forest gameplay view 2" width="420"> |
| --- | --- |
| Stepping-stone river crossing in Night Forest | Winding river integrated into the forest level |

<!-- SPLINE_RIVER_GENERATION_GIF: docs/gifs/spline-river-generation.gif -->
<!-- SPLINE_RIVER_TECHNICAL_DIAGRAM: docs/architecture/spline-river-diagram.png -->
