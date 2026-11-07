# Third-party sources and migration record

## WIMHome

Source: https://github.com/Haoyu-Tan/WIMHome
Imported revision: ac597dbb00963b5bdac6303c48acb8dc5d274b49
Original project: WIMHomeDecoration, Unity 2020.3.18f1.

Sabid reports that the author directly authorized this project's reuse. Private correspondence is not included. The upstream repository did not include a LICENSE file at inspection; this adaptation does not declare the upstream code to be MIT-licensed or grant broader redistribution rights. Preserve attribution and confirm any expanded distribution with the author.

The original README is preserved as UPSTREAM_README.md, including its author-provided asset credits. The full upstream checkout is retained separately in the local workspace as WIMHome-reference.

Inherited: room layouts, bubble selection, miniature/full-room pairing, catalogue spawning, rotation/scaling, placement feedback, deletion, and viewpoint marker behavior. The team must credit these when presenting.

Adaptations:
- Unity 6000.6.8f1 and compatible package versions.
- Windows PC OpenXR and Oculus Touch profile instead of old Oculus/WindowsMR providers.
- XR Origin replaces the unsupported XR Rig component.
- 146 visual replacements using Dollhouse FBX models; original interaction bounds and room/furniture links preserved.
- Empty-target guards in RegularGrabber prevent dereferencing a missing bubble selection.
- BaselineRoom scene, configuration/validation utilities, and team instructions.
- Unused legacy models/prefabs are excluded from this baseline. The local migration retained them outside Assets, and the upstream revision remains available.

## Dollhouse Free / Low Poly Interiors Free

Publisher: ForgeWorks
Asset Store product: https://assetstore.unity.com/packages/3d/props/interior/dollhouse-free-modular-low-poly-interiors-furniture-room-kit-411314
Version: 1.0; acquired through Sabid's Unity account after the user confirmed reviewing and accepting the terms.
Imported folder: Assets/LowPolyInteriorsFree.

The asset remains subject to the Unity Asset Store agreement; it is not relicensed by this repository. Do not publish the raw asset pack as a separate download. Each collaborator should acquire their own free entitlement for independent use. Included publisher scripts and documentation retain their original content.

## Other retained WIMHome assets

The baseline still uses some original environment, controller, material, and indicator assets. The upstream README credits Quaternius, Arrow Waypointer, skybox, ground, wood, and floor packs. Preserve those credits; author permission for WIMHome does not replace third-party asset terms.

Unity package dependencies retain their own licenses and are resolved through Unity's official registry. No package-cache copies are committed.
