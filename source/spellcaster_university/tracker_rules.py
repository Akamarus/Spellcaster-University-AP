"""Universal Tracker estimates. No game counters are sent over the AP protocol."""
from . import (BASE, LICENSES, SPECIALISTS, PERMITS, EXTRA, PLANS, GROW, MILESTONES,
               SKILLS)
from .career_requirements import CAREERS

# Skill order is Nature/Light/Arcane/Shadow/Alchemy, unlike deck order.
SCHOOL = (0,0,0,3,3,3,1,1,1,2,2,2,4,4,4)
SPECIALIST = (0,2,1,9,10,11,3,4,5,7,8,6,14,13,12)
# Alternate teachers that come from another deck. The starter Refectory
# has a general slot. None of these three cards is a shuffled artifact.
# Light Weapons Rack -> Assassination, Shadow Tentacle -> Portals,
# Nature Ent-pine -> Elements and Necromancy.
ALTERNATE = {11:3, 7:2, 6:0, 10:0}
ROOMS = dict(zip((14,15,58,59,60,*range(381,396)),
                 (10,20,5,15,25,8,12,18,22,30,32,35,38,40,42,45,48,50,55,60)))
OPTIONAL = "Spellcaster UT potential routes"


def configure(world):
    world.glitches_item_name = OPTIONAL
    p = world.player

    def rule(i, original):
        def reachable(state):
            # UT checks normal logic first, then retries with OPTIONAL.
            # Never narrow a generator route in the second pass.
            if original(state):
                return True
            if not state.has(OPTIONAL, p):
                return False

            def has(name):
                return state.has(name, p)
            def skilled(index, level):
                # Slower training via base rooms or alternate teachers.
                return has(LICENSES[SCHOOL[index]]) or (
                    index in ALTERNATE and has(LICENSES[ALTERNATE[index]]))

            if 61 <= i <= 100 or 126 <= i <= 175:
                # A missing license, permit or plan still blocks this check.
                return False
            if 16 <= i <= 45:
                deck = (i-16)//3 if i<=30 else (i-31)//2 if i<=40 else i-41
                return has(LICENSES[deck])
            if 46 <= i <= 50:
                k = i-46
                return has(LICENSES[k]) and all(map(has, SPECIALISTS[k*3:k*3+3]))
            if 321 <= i <= 335:
                return has(LICENSES[(i-321)%5])
            if i in ROOMS:
                # A footprint is an upper bound, not a buildable layout.
                width, height = (state.count(k,p) for k in GROW)
                if world.options.construction_limits and max(width,height)<3:
                    if ROOMS[i] > (7+3*width)*(5+3*height):
                        return False
                return True
            if 111 <= i <= 120 or 211 <= i <= 300:
                req = CAREERS[i-111 if i<=120 else i-201]
                return all(skilled(skill,level) for skill,level in req)
            if 421 <= i <= 450:
                return skilled((i-421)%15, 3 if i<=435 else 5)
            if 406 <= i <= 420 or 366 <= i <= 380:
                return True
            if 176 <= i <= 210 or 396 <= i <= 405 or i>450:
                if i<=210:
                    metric,target,cat = "Types",i-175,6
                elif i<=405:
                    metric,target,cat = "Placed",2*(i-395),6
                else:
                    metric,target,cat,_ = MILESTONES[i-451]
                if cat in (6,12):
                    return world.compatible_slots(
                        state,metric,target,tracker=True,optional=True)
                if metric.startswith("Mana"):
                    return has(LICENSES[int(metric[-1])])
                if metric=="Combined":
                    return any(map(has,LICENSES))
                if metric=="Utility":
                    return sum(map(has,PERMITS+EXTRA))>=target
                if metric=="Ranks":
                    return sum(min(3,state.count(plan,p)) for r,plan in enumerate(PLANS)
                               if (has(LICENSES[r]) if r<5 else
                                   has(LICENSES[(r-5)//3]) and has(SPECIALISTS[r-5])))>=target
                if metric=="Skills":
                    return sum(skilled(j,5) for j in range(len(SKILLS)))>=target
                return True
            # Admissions, graduations, first careers, diplomacy and starter
            # buildings have no additional AP item requirement.
            return True
        return reachable

    for loc in world.multiworld.get_locations(p):
        if loc.address and BASE < loc.address <= BASE+600:
            loc.access_rule = rule(loc.address-BASE,loc.access_rule)
