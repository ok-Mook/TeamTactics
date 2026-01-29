_TeamTactics_

## Setup
### 1.) Install Prerequisites
Git
- Mac OS: Can be installed in the terminal via <mark>brew install git</mark>
- Windows: Install from [git-scm](https://git-scm.com/install/windows)
Git LFS (Large File Storage)
- Used for binary assets (audio, source art files, etc.) to keep repo manageable. 
	- Mac: Can be installed in the terminal via <mark>brew install git-lfs</mark>
	- Windows: Install from [git-lfs](https://github.com/git-lfs/git-lfs?tab=readme-ov-file#installing)

### 2.) Clone Repository
Recommended: GitHub Desktop -> [download](https://desktop.github.com/download/)
- Clone repository TeamTactics

### 3.) Initialize Git LFS (one-time per)
From the repo root:
- <mark>git lfs install</mark>

If assets don't appear correctly after cloning:
- <mark> git lfs pull</mark>

Note: If you add new binary file types (images/music), update <mark>.gitattributes</mark>.
Currently supported: Audio (<mark>.wav .mp3 .ogg</mark>), Image source files (<mark>.psd .aseprite</mark>)

### 4.) Open the Unity Project
In Unity Hub, open the project folder:
- TeamTactics/ (the folder that contains Assets/, Packages/, ProjectSettings/)
- Library/, Temp/, and Logs/ will be generated locally and should **never** be committed.
- Note: If Unity Hub asks for a project path, choose the inner TeamTactics/ folder—not the repo root.
 
### 5.) Unity settings (required)
Within Unity:
- Edit -> Project Settings -> Editor
	- Asset Serialization: Force Text
- Edit -> Project Settings -> Version Control
	- Version Control: Visible Meta Files (required for Git)
	- Unity Version Control: Disabled

 
## Workflow Rules:
### Branching
- <mark>main</mark> should always stay in a working/playable state.
- Create branches per task:
  - feature/menu
  - feature/player-controller
  - bugfix/player-movement
### Merging
- Open a PR into <mark>main</mark> when your change runs and the project opens cleanly.
- Pull latest <mark>main</mark> before you start work and before opening a PR.
### Features
- Any worked on or planned feature(s) should be either modified|added in _Issues_ or _Projects_
