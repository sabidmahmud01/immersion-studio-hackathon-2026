# Study the baseline and plan the original contribution

## Checkpoint — November 7, 2026

Sabid reports that the room looks good after connecting a Meta Quest 3S over USB Quest Link and starting Unity Play Mode. This is a user-confirmed headset viewing check, not a measured performance test or exhaustive controller test. Windows build and automated movement/pairing/rollback checks passed earlier. The editor search-cache error remains a separate known issue.

The baseline is single-user. Two linked copies of furniture are NOT two networked users. Multiplayer is still required for the hackathon's shared interaction brief.

## Start at home

1. Clone the private repository or fetch and switch to main after this checkpoint is merged. Pull before opening Unity.
2. Open the repository folder in Unity Hub with 6000.6.8f1. Let packages finish importing.
3. Open Assets/Scenes/BaselineRoom.unity, or choose Team > Open baseline room.
4. For VR, install Meta Horizon Link, connect the headset, launch Quest Link, make Meta the active OpenXR runtime, then press Play in Unity. Stop/restart Play after reconnecting a headset.
5. Without a headset, explore with Scene view: hold right mouse and use WASD, Q/E. This is editor navigation, not implemented player locomotion.
6. Branch from main before making changes. Only one person should edit BaselineRoom at a time; other people can work in their own test scenes or scripts. Always commit .meta files with assets.

Generated Library, Temp, Logs, and Builds folders are deliberately excluded from Git. Teammates rebuild these locally. Acquire the free Dollhouse pack through your own Unity account. Read THIRD_PARTY.md before sharing assets outside the team.

## Five Unity concepts to understand first

- GameObject: a named object in the Hierarchy, such as a chair or controller.
- Component: behavior or data attached to an object: Transform, collider, renderer, or our C# scripts.
- Transform: position, rotation, and scale. Local coordinates are relative to the parent; world coordinates are relative to the scene.
- Serialized field: a script reference stored by Unity, usually assigned in the Inspector. A missing reference can produce a NullReferenceException.
- Prefab: a reusable object template. A scene stores an arrangement of objects and prefab instances.

Awake initializes a component; Start sets up its runtime behavior before its first Update; Update runs each frame. Input action callbacks react to controller input. Start order between different scripts should not be assumed unless explicitly configured.

## What to read, in order

| File in Assets/Scripts | What it owns | Methods to trace |
| --- | --- | --- |
| RReference.cs | Link between a miniature room and its full-size room | referredRoom field |
| DReference.cs | Link between a furniture object and its counterpart | UpdateRefObject, UpdateRefScale, ChangeRoom, DestroyRefObj |
| Grabbable.cs | Saved starting transform, placement feedback, overlap checks, rollback | SetCurrentGrabber, UpdatePosAngNor, DisplayWarningMaterial, OnTriggerEnter/Exit |
| Grabber.cs | Base interface for grab/release behavior | Grab, Release |
| RegularGrabber.cs | Right-controller selection, movement, rotation, catalogue spawning and deletion | Start, findCurrentObject, Grab, Update, Release, ManipulateModel |
| WIMController.cs | Left-controller miniature, room switching, catalogue visibility | Start, ManipulateWIM, TriggerDown/Up, WareHouseOnOff |
| CameraRef.cs | Moves the XR origin from the viewpoint marker | myReferenceUpdate |
| Wall.cs | Shows/hides a wall based on the viewing direction | Update |

Assets/Editor contains setup and validation tools, not the runtime game loop. Assets/LowPolyInteriorsFree contains the publisher's models, materials, prefabs, examples, and tools. Packages/manifest.json pins the framework versions.

## Trace one action: moving a chair

1. RegularGrabber.Start subscribes Grab/Release to the right-hand grip action and subscribes rotation/deletion callbacks.
2. findCurrentObject selects via a ray in the full room or a bubble cursor near the miniature/catalogue.
3. Grab stores grabbedObject and calls Grabbable.SetCurrentGrabber(this). Grabbable saves the original parent, position, rotation and scale and turns on its indicator.
4. RegularGrabber.Update moves the held object. The full-room ray computes a floor intersection; miniature selection follows the controller. Grabbable constrains local height to the floor.
5. Grabbable's feedback update invokes DReference.UpdateRefObject, copying the local transform to the counterpart.
6. Trigger overlaps track whether placement is valid. Release calls SetCurrentGrabber(null): a valid placement stays; an invalid placement restores the saved state. A newly spawned invalid object can be discarded.

Why local coordinates? The miniature parent is smaller than the full-size room parent. The same local position places the chair at corresponding locations in both spaces despite their different world sizes.

Why disable the Dollhouse mesh colliders? WIMHome's ray checks for Grabbable on the hit collider's object. The preserved root collider owns that script. A child collider would intercept the ray without exposing that root component.

Catalogue templates initially have no counterpart. Grab instantiates both copies, assigns their DReference links, and marks the new object as awaiting valid placement.

## One-hour team study session

- 0–10 minutes, everyone: run the scene, identify XR Rig, Room1, the miniature and one chair in the Hierarchy. In Edit Mode inspect its Grabbable and DReference fields without changing them.
- 10–30 minutes, proposed split: Sabid traces Grabbable and DReference; Adel traces RegularGrabber and controller input; Wazeeh traces WIMController, CameraRef and scene structure. These are suggestions, not assigned tasks.
- 30–45 minutes: each person teaches the other two their flow while pointing at the actual methods. Explain what triggers the method, what data it reads, and what it changes.
- 45–60 minutes: on separate branches, add one temporary Debug.Log at grab/release, observe it, then remove it. Predict what happens if a pair reference is missing or the selection ray hits a child collider. Discuss the difference between this local pairing and real multiplayer.

Everyone should be able to answer: Who owns the selected object? When is its original position saved? Why does the miniature follow? What causes rollback? What is saved in the scene versus computed at runtime?

## Candidate original interactions — not implemented

These are proposed differentiators, not claims that nobody has ever built them. Build one coherent two-person interaction before adding more graphics or AI.

### 1. Resident-approved furniture proposals — recommended

A PC designer proposes a furniture position. The VR resident sees a translucent preview at full scale and accepts or rejects it with a controller action. Only acceptance moves the real furniture for both users. Rejection keeps the original and can leave a spatial note.

Why two people matter: one person arranges the layout; the person inside it judges the result at human scale. The approval step prevents furniture changing underneath the resident without warning.

Smallest demo: one room, one movable chair, one ghost preview, accept/reject, synchronized final position. Add stable furniture IDs, a proposal record, and one authoritative decision path. Keep previews separate from committed furniture so DReference does not accidentally commit every preview movement. Prevent competing grabs of the same object.

### 2. Protect my route

The VR resident marks a start and destination and specifies a simplified clearance requirement. The PC designer rearranges furniture while a shared corridor highlights intersections. Both confirm when the route becomes clear.

Why 3D matters: a route that looks clear from above can feel obstructed at eye level. Start with one straight corridor and box intersections, not a complete path planner. Present it as a prototype clearance aid, not a validated accessibility or safety assessment.

Extension points: object bounds from Grabbable, a separate route/clearance component, and synchronized endpoints. A live scan or computer vision is optional later, not a prerequisite.

### 3. Show me your viewpoint

The VR resident places a spatial marker where something blocks a view or feels inconvenient. The designer can inspect a camera preview from that marker and propose a change. The resident retests the same viewpoint after the change.

Smallest demo: one marker, one linked viewpoint preview, one furniture change. Use CameraRef as a reference for coordinate conversion; do not repurpose it to unexpectedly move the VR user's head.

## Next-session decision and implementation order

Recommended direction: resident-approved proposals, with one spatial issue marker if time permits. Keep role switching, multiple personas, hand gestures, live scanning, AI generation, and a full graphics migration out of the first shared test.

1. Choose one story and draw its two-user interaction sequence.
2. Establish a two-computer shared session with one authoritative furniture object and a minimal desktop interaction. Do this before polishing the scene.
3. Implement proposal preview and resident approval for that one object.
4. Test simultaneous input, rejection, disconnect, and rejoin. A single-user mirror is not proof of multiplayer.
5. Expand to a small room only after the loop works. Then improve materials and lighting if time remains.

## Presentation structure (3–5 minutes)

- State the problem and show the two distinct users.
- Demonstrate a blocked or inconvenient layout, a proposal, resident feedback, and the final shared result.
- Explain one real code path, such as proposal -> preview -> approval -> authoritative update -> both clients.
- Credit WIMHome for the baseline interaction and layouts, ForgeWorks for the furniture, and Unity frameworks for XR. Clearly identify the team's own additions.
- State tested devices, limitations, and what remains future work.

Avoid presenting the inherited miniature/bubble cursor as the team's original invention. Today we have a working starting point; the shared interaction will be the contribution to develop and demonstrate.
