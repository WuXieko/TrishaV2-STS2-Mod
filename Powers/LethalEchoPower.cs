using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace TrishaV2.Powers;

public class LethalEchoPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;
    public override string? CustomPackedIconPath => "TrishaV2/images/powers/LethalEchoPower.png";
    public override string? CustomBigIconPath => "TrishaV2/images/powers/big/LethalEchoPower.png";
}
