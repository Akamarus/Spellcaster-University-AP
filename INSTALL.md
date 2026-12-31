# Installation

This project supports **Quick Play on Windows x64**. If you only generate seeds, follow the host instructions. Players need the game client. Universal Tracker is optional.

## Get the source

Use **Code → Download ZIP** on GitHub and extract it to a writable folder, or clone the repo. Open PowerShell 7 in the folder containing this file. Keep the project outside the Steam game directory.

## Host a multiworld

1. Install [Archipelago](https://archipelago.gg/) 0.6.8 and run the following command from the repository root.

   ~~~powershell
   .\source\Build.ps1 -WorldOnly
   ~~~

2. Open Archipelago Launcher, choose **Install APWorld**, select `source/build/spellcaster_university.apworld`, and restart the launcher.
3. Copy [Nature.yaml](examples/Nature.yaml) into the launcher's **Players** folder. Replace **YourSlot** with a unique slot name. Keep one YAML per player and remove unrelated YAMLs from the generation folder.
4. Generate the room as usual. Share the room address and slot name with each player. Use the same APWorld version for generation and tracking.

The example starts with Nature, uses 450 checks and requires 30 of 50 University Crest Fragments plus 100 graduates. The client checks graduations in-game. Change the YAML before generating a seed. Editing a local YAML won't change an existing room.

## Build the game client

Install the Windows Steam version of Spellcaster University, [PowerShell 7](https://github.com/PowerShell/PowerShell/releases), a [.NET SDK](https://dotnet.microsoft.com/download) in the default Windows location and .NET Framework 4.8. Allow about 7 GB for the separate game copy.

Download both packages and keep them **unextracted** beside Play.cmd. The launcher verifies the package hashes before copying game files.

| Package | File name expected by setup |
| --- | --- |
| [BepInEx 5.4.23.5, Windows x64](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5) | BepInEx_win_x64_5.4.23.5.zip |
| [Archipelago.MultiClient.Net 6.7.1](https://www.nuget.org/packages/Archipelago.MultiClient.Net/6.7.1) | archipelago.multiclient.net.6.7.1.nupkg |

Run these commands in order. Setup creates Runtime/Game from your Steam installation. The second command builds the plugin and APWorld.

~~~powershell
.\source\Build.ps1 -Setup
.\source\Build.ps1
.\source\build\ReleaseRules.exe
.\source\tests\ManualGoalTest.ps1
~~~

## Connect and play

1. Double-click **Play.cmd**. Keep the launcher window open while playing.
2. Enter the room address, your exact YAML slot name and any room password. For an Archipelago-hosted game, enter **archipelago.gg** followed by a colon and the room port. The client selects secure WebSockets automatically.
3. Connect, verify the slot and starting school, then start **Quick Play**. To resume, reconnect to the same room and load that campus.
4. Press **F4** to review outstanding checks or **F6** for the log and chat. Use **F8** for connection settings.

## Universal Tracker

Install the matching Spellcaster APWorld and Universal Tracker in the same launcher. Put the matching YAML in Players, restart the launcher and open Universal Tracker. Connect with the same room and slot. Green follows generation rules. Yellow indicates possible extra checks that can depend on time, card draws or events. The tracker cannot read every in-game counter.

## Updates and troubleshooting

- **Missing package** — Verify the two filenames, versions and architecture. Setup expects the original downloads.
- **No overlay** — Launch Play.cmd from the built project. Starting the Steam copy directly opens the unmodified game.
- **Wrong seed or slot** — Check the original room and slot before loading a campus. Keep each seed's saves separate.
- **Updating the client** — Close the game, back up Runtime/Game/UniversityAP, update the source and rerun the full build. Play.cmd copies the updated plugin into the runtime on launch.
- **Reporting a problem** — Include the client and APWorld versions, what you did and what happened. Check Runtime/Game/APLogs locally. Redact chat, player names, addresses and credentials before sharing any log excerpts.
