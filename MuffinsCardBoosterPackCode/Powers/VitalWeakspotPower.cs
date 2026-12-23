using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class VitalWeakspotPower : MuffinsCardBoosterPackPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterArrowImpaled(ImpaledPower power, ArrowSlot arrow, PlayerChoiceContext context,
        CardModel? source)
    {
        if (arrow.owner.Creature != Owner)
        {
            return;
        }

        Flash();
        await PowerCmd.Apply<WeakPower>(context, power.Owner, 1m, Owner, null);
    }

    public override async Task AfterArrowDislodged(ImpaledPower power, ArrowSlot arrow, PlayerChoiceContext context,
        CardModel? source)
    {
        if (arrow.owner.Creature != Owner)
        {
            return;
        }

        Flash();
        await PowerCmd.Apply<VulnerablePower>(context, power.Owner, 1m, Owner, null);
    }
}
