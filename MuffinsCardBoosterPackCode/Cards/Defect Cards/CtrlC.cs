using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(DefectCardPool))]
public class CtrlC() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Channeling)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var orbs = Owner.PlayerCombatState?.OrbQueue.Orbs;
        if (orbs == null || orbs.Count == 0)
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        // OrbQueue.Orbs[0] is the rightmost orb (the same orb GoldPlatedCables checks for its rightmost-orb bonus).
        OrbModel rightmost = orbs[0];
        var copy = (OrbModel)rightmost.MutableClone();
        await OrbCmd.Channel(choiceContext, copy, Owner);
    }
}
