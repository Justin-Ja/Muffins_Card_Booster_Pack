---
name: Add Card
description: Add a new Slay the Spire 2 card to MuffinsCardBoosterPack (attack, skill, or power card), including C# code, English localization, and placeholder TODO art.
---

# Adding a card to MuffinsCardBoosterPack

Use this skill whenever the user asks to add a new card (or a card that applies a new power). Follow `AGENTS.md` for project-wide rules. In particular:

- **Ask for a reference card/relic name** if the user described a card without providing one and did not say no reference exists. Then inspect the base game implementation before writing effect code.
- **Do not commit or push automatically.** Leave work uncommitted and prompt the user when done.
- Goal: the card **compiles** (`dotnet build`) with valid localization and placeholder art in place so the user can playtest it.

## Vocabulary: card types vs. agent skills

In-game card types are `CardType.Attack`, `CardType.Skill`, and `CardType.Power` (also Status/Curse/etc., not used for normal cards here).

- `CardType.Attack`: deals damage (or is an attack-based effect). Usually `TargetType.AnyEnemy`, `AllEnemies`, or `RandomEnemy`.
- `CardType.Skill`: utility/block/draw/effects. Usually `TargetType.Self`, `AnyEnemy`, `AnyPlayer`, etc. This is a **game card type**, unrelated to OpenCode agent skills.
- `CardType.Power`: applies a persistent buff/debuff for the combat via a separate `PowerModel` class. **Extra work required — see the Power cards section.**

## Naming rules (important for assets and localization)

BaseLib prefixes every model ID with the root namespace (`MuffinsCardBoosterPack`):

| Thing | Rule | Example for class `ExampleStrike` |
| --- | --- | --- |
| Model ID / localization key | `MUFFINSCARDBOOSTERPACK-<SNAKE_UPPER_CLASS>` | `MUFFINSCARDBOOSTERPACK-EXAMPLE_STRIKE` |
| Image file base name | `<snake_lower_class>.png` | `example_strike.png` |

`StringHelper.Slugify` converts PascalCase to SNAKE_CASE: `ExampleStrike` -> `EXAMPLE_STRIKE`; `Bonk` -> `BONK`. Keep new classes in the `MuffinsCardBoosterPack.*` namespace tree (first namespace segment must stay `MuffinsCardBoosterPack`).

## Files required for every card

1. **Code**: `MuffinsCardBoosterPackCode/Cards/<ClassName>.cs`
   - `public class <ClassName> : MuffinsCardBoosterPackCard` (see `Cards/MuffinsCardBoosterPackCard.cs`).
   - Constructor base call: `(cost, CardType, CardRarity, TargetType)`.
   - Add `[Pool(typeof(<Pool>))]` on the class so it is obtainable. Pool classes live in `MegaCrit.Sts2.Core.Models.CardPools`: `ColorlessCardPool`, `IroncladCardPool`, `SilentCardPool`, `DefectCardPool`, `NecrobinderCardPool`, `RegentCardPool`, etc. (The earlier `../ColourlessCardTest` mod used `ColorlessCardPool`.)
   - Use `CanonicalVars` for base numbers (`DamageVar`, `BlockVar`, `CardsVar`, `PowerVar<T>`, `RepeatVar`, `EnergyVar`, ...), `CanonicalKeywords` for keywords, `OnPlay` for the effect, and `OnUpgrade` for upgrade changes.
2. **English localization**: edit `MuffinsCardBoosterPack/localization/eng/cards.json` (keep it valid JSON, add entries inside the existing `{}`). **Minimum: title and description**:
   ```json
   "MUFFINSCARDBOOSTERPACK-EXAMPLE_STRIKE.title": "Example Strike",
   "MUFFINSCARDBOOSTERPACK-EXAMPLE_STRIKE.description": "Deal {Damage:diff()} damage."
   ```
   Use SmartFormat variable placeholders matching the card's vars (`{Damage:diff()}`, `{Block:diff()}`, `{Cards:diff()}`, `{Energy:diff()}`, ...). Keyword names like `Exhaust` can be written in text if the card has that keyword.
3. **Card art**: `MuffinsCardBoosterPack/images/card_portraits/big/<snake>.png`
   - Required. Size target 1000x760 (normal art) or 606x852 (full art). Only this big image is required for the card to work.
   - Optional smaller image: `MuffinsCardBoosterPack/images/card_portraits/<snake>.png` (250x190 / 250x350). Optional beta art: `MuffinsCardBoosterPack/images/card_portraits/beta/<snake>.png`.
   - Use the TODO placeholder procedure below instead of leaving art missing or skipping it.

If the card needs custom keywords or hover tips, also update `localization/eng/card_keywords.json` / `static_hover_tips.json`. Cards using existing base-game keywords (e.g. `CardKeyword.Exhaust`) do not need keyword entries.

## Placeholder art procedure (TODO)

The user makes the real art later. For **every required art file** a new card/power needs:

1. If `TODO.png` exists at the **repository root**, copy it to the required target path(s).
2. If `TODO.png` does not exist, create the target file as a minimal valid blank/transparent 1x1 PNG using the base64 filler below.
3. Put the file at the exact path the card expects, named `<snake_lower_class>.png`, so the user can simply replace that file later.
4. Mention in your final response which placeholder files were created for the user to replace.

Minimal blank PNG filler (68 bytes, 1x1 transparent):

```text
iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=
```

Example Bash command (from repo root):

```bash
mkdir -p "MuffinsCardBoosterPack/images/card_portraits/big"
if [ -f TODO.png ]; then
  cp TODO.png "MuffinsCardBoosterPack/images/card_portraits/big/example_strike.png"
else
  echo 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=' \
    | base64 -d > "MuffinsCardBoosterPack/images/card_portraits/big/example_strike.png"
fi
```

The base classes fall back to `images/card_portraits/big/card.png` if a portrait is missing, but still create the named placeholder so the user has the right file to replace.

## Attack card template

```csharp
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class ExampleStrike() : MuffinsCardBoosterPackCard(1,
    CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ExampleStrike card = this;
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(card.DynamicVars.Damage.BaseValue)
            .FromCard((CardModel)card, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
```

- All enemies: `TargetType.AllEnemies` and `.TargetingAllOpponents(CombatState)` instead of `.Targeting(cardPlay.Target)`.
- Random enemy: `TargetType.RandomEnemy` and `.TargetingRandomOpponents(CombatState)`.
- Multi-hit: add `new RepeatVar(3)` to `CanonicalVars` and `.WithHitCount(DynamicVars.Repeat.IntValue)`.
- Keywords: override `protected override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];` (uses `CardKeyword` from `MegaCrit.Sts2.Core.Entities.Cards`).

## Skill card template

```csharp
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class ExampleGuard() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(5, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}
```

Other common commands (draw: `new CardsVar(1)` + `CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner)`; exhaust: `CardCmd.Exhaust(choiceContext, card)`; etc.) are listed in the Commands Cookbook linked from `AGENTS.md`. Match the reference card's implementation where possible.

## Power cards (extra requirements)

A power card is a card with `CardType.Power` (usually `TargetType.Self`) that applies a persistent `PowerModel` for the combat. It requires **all normal card files above**, plus a separate power class, power localization, and power icons (the buff icon the user mentioned).

### 1. Card class

```csharp
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class ExamplePowerCard() : MuffinsCardBoosterPackCard(1,
    CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ExamplePower>(2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ExamplePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(ExamplePower)].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(ExamplePower)].UpgradeValueBy(1);
}
```

### 2. Power model class

Create `MuffinsCardBoosterPackCode/Powers/<Name>Power.cs`:

```csharp
using MegaCrit.Sts2.Core.Entities.Powers;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class ExamplePower : MuffinsCardBoosterPackPower
{
    public override PowerType Type => PowerType.Buff;          // Buff or Debuff
    public override PowerStackType StackType => PowerStackType.Counter; // Counter or Single
}
```

- `MuffinsCardBoosterPackPower` (in `Powers/MuffinsCardBoosterPackPower.cs`) already handles icon paths from the class name; it requires `Type` and `StackType`.
- Implement actual power behavior by overriding the appropriate `PowerModel` hooks (e.g. `ModifyDamageAdditive`, turn-start/end hooks, etc.) — copy the pattern from the base-game power class you are referencing.
- In the card's code, reference the power in `PowerVar<T>` and `DynamicVars[nameof(T)]`.

### 3. Power localization

Add the power's own title and description to `MuffinsCardBoosterPack/localization/eng/powers.json` (separate from the card's entries in `cards.json`):

```json
"MUFFINSCARDBOOSTERPACK-EXAMPLE_POWER.title": "Example Power",
"MUFFINSCARDBOOSTERPACK-EXAMPLE_POWER.description": "At the start of your turn, ..."
```

### 4. Power icons (buff icon)

`MuffinsCardBoosterPackPower` resolves icons from the power class's snake_case name (`ExamplePower` -> `example_power.png`). Create both:

- `MuffinsCardBoosterPack/images/powers/<power_snake>.png` — the buff/debuff icon shown in combat.
- `MuffinsCardBoosterPack/images/powers/big/<power_snake>.png` — the larger icon.

Use the TODO placeholder procedure for both. **Power cards need card art (card_portraits) in addition to these power icons.** The base class falls back to `power.png` in each folder, but still place named placeholders so the user can replace them.

## Validation checklist

Before finishing:

- [ ] Card class inherits `MuffinsCardBoosterPackCard`, is `public`, and has `[Pool(typeof(...))]`.
- [ ] Required overrides/members compile (`CanonicalVars`, `OnPlay`, `OnUpgrade`, plus `Type` and `StackType` on any power model).
- [ ] `localization/eng/cards.json` has `.title` and `.description` for the card; power cards also have power `.title`/`.description` in `localization/eng/powers.json`.
- [ ] Card portrait placeholder exists at `images/card_portraits/big/<card_snake>.png`.
- [ ] For power cards: power model class, localization, and `images/powers/<power_snake>.png` + `images/powers/big/<power_snake>.png` all exist.
- [ ] Run `dotnet build` and fix compile errors/warnings (including analyzer missing-localization warnings).
- [ ] Do **not** commit or push; tell the user the card is ready and prompt them to commit/push, and list any TODO placeholder files to replace.
