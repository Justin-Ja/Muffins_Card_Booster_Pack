using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Cards;

namespace MuffinsCardBoosterPack.MuffinsCardBoosterPackCode.Powers;

public class PaperCutStrengthPower : CustomTemporaryPowerModelWrapper<PaperCut, StrengthPower>
{
    protected override bool InvertInternalPowerAmount => true;
}
