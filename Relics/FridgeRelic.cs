using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace TrishaV2.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class FridgeRelic : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;
    public override bool ShouldReceiveCombatHooks => true;
    public override bool IsAllowed(IRunState runState) => true;

    public override string PackedIconPath           => "TrishaV2/images/relics/FridgeRelic.png";
    protected override string PackedIconOutlinePath => "TrishaV2/images/relics/FridgeRelic_outline.png";
    protected override string BigIconPath           => "TrishaV2/images/relics/big/FridgeRelic.png";

    private bool _triggered;

    public override Task BeforeCombatStart()
    {
        _triggered = false;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_triggered) return;

        var player = cardPlay.Card.Owner;
        if (player == null) return;

        var combatState = player.PlayerCombatState;
        if (combatState == null) return;

        if (combatState.Hand.Cards.Count == 0 && combatState.Energy == 0)
        {
            _triggered = true;
            Flash();
            await PlayerCmd.GainEnergy(3m, player);
            await CardPileCmd.Draw(choiceContext, 3, player, false);
        }
    }
}
