using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class ReverbPower : MuffinsCardBoosterPackPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterForge(decimal amount, Player forger, AbstractModel? source)
    {
        if (source == this || forger != Owner.Player)
        {
            return;
        }

        Flash();
        await ForgeCmd.Forge(Amount, forger, this);
    }
}
