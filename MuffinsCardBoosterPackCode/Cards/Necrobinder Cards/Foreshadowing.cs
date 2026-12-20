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

[Pool(typeof(NecrobinderCardPool))]
public class Foreshadowing() : MuffinsCardBoosterPackCard(1,
    CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ForeshadowingPower>(13m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ForeshadowingPower>(),
        HoverTipFactory.FromPower<DoomPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<ForeshadowingPower>(choiceContext, Owner.Creature,
            DynamicVars[nameof(ForeshadowingPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() =>
        DynamicVars[nameof(ForeshadowingPower)].UpgradeValueBy(4m);
}
