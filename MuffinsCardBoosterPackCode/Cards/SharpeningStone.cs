using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(IroncladCardPool))]
public class SharpeningStone() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Sharp", 3m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromEnchantment<Sharp>(DynamicVars["Sharp"].IntValue);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var sharp = ModelDb.Enchantment<Sharp>();
        int amount = DynamicVars["Sharp"].IntValue;

        if (IsUpgraded)
        {
            foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards.Where(sharp.CanEnchant).ToList())
            {
                CardCmd.Enchant<Sharp>(card, amount);
                CardCmd.Preview(card);
            }
            return;
        }

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        var selected = await CardSelectCmd.FromHand(choiceContext, Owner, prefs,
            c => sharp.CanEnchant(c), this);

        foreach (CardModel card in selected)
        {
            CardCmd.Enchant<Sharp>(card, amount);
            CardCmd.Preview(card);
        }
    }
}
