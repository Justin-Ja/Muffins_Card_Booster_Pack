using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(FoolCardPool))]
public class RhythmicTrance() : MuffinsCardBoosterPackCard(2,
    CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<RhythmicTrancePower>(2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RhythmicTrancePower>(),
        HoverTipFactory.FromPower<AimPower>(),
        HoverTipFactory.Static(StaticHoverTip.WahMelody),
        HoverTipFactory.Static(StaticHoverTip.ChoMelody),
        HoverTipFactory.Static(StaticHoverTip.KiMelody)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<RhythmicTrancePower>(choiceContext, Owner.Creature,
            DynamicVars[nameof(RhythmicTrancePower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() =>
        DynamicVars[nameof(RhythmicTrancePower)].UpgradeValueBy(1m);
}
