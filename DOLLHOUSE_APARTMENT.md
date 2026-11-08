# Dollhouse apartment scene

Open **Assets/Scenes/DollhouseApartment.unity**, or use **Team > Dollhouse Apartment > Open and frame**. Use Edit Mode and Scene view for the first visual review; a headset is not needed for that. Select an object and press F to focus it.

This is a separate scene. BaselineRoom, the original runtime scripts, source prefabs, package versions and default build scene are unchanged. Development is on `feature/dollhouse-apartment`.

## Included layouts

| Existing slot | Dollhouse layout | Movable furniture |
| --- | --- | --- |
| Room1 | FlatCompact: living area, bedroom, kitchen/dining area, bathroom and hall | 30 |
| Room2 | Living room | 8 |
| Room3 | Office | 9 |

The layouts, furniture and materials come from the already imported ForgeWorks Dollhouse Free pack. Furniture placement follows the pack's authored arrangements at their original metre scale. Small supported decorations are grouped with their furniture where possible. Architecture, kitchen units and bathroom fixtures stay fixed. These are the pack's cutaway demo environments; no enclosed house model or new locomotion system was added.

The full-size rooms are under **Apartment Rooms** in the Hierarchy. Miniatures remain under **XR Rig / Camera Offset / LeftHand Controller / WIM**. Each movable furniture root has a **Dollhouse Visual**, a placement indicator, a selection collider and a reciprocal `DReference` link. Keep these roots directly under their room when editing.

The starting position is a clear standing area in the apartment's living area, facing the seating. Lighting uses a warm daylight key and a shadowless cool fill. The floor-plan gaps have invisible placement blockers so furniture cannot be left over empty space. The existing catalogue entries are retained, with their scene-instance visuals and collider bottoms aligned to the new floor. Source catalogue prefabs are unchanged.

## Check in Unity

1. Open the new scene with Play Mode stopped and inspect Room1 in Scene view. Review furniture placement, lighting and scale.
2. Connect Quest Link as described in README.md, then press Play.
3. Grab and move a chair with right grip. Confirm its miniature counterpart follows. Rotate and resize with the right stick.
4. Release at a clear location. Then try overlapping another item or placing over a gap in the apartment outline; invalid placement should warn and roll back.
5. Press X, grab a catalogue item, place it, then test deletion by holding B while holding the item.
6. Hold left trigger and move the left stick horizontally to switch the miniature layout. The inherited viewpoint-marker placement changes the full-size room; switching the miniature alone does not move the resident.

For visual inspection of the other full-size layouts in Edit Mode, temporarily deactivate Room1 and activate Room2 or Room3 under Apartment Rooms. Reopen the saved scene without saving those temporary toggles before a normal Play Mode test.

## Validation

The scene passed Unity compilation and static checks for scripts, meshes, material/shader references, furniture pairs and required component references. An isolated batch Play Mode run passed startup, clear spawn, movement in both directions, rotation, scaling, valid placement, out-of-room rollback, furniture overlap rollback, floor-plan-gap rejection, catalogue spawning/deletion, and miniature/full-size room switching using simulated input.

Runtime result: **zero project errors**. Unity emitted one known `UnityEditor.Search.SearchDatabase` editor exception, reported separately as in the baseline. Headset tracking, physical button mappings, visual quality, comfort and frame rate still need local review.

Local reports are in **Logs/apartment-validation.txt** and **Logs/apartment-static-validation.txt** (ignored by Git). `Assets/Editor/DollhouseApartmentValidation.cs` provides the batch validation entry point; run it in a disposable project copy because it enters Play Mode and exits Unity. XR startup is disabled only in memory for this headset-free validation.

`Assets/Editor/DollhouseApartmentSetup.cs` contains the scene-generation recipe and the Open and frame menu. Generation refuses to overwrite an existing apartment scene, protecting later manual edits. The saved scene runs without the editor utilities.
