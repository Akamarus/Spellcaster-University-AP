# Getting started

## I'm joining a game

1. Install Spellcaster University through Steam on Windows. Leave about 7 GB free for the modded copy.
2. Download **[Spellcaster-University-AP-Windows.zip](https://github.com/Akamarus/Spellcaster-University-AP/releases/latest/download/Spellcaster-University-AP-Windows.zip)**. Right-click it, choose **Extract All** and pick a folder you can keep, like Documents. Open the extracted folder.
3. Open **SpellcasterUniversity.yaml** with Notepad. Replace `YourSlot` on the `name:` line with your player name. For example, `name: Merlin`. Save it and send the YAML to your host. If the room is already generated, use the name you originally submitted.
4. Double-click **SpellcasterAP.exe**. Click **Install and play**. The first time, it downloads BepInEx and the Archipelago client library, checks both files and copies the game. You don't need to move anything into Steam.
5. In the game, press **F8** if you don't see the connection window. Enter the address your host gave you, like `archipelago.gg:12345`. Use your slot name and leave the password blank unless your host gave you one.
6. Click **Connect to Archipelago**. Once connected, start **Quick Play**. Coming back later? Open **SpellcasterAP.exe**, reconnect to the same room and load your campus.

## I want to change my settings

Edit the YAML **before** your host generates. Keep the spaces at the start of each line. The supplied settings give you 450 checks and a goal of 30 crest fragments and 100 graduates.

- **starting_school** picks your first school. Leave it on `any` for a random one or choose `nature`, `arcane`, `shadow`, `light` or `alchemy`.
- **crest_fragments_required** sets how many fragments you need. Standard has 50 available.
- **graduates** sets the number of students you need to graduate. Zero uses the preset.

## I'm hosting

1. Install [Archipelago](https://archipelago.gg/) and download [spellcaster_university.apworld](https://github.com/Akamarus/Spellcaster-University-AP/releases/latest/download/spellcaster_university.apworld). You can host without owning the game.
2. In Archipelago Launcher, choose **Install APWorld**, select the file and restart the launcher.
3. Put the submitted YAMLs in **Players**. Include only the players for this game. Generate as usual and share the room address with everyone.

## I'm using Universal Tracker

Install the same APWorld your host used and Universal Tracker in your Archipelago Launcher. Put your submitted YAML in **Players**, restart the launcher and connect Universal Tracker to your room and slot. Green follows the generation rules. Yellow can depend on time, draws or events. Use **F4** in the game to check what's actually left.

## Something went wrong

- **Can't find the game?** Right-click Spellcaster University in Steam, choose **Manage > Browse local files**, then select **Spellcaster University.exe** in the launcher file picker.
- **Download failed?** Open the link shown in the error message. Save the file beside SpellcasterAP.exe without extracting it and try again.
- **No overlay?** Start through SpellcasterAP.exe and try F7 or F8. If you have no SpellcasterAP.exe, check that you downloaded the Windows ZIP under Assets.
- **Can't connect?** Check the port and the name in the YAML your host used. You can type the address directly without adding wss://.
- **Updating?** Close the game and back up **Runtime/Game/UniversityAP**. Extract the new ZIP over the same folder, replacing the launcher and mod. Keep your existing player YAML somewhere safe first. The ZIP includes a fresh player template. Use SpellcasterAP.exe after updating.
- **Still stuck?** [Open an issue](https://github.com/Akamarus/Spellcaster-University-AP/issues) with what happened and your versions. Logs are in **Runtime/Game/APLogs**. Remove private details and chat before sharing.
