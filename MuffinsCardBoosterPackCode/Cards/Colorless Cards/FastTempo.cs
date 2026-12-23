using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class FastTempo() : MuffinsCardBoosterPackCard(1,
    CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar("CardsNextTurn", 2),
        new EnergyVar("EnergyNextTurn", 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FastTempoPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        FastTempoPower? power = await PowerCmd.Apply<FastTempoPower>(choiceContext, Owner.Creature,
            1m, Owner.Creature, this);

        power?.AddBonus(
            DynamicVars["CardsNextTurn"].BaseValue,
            DynamicVars["EnergyNextTurn"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CardsNextTurn"].UpgradeValueBy(1m);
        DynamicVars["EnergyNextTurn"].UpgradeValueBy(1m);
    }
}
