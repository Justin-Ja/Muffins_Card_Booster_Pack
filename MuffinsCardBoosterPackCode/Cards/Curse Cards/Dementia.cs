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
        var otherCards = PileType.Hand.GetPile(Owner).Cards.Where(c => c != this).ToList();
        CardModel? otherCard = Owner.RunState.Rng.CombatCardSelection.NextItem(otherCards);

        if (otherCard != null)
        {
            await CardCmd.Exhaust(choiceContext, otherCard);
            return;
        }

        // No other cards in hand: mark self as Ethereal so the turn-end handler exhausts this card
        // instead of discarding it.
        AddKeyword(CardKeyword.Ethereal);
    }
}
