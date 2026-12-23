using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class CounterOffensiveThornsPower : CustomTemporaryPowerModelWrapper<CounterOffensive, ThornsPower>
{
    protected override bool UntilEndOfOtherSideTurn => true;
}
