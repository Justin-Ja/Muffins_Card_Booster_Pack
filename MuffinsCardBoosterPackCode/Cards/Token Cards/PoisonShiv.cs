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

[Pool(typeof(TokenCardPool))]
public class PoisonShiv() : MuffinsCardBoosterPackCard(0,
    CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Shiv];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(2m, ValueProp.Move),
        new PowerVar<PoisonPower>(3m)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PoisonPower>()
    ];

    public override TargetType TargetType =>
        HasFanOfKnives ? TargetType.AllEnemies : TargetType.AnyEnemy;

    private bool HasFanOfKnives =>
        IsMutable && Owner != null && Owner.Creature.HasPower<FanOfKnivesPower>();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combatState)
        {
            return;
        }

        AttackCommand attackCommand = DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard((CardModel)this, cardPlay);

        if (HasFanOfKnives)
        {
            attackCommand = attackCommand
                .TargetingAllOpponents(combatState)
                .WithHitFx("vfx/vfx_attack_slash");
        }
        else
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
            attackCommand = attackCommand
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash");
        }

        if (Owner.Character is Silent)
        {
            attackCommand.WithAttackerAnim("Shiv", 0.2f);
        }

        await attackCommand.Execute(choiceContext);

        if (HasFanOfKnives)
        {
            await PowerCmd.Apply<PoisonPower>(choiceContext, combatState.HittableEnemies,
                DynamicVars[nameof(PoisonPower)].BaseValue, Owner.Creature, this);
        }
        else if (cardPlay.Target != null)
        {
            await PowerCmd.Apply<PoisonPower>(choiceContext, cardPlay.Target,
                DynamicVars[nameof(PoisonPower)].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() =>
        DynamicVars[nameof(PoisonPower)].UpgradeValueBy(1m);
}
