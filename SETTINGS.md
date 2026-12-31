# Optional YAML settings

[Back to the player settings](README.md#yaml-settings)

You can leave all of these out. To change one, add it under `Spellcaster University:` with two spaces in front. For example, add these lines below `graduates` to remove dungeon checks and let the campus grow without waiting for expansion items.

```yaml
  dungeon_checks: false
  construction_limits: false
```

## Goals

Every goal also requires the number of graduates you set. Where three numbers are listed, they go in order from short to standard to extended.

| Set `goal` to | What you need besides graduates |
| --- | --- |
| `crest_hunt` | Collect the requested fragments. You can skip individual rooms, careers and dungeons. |
| `academic` | Build all 20 classrooms and earn 20 / 30 / 40 certified upgrades. |
| `alumni` | Graduate students into 20 / 30 / 40 different careers. |
| `builder` | Build all 20 classrooms and all 15 utility room types. |
| `diplomat` | Reach 50 reputation with three factions. |
| `explorer` | Win five dungeon battles. You have to wait for dungeon events. |
| `grandmaster` | Meet the classroom and campus targets below. |

## Game settings

| Setting | If omitted | What it changes |
| --- | --- | --- |
| `crest_fragments_available` | `0` | Number of fragments in the pool. Zero uses the maximum of 30 / 50 / 75. You can lower it to any positive number below that limit. |
| `crest_fragments_required` | `0` | Zero uses 20 / 35 / 50. The download sets this to **30**. You can never need more than the number available. |
| `graduates` | `0` | Zero uses 50 / 100 / 150 for Crest Hunt or 75 / 100 / 150 for other goals. Choose 1–500 for a fixed target. |
| `construction_limits` | `true` | Start with less building space and find expansion items. Set to `false` to remove the mod's limits. |
| `career_checks` | `true` | Earn checks for specific graduate careers. |
| `artifact_checks` | `true` | Earn checks for installing artifacts. Standard and extended also track animals, dragons and what slots you fill. |
| `artifact_shuffle` | `false` | Require Archipelago unlocks before placing tracked artifacts. You still need to draw the cards. |
| `equipment_shuffle` | `true` | Require unlocks for ten pieces of equipment. You still draw them in game. |
| `faction_checks` | `true` | Earn checks for reaching reputation milestones. |
| `dungeon_checks` | `true` | Earn checks for dungeon wins. These are optional for Crest Hunt. |
| `forces_of_evil` | `paused` | Keep the timer stopped, or use `half_speed` or `vanilla`. A running timer can end your game early. |
| `trap_percentage` | `0` | Replace 0–50% of filler rolls with gold or mana penalties. |
| `death_link` | `false` | Student deaths send DeathLink to other participating players. An incoming DeathLink affects one student. |
| `accessibility` | `full` | Archipelago plans for every check to be reachable. `minimal` only guarantees a path to the goal. |
| `progression_balancing` | `50` | How strongly Archipelago tries to move progression earlier for players falling behind. Use 0–99. |

## Grandmaster targets

These only apply to `goal: grandmaster`. Leave out a line to use its preset. Except for classrooms, `-1` selects the preset and `0` turns off that requirement.

| Setting | Short / standard / extended | What counts |
| --- | --- | --- |
| `gm_classrooms` | 20 / 20 / 20 | 5–20 distinct classrooms, including all five basic rooms. |
| `gm_upgrades` | 20 / 35 / 45 | Up to 60 certified room upgrades. |
| `gm_careers` | 20 / 35 / 45 | Up to 75 different careers. |
| `gm_utilities` | 8 / 12 / 15 | Up to 15 utility room types. |
| `gm_allies` | 2 / 3 / 4 | Up to five factions at 50 reputation. |
| `gm_wins` | 0 / 0 / 0 | Up to 20 dungeon battle wins. |
| `gm_artifacts` | 6 / 15 / 20 | Up to 35 distinct artifacts installed over the run. |
| `gm_disciplines` | 6 / 10 / 12 | Up to 15 different disciplines in which a student reaches level three. |

Turning off faction, dungeon or artifact checks also removes the corresponding Grandmaster target. Turning off career checks leaves the career target in place. To skip it, set `gm_careers: 0`.
