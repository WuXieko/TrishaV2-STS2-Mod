using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace TrishaV2.Powers;

public class ExtremeKillingIntentPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;
    public override string? CustomPackedIconPath => "TrishaV2/images/powers/ExtremeKillingIntentPower.png";
    public override string? CustomBigIconPath => "TrishaV2/images/powers/big/ExtremeKillingIntentPower.png";

    /// <summary>Strength gained per crit rate overflow event (set by the card after applying).</summary>
    public int StrengthPerOverflow { get; set; } = 1;
}
