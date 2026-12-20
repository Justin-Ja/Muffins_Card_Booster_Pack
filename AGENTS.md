# AGENTS.md — MuffinsCardBoosterPack

## What this repo is

A content mod for **Slay the Spire 2** (Early Access), written in C# / .NET 9 on **Godot 4.5.1** (MegaDot, Mono). It is built on top of **Alchyr's BaseLib** (`Alchyr.Sts2.BaseLib`), which provides the `CustomCardModel`, `CustomPowerModel`, and `CustomRelicModel` base classes and takes care of registering content and loading mod assets.

- Mod ID: `MuffinsCardBoosterPack`
- Code namespace: `MuffinsCardBoosterPack.MuffinsCardBoosterPackCode`
- Manifest: `MuffinsCardBoosterPack.json` (BaseLib dependency version is auto-updated on build)
- Game is in Early Access, so game APIs and BaseLib change between updates.

## Repository layout

```
MuffinsCardBoosterPackCode/          C# source
  MainFile.cs                        [ModInitializer], Harmony entry point, logger, ResPath
  Cards/MuffinsCardBoosterPackCard.cs    base class for cards (portrait path helpers)
  Cards/Ironclad Cards/              Ironclad card classes
  Powers/MuffinsCardBoosterPackPower.cs  base class for powers
  Relics/MuffinsCardBoosterPackRelic.cs  base class for relics
  Extensions/StringExtensions.cs         asset path helpers with fallbacks
MuffinsCardBoosterPack/              Godot resources / assets shipped in the .pck
  localization/eng/*.json            cards, powers, relics, keywords, ancients, hover tips
  images/card_portraits/<Pool> Cards/       <cardname>.png (smaller portrait)
  images/card_portraits/big/<Pool> Cards/   <cardname>.png (TODO_big placeholder source)
  images/powers(/big)/               <powername>.png (placeholder: power.png)
  images/relics(/big)/               <relicname>.png (placeholder: relic.png)
MuffinsCardBoosterPack.csproj        build, deploy-to-game, and .pck export targets
Directory.Build.props                GodotPath for export; optional Sts2Path override
Sts2PathDiscovery.props              auto-locates the StS2 install + mods folder
```

Cards are grouped by pool: code in `Cards/<Pool> Cards/` (e.g. `Cards/Ironclad Cards/`) and portraits in `images/card_portraits/<Pool> Cards/` plus `images/card_portraits/big/<Pool> Cards/`. `MuffinsCardBoosterPackCard` derives the folder from `Pool.Title` capitalized plus ` Cards` (`IroncladCardPool` -> `Ironclad Cards`). The C# namespace stays `MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards` regardless of folder.

New cards/powers/relics should inherit the matching base class in `MuffinsCardBoosterPackCode/`, so asset paths resolve automatically from the class name (lowercase, no mod prefix).

## Build and deploy

```bash
dotnet build      # builds the DLL and copies .dll, .pdb, and manifest .json into <StS2>/mods/MuffinsCardBoosterPack/
dotnet publish    # also exports the Godot .pck via MegaDot (GodotPath in Directory.Build.props)
```

- The game install is auto-discovered by `Sts2PathDiscovery.props`; override with `local.props` or `/p:Sts2Path=...` if needed.
- Do not bump the Godot version casually: the game only loads `.pck` files exported with a compatible (4.5.1) Godot.
- This is a personal project: We're pushing to main. HOWEVER DO NOT DO THIS AUTOMATICALLY. Leave work uncommitted and prompt the user to commit and push when done
- The analyzer package (`Alchyr.Sts2.ModAnalyzers`) reports missing localization and similar issues; treat its warnings as real problems.

## Reference mod

`../ColourlessCardTest` (one directory above this repo, not committed here) is a working earlier mod that adds a single card. Use it as the reference for structure and style:

- `../ColourlessCardTest/ColourlessCardTestCode/Cards/BONK.cs` — complete card example: `[Pool(typeof(ColorlessCardPool))]`, `CanonicalVars`, `CanonicalKeywords`, `OnPlay` using `DamageCmd.Attack(...)`, and `OnUpgrade`.
- Its `localization/eng/cards.json` shows the localization key format: `<MODID_UPPER>-<CLASS_UPPER>.title` / `.description`.

## Working on cards (important)

When the user describes a card (or power/relic) to implement:

1. **Ask for a reference card/relic name** if the user did not provide one and did not explicitly say there is no reference. The user can look up a base-game card/relic that performs one or all of the needed actions. Do not guess mechanics when a reference is available.
2. Inspect the game's implementation of that reference to match its behavior, commands, variables, keywords, and edge cases.
3. Implement the new content following the patterns in this repo and `../ColourlessCardTest`.
4. Add localization entries for at least `eng` (title + description, using SmartFormat variables like `{Damage:diff()}`), and add art or rely on the placeholder fallbacks.

The user has their own way of supplying references (including in-game lookup), so prompt for the card/relic name rather than assuming none exists.

## Game source / decompiled information

The game's managed code is at `<StS2Path>/data_sts2_windows_x86_64/sts2.dll` (plus `0Harmony.dll`). There is no decompiled source checked into this repo; decompile `sts2.dll` with a C# decompiler (e.g. ILSpy / `ilspycmd`) when you need to see how base-game cards, relics, powers, commands, or pools work. The project already references `sts2.dll` and allows publicizing private members in the csproj (commented-out `Publicize` item group).

Key namespaces seen in this codebase: `MegaCrit.Sts2.Core.Models`, `.Models.CardPools`, `.Models.Characters`, `.Models.Powers`, `.Entities.Cards`, `.Entities.Powers`, `.Commands`, `.Commands.Builders`, `.GameActions.Multiplayer`, `.Localization.DynamicVars`, `.ValueProps`, and `BaseLib.Abstracts` / `BaseLib.Extensions` / `BaseLib.Utils`.

## Documentation

- StS2 modding guide (built on BaseLib): https://github.com/Alchyr/ModTemplate-StS2/wiki
  - Adding Cards: https://github.com/Alchyr/ModTemplate-StS2/wiki/Adding-Cards
  - Common Commands Cookbook: https://github.com/Alchyr/ModTemplate-StS2/wiki/Common-Commands-Cookbook
  - Decompiling: https://github.com/Alchyr/ModTemplate-StS2/wiki/Decompiling
- BaseLib docs: https://alchyr.github.io/BaseLib-Wiki/
- Custom hooks, Harmony patching, and asset/text extraction pages are also on the wiki.
