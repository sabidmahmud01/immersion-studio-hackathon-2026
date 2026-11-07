# Immersion Studio Hackathon

Shared Unity project for Sabid, Adel, and Wazeeh. The final project name is undecided.

## Project direction

A desktop designer and a VR resident collaborate on the same room. The resident identifies spatial problems; the designer proposes furniture changes for them to evaluate together.

This repository currently contains the official Universal 3D (URP) starter project. Multiplayer, VR interactions, and gameplay are the next development milestone; they are not implemented yet.

## Open the project

1. Install **Unity Editor 6000.6.8f1** through Unity Hub and activate your Unity license.
2. Accept the GitHub repository invitation and clone this repository (or pull if already cloned).
3. In Unity Hub, choose **Projects > Add > Add project from disk** and select the cloned repository folder containing `Assets`, `Packages`, and `ProjectSettings`.
4. Open it with **6000.6.8f1**. Allow Unity to download packages and complete the first import.
5. Open `Assets/Scenes/SampleScene.unity`. This is the template scene, not a finished game.

Use this shared copy; do not create separate Unity projects or upgrade the Editor independently. The initial desktop setup does not require a headset. Headset support will be configured after the device is confirmed.

## Working together

- [Team board](https://github.com/users/sabidmahmud01/projects/5)
- [First milestone: shared cube and feedback](https://github.com/sabidmahmud01/immersion-studio-hackathon-2026/issues/2)
- [Onboarding checklist](https://github.com/sabidmahmud01/immersion-studio-hackathon-2026/issues/1)
- [Contribution guide](CONTRIBUTING.md)

Pull before starting, create a branch for your task, and open a pull request when it is ready. Have one teammate review before merging. Coordinate before editing the same scene or prefab; work on separate prefabs or test scenes when possible.

Commit `Assets` (including `.meta` files), `Packages`, and `ProjectSettings`. Do not commit `Library`, `Temp`, `Logs`, builds, or personal settings. Visible Meta Files and Force Text serialization are enabled for Git collaboration.

GitHub shares the project files and change history; it does not provide simultaneous Unity editing or in-game multiplayer. The multiplayer connection will be implemented separately.
