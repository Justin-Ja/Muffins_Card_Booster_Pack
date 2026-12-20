using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class ForeshadowingPower : MuffinsCardBoosterPackPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented)
        {
            return;
        }

        var combatState = Owner.CombatState;
        if (combatState == null || combatState.HittableEnemies.Count == 0)
        {
            return;
        }

        Flash();
        await PowerCmd.Apply<DoomPower>(choiceContext, combatState.HittableEnemies,
            Amount, Owner, null);
    }
}
