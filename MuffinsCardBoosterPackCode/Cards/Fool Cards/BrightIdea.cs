using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(FoolCardPool))]
public class BrightIdea() : MuffinsCardBoosterPackCard(1,
    CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Sadness>(),
        HoverTipFactory.Static(StaticHoverTip.Transform)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        List<Sadness> sadnessCards = PileType.Hand.GetPile(Owner).Cards.OfType<Sadness>().ToList();
        if (sadnessCards.Count == 0)
        {
            return;
        }

        sadnessCards.StableShuffle(Owner.RunState.Rng.CombatCardSelection);
        Sadness sadness = sadnessCards[0];

        List<CardModel> foolCards = ModelDb.CardPool<FoolCardPool>()
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .ToList();

        List<CardTransformation> transformations =
        [
            new CardTransformation(sadness, foolCards)
        ];

        await CardCmd.Transform(transformations, Owner.RunState.Rng.CombatCardGeneration);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
