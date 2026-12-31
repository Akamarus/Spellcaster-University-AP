from .checks import CHECKS
from .milestones import MILESTONES, STANDARD_EXTRA, ROOM_SLOTS, CARDS
from BaseClasses import Item, ItemClassification as IC, Location, Region, LocationProgressType
from worlds.AutoWorld import World

GAME = "Spellcaster University"
BASE = 89562000
SCHOOLS = ("Nature", "Arcane", "Shadow", "Light", "Alchemy")
from .items import ITEMS

def item_range(first,last):
    return tuple(ITEMS[first:last+1])

LICENSES = item_range(1,5)
REWARDS = item_range(6,15)
SPECIALISTS = item_range(22,36)
PERMITS = item_range(37,41)
PLANS = item_range(42,61)
EXTRA = item_range(62,71)
ART = item_range(72,106)
GROW = item_range(107,108)
FOCUS = item_range(109,113)
TRAPS = item_range(114,115)
FAVORS = item_range(116,120)
TRAINING = item_range(121,124)
GEAR_ITEMS = item_range(125,134)

FRAGMENT = ITEMS[135]

class UniversityItem(Item):
    game = GAME


class UniversityLocation(Location):
    game = GAME


from .options import UniversityOptions
from .catalog import JOBS, UTILITIES, RELICS, SKILLS

FACTIONS = ("Adventurers","Orcs","Inquisition","Peasants","King")
assert len(set(CHECKS)) == len(CHECKS) == 600
assert len(ITEMS) == 136 and len(set(filter(None, ITEMS))) == 129

# Placement pacing only. The client still credits milestones as soon as earned.
# Count distinct decks in any order, retaining the matching deck for mana.
MILESTONE_DECKS = {
    **dict.fromkeys((52, 338, 339, 55, 351, *range(18,31,3)), 2),  # 30-40 admits, 15-20 grads, 1000 mana
    **dict.fromkeys((6, 340, 9, 352, 56, 121, 122, *range(41,46), *range(321,326)), 3),  # 50-60, 25-45, 1500-2000
    **dict.fromkeys((53, 341, 342, 10, 123, 124, 125, 353, *range(326,331)), 4),  # 75-90, 50-70, 3000
    **dict.fromkeys((*range(343,351), 57, *range(354,366), *range(331,336)), 5),  # 100+, 75+, 5000
}

def selected(size, careers, artifacts, factions, dungeons):
    ends = (165,175,210,300,320,335,350,365,380,395,405,420,450)
    counts = ((40,10,10,10,0,0,0,0,0,0,0,5,0),
              (40,10,20,30,10,10,5,5,5,5,5,5,25),
              (40,10,35,90,20,15,15,15,15,15,10,15,30))[size]
    ids = [i for i in range(1,126) if i<101 or i>120 or (factions if i<=110 else careers)]
    for i,(begin,count) in enumerate(zip((125,)+ends,counts)):
        if (i in (2,10) and not artifacts or i==3 and not careers or
            i==4 and not factions or i==11 and not dungeons):
            continue
        ids.extend(range(begin+1,begin+count+1))
    if size == 1:
        ids.extend(i for i in STANDARD_EXTRA if artifacts or not (196<=i<=210 or 401<=i<=405))
    if size:
        for i,(_,_,category,standard) in enumerate(MILESTONES,451):
            if (size==1 and not standard or category in (6,12) and not artifacts
                    or category==8 and not factions):
                continue
            ids.append(i)
    return sorted(ids)

SLOT_KINDS = ("Animal","General","Shelf","Bed","Relic","Utensil","Decoration")


class UniversityWorld(World):
    game = GAME
    options_dataclass = UniversityOptions
    options: UniversityOptions
    item_name_to_id = {name: BASE+i for i,name in enumerate(ITEMS) if name}
    location_name_to_id = {name: BASE+i for i,name in enumerate(CHECKS,1)}
    item_name_groups = {"Deck Unlocks":set(LICENSES), "Classroom Unlocks":set(SPECIALISTS),
                        "Utility Unlocks":set(PERMITS+EXTRA), "Artifact Unlocks":set(ART),
                        "Equipment Unlocks":set(GEAR_ITEMS), "Training":set(TRAINING),
                        "Licenses":set(LICENSES), "Specialist Licenses":set(SPECIALISTS),
                        "Upgrades":set(PLANS), "Utility Permits":set(PERMITS+EXTRA)}
    def generate_early(self):
        o = self.options
        self.start = o.starting_school.value-1 if o.starting_school.value else self.random.randrange(5)
        self.ids = selected(o.pool_size.value,o.career_checks,o.artifact_checks,o.faction_checks,o.dungeon_checks)
        size = o.pool_size.value
        self.crest = o.goal.value == 6
        cap = (30,50,75)[size]
        self.available = min(cap,o.crest_fragments_available.value or cap)
        self.required = min(self.available,o.crest_fragments_required.value or (20,35,50)[size])
        self.targets = {}
        for key, values in {
            "upgrades": (20,35,45), "careers": (20,35,45), "utilities": (8,12,15),
            "allies": (2,3,4), "wins": (0,0,0), "artifacts": (6,15,20), "disciplines": (6,10,12)
        }.items():
            requested = getattr(o, "gm_"+key).value
            self.targets[key] = values[size] if requested == -1 else requested
        for name, enabled in (("allies",o.faction_checks),("wins",o.dungeon_checks),("artifacts",o.artifact_checks)):
            if not enabled:
                self.targets[name] = 0
        if o.construction_limits:
            for name in GROW:
                self.multiworld.early_items[self.player][name] = 1
        self.multiworld.push_precollected(self.create_item(LICENSES[self.start]))

    def compatible_slots(self, state, metric, target, *, tracker=False, optional=False):
        # Each room contributes at most once, even if duplicates are buildable.
        has = lambda name: state.has(name, self.player)
        schools = [has(name) for name in LICENSES]
        rooms = schools + [schools[i//3] and has(name) for i,name in enumerate(SPECIALISTS)]
        rooms += [has(name) for name in PERMITS+EXTRA] + [True, True]
        capacity = [0]*7
        for idx,(unlocked, slots) in enumerate(zip(rooms, ROOM_SLOTS)):
            if unlocked:
                if tracker and idx == 29:
                    # SalleCommune and Thermes share an ID. One room, not both.
                    slots = (0,1,3,3)
                for kind in slots:
                    capacity[kind] += 1
        if tracker:
            # One entrance (either orientation) has animal + decoration.
            # Belvedere and Cochonier can each add one optional animal.
            capacity[0] += 3 if optional else 1
            capacity[6] += 1
        available = [0]*7
        dragons = 0
        for kind,deck,lock,dragon in CARDS:
            if deck < 5 and not schools[deck]:
                continue
            if (self.options.artifact_shuffle and lock >= 0 and 176+lock in self.ids
                    and not has(ART[lock])):
                continue
            available[kind] += 1
            dragons += dragon
        counts = [min(a,c) for a,c in zip(available,capacity)]
        if metric == "Categories":
            return sum(n>0 for n in counts)>=target
        if metric == "Dragon":
            return min(dragons,capacity[0])>=target
        if metric in ("Placed","Types"):
            return sum(counts)>=target
        return counts[0 if metric=="ActiveAnimals" else SLOT_KINDS.index(metric)]>=target

    def create_regions(self):
        campus = Region("Menu", self.player, self.multiworld)
        self.multiworld.regions.append(campus)
        for i in self.ids:
            loc = UniversityLocation(self.player, CHECKS[i-1], BASE+i, campus)
            campus.locations.append(loc)
            keys = ()
            if i>450 or 176<=i<=210 or 396<=i<=405:
                if i>450:
                    metric,target,category,_ = MILESTONES[i-451]
                elif i<=210:
                    metric,target,category = "Types",i-175,6
                else:
                    metric,target,category = "Placed",2*(i-395),6
                # No progression on collection, RNG, or extreme milestones.
                if category in (6,12):
                    loc.progress_type = LocationProgressType.EXCLUDED
                    # Small collections fit the starting footprint. Larger collections
                    # reserve space conservatively. The client always pays immediately.
                    space = (min(3, target//10) if metric in ("Types","Placed")
                             else min(2, target//4))
                    loc.access_rule = lambda state,m=metric,n=target,space=space: (
                        (not space or not self.options.construction_limits or all(state.has(k,self.player,space) for k in GROW))
                        and sum(state.has(k,self.player) for k in LICENSES)>=2
                        and self.compatible_slots(state,m,n))
                else:
                    if target > {"Admit":300,"Graduate":250,"Cards":100,"Gold":25000}.get(metric,0):
                        loc.progress_type = LocationProgressType.EXCLUDED
                    keys = LICENSES
                    if metric in ("Utility","Ranks","Skills"):
                        keys += SPECIALISTS+PERMITS+EXTRA
                    loc.access_rule = lambda state,req=keys,ranks=target if metric=="Ranks" else 0: (
                        state.has_all(req,self.player) and
                        (not ranks or sum(min(3,state.count(k,self.player)) for k in PLANS)>=ranks))
                continue
            if 16<=i<=30:
                keys = (LICENSES[(i-16)//3],)
            elif 31<=i<=45:
                keys = (LICENSES[(i-31)//2 if i<=40 else i-41],)
            elif 46<=i<=50:
                k = i-46
                keys = (LICENSES[k],)+SPECIALISTS[3*k:3*k+3]
            elif 61<=i<=75:
                keys = (LICENSES[(i-61)//3],SPECIALISTS[i-61])
            elif 76<=i<=95 or 126<=i<=165:
                r,rank = (i-76,1) if i<=95 else ((i-126)%20,2+(i-126)//20)
                keys = ((LICENSES[r],) if r<5 else (LICENSES[(r-5)//3],SPECIALISTS[r-5])) + (PLANS[r],)*rank
            elif 96<=i<=100:
                keys = (PERMITS[i-96],)
            elif 166<=i<=175:
                keys = (EXTRA[i-166],)
            elif 321<=i<=335:
                keys = (LICENSES[(i-321)%5],)
            elif 11<=i<=13:
                keys = LICENSES
            elif 101<=i<=120 or 176<=i<=320 or 366<=i<=380 or i>=396:
                loc.progress_type = LocationProgressType.EXCLUDED
                keys = LICENSES + SPECIALISTS + PERMITS + EXTRA
            # Keep later space-dependent objectives out of the initial sphere.
            if self.options.construction_limits:
                if i in (14,59,381,382,383) or 46<=i<=50:
                    keys += GROW
                elif i in (15,60) or 384<=i<=387:
                    keys += GROW*2
                elif 388<=i<=395:
                    keys += GROW*3
            # The largest shuffled pools need the third upgrade tier for fill.
            dense = self.crest and self.options.artifact_shuffle and self.options.artifact_checks
            if 387<=i<=395 or (146<=i<=165 and self.options.pool_size.value>0 and not dense):
                loc.progress_type = LocationProgressType.EXCLUDED
            if i in (1,2,3,4,7,58):
                loc.item_rule = lambda item: item.name not in PLANS or item.game != GAME
            decks = MILESTONE_DECKS.get(i, 0)
            if keys or decks:
                required = tuple((name,keys.count(name)) for name in sorted(set(keys)))
                loc.access_rule = lambda state, req=required, minimum=decks: (
                    all(state.has(k,self.player,n) for k,n in req)
                    and (not minimum or sum(state.has(k,self.player) for k in LICENSES) >= minimum)
                )


    @property
    def classroom_target(self):
        return self.options.gm_classrooms.value if self.options.goal.value == 0 else 20

    def set_rules(self):
        # UT regenerates a world without filling it. Keep placement rules
        # intact in every real seed, even when tracker.apworld is installed.
        if getattr(self.multiworld, "generation_is_fake", False):
            from .tracker_rules import configure
            configure(self)
        if self.crest:
            # The game independently verifies actual graduations before GOAL.
            self.multiworld.completion_condition[self.player] = lambda state: state.has(FRAGMENT,self.player,self.required)
            return
        def complete(state):
            if not state.has_all(LICENSES, self.player):
                return False
            licensed = [i for i, name in enumerate(LICENSES + SPECIALISTS) if state.has(name, self.player)]
            if len(licensed) < self.classroom_target:
                return False
            if self.options.construction_limits and any(not state.has(k,self.player,3) for k in GROW):
                return False
            goal = self.options.goal.value
            upgrades = self.targets["upgrades"] if goal==0 else 20+10*self.options.pool_size.value
            if goal in (0,1) and sum(min(3,state.count(PLANS[i],self.player)) for i in licensed)<upgrades:
                return False
            return sum(state.has(k,self.player) for k in PERMITS+EXTRA)>=(15 if goal==3 else self.targets["utilities"] if goal==0 else 0)
        self.multiworld.completion_condition[self.player] = complete

    def create_item(self,name):
        if name == getattr(self, "glitches_item_name", "") and name:
            return UniversityItem(name, IC.progression, None, self.player)
        kind = (IC.progression if name in LICENSES+SPECIALISTS+PERMITS+EXTRA+PLANS+GROW or
                (name in ART and self.options.artifact_shuffle) else IC.trap if name in TRAPS
                else IC.useful if name in REWARDS[:4]+FOCUS+ART+TRAINING+GEAR_ITEMS else IC.filler)
        if name == FRAGMENT:
            kind = IC.progression_skip_balancing
        elif self.options.goal.value == 6 and kind == IC.useful and name in FOCUS+TRAINING+GEAR_ITEMS:
            # Non-gating bonuses can fill excluded checks in dense presets.
            kind = IC.filler
        return UniversityItem(name,kind,self.item_name_to_id[name],self.player)

    def create_items(self):
        pool = [k for i,k in enumerate(LICENSES) if i!=self.start]
        pool.extend(SPECIALISTS+PERMITS+PLANS*3+EXTRA+FOCUS)
        if self.options.artifact_shuffle:
            pool.extend(k for i,k in enumerate(ART,176) if i in self.ids)
        if self.options.construction_limits:
            pool.extend(GROW*3)
        pool.extend(TRAINING*3)
        if self.options.equipment_shuffle:
            pool.extend(GEAR_ITEMS)
        if self.crest:
            pool.extend([FRAGMENT]*self.available)
            # Short with all optional checks off has two fewer slots.
            for bonus in reversed(TRAINING*2):
                if len(pool)<=len(self.ids):
                    break
                pool.remove(bonus)
        remaining = len(self.ids)-len(pool)
        if remaining < 0:
            raise ValueError("Spellcaster item count exceeds the selected pool")
        # Guarantee enough filler for every excluded check, even with no traps.
        free = remaining - sum(loc.progress_type == LocationProgressType.EXCLUDED for loc in self.multiworld.get_locations(self.player))
        for _ in range(max(0,min(free-4,remaining//6))):
            pool.append(self.random.choice(REWARDS[:4]))
            remaining -= 1
        for _ in range(remaining):
            pool.append(self.random.choice(TRAPS if self.random.randrange(100)<self.options.trap_percentage.value
                                           else REWARDS[4:]*3+FAVORS))
        self.multiworld.itempool.extend(self.create_item(k) for k in pool)

    def get_filler_item_name(self):
        return REWARDS[4]

    def fill_hook(self, progitempool, usefulitempool, filleritempool, fill_locations):
        if not self.crest or self.options.accessibility != "minimal":
            return
        # Restrictive fill consumes each player's items from the end. While
        # the remaining pool contains enough fragments to win, Minimal can
        # ignore access rules and strand the decks needed to reach the rest.
        # Place fragments first, preserving other players' positions and the
        # randomized order within both groups. No locations are preassigned.
        indices = [i for i, item in enumerate(progitempool) if item.player == self.player]
        ordered = sorted((progitempool[i] for i in indices), key=lambda item: item.name == FRAGMENT)
        for i, item in zip(indices, ordered):
            progitempool[i] = item

    def fill_slot_data(self):
        o = self.options
        # Schema 11 adds the expanded late-game catalog.
        hunt = {"crest_fragments_available":self.available, "crest_fragments_required":self.required} if self.crest else {}
        return {**hunt, "schema":11, "gm_classrooms":self.classroom_target,
                "gm":",".join(str(self.targets[k]) for k in ("upgrades","careers","utilities","allies","wins","artifacts","disciplines")),
                "gear":int(o.equipment_shuffle.value), "death_link":int(o.death_link.value), "pressure":o.forces_of_evil.value, "starting_school":self.start, "size":o.pool_size.value,
                "goal":o.goal.value, "graduates":o.graduates.value or ((50,100,150) if self.crest else (75,100,150))[o.pool_size.value],
                "limits":int(o.construction_limits.value), "locks":int(o.artifact_shuffle.value),
                "checks":len(self.ids), "active":",".join(map(str,self.ids))}
