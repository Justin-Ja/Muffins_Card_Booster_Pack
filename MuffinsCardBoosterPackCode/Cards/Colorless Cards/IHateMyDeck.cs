using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class IHateMyDeck() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Transform)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardTransformation> transformations = PileType.Draw.GetPile(Owner).Cards
            .Select(c => new CardTransformation(c))
            .ToList();

        if (transformations.Count == 0)
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CardCmd.Transform(transformations, Owner.RunState.Rng.CombatCardGeneration,
            CardPreviewStyle.GridLayout);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
