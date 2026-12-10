# The Cartographer's Curse (TeamTactics)

A collaborative, grid-based, turn-based tactical RPG developed in Unity and C#. The project explores tactical combat, character control, exploration and game systems through iterative team development.

## Project overview

The Unity project contains gameplay scripts for combat, turn management, player and enemy controllers, grid snapping, inventory, interactable objects, tutorials and UI. The repository also contains scenes, models and supporting assets.

This is a team project; individual contributions should be attributed through the commit history and pull requests. This README does not claim that any one contributor implemented every system.

## Getting started

1. Install Git, Git LFS and Unity Hub.
2. Clone the repository, using GitHub Desktop or the command line:
   ```sh
   git clone https://github.com/ok-Mook/TeamTactics.git
   cd TeamTactics
   git lfs install
   git lfs pull
   ```
3. Open `the-cartographers-curse/` in Unity Hub using Unity **6000.3.8f1**, as specified in `ProjectSettings/ProjectVersion.txt`.
4. In Unity's Project Settings, use Force Text asset serialization, visible meta files and disable Unity Version Control for the Git workflow. Exact setting locations may differ by editor version.

If binary assets are missing, run `git lfs pull` again. Git LFS currently tracks audio (`.wav`, `.mp3`, `.ogg`) and source art (`.psd`, `.aseprite`); update `.gitattributes` when introducing new large asset types. Do not commit generated `Library/`, `Temp/` or `Logs/` directories.

## Repository structure

- `the-cartographers-curse/Assets/Scripts/` — gameplay and UI logic.
- `the-cartographers-curse/Assets/Scenes/` — Unity scenes.
- `the-cartographers-curse/Packages/` — package configuration.
- `the-cartographers-curse/ProjectSettings/` — editor and project configuration.

## Team workflow

Keep `main` in a working state. Create feature or bug-fix branches, pull the latest `main` before work and before opening a PR, and open a PR when the project opens cleanly and the change runs. Track planned and active features in Issues or Projects.

This README describes the repository as inspected; a fresh editor import, playable build and asset-license audit have not been performed for this documentation update.
