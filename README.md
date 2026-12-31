# Spellcaster University for Archipelago

A Quick Play integration for the Windows Steam edition of Spellcaster University. Build classrooms, train students and earn checks for your multiworld. The in-game client tracks received items, sent items and remaining objectives. Campaign saves are unsupported.

| Component | Version |
| --- | --- |
| APWorld | 1.3.2 |
| BepInEx client | 1.3.3 |
| Tested Archipelago | 0.6.8 |

**[Installation guide](INSTALL.md)** · [Nature example](examples/Nature.yaml) · [Tests](source/tests/README.txt)

## Host a game

1. Run `./source/Build.ps1 -WorldOnly` in PowerShell. The APWorld can be built without the game.
2. Install `source/build/spellcaster_university.apworld` through Archipelago Launcher and restart the launcher.
3. Copy [the Nature example](examples/Nature.yaml) to your Players folder. Change `YourSlot` to your Archipelago slot name. Give the host the same APWorld and YAML.
4. Generate the multiworld. This preset has 450 checks and requires 30 of 50 crest fragments and 100 graduates. Other presets can change these totals.

## Build and play on Windows x64

Use PowerShell 7, a .NET SDK, .NET Framework 4.x and an installed Steam copy of the game. Place the following original packages at the repository root. The setup helper verifies their checksums and creates a separate game copy under `Runtime/Game` (about 7 GB).

- `BepInEx_win_x64_5.4.23.5.zip` from BepInEx
- `archipelago.multiclient.net.6.7.1.nupkg` from NuGet

Run these commands from the repository root.

```powershell
./source/Build.ps1 -Setup
./source/Build.ps1
./source/build/ReleaseRules.exe
./source/tests/ManualGoalTest.ps1
./Prepare.exe
```

Connect before starting Quick Play. Enter the server address and your slot name. A bare `archipelago.gg` address with a port uses secure WebSockets. For a local server, use `127.0.0.1:38281` or your chosen port.

| Key | In-game action |
| --- | --- |
| F4 | Remaining checks |
| F5 | Career requirements |
| F6 | Expand the log and chat |
| F7 | Toggle the overlay |
| F8 | Session settings |

## Universal Tracker

Install Universal Tracker separately and use the host's APWorld and YAML. Green checks follow generation logic. Yellow checks are estimates for additional routes, including grinding and random events. UT cannot see all live game counters.

## Multiplayer notice

Client 1.3.3 includes a manual goal override. With host approval only, `/forcegoal` followed by `/forcegoal confirm` within 60 seconds reports completion without checking the victory requirements. This can trigger automatic item release. The server announces the goal. Treat other chat input as public.

See [test notes](source/tests/README.txt) for regression and local multiworld tests. The repository excludes Steam files, game saves, third-party binaries and generated rooms.
