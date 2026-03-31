using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace TrishaV2.Powers;

public class ShadowGuardInstinctPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;
    public override string? CustomPackedIconPath => "TrishaV2/images/powers/ShadowGuardInstinctPower.png";
    public override string? CustomBigIconPath => "TrishaV2/images/powers/big/ShadowGuardInstinctPower.png";
}
