using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models.Orbs;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class PerformanceModePower : MuffinsCardBoosterPackPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player != Owner.Player || player.PlayerCombatState == null)
        {
            return count;
        }

        bool hasPlasma = player.PlayerCombatState.OrbQueue.Orbs.Any(orb => orb is PlasmaOrb);
        return hasPlasma ? count + (decimal)Amount : count;
    }
}
