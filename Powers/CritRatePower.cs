using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace TrishaV2.Powers;

public class CritRatePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string? CustomPackedIconPath => "TrishaV2/images/powers/CritRatePower.png";
    public override string? CustomBigIconPath => "TrishaV2/images/powers/big/CritRatePower.png";
}
