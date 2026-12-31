from dataclasses import dataclass
from Options import Choice, Range, Toggle, DefaultOnToggle, PerGameCommonOptions


class Size(Choice):
    """Short 200, Standard 450 or Extended 600 locations before optional categories are disabled."""
    display_name = "Pool size"
    option_short = 0
    option_standard = 1
    option_extended = 2
    default = 1

class Goal(Choice):
    """Victory objective. Every goal includes the graduation target."""
    display_name = "Victory"
    option_grandmaster = 0
    option_academic = 1
    option_alumni = 2
    option_builder = 3
    option_diplomat = 4
    option_explorer = 5
    option_crest_hunt = 6
    default = 6

class FragmentsAvailable(Range):
    """Zero uses the preset maximum. Short, Standard and Extended cap the pool at 30, 50 and 75."""
    display_name = "Crest fragments available"
    range_start = 0
    range_end = 75
    default = 0

class FragmentsRequired(Range):
    """Zero uses 20, 35 or 50. The target cannot exceed the number available."""
    display_name = "Crest fragments required"
    range_start = 0
    range_end = 75
    default = 0

class Starter(Choice):
    """First licensed faculty."""
    display_name = "Starting school"
    option_any = 0
    option_nature = 1
    option_arcane = 2
    option_shadow = 3
    option_light = 4
    option_alchemy = 5
    default = 0

class Graduates(Range):
    """Zero uses the preset target of 50, 100 or 150 for Crest Hunt, otherwise 75, 100 or 150."""
    display_name = "Graduates"
    range_start = 0
    range_end = 500
    default = 0

class TrapRate(Range):
    """Percentage of filler rolls replaced by bounded gold or mana penalties."""
    display_name = "Trap percentage"
    range_start = 0
    range_end = 50
    default = 0

class Building(DefaultOnToggle):
    """Start with a restricted footprint and find six expansions."""
    display_name = "Construction limits"

class Careers(DefaultOnToggle):
    """Include specific graduate careers."""
    display_name = "Career checks"

class Artifacts(DefaultOnToggle):
    """Count different artifact types and simultaneous totals. Standard and Extended also include animals, dragons and slot categories. Artifact unlocks are added when artifact shuffle is enabled."""
    display_name = "Artifact checks"

class LockArtifacts(Toggle):
    """Require an unlock before installing tracked artifacts."""
    display_name = "Artifact shuffle"

class Factions(DefaultOnToggle):
    """Include reputation thresholds."""
    display_name = "Faction checks"

class Dungeons(DefaultOnToggle):
    """Include dungeon victories."""
    display_name = "Dungeon checks"

class Evil(Choice):
    """Paused protects long games. Half speed and vanilla can end the run early."""
    display_name = "Forces of Evil"
    option_paused = 0
    option_half_speed = 1
    option_vanilla = 2
    default = 0

class Linked(Toggle):
    """A student death sends DeathLink. Each received DeathLink affects one student."""
    display_name = "DeathLink"

class Equipment(DefaultOnToggle):
    """Require unlocks for ten pieces of equipment. Draw the cards through normal gameplay."""
    display_name = "Equipment shuffle"

class GMClassrooms(Range):
    """Minimum distinct Grandmaster classrooms. All five basic rooms are required.
    The rest can be any specialists. Upgrade requirements still apply independently."""
    display_name = "Grandmaster classrooms"
    range_start = 5
    range_end = 20
    default = 20

class GrandTarget(Range):
    """Use -1 for the preset target or 0 to disable this objective."""
    range_start = -1
    default = -1

class GMUpgrades(GrandTarget):
    """Required certified room upgrades."""
    display_name = "Grandmaster upgrades"
    range_end = 60

class GMCareers(GrandTarget):
    """Required distinct careers."""
    display_name = "Grandmaster careers"
    range_end = 75

class GMUtilities(GrandTarget):
    """Required utility types."""
    display_name = "Grandmaster utilities"
    range_end = 15

class GMAllies(GrandTarget):
    """Factions to reach 50 standing with."""
    display_name = "Grandmaster allies"
    range_end = 5

class GMWins(GrandTarget):
    """Optional dungeon battle wins. All presets skip this event-dependent goal."""
    display_name = "Grandmaster wins"
    range_end = 20

class GMArtifacts(GrandTarget):
    """Distinct artifacts installed over the run."""
    display_name = "Grandmaster artifacts"
    range_end = 35

class GMSkills(GrandTarget):
    """Different disciplines reaching student level three."""
    display_name = "Grandmaster disciplines"
    range_end = 15

@dataclass
class UniversityOptions(PerGameCommonOptions):
    forces_of_evil: Evil
    death_link: Linked
    equipment_shuffle: Equipment
    gm_classrooms: GMClassrooms
    gm_upgrades: GMUpgrades
    gm_careers: GMCareers
    gm_utilities: GMUtilities
    gm_allies: GMAllies
    gm_wins: GMWins
    gm_artifacts: GMArtifacts
    gm_disciplines: GMSkills
    pool_size: Size
    goal: Goal
    crest_fragments_available: FragmentsAvailable
    crest_fragments_required: FragmentsRequired
    starting_school: Starter
    graduates: Graduates
    trap_percentage: TrapRate
    construction_limits: Building
    career_checks: Careers
    artifact_checks: Artifacts
    artifact_shuffle: LockArtifacts
    faction_checks: Factions
    dungeon_checks: Dungeons
