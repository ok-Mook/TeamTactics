_TeamTactics_

## Prerequisites 
### 1.) Install Git
- Mac OS: Can be installed in the terminal via <mark>brew install git</mark>
- Windows: Install from [git-scm](https://git-scm.com/install/windows)
	
### 2.) Install Git LFS (Large File Storage)
Used for binary assets (audio, source art files, etc.) to keep repo well kept. 
- Mac: Can be installed in the terminal via <mark>brew install git-lfs</mark>
- Windows: Install from [git-lfs](https://github.com/git-lfs/git-lfs?tab=readme-ov-file#installing)
 
### 3.) To ensure .meta files are tracked correctly  and assests are merge friendly
	Should be on by default but just in case. 
	
	Within Unity Editor Settings
	Edit -> Project Settings -> Editor
		Asset Serialization: Force Text
	Project Settings -> Version Control
	Version Control: Visible Meta Files
	Disable Unity Version Control

### Recommended
GitHub Desktop:
  [download](https://desktop.github.com/download/)
  - Once installed, clone respository 'TeamTactics'
 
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
