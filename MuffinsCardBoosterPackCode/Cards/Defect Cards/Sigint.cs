using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(DefectCardPool))]
public class Sigint() : MuffinsCardBoosterPackCard(2,
    CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    private const int StatusCount = 4;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(15m, ValueProp.Move),
        new BlockVar(10m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard((CardModel)this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        if (CombatState != null)
        {
            List<CardModel> statuses = [];
            for (int i = 0; i < StatusCount; i++)
            {
                int roll = Owner.RunState.Rng.CombatCardGeneration.NextInt(5);
                CardModel status = roll switch
                {
                    0 => CombatState.CreateCard<Burn>(Owner),
                    1 => CombatState.CreateCard<MegaCrit.Sts2.Core.Models.Cards.Void>(Owner),
                    2 => CombatState.CreateCard<Wound>(Owner),
                    3 => CombatState.CreateCard<Dazed>(Owner),
                    _ => CombatState.CreateCard<Slimed>(Owner)
                };
                statuses.Add(status);
            }

            await CardPileCmd.AddGeneratedCardsToCombat(statuses, PileType.Discard, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5m);
        DynamicVars.Block.UpgradeValueBy(5m);
    }
}
