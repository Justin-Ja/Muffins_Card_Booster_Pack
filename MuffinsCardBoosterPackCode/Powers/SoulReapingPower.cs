using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class SoulReapingPower : MuffinsCardBoosterPackPower
{
    public bool UpgradeSouls { get; set; }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || creature.Side == Owner.Side)
        {
            return;
        }

        var combatState = Owner.CombatState;
        var player = Owner.Player;
        if (combatState == null || player == null)
        {
            return;
        }

        Flash();

        var drawSouls = Soul.Create(player, Amount, combatState).ToList();
        var handSouls = Soul.Create(player, 1, combatState).ToList();

        if (UpgradeSouls)
        {
            foreach (Soul soul in drawSouls.Concat(handSouls))
            {
                CardCmd.Upgrade(soul);
            }
        }

        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(
            drawSouls, PileType.Draw, player, CardPilePosition.Random));
        await CardPileCmd.AddGeneratedCardsToCombat(handSouls, PileType.Hand, player);
    }
}
