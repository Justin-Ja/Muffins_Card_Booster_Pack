using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(FoolCardPool))]
public class RopeOnAnArrow() : MuffinsCardBoosterPackCard(1,
    CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Shoot];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move | ValueProp.FromArrow)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        base.ArrowHoverTip,
        HoverTipFactory.FromPower<ImpaledPower>()
    ];

    protected override bool ShouldGlowRedInternal =>
        !ArrowCmd.PlayerHasAnyArrows(Owner) &&
        !(CombatState?.HittableEnemies.Any(c => ArrowCmd.CreatureIsImpaledByPlayersArrow(c, Owner)) ?? false);

    protected override bool ShouldGlowGoldInternal =>
        CombatState?.HittableEnemies.Any(c => ArrowCmd.CreatureIsImpaledByPlayersArrow(c, Owner)) ?? false;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (ArrowCmd.CreatureIsImpaledByPlayersArrow(cardPlay.Target, Owner))
        {
            while (ArrowCmd.CreatureIsImpaledByPlayersArrow(cardPlay.Target, Owner))
            {
                await ArrowCmd.DislodgeArrow(cardPlay.Target, Owner, choiceContext, this);
            }
        }

        if (cardPlay.Target.IsDead)
        {
            return;
        }

        AttackCommand attackCommand = DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromArrow()
            .FromCard((CardModel)this, cardPlay)
            .WithAttackerAnim(Fool.GetShootBowAnimIfApplicable(Owner.Character),
                Fool.GetShootBowDelayIfApplicable(Owner.Character))
            .WithAttackerFx(null, "event:/sfx/characters/fool/fool_shot")
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash");

        await ArrowCmd.ShootArrowAtTarget(cardPlay.Target, Owner, attackCommand, choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
