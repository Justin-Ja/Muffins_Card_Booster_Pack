using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class FastTempoPower : MuffinsCardBoosterPackPower
{
    private const int CardsRequired = 9;

    private bool _triggeredThisTurn;
    private decimal _cardsNextTurn;
    private decimal _energyNextTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public void AddBonus(decimal cardsNextTurn, decimal energyNextTurn)
    {
        _cardsNextTurn += cardsNextTurn;
        _energyNextTurn += energyNextTurn;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_triggeredThisTurn || cardPlay.Card.Owner != Owner.Player)
        {
            return;
        }

        int cardsPlayed = CombatManager.Instance.History.CardPlaysFinished.Count(c =>
            c.HappenedThisTurn(Owner.CombatState) && c.CardPlay.Player == Owner.Player);

        if (cardsPlayed < CardsRequired)
        {
            return;
        }

        _triggeredThisTurn = true;
        Flash();
        await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, Owner,
            _cardsNextTurn, Owner, null);
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner,
            _energyNextTurn, Owner, null);
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
        {
            _triggeredThisTurn = false;
        }
        return Task.CompletedTask;
    }
}
