using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(RegentCardPool))]
public class GoMyMinions() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        List<CardModel> handCards = PileType.Hand.GetPile(Owner).Cards.ToList();
        int count = handCards.Count;
        foreach (CardModel card in handCards)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        if (count == 0)
        {
            return;
        }

        var minionCards = ModelDb.AllCards
            .Where(c => c.Tags.Contains(CardTag.Minion))
            .ToList();

        List<CardModel> generated = CardFactory.GetForCombat(
            Owner, minionCards, count, Owner.RunState.Rng.CombatCardGeneration).ToList();

        if (IsUpgraded)
        {
            CardCmd.Upgrade(generated, CardPreviewStyle.None);
        }

        await CardPileCmd.AddGeneratedCardsToCombat(generated, PileType.Hand, Owner);
    }
}
