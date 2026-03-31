using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TrishaV2.Systems;

namespace TrishaV2.Powers;

public class ShadowAccumulationPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;
    public override string? CustomPackedIconPath => "TrishaV2/images/powers/ShadowAccumulationPower.png";
    public override string? CustomBigIconPath => "TrishaV2/images/powers/big/ShadowAccumulationPower.png";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner.Player == player)
        {
            await TrishaCritSystem.AddShadowStacks(player, (int)Amount, choiceContext);
        }
    }
}
