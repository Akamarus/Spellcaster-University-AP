Run Build.ps1 from source with a .NET SDK and the initialized runtime.
ReleaseRules.exe runs local rule tests. SpecialistRules.exe accepts legacy
save.xml paths for read-only compatibility checks. ReleaseRules.exe multi
submits all checks to a disposable localhost server on port 39687. It needs
an Extended slot YourSlot and a Short slot Partner, all check categories,
construction limits, equipment, default Grandmaster targets and DeathLink.
Never run this against a real room.
After Build.ps1, tests/TrackerTest.ps1 tests the compiled mod against local
saves in memory. Keep source/build out of distributions. The tracker test
uses local game assemblies and does not start the game or connect to AP.

Run TrackerTest.ps1 and then CareerTest.ps1 after Build.ps1. The latter
checks the installed game method layouts, manual handling and selection
for 100 named careers. Verify actual graduation callbacks in Unity.

MinimalCrest.yaml reproduces the options from Ionium run 3042. Generate
it with AP 0.6.8, seed 602572570. Run CrestHunt.verify(multiworld) after
Main.main. Expect 425 locations, 50 fragments and a target of 27.
Exercise multiple seeds because the failure depends on placement order.
