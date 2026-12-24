# Medkits Assorted

A Barotrauma mod adding new medkits: portable containers that accept only medical items.
Works on the vanilla game and is compatible with Neurotrauma and Neurotrauma CS and their addons
(mods that change the medic talent tree need attention, see [Medic talent tree override](#medic-talent-tree-override)).

**Steam Workshop:** https://steamcommunity.com/sharedfiles/filedetails/?id=3841432149

## AI use

> **AI use disclaimer:**
> The item sprites and talent icons were generated with AI, some with minor manual edits.
> The infographics and the mod's cover are rendered by a script written by an AI coding agent.
> The mod's code was written with the help of an AI coding agent, and I reviewed all of it myself (I'm a software
> developer by profession).
> Design, testing and balancing were done by me.

> **Author's note:** I know AI is controversial, and I'm not a fan of AI "art" myself. I only decided to publish the mod
> because the final result doesn't have that "AI slop" feel, especially at Barotrauma's item scale (with the possible
> exception of the First Responder Vest, whose front still looks like slop). That being said, as a programmer I can
> vouch for AI code: coding agents have improved significantly over the past *few* years, and in many cases they write
> higher-quality code than many programmers do.

## Features

| Item | Slots | Carried |
|---|---|---|
| IFAK | 4 | inventory slot, one hand, backpack, belt, uniform pocket |
| Medkit | 9 | inventory slot, one hand, medic uniform pocket |
| Large Medical Bag | 12 | inventory slot, one hand |
| Medical Backpack | 3 for medkits and surgical kits, 6 for medical supplies, 3 for any small item; +10 Medical skill | bag slot |
| Trauma Bag | 20, breaks down in water | one hand |
| Waterproof Trauma Bag | 16 | one hand |
| First Responder Tactical Vest | 6 + 2 for bandages, light armor | outer clothing slot |
| Large Surgical Kit (Neurotrauma) | 12 + 4 for sutures, empty or with tools | inventory slot, one hand |
| Basic Surgical Kit (NTCS) | 4 + 2 for sutures, enables surgical tool buttons in the health menu | inventory slot, one hand |

- **2 medic talents**: First Responder and Always Prepared, unlocking recipes for the bigger kits.
- **Uniform pockets**: Medkit and IFAK attached to a uniform open straight from there.
- **White surgical kits**: both surgical kits can be repainted white (and back) in a fabricator; the contents stay in
  the kit.

## Requirements

- **Barotrauma 1.15.40.0** or newer. No other mods are required.
- The mod contains a code plugin (C#, source in `plugin/`). The game asks you to confirm before enabling it, and in
  multiplayer every player has to subscribe on the Steam Workshop: mods with code can't be downloaded from a server.

Optional:

| Mod | What it adds |
|---|---|
| [Neurotrauma](https://steamcommunity.com/sharedfiles/filedetails/?id=3190189044) or [Neurotrauma CS](https://steamcommunity.com/sharedfiles/filedetails/?id=3744761298) | Large Surgical Kit (with the Always Prepared talent); the medkits accept NT medical items |
| [Neurotrauma CS](https://steamcommunity.com/sharedfiles/filedetails/?id=3744761298) | Basic Surgical Kit, which enables the surgical tool buttons in the NTCS health menu |

## Medic talent tree override

> [!WARNING]
> The mod **overrides the whole medic talent tree** to add two talents: First Responder (an alternative to Medical
> Expertise) and Always Prepared (second row of the main tree). Their recipes unlock the First Responder Tactical Vest,
> the Medical Backpack, the Large Medical Bag and, with Neurotrauma, the Large Surgical Kit.

Barotrauma uses only one version of a talent tree. If another enabled mod also changes the medic tree (e.g.
NTCS Grafting), the game keeps the tree from the mod with the highest priority. In the mod list, mods **higher up**
take priority. Choose with the load order:

- **Medkits Assorted above the other mod**: you get this mod's talents, but the other mod's changes to the medic tree are lost.
- **Medkits Assorted below the other mod**: the other mod's tree wins and First Responder and Always Prepared can't
  be picked. The mod notices that its talents aren't in any tree and unlocks their items for
  everyone. If you'd rather avoid the tree override altogether, use
  **Medkits Assorted Lite** ([Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3841441003) · [GitHub](https://github.com/DawidZZ/medkits-assorted-lite)) instead.

## Medkits Assorted Lite

A separate, lightweight version of this mod: pure XML, **no code and no overrides** of game files, so it doesn't
conflict with mods that change the medic talent tree.

- Same items and identifiers (`mka_*`), except the surgical kits.
- No talents: the vest, the Medical Backpack and the Large Medical Bag can be fabricated by anyone.
- No code: medkits don't fit into uniform pockets.
- Saves keep working when switching between the two versions. **Don't enable both at once**, they define the same items.

Lite: [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3841441003) · [GitHub](https://github.com/DawidZZ/medkits-assorted-lite)

## Development

```bash
scripts/link-localmods.sh   # symlinks the mod to <game>/LocalMods/MedkitsAssorted
scripts/build-plugin.sh     # builds the plugin (needs the .NET 8 SDK) into MedkitsAssorted/<Platform>/<Client|Server>/
```

The code lives in `plugin/`, a plugin project based on the [BaseBaroPlugin](https://github.com/FakeFishGames/BaseBaroPlugin)
template ([plugin docs](https://regalis11.github.io/BaroModDoc/Plugins/WhatArePlugins.html)): shared code in
`SharedProject/SharedSource`, client-only code (fabricator UI, NTCS health menu, uniform pockets UI) in
`ClientProject/ClientSource`. The built DLLs aren't committed: run `scripts/build-plugin.sh` before testing or
publishing. Up to 1.2.0 the same features were Lua scripts for LuaCsForBarotrauma.

`workshop/` holds the Steam Workshop description (`description.bbcode`, Steam BBCode) and the item infographics it
embeds (`images/`, copied from `medkits-assorted-infographics/output/medkits-assorted/en/`; recopy after rerunning it).
The description links the images through `raw.githubusercontent.com` pinned to a commit hash, because Steam caches
images by URL: after pushing new images, replace the hash in `description.bbcode` with the pushed commit
(`git rev-parse origin/main`).

## License

Copyright (C) 2026 DawidZZ

This mod is free software: you can redistribute it and/or modify it under the terms of the
GNU General Public License as published by the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

It is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the [LICENSE](LICENSE) file for the full text of the
GNU General Public License v3.0.
