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

1. **Code**: `MuffinsCardBoosterPackCode/Cards/<Pool> Cards/<ClassName>.cs` (e.g. `Cards/Ironclad Cards/Foo.cs`). Cards are grouped by pool folder, but the C# namespace stays `MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards`.
   - `public class <ClassName> : MuffinsCardBoosterPackCard` (see `Cards/MuffinsCardBoosterPackCard.cs`).
   - Constructor base call: `(cost, CardType, CardRarity, TargetType)`.
   - Add `[Pool(typeof(<Pool>))]` on the class so it is obtainable. Pool classes live in `MegaCrit.Sts2.Core.Models.CardPools`: `ColorlessCardPool`, `IroncladCardPool`, `SilentCardPool`, `DefectCardPool`, `NecrobinderCardPool`, `RegentCardPool`, etc. (The earlier `../ColourlessCardTest` mod used `ColorlessCardPool`.)
   - Use `CanonicalVars` for base numbers (`DamageVar`, `BlockVar`, `CardsVar`, `PowerVar<T>`, `RepeatVar`, `EnergyVar`, ...), `CanonicalKeywords` for keywords, `OnPlay` for the effect, and `OnUpgrade` for upgrade changes.
2. **English localization**: edit `MuffinsCardBoosterPack/localization/eng/cards.json` (keep it valid JSON, add entries inside the existing `{}`). **Minimum: title and description**:
   ```json
   "MUFFINSCARDBOOSTERPACK-EXAMPLE_STRIKE.title": "Example Strike",
   "MUFFINSCARDBOOSTERPACK-EXAMPLE_STRIKE.description": "Deal {Damage:diff()} damage."
   ```
   Use SmartFormat variable placeholders matching the card's vars (`{Damage:diff()}`, `{Block:diff()}`, `{HpLoss:diff()}`, `{Heal:diff()}`, `{Cards:diff()}`, `{Energy:diff()}`, ...). **`PowerVar<T>` uses the power class's full type name as its placeholder** — e.g. `new PowerVar<VulnerablePower>(1)` is `{VulnerablePower:diff()}`, NOT `{Vulnerable:diff()}`; `PowerVar<RegenPower>` is `{RegenPower:diff()}`. A wrong placeholder breaks the whole description string at runtime (other placeholders in the same description may render broken/unformatted too). Keyword names like `Exhaust` can be written in text if the card has that keyword.
   **Do NOT put keyword names like `Exhaust`/`Retain` in the description text when they are in `CanonicalKeywords`** — the card UI appends keyword labels automatically (Exhaust goes after the description, Retain/Innate etc. before it), so writing it yourself duplicates it. Only mention keywords in prose when they are not actual keywords on the card.
3. **Card art**: `MuffinsCardBoosterPack/images/card_portraits/big/<Pool> Cards/<snake>.png` (e.g. `big/Ironclad Cards/foo.png`)
   - Required. Size target 1000x760 (normal art) or 606x852 (full art). Only this big image is required for the card to work.
   - Optional smaller image: `MuffinsCardBoosterPack/images/card_portraits/<Pool> Cards/<snake>.png` (250x190 / 250x350). Optional beta art: `MuffinsCardBoosterPack/images/card_portraits/<Pool> Cards/beta/<snake>.png`.
   - `<Pool> Cards` is the pool's `Pool.Title` capitalized plus ` Cards` (`IroncladCardPool` -> `Ironclad Cards`, `ColorlessCardPool` -> `Colorless Cards`); the base class resolves this automatically.
   - Use the TODO placeholder procedure below instead of leaving art missing or skipping it.

If the card needs custom keywords or hover tips, also update `localization/eng/card_keywords.json` / `static_hover_tips.json`. Cards using existing base-game keywords (e.g. `CardKeyword.Exhaust`) do not need keyword entries.

## Placeholder art procedure (TODO / defaults)

The user makes the real art later. The project provides TODO images at the root of the mod resource folder (`MuffinsCardBoosterPack/`):

| Art kind | TODO source | Size | Default fallback source |
| --- | --- | --- | --- |
| Big card portrait, normal art | `MuffinsCardBoosterPack/TODO_big.png` | 1000x760 | `MuffinsCardBoosterPack/images/card_portraits/big/card.png` |
| Big card portrait, full-art card | `MuffinsCardBoosterPack/TODO.png` | 606x852 | `MuffinsCardBoosterPack/images/card_portraits/big/card.png` |
| Small card portrait (optional) | use default `images/card_portraits/card.png` (250x190); no dedicated TODO small image | 250x190 | `MuffinsCardBoosterPack/images/card_portraits/card.png` |
| Power icon | no dedicated TODO image; use default `images/powers/power.png` | 64x64 | `MuffinsCardBoosterPack/images/powers/power.png` |
| Big power icon | no dedicated TODO image; use default `images/powers/big/power.png` | 256x256 | `MuffinsCardBoosterPack/images/powers/big/power.png` |
| Relic icons (if/when needed) | no dedicated TODO image; use defaults | - | `images/relics/relic.png`, `images/relics/big/relic.png`, `images/relics/relic_outline.png` |

For **every required art file** a new card/power needs:

1. Pick the TODO source above for that art kind if it exists (for normal-art cards use `TODO_big.png`; for full-art cards use `TODO.png`) and copy it to the required target path.
2. Otherwise copy the default fallback image for that art kind.
3. Only if neither the TODO nor the default exists, create the target file as a minimal valid blank/transparent 1x1 PNG using the base64 filler below.
4. Put the file at the exact path the card expects, named `<snake_lower_class>.png`, so the user can simply replace that file later.
5. Mention in your final response which placeholder files were created for the user to replace.

Minimal blank PNG filler (68 bytes, 1x1 transparent):

```text
iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=
```

Example Bash command (from repo root):

```bash
# Normal-art card example; replace "Ironclad Cards" with the card's pool folder.
# For a full-art card use MuffinsCardBoosterPack/TODO.png instead.
target="MuffinsCardBoosterPack/images/card_portraits/big/Ironclad Cards/example_strike.png"
mkdir -p "$(dirname "$target")"
if [ -f "MuffinsCardBoosterPack/TODO_big.png" ]; then
  cp "MuffinsCardBoosterPack/TODO_big.png" "$target"
elif [ -f "MuffinsCardBoosterPack/TODO.png" ]; then
  cp "MuffinsCardBoosterPack/TODO.png" "$target"
elif [ -f "MuffinsCardBoosterPack/images/card_portraits/big/card.png" ]; then
  cp "MuffinsCardBoosterPack/images/card_portraits/big/card.png" "$target"
else
  echo 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=' \
    | base64 -d > "$target"
fi
```

The base classes fall back to the global `images/card_portraits/big/card.png` if a portrait is missing, but still create the named placeholder (from TODO or the default) in the pool folder so the user has the right file to replace.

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

Create both using the placeholder art procedure (copy the default `power.png` / `big/power.png` to the named placeholder path, or the blank filler if a default is missing). **Power cards need card art (card_portraits) in addition to these power icons.** The base class falls back to `power.png` in each folder, but still place named placeholders so the user can replace them.

## Temporary combat enchantments (research notes)

Enchantments can be applied only for the duration of a combat. The game already separates persistent cards from combat cards:

- `PileType.Deck` holds the persistent run cards. **When a new combat starts, every deck card is cloned into the draw pile** (`Player.PopulateCombatState` calls `combatState.CloneCard(deckCard)` and assigns `combatCard.DeckVersion = deckCard`). The game's own comment on `PileType.Deck`: "modifications to cards in combat won't modify cards in here."
- `PileType.Hand` / `Draw` / `Discard` / `Exhaust` / `Play` hold those combat clones. They are dropped after combat; the deck originals are untouched.
- Therefore: **calling `CardCmd.Enchant<Sharp>(combatCard, amount)` on a card in a combat pile is naturally combat-only.** It modifies the clone; nothing is written back to the deck card, and next combat clones fresh from the deck. This is the same reason Armaments upgrading a hand card is temporary for the combat (`CardCmd.Upgrade(handCard)`).
- Do **not** pass a card from `PileType.Deck` (or use `CardSelectCmd.FromDeckForEnchantment`) for temporary enchantments — that is how permanent run enchantments work. `Kifuda` / `GnarledHammer` iterate `FromDeckForEnchantment`, then call `CardCmd.Enchant(canonicalEnchantment.ToMutable(), deckCard, amount)`, which permanently modifies the deck card and saves with the run (`CardModel.ToSerializable` includes `Enchantment`).
- There is no built-in duration/timer on `EnchantmentModel`. Combat-lifetime comes from combat clones; if you need it to end earlier than combat end, call `CardCmd.ClearEnchantment(card)` (see caveats below).

### Example: `Sharp`

`MegaCrit.Sts2.Core.Models.Enchantments.Sharp` is a good template:

```csharp
public sealed class Sharp : EnchantmentModel
{
    public override bool ShowAmount => true;
    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;
    public override decimal EnchantDamageAdditive(decimal originalDamage, ValueProp props) =>
        props.IsPoweredAttack() ? base.Amount : 0m;
}
```

- It only applies to Attacks; it adds `Amount` damage to powered attacks.
- It does **not** mutate the card's `DynamicVars`, keywords, cost, etc. in `OnEnchant()`. Its effect is read live from `card.Enchantment` during damage calculation (`Hook.ModifyDamage` / `DamageVar.UpdateCardPreview`) and `EnchantDamageAdditive`.
- Because of that, clearing it (`CardCmd.ClearEnchantment`) immediately removes the bonus with no stat rollback needed. Same style of hook-driven enchantments: `Nimble` (block), `Adroit` (block), `Instinct`/`Corrupted` (damage multiplier), `Glam` (play count).
- `Sharp` uses default `IsStackable => false`: a card can have only one enchantment, and `CardCmd.Enchant` throws if `CanEnchant(card)` is false (e.g. non-Attack, already enchanted). Always filter/guard with `ModelDb.Enchantment<Sharp>().CanEnchant(card)`.

### Applying to a hand card in combat

```csharp
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

// In OnPlay:
var sharp = ModelDb.Enchantment<Sharp>();
int amount = 2;
var selected = await CardSelectCmd.FromHand(
    choiceContext, Owner,
    new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1),
    c => sharp.CanEnchant(c),
    this);

foreach (var card in selected)
{
    CardCmd.Enchant<Sharp>(card, amount); // modifies the combat clone only
    CardCmd.Preview(card);                // optional value-change preview VFX
}
```

- `CardCmd.Enchant<T>(card, amount)` creates a mutable enchantment via `ModelDb.Enchantment<T>().ToMutable()` and calls `card.EnchantInternal` + `enchantment.ModifyCard()`.
- `HoverTipFactory.FromEnchantment<T>(amount)` already returns `IEnumerable<IHoverTip>` — assign it directly to `ExtraHoverTips` (or `.ToList()`), don't wrap it in a `[...]` collection expression.
- `CardSelectorPrefs.EnchantSelectionPrompt` is a built-in prompt string, so no card-specific `.selectionScreenPrompt` localization is required for this selection.
- For non-targeted application (e.g. all Attacks in hand), loop `PileType.Hand.GetPile(Owner).Cards.Where(c => sharp.CanEnchant(c))`, call `CardCmd.Enchant<Sharp>(c, amount)`, and guard each card.
- `CardCmd.Enchant` on a combat card also checks `canEnchant` and won't record deck enchant history (that history block only runs for `PileType.Deck` cards).

### Caveats for temporary enchantments that end before combat ends

- `CardCmd.ClearEnchantment(card)` calls `card.ClearEnchantmentInternal()`, which clears the enchantment reference and fires `EnchantmentChanged`. It does **not** call a custom "un-enchant" undo hook and does not automatically recalc card vars.
- Hook-based enchantments (`Sharp`, `Nimble`, `Adroit`, `Instinct`, `Corrupted`, `Glam`, etc.) are safe: once the reference is cleared, the hook contribution is gone.
- Enchantments that mutate the card in `OnEnchant()` do **not** undo themselves on clear, so be careful using them for temporary effects:
  - `RoyallyApproved` adds `Innate` + `Retain` keywords
  - `Goopy` adds `Exhaust` (and also bumps `DeckVersion.Enchantment.Amount` — do not copy for temporary)
  - `Steady` adds `Retain`; `TezcatarasEmber` changes energy cost; `SoulsPower` etc. also mutate state
- If you need one of those temporarily, snapshot the affected card fields before applying and restore them alongside `ClearEnchantment`, or implement a custom temporary power/hook instead. For most "buff this card's numbers for combat" ideas, a hook-driven existing enchantment like `Sharp`/`Nimble` is the safe choice, or build a custom `EnchantmentModel` implementing `EnchantDamageAdditive`/`EnchantBlockAdditive`/`EnchantDamageMultiplicative`.
- Applying an enchantment to a card that already has a different enchantment is rejected by `CanEnchant`; choose unenchanted cards or plan a custom model.

## Validation checklist

Before finishing:

- [ ] Card class inherits `MuffinsCardBoosterPackCard`, is `public`, and has `[Pool(typeof(...))]`.
- [ ] Required overrides/members compile (`CanonicalVars`, `OnPlay`, `OnUpgrade`, plus `Type` and `StackType` on any power model).
- [ ] `localization/eng/cards.json` has `.title` and `.description` for the card; power cards also have power `.title`/`.description` in `localization/eng/powers.json`.
- [ ] Card portrait placeholder exists at `images/card_portraits/big/<Pool> Cards/<card_snake>.png`.
- [ ] For power cards: power model class, localization, and `images/powers/<power_snake>.png` + `images/powers/big/<power_snake>.png` all exist.
- [ ] Run `dotnet build` and fix compile errors/warnings (including analyzer missing-localization warnings).
- [ ] Do **not** commit or push; tell the user the card is ready and prompt them to commit/push, and list any TODO placeholder files to replace.
