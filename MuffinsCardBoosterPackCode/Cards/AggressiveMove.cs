using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(IroncladCardPool))]
public class AggressiveMove() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Vigorous", 8m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromEnchantment<Vigorous>(DynamicVars["Vigorous"].IntValue);

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var vigorous = ModelDb.Enchantment<Vigorous>();
        var candidates = PileType.Draw.GetPile(Owner).Cards
            .Where(vigorous.CanEnchant)
            .TakeRandom(1, Owner.RunState.Rng.CombatCardSelection)
            .ToList();

        foreach (CardModel card in candidates)
        {
            CardCmd.Enchant<Vigorous>(card, DynamicVars["Vigorous"].IntValue);
            CardCmd.Preview(card);
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade() =>
        DynamicVars["Vigorous"].UpgradeValueBy(4m);
}
