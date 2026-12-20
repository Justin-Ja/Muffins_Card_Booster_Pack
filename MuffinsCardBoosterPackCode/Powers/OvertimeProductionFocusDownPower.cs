using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class OvertimeProductionFocusDownPower : CustomTemporaryPowerModelWrapper<OvertimeProduction, FocusPower>
{
    protected override bool InvertInternalPowerAmount => true;
}
