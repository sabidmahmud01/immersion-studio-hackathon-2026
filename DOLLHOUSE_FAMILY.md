# Dollhouse Family scene

Open **Assets/Scenes/DollhouseFamily.unity**, or select **Team > Dollhouse Family > Open and frame** after Unity finishes importing. Use Scene view in Edit Mode for a first look.

This scene uses the pack's assembled **FlatFamily** layout: living room, kitchen/dining area, bedroom, kids' room, office, bathroom, utility room, hallway and garage. It retains the publisher's floor plan, furnishing arrangement, materials and full-size model scale.

The family layout has **59 movable items**, including kids' furniture, the garage workbench and utility furniture. Supported decorations move with their furniture; the workbench's toolbox and the ironing board's iron are grouped with their supports. Fixed architecture, kitchen units and bathroom fixtures stay fixed. Placement warnings and rollback cover furniture collisions, room boundaries and gaps in the floor plan.

Lighting now uses neutral daylight, strong ambient fill, softer shadows and an overhead light. A scene-owned procedural sky replaces the inherited morning skybox, giving the exterior a neutral blue-gray background. The copied baseline bake references are cleared. Use **Team > Dollhouse Family > Apply bright daylight** in Edit Mode to reapply this lighting to an already open Family scene without rebuilding its layout.

The existing three miniature slots contain Family, Living and Office. The latter two are separate alternatives, not extensions to the family house. The Family miniature uses 3% scale to fit the larger plan beside the catalogue; the full-size house keeps its original scale. Catalogue spacing is adjusted in this scene only. Full-size rooms are under **Family Rooms** in the Hierarchy.

Controls are the same as the baseline: right grip to grab/place, right stick to rotate/resize, hold B while holding to delete, X for the catalogue, and left trigger plus left stick to switch the miniature layout. The inherited viewpoint marker changes the resident's position or full-size room. No new walking or multiplayer system is added.

**BaselineRoom.unity and DollhouseApartment.unity are unchanged**, as are the runtime scripts, source asset prefabs, packages and default build scene. The editor generation/validation tools now support separate scene paths; neither earlier scene is regenerated.

Local checks use an isolated Unity project copy. Reports are written to **Logs/family-static-validation.txt** and **Logs/family-validation.txt**, with the known Unity editor search-index exception reported separately from project errors. Headset visuals, physical controller mappings, comfort and frame rate still need local review.

The daylight update was compiled and rendered in Unity. A matching camera view measured a mean house-pixel luminance increase from 0.599 to 0.756 (about 26%). A serialized-scene comparison confirmed that all existing scripts, colliders, rigidbodies and prefab instances match the pre-lighting scene exactly. The local lighting report and overview are **Logs/family-lighting-review.txt** and **Logs/family-daylight-overview.png**. These files are ignored by Git.

`DollhouseFamilySetup.Create` generates this scene and refuses to overwrite an existing file. `DollhouseFamilySetup.Validate` checks all nine areas, interactive kids/garage furniture, supported utility props and catalogue clearance, then runs the shared static and simulated-input Play Mode checks. Run validation only in a disposable batch-mode project copy; it exits Unity when finished.
