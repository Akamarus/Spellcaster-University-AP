# Spellcaster University Archipelago

Collect 30 of the 50 crest fragments and graduate 100 students to win. I use these settings for syncs (450 checks). You start with a random school and can finish without clearing every check.

## Install on Windows

1. Close the game and download [Spellcaster-University-AP-Windows.zip](https://github.com/Akamarus/Spellcaster-University-AP/releases/download/v1.3.6/Spellcaster-University-AP-Windows.zip). Right-click the ZIP and choose **Extract All**.
2. Open `SpellcasterUniversity.yaml` in Notepad, replace `YourSlot` with your player name and send the file to your host. If the room is already generated, use the name you submitted.
3. Double-click `SpellcasterAP.exe` and click **Install and play**. The first launch downloads the required files and makes a separate copy of the game (about 7 GB).
4. Enter your room address and slot name in the Archipelago panel. Click **Connect to Archipelago**, wait for **Connected**, then start **Quick Play**. Give each seed its own save and reconnect before loading it.

**Coming back to play?** Use `SpellcasterAP.exe` and click **Play** each time. Launching through Steam opens the unmodded game.

**F4** shows remaining checks. **F5** shows career requirements. **F6** opens chat and item history. **F7** toggles the overlay. **F8** opens connection and save settings.

## YAML settings

For a standard sync, **just change `YourSlot`** and send the file to your host. If you want to customize it, edit the values on the right and keep the indentation. Changes only apply to new seeds.

| Setting | In the download | What it does |
| --- | --- | --- |
| `name` | `YourSlot` | Your player name. Use the same name when connecting. |
| `game` | `Spellcaster University` | Tells Archipelago which game to generate. Leave this and the matching section heading alone. |
| `starting_school` | `any` | Picks a random first school. Choose `nature`, `arcane`, `shadow`, `light` or `alchemy` to pick your own. |
| `pool_size` | `standard` | Choose `short` (200 checks), `standard` (450) or `extended` (600). Turning off check types lowers the total. |
| `goal` | `crest_hunt` | Collect crest fragments and graduate students. [Other goals and optional settings](https://github.com/Akamarus/Spellcaster-University-AP/blob/main/SETTINGS.md) |
| `crest_fragments_required` | `30` | Fragments needed to win. There are 30, 50 or 75 available by size. For a short game, try `20` so you can miss a few. |
| `graduates` | `100` | Students you need to graduate. This stays at 100 if you only change the pool size. Set it to `0` to scale with size. |

## Hosting and Universal Tracker

- **Hosts** need [spellcaster_university.apworld](https://github.com/Akamarus/Spellcaster-University-AP/releases/download/v1.3.6/spellcaster_university.apworld) in `custom_worlds` and Archipelago 0.6.8 or newer.
- **Optional UT** uses that same APWorld plus `tracker.apworld` in `custom_worlds`. Put your YAML in `Players`, restart the launcher and open **Universal Tracker**.

[Player YAML](https://github.com/Akamarus/Spellcaster-University-AP/releases/download/v1.3.6/SpellcasterUniversity.yaml) · [Setup and troubleshooting](https://github.com/Akamarus/Spellcaster-University-AP/blob/main/INSTALL.md) · [Build instructions](https://github.com/Akamarus/Spellcaster-University-AP/blob/main/BUILD.md)

Built for Spellcaster University on Steam (Windows x64). **Quick Play only.** Client **1.3.5** uses APWorld **1.3.2**.
