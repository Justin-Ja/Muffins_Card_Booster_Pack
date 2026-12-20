using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(IroncladCardPool))]
public class FrighteningStare() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<WeakPower>(1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<WeakPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        if (IsUpgraded)
        {
            CardModel? selected = (await CardSelectCmd.FromHand(
                choiceContext, Owner,
                new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
                null, this)).FirstOrDefault();

            if (selected != null)
            {
                await CardCmd.Exhaust(choiceContext, selected);
            }
        }
        else
        {
            CardModel? randomCard = Owner.RunState.Rng.CombatCardSelection.NextItem(
                PileType.Hand.GetPile(Owner).Cards);

            if (randomCard != null)
            {
                await CardCmd.Exhaust(choiceContext, randomCard);
            }
        }

        if (CombatState != null)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, CombatState.HittableEnemies,
                DynamicVars[nameof(WeakPower)].BaseValue, Owner.Creature, this);
        }
    }
}
