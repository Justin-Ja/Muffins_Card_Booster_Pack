using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(CurseCardPool))]
public class Dementia() : MuffinsCardBoosterPackCard(-1,
    CardType.Curse, CardRarity.Curse, TargetType.None)
{
    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Unplayable
    ];

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        List<CardModel> cardsInHand = PileType.Hand.GetPile(Owner).Cards.ToList();
        if (!cardsInHand.Contains(this))
        {
            cardsInHand.Add(this);
        }

        CardModel? chosen = Owner.RunState.Rng.CombatCardSelection.NextItem(cardsInHand);
        if (chosen == null)
        {
            return;
        }

        if (chosen == this)
        {
            // This card is in the Play pile during OnTurnEndInHand; Ethereal makes the turn-end
            // cleanup exhaust it instead of discarding it.
            AddKeyword(CardKeyword.Ethereal);
            return;
        }

        await CardCmd.Exhaust(choiceContext, chosen);
    }
}
