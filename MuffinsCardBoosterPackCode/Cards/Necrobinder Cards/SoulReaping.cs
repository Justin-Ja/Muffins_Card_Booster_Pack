using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(NecrobinderCardPool))]
public class SoulReaping() : MuffinsCardBoosterPackCard(1,
    CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<SoulReapingPower>(2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SoulReapingPower>(),
        HoverTipFactory.FromCard<Soul>(IsUpgraded)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        SoulReapingPower? power = await PowerCmd.Apply<SoulReapingPower>(choiceContext, Owner.Creature,
            DynamicVars[nameof(SoulReapingPower)].BaseValue, Owner.Creature, this);

        if (power != null && IsUpgraded)
        {
            power.UpgradeSouls = true;
        }
    }
}
