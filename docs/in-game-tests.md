# In-game tests for the native plugin

Nothing here has run yet: the plugin has not even been compiled (no .NET SDK on the dev machine).

## Update of an existing install
- [ ] Start the game with the old version enabled, then update: the code warning appears at startup. Accept it: the mod loads, the console shows no `[Medkits Assorted]` errors.
- [ ] Same, but cancel the warning: does the game disable the whole mod (items and talents too) or only the plugin? Do not save a campaign in that state.
- [ ] Load a campaign started on 1.2.0 (LuaCs): items, medkit contents and picked talents (First Responder, Always Prepared) are still there.
- [ ] LuaCs still enabled, no Lua errors and no doubled features (one kit per repaint).

## Talent tree (branch claude/no-tree-override)
- [ ] Vanilla: First Responder sits next to Medical Expertise, Always Prepared in the second row of the main tree. The console says "Talents added to the medic talent tree".
- [ ] A character who picked them before the update keeps them, and the talent point count is unchanged.
- [ ] With a mod that overrides the medic tree (NTCS Grafting), in either load order: both talents show up, the other mod's changes stay.
- [ ] Organ Transport Assorted enabled: Slightly Used sits in the third medic row (next to Dr. Submarine), Organ Courier in the second (next to Medical Assistance). The organ and limb perfusion boxes (`cla_perfusionbox`, `cla_limbperfusionbox`) can only be fabricated with Slightly Used, the transplant backpack (`cla_transplantbackpack`) only with Organ Courier. Organ Transport disabled: both talents disappear from the tree.
- [ ] A tree row with 3 options still looks right in the talent menu.
- [ ] Multiplayer: picking each talent works and stays picked after the round (the server accepts the choice).

## Features
- [ ] Medkit fits medic uniform pockets, IFAK any uniform's small pockets (SP and MP, host and client).
- [ ] Hovering a kit in a pocket opens it to the left of the pocket; it can't be dragged away; it closes when the kit is moved.
- [ ] Neurotrauma: repaint keeps the contents (also with a full output slot), the Large kit made with the (kit) recipe gets its tools, also when it is taken out of the fabricator at once or when the output is full.
- [ ] Repaint recipes appear only under Misc in the fabricator.
- [ ] NTCS: the Basic Surgical Kit enables the surgical tool buttons in the health menu.
- [ ] Enable and disable the mod a few times without restarting: no errors, the medic tree goes back to vanilla when disabled.
