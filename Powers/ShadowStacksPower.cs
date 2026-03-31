using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace TrishaV2.Powers;

public class ShadowStacksPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string? CustomPackedIconPath => "TrishaV2/images/powers/ShadowStacksPower.png";
    public override string? CustomBigIconPath => "TrishaV2/images/powers/big/ShadowStacksPower.png";
}
