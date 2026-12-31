"""Run verify(multiworld) after Main.main on default Crest Hunt test seeds.
Use normal fill, no custom plando, start inventory or item links.
"""
from BaseClasses import CollectionState, LocationProgressType


def verify(mw):
    import worlds.spellcaster_university as su

    assert mw.can_beat_game()
    legacy = False
    for player, world in mw.worlds.items():
        if world.game != su.GAME:
            continue
        data = world.fill_slot_data()
        milestones = [loc for loc in mw.get_locations(player)
                      if 176 <= loc.address - su.BASE <= 210]
        expected = (10, 35, 35)[data["size"]] if world.options.artifact_checks else 0
        assert len(milestones) == expected
        assert all("artifact type" in loc.name and loc.progress_type == LocationProgressType.EXCLUDED
                   for loc in milestones)
        if expected:
            # No animals fit in basic classrooms, dormitory or refectory.
            fresh = CollectionState(mw)
            for name in su.LICENSES:
                fresh.collect(world.create_item(name), True)
            assert not world.compatible_slots(fresh, "Animal", 1)
            assert world.compatible_slots(fresh, "Utensil", 2)
            assert not world.compatible_slots(fresh, "Utensil", 3)
            for name in su.ART:
                fresh.collect(world.create_item(name), True)
            fresh.collect(world.create_item(su.SPECIALISTS[0]), True)
            assert world.compatible_slots(fresh, "Animal", 3)
            assert not world.compatible_slots(fresh, "Animal", 4)
            # Single copies of a 15-room subset, plus basic campuses.
            rooms = su.LICENSES + su.SPECIALISTS + su.PERMITS + su.EXTRA
            for index in (8,13,14,15,16,17,18,27,28,29,31,33):
                fresh.collect(world.create_item(rooms[index]), True)
            for metric, target, category, _ in su.MILESTONES:
                if category in (6,12):
                    assert world.compatible_slots(fresh,metric,target), (metric,target)
            for loc in mw.get_locations(player):
                if loc.address-su.BASE>450 and su.MILESTONES[loc.address-su.BASE-451][2] in (6,12):
                    assert loc.progress_type == LocationProgressType.EXCLUDED
        if data["goal"] != 6:
            legacy = True
            assert data["schema"] == 11
            continue
        available = data["crest_fragments_available"]
        required = data["crest_fragments_required"]
        assert data["schema"] == 11 and 0 < required <= available
        assert sum(loc.item.name == su.FRAGMENT and loc.item.player == player
                   for loc in mw.get_filled_locations()) == available
        state = CollectionState(mw)
        for _ in range(required):
            assert not mw.completion_condition[player](state)
            state.collect(world.create_item(su.FRAGMENT), True)
        assert mw.completion_condition[player](state)
        for loc in mw.get_locations(player):
            if loc.progress_type == LocationProgressType.EXCLUDED:
                assert not loc.item.advancement, loc

    if legacy:
        return
    state = CollectionState(mw)
    while True:
        sphere = [loc for loc in mw.get_reachable_locations(state)
                  if loc not in state.locations_checked and not (
                      mw.worlds[loc.player].game == su.GAME and
                      loc.progress_type == LocationProgressType.EXCLUDED)]
        if not sphere:
            break
        for loc in sphere:
            state.collect(loc.item, True, loc)
    assert mw.has_beaten_game(state)
