using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace TrishaV2.Powers;

public class HearpiercerEffectPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;
    public override string? CustomPackedIconPath => "TrishaV2/images/powers/HearpiercerEffectPower.png";
    public override string? CustomBigIconPath => "TrishaV2/images/powers/big/HearpiercerEffectPower.png";

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side == CombatSide.Player)
        {
            await PowerCmd.Remove(this);
        }
    }

    /// <summary>Called by TrishaCritSystem whenever crit rate changes while this power is active.</summary>
    public async Task TriggerOnCritRateChange(PlayerChoiceContext ctx)
    {
        if (Owner?.CombatState == null) return;
        Flash();
        foreach (var enemy in Owner.CombatState.HittableEnemies)
        {
            await CreatureCmd.Damage(ctx, enemy, Amount, ValueProp.Unpowered, Owner, null);
        }
    }
}
