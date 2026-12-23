using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class RhythmicTrancePower : MuffinsCardBoosterPackPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.WahMelody),
        HoverTipFactory.Static(StaticHoverTip.ChoMelody),
        HoverTipFactory.Static(StaticHoverTip.KiMelody),
        HoverTipFactory.FromPower<AimPower>()
    ];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player)
        {
            return;
        }

        int gained = 0;
        if (cardPlay.Card.Tags.Contains(CardTag.Wah) && MelodyCmd.IsFirstPlayOfMelody(cardPlay, CardTag.Wah))
        {
            gained++;
        }
        if (cardPlay.Card.Tags.Contains(CardTag.Cho) && MelodyCmd.IsFirstPlayOfMelody(cardPlay, CardTag.Cho))
        {
            gained++;
        }
        if (cardPlay.Card.Tags.Contains(CardTag.Ki) && MelodyCmd.IsFirstPlayOfMelody(cardPlay, CardTag.Ki))
        {
            gained++;
        }

        if (gained == 0)
        {
            return;
        }

        Flash();
        await PowerCmd.Apply<AimPower>(choiceContext, Owner, Amount * gained, Owner, null);
    }
}
