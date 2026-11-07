# Room interaction prototype

Open Assets/Scenes/SharedRoom.unity and press Play. RoomPrototype.cs automatically starts only in that scene. It creates three block placeholders for furniture and reuses the saved floor. These runtime objects disappear when Play stops; the script recreates them next time.

## Demonstrate the interaction

1. In Designer view, click the orange table.
2. Click an exposed part of the floor. The cyan box represents a proposed position; the original object stays put.
3. Switch to Resident. This camera is 0.9 Unity units above the floor as an illustrative child-height perspective.
4. Mark the selected object for attention. A red marker becomes its child, so movement carries the marker along.
5. Accept the move, or reject it. Acceptance updates the furniture Transform.position; rejection discards the proposal.

## Explain the code

- Boot: creates the behavior when SharedRoom starts.
- Start: sets up the floor, camera, and placeholder furniture.
- Box: creates a cube and applies its size and color.
- SetView: changes the camera position and viewing direction for each role.
- Update: checks for a click, casts a ray from the camera through the cursor, and identifies the object hit by that ray. The built-in Respawn tag currently distinguishes the three selectable placeholders from the floor.
- OnGUI: draws prototype controls and handles role switching, feedback, and proposal approval.

A Collider makes an object detectable by the ray. A Transform stores its position, rotation, and scale. A Material controls its visual surface. Parenting the marker to furniture makes its position relative to that furniture.

## Validation and limitations

Tested in the Unity Editor: the scene runs, furniture selection works, a proposed position appears, the resident viewpoint opens, a feedback marker appears, and accepting a proposal moves the selected object. Play mode was stopped after testing.

This is a local interaction prototype with role switching. It does not yet connect two users or support a headset. The preview is currently a solid cyan placeholder, there is one feedback marker at a time, and placement only checks room boundaries, not furniture overlap. No real-world safety assessment is performed.

Next: replace local role switching with two connected players, synchronize proposals and feedback, add resident navigation, and validate XR controls on the actual headset.
