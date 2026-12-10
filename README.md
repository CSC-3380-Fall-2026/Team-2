<h1>
  Rattom Phaser™<br>
  <sub><sub><em>A Game Developed by Team #2</em></sub></sub>
</h1>

## Members
Project Manager: Zavier Lamotte (@Zaevir)\
Communications Lead: Cole Salinas (@ThickHamm)\
Git Master: Ulisess Munoz (@ulisesst2)\
Design Lead: Ben Bertoni (@gizmo-rat)\
Quality Assurance Tester: Anthony Meiers (@bobbbbbbbbbbbbbbbbbbbbbbbb)\
Quality Assurance Tester: Malcolm Jones (@MalcolmJ-Cyber)

## About Our Game
Rattom Phaser ™ is a top-down, puzzle-based, rogue-like game. You play as a fat rat named Nathaniel inside the "Quantum World" after he was shrunk down from a science experiment. The objective is to clear maps by completing puzzles, defeating enemies, and slaying the map's boss, by taking advantage of the player's movement and "atom phasing" abilities. This program was made on Unity with C#.

## Platforms Tested on
- Windows 11
- Mac OS - 27

# Important Links
[Kanban Board](https://project3380.atlassian.net/jira/software/projects/PROJ/boards/3?filter=&groupBy=none&atlOrigin=eyJpIjoiMjQwOWYwOGI0YjQwNDFmODgxOWNlOWJhYzVhZGYxOTYiLCJwIjoiaiJ9) \
[Designs](https://docs.google.com/document/d/1UxpJH42OR5xD8kOiIZTW70H3iBM0Vnb5hL0EZOIKJiY/edit?usp=sharing) \
[Style Guide](https://docs.google.com/document/d/1Yz1OhbzJJStCec292NNgdt1r_GBJsA2VJSNYZZ6JO60/edit?usp=sharing)

# How to Run Dev and Test Environment
### Dependencies

Use **Unity Editor `6000.6.2f1`** to run Rattom Phaser™. Unity will compile the C# gameplay scripts and run the game UI in the same Play Mode session.

| Dependency | Minimum Version | What is the dependency for? |
|:---:|:---:|:---:|
| [Unity Hub](https://docs.unity.com/en-us/hub/install-hub) | `4.0.0` | Installs the Unity Editor, manages your license, and opens the project. |
| [Unity Editor](https://docs.unity.com/en-us/hub/add-editor) | **`6000.6.2f1`** | Runs and tests the game from source. This is the project’s required Editor version. |
| [Git](https://git-scm.com/install/windows) | `2.56.1` recommended | Clones the project. On macOS, Git from Apple’s Command Line Tools also works for the clone commands. |
| [Git LFS](https://git-lfs.com/) | `3.8.1` | Downloads large project assets. |
| [Github Desktop](https://github.com/apps/desktop) | `3.8.1` | Managing Branches locally as well as for easing local developments. |
| [Visual Studio Code](https://code.visualstudio.com/download) | `1.150` Stable | Recommended IDE for developments on the project. |
| [Visual Studio Editor Unity Package](https://docs.unity3d.com/Packages/com.unity.ide.visualstudio@latest/) | `2.0.20` or later | Connects Unity to VS Code for script editing and debugging. |



[Unity Package Manager](https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/environment-and-tools/scripting-ide-support) installs the project’s packages on first open using `Packages/manifest.json` and the versions resolved in `Packages/packages-lock.json`.

### IDE

Overall, we recommend using the VS Code IDE to develop on the project. We choose this because the [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit#license) is free for academic use, the IDE is also recommended for a lot of different LSU courses. Below are the minimum extensions required to use VS Code with our project and make developments. Of course, you can also use other IDE's for the project like Rider, or Cursor.
| Extension | Minimum Version | Marketplace ID |
|:---:|:---:|:---:|
| [.NET Install Tool](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.vscode-dotnet-runtime) | `3.2.0` | `ms-dotnettools.vscode-dotnet-runtime` |
| [C#](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp) | `11.10.7` | `ms-dotnettools.csharp` |
| [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) | `11.12.6` | `ms-dotnettools.csdevkit` |
| [Unity](https://marketplace.visualstudio.com/items?itemName=VisualStudioToolsForUnity.vstuc) | `1.3.2` | `VisualStudioToolsForUnity.vstuc` |

### Downloading Dependencies

#### 1. Install Git and Git LFS

- **Windows:** Run the Git for Windows installer and leave **Git LFS** selected. Open **Git Bash** from the Start menu.
  see [Downloading Git for Windows](https://git-scm.com/install/windows)
- **macOS:** Open **Terminal**. If Homebrew is installed, run `brew install git git-lfs`. You can also run `xcode-select --install` to install Git through Apple’s Command Line Tools, then install Git LFS separately.
  see [Git LFS downloads](https://git-lfs.com/) or [Git for macOS](https://git-scm.com/install/mac)

Verify the installation and enable Git LFS:

```bash
git --version
git lfs version
git lfs install
```

#### 2. Install Unity Hub and Unity Editor

1. Download [**Unity Hub**](https://docs.unity.com/en-us/hub/install-hub) for your operating system. On Windows, run the installer. On macOS, open the downloaded disk image and move Unity Hub to **Applications**.
2. Open Unity Hub and sign in with a Unity account. If prompted, activate your **Unity Personal** license.
3. In Hub, go to **Installs → [Install Editor](https://unity.com/releases/editor/whats-new/6000.6.2f1)** and select **`6000.6.2f1`**. If it’s missing from the list, open the release page for that exact version and choose the Unity Hub install option.

#### 3. Install VS Code and Its Extensions

1. Install **VS Code Stable**. On Windows, select **Add to PATH** in the installer if offered. On macOS, move VS Code into **Applications**, open it, press **Cmd+Shift+P**, and search for **Install `code` command in PATH**. Reopen your terminal afterward.
  see [VS Code downloads](https://code.visualstudio.com/Download) & [VS Code command-line setup](https://code.visualstudio.com/docs/configure/command-line)
3. Install the listed extension versions from Git Bash or Terminal:

   ```bash
   code --install-extension ms-dotnettools.vscode-dotnet-runtime@3.2.0
   code --install-extension ms-dotnettools.csharp@11.10.7
   code --install-extension ms-dotnettools.csdevkit@11.12.6
   code --install-extension VisualStudioToolsForUnity.vstuc@1.3.2
   code --list-extensions --show-versions
   ```

4. After opening the project in Unity, open **Package Manager** and confirm **Visual Studio Editor** is installed. In Unity’s **Preferences → External Tools**, set **External Script Editor** to **Visual Studio Code**. Double-click any C# script in Unity to verify it opens in VS Code.
  see [Unity setup for VS Code](https://code.visualstudio.com/docs/other/unity)

## Commands for Running the Project from Code

### 1. Clone the Project

Open **Git Bash** on Windows or **Terminal** on macOS. Replace the placeholder with the clone URL under the code option above.

```bash
mkdir -p "$HOME/Projects"
cd "$HOME/Projects"
git clone "https://github.com/CSC-3380-Fall-2026/Team-2.git" rattom-phaser && cd rattom-phaser && git lfs pull
```

After cloning, the project is in `~/Projects/rattom-phaser`. Select the folder containing `Assets`, `Packages`, and `ProjectSettings` when opening it in Unity.

### 2. Open the Source Project in Unity

In **Unity Hub → Projects → Add project from disk**, select the `rattom-phaser` folder and open it with Unity Editor `6000.6.2f1`**. Wait for Unity to finish importing assets and compiling scripts. 
  see [Open a project in Unity Hub](https://docs.unity.com/en-us/hub/project-manage)

You can also open the source project from the terminal. These commands use Unity Hub’s default Editor installation paths. 
  see [Unity Editor command-line guide](https://docs.unity.com/en-us/engine/6000.6/manual/unity-editor/command-line-arguments/run-unity)

**Windows — Git Bash**

```bash
cd "$HOME/Projects/rattom-phaser"
"/c/Program Files/Unity/Hub/Editor/6000.6.2f1/Editor/Unity.exe" \
  -projectPath "$(cygpath -w "$PWD")"
```

**macOS — Terminal**

```bash
cd "$HOME/Projects/rattom-phaser"
"/Applications/Unity/Hub/Editor/6000.6.2f1/Unity.app/Contents/MacOS/Unity" \
  -projectPath "$PWD"
```

### 3. Run the Game in Play Mode

1. In Unity’s **Project** window, go to **Assets → Scenes → Actual Rooms**.
2. Double-click **Start Menu** to open the starting scene.
3. Click **Play** at the top of the Unity Editor, maximize the gameplay window by clicking the vertical triple dots in the corner and clicking **Maximize**.
4. Click inside the **Game** tab, select a map and save slot, then start a new game.
5. Click **Play** again to stop.

## Puzzle Objectives Ingame

For the Maze4 scene in Map #1, you are racing through a maze with falling floors to get to the key in the middle of the maze, and then going the opposite way to return back to the entrance to proceed to the boss room.

For Map #2, inside the left room (Room #1) you have to make it to the key before the sliding doors close. Inside the the upper room, you have to light the torches in the correct order before the player burns. Finally in the right room, you have to push a cheese block onto the conveyor in the middle of the room and activate the correct buttons to move the cheese block to the end button without destroying it (cheese respawns on destruction). Do all of these and the boss room will open.

# Credits
- Sprites outside of the one's created by the design lead were taken from [CraftPix.Net](https://craftpix.net/)
- Sound Effects and Music were taken from [Pixabay](https://pixabay.com/sound-effects/) & [OpenGameArt](https://opengameart.org/)

