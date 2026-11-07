# Working together

Team: Sabid, Adel, and Wazeeh. We are building a shared room-design experience with desktop designer and VR resident roles. The final name is undecided. Current work is limited to the WIMHome-based PC VR baseline; shared networking comes later. See the README for the current scope.

## Shared workspace

- Code and files: this repository.
- Task board: [Team board](https://github.com/users/sabidmahmud01/projects/5).
- Tasks and blockers: [GitHub Issues](https://github.com/sabidmahmud01/immersion-studio-hackathon-2026/issues).
- Tool setup: [team onboarding checklist](https://github.com/sabidmahmud01/immersion-studio-hackathon-2026/issues/1).
- Quick coordination: the existing team group chat. Record decisions that affect implementation in the related issue.

## Before development

1. Accept your GitHub invitation and clone this repository.
2. Install Unity Editor **6000.6.8f1** and confirm your license in Unity Hub.
3. Confirm your setup in the onboarding issue.
4. Add the cloned repository folder to Unity Hub and open the shared project. Do not create a separate project. Follow the README for the starting scene.

## Tasks

Create one issue per concrete task. Include its outcome, one owner, and how we will verify completion. Use the shared board:

- To do: open and not started.
- In progress: the owner comments that work has started and links their branch.
- Review: link a pull request and ask one teammate to review.
- Done: merge the reviewed change and close the issue after checking it works.

If blocked, explain the blocker and who or what is needed in the issue, then alert the group chat.

## Changes

- Keep main usable. Work in short branches such as feature/adel-object-selection or fix/sabid-camera-input.
- Until the baseline is reviewed and merged, branch from baseline/wimhome-quest-pc. After merge, pull the latest main before starting new work.
- Open a pull request with a short explanation and what you checked.
- Ask a teammate to review before merging. These are team conventions, not enforced branch protections.
- Commit throughout the event. Avoid large last-minute uploads.

## Unity coordination

- Keep the same exact Editor version across the team; discuss upgrades first.
- Commit Assets, Packages, ProjectSettings, and the corresponding .meta files.
- Keep generated files excluded using the repository's Unity .gitignore.
- Keep Visible Meta Files and Force Text serialization enabled.
- Coordinate before editing the same scene or prefab. Agree on ownership for shared files.
- Discuss large binary assets before adding them; configure Git LFS if needed.

## Submission reminder

Deadline from the organizer's announcement: Monday, November 9, 2026, at noon. Confirm the organizer's timezone.

Deliver a 3–5 minute demo video and repository link, including a short explanation by team members of a key code section. Everyone must understand their contributions. Verify reviewer access before submission; do not change repository visibility without a team decision.

