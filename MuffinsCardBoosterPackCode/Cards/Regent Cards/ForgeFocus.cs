using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(RegentCardPool))]
public class ForgeFocus() : MuffinsCardBoosterPackCard(0,
    CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override int CanonicalStarCost => 2;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromForge();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var forgeCards = Owner.Character.CardPool
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(c => c.DynamicVars.ContainsKey(ForgeVar.defaultName))
            .ToList();

        if (forgeCards.Count == 0)
        {
            return;
        }

        List<CardModel> choices = CardFactory.GetDistinctForCombat(
            Owner, forgeCards, 3, Owner.RunState.Rng.CombatCardGeneration).ToList();

        if (choices.Count == 0)
        {
            return;
        }

        if (IsUpgraded)
        {
            CardCmd.Upgrade(choices, CardPreviewStyle.HorizontalLayout);
        }

        CardModel? chosen = await CardSelectCmd.FromChooseACardScreen(
            choiceContext, choices, Owner, canSkip: true);

        if (chosen != null)
        {
            await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, Owner);
        }
    }
}
