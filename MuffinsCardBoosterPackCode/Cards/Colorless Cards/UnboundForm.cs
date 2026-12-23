using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class UnboundForm() : MuffinsCardBoosterPackCard(3,
    CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        List<CardModel> forms =
        [
            ModelDb.Card<DemonForm>(),
            ModelDb.Card<SerpentForm>(),
            ModelDb.Card<VoidForm>(),
            ModelDb.Card<ReaperForm>(),
            ModelDb.Card<EchoForm>(),
            ModelDb.Card<MythicForm>()
        ];

        CardModel? card = CardFactory.GetForCombat(
            Owner, forms, 1, Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();

        if (card == null)
        {
            return;
        }

        if (IsUpgraded)
        {
            CardCmd.Upgrade(card);
        }

        card.SetToFreeThisTurn();
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }
}
