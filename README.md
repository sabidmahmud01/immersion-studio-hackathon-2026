# Room baseline — WIMHome adaptation

Shared Unity project for Sabid, Adel, and Wazeeh. The final project name is undecided.

This branch adapts [WIMHome](https://github.com/Haoyu-Tan/WIMHome), rather than rebuilding its room editor. It contains the original three room layouts, controller-driven furniture interactions, miniature-room links, and furniture catalogue, with 146 furniture visuals replaced using ForgeWorks' Dollhouse Free pack. These interaction techniques are inherited from WIMHome, not original team inventions.

Current scope: a **single-user PC VR foundation**. Multiplayer, resident roles, custom movement, isometric views, and AI are not implemented. Keep those changes separate until this baseline has been tested on the headset.

## Open this version

1. Use Unity **6000.6.8f1**, the same exact version for everyone.
2. In GitHub Desktop, fetch, switch to **main**, and pull. The old prototype remains on `feature/room-interaction`.
3. Add your clone to Unity Hub and open it. Allow packages and assets to import.
4. Open **Assets/Scenes/BaselineRoom.unity**. Do not use the asset pack's demonstration scenes as the application scene.

For Sabid, the separate local working copy is the `wimhome-baseline` folder beside the original repository. It contains Assets, Packages, and ProjectSettings and is the Unity project to open.

## Additional furnished scenes

- **Assets/Scenes/DollhouseFamily.unity**: the larger Family layout, with nine areas, 59 movable items, and bright neutral daylight. Open it through **Team > Dollhouse Family > Open and frame**. See [DOLLHOUSE_FAMILY.md](DOLLHOUSE_FAMILY.md) for controls and validation details.
- **Assets/Scenes/DollhouseApartment.unity**: the Compact apartment adaptation, with 30 movable items in its main layout. See [DOLLHOUSE_APARTMENT.md](DOLLHOUSE_APARTMENT.md).

Both scenes retain the inherited miniature, catalogue and furniture interactions. Doors are static. The original BaselineRoom scene remains the default build scene; multiplayer and new locomotion are still unimplemented.

## Quest 2 connected to Windows

1. Install/open the Meta Quest Link PC app and connect the headset with a suitable Link cable.
2. In Meta Quest Link settings, make Meta Quest Link the active OpenXR runtime if prompted.
3. Enable Quest Link inside the headset and reach its PC VR environment.
4. With BaselineRoom open in Unity, press Play. Use both Touch controllers.
5. If the headset is not detected, stop Play, check the Link connection/runtime, then retry.

Project configuration: Windows x64, Direct3D 11, OpenXR 1.19.0 with the Oculus Touch interaction profile, XR Interaction Toolkit 3.7.0, Input System 1.20.0, Built-in rendering, and the Windows Mono scripting backend. This is **not** an Android/APK build. No hand tracking is required.

The original controller input bindings are retained. The current toolkit still provides the ActionBasedController components used here; the obsolete XR Rig component was replaced with XR Origin.

## Controls inherited from WIMHome

| Control | Action |
| --- | --- |
| Right controller, outside the miniature | Point at furniture with the ray |
| Right controller, inside the miniature | Select nearby furniture with the bubble cursor |
| Hold right grip | Grab the selected furniture; move the controller to reposition it |
| Release right grip | Place it; invalid placement returns it to its previous position |
| Right stick left/right while holding | Rotate furniture |
| Right stick up/down while holding | Resize furniture |
| Hold B while holding furniture | Delete it after about half a second |
| Left stick | Rotate/scale the miniature |
| Left trigger + left stick left/right | Switch the miniature room |
| X | Show/hide the furniture catalogue; grab from it to add furniture |

First hardware check: point at one chair, hold grip, move it, rotate it, release, and confirm its miniature counterpart matches. Then try an invalid placement and add one catalogue item. On November 7, Sabid confirmed that the scene looked good in a Quest 3S connected by USB Quest Link. This does not replace detailed button-mapping, comfort, or performance checks.

## Understand the code for the presentation

- **RegularGrabber.cs** chooses an object using the ray or bubble cursor, listens to controller actions, and asks the object to move, rotate, or release.
- **Grabbable.cs** saves the object's original transform when grabbed. It shows placement feedback and restores the transform if placement is invalid.
- **DReference.cs** links a furniture object to its counterpart. Its update methods copy local position, rotation, and scale between the full-size room and miniature.
- **RReference.cs** links the two room containers.
- **WIMController.cs** manages the existing miniature and catalogue.
- **CameraRef.cs** contains WIMHome's inherited viewpoint-marker behavior.

The new furniture keeps the original root colliders, indicators, and links. Its mesh is a child named `Dollhouse Visual`. The visual's own colliders are disabled so they do not intercept selection rays before the Grabbable root. Models were fitted to the original interaction bounds; they are not architectural measurements.

## Checks and known limits

The Windows x64 development build succeeded. Automated checks passed for scene references, startup, furniture movement/pair synchronization, release, invalid-placement rollback, and empty-room selection. A null-target crash in the original bubble selection was fixed.

Unity 6.6 also emitted an editor-only `UnityEditor.Search.SearchDatabase` indexing exception in batch Play Mode. The validation report counts this separately from project errors; it is not hidden or treated as a headset pass.

Initial headset viewing was confirmed by Sabid on Quest 3S over USB; exhaustive hardware verification is pending. Without a connected OpenXR headset, Unity may report that OpenXR could not initialize; this does not test VR tracking. The inherited interaction design needs usability testing before the final demo.

Local Windows builds go to `Builds/Windows/RoomBaseline.exe` and are excluded from Git. Editor validation utilities are under `Assets/Editor`.

## Team workflow and attribution

Coordinate ownership before editing BaselineRoom; Unity scene conflicts are difficult to merge. Work on separate branches and keep `.meta` files with every asset. See CONTRIBUTING.md.

See **THIRD_PARTY.md** and **UPSTREAM_README.md** for source and asset credits. Keep the repository private. Each teammate should acquire the free Dollhouse asset through their own Unity account before independently using the pack.


## Learn and plan the next session

Read [STUDY_GUIDE.md](STUDY_GUIDE.md) for the code walkthrough, proposed study split, and three candidate shared interactions. These ideas are not implemented yet.

