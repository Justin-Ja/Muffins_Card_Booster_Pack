using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.ValueProps;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(FoolCardPool))]
public class PlanningShot() : MuffinsCardBoosterPackCard(1,
    CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Shoot];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12m, ValueProp.Move | ValueProp.FromArrow)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        base.ArrowHoverTip,
        HoverTipFactory.FromKeyword(CardKeyword.Retain)
    ];

    protected override bool ShouldGlowRedInternal => !ArrowCmd.PlayerHasAnyArrows(Owner);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        AttackCommand attackCommand = DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromArrow()
            .FromCard((CardModel)this, cardPlay)
            .WithAttackerAnim(Fool.GetShootBowAnimIfApplicable(Owner.Character),
                Fool.GetShootBowDelayIfApplicable(Owner.Character))
            .WithAttackerFx(null, "event:/sfx/characters/fool/fool_shot")
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash");

        await ArrowCmd.ShootArrowAtTarget(cardPlay.Target, Owner, attackCommand, choiceContext);

        CardModel? chosen = (await CardSelectCmd.FromHand(
            choiceContext, Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, 1),
            c => !c.Keywords.Contains(CardKeyword.Retain), this)).FirstOrDefault();

        if (chosen != null)
        {
            CardCmd.ApplyKeyword(chosen, CardKeyword.Retain);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}
