using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

[Pool(typeof(FoolCardPool))]
public class DefensivePlanning() : MuffinsCardBoosterPackCard(0,
    CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StretchPower>(8m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.ChoMelody),
        HoverTipFactory.Static(StaticHoverTip.KiMelody),
        HoverTipFactory.FromPower<StretchPower>()
    ];

    private bool HasMelodies =>
        MelodyCmd.HasChoMelody(Owner) && MelodyCmd.HasKiMelody(Owner);

    protected override bool ShouldGlowGoldInternal => HasMelodies;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!HasMelodies)
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<StretchPower>(choiceContext, Owner.Creature,
            DynamicVars[nameof(StretchPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() =>
        DynamicVars[nameof(StretchPower)].UpgradeValueBy(3m);
}
