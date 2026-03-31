using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using TrishaV2.Cards;
using TrishaV2.Powers;
using TrishaV2.Systems;

namespace TrishaV2.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class ShadowCloneRelic : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool ShouldReceiveCombatHooks => true;
    public override bool IsAllowed(IRunState runState) => true;

    public override string PackedIconPath           => "TrishaV2/images/relics/ShadowCloneRelic.png";
    protected override string PackedIconOutlinePath => "TrishaV2/images/relics/ShadowCloneRelic_outline.png";
    protected override string BigIconPath           => "TrishaV2/images/relics/big/ShadowCloneRelic.png";

    // Tracks number of non-free cards played this turn (for ShadowSlash first-card detection)
    public int CardsPlayedThisTurn { get; private set; }

    private bool _nextCardFree;
    internal bool ShadowCurtainPending;
    internal int ShadowCurtainEnergyBonus;

    public override Task BeforeCombatStart()
    {
        CardsPlayedThisTurn = 0;
        _nextCardFree = false;
        ShadowCurtainPending = false;
        ShadowCurtainEnergyBonus = 0;
        return Task.CompletedTask;
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (_nextCardFree && card.Owner == Owner)
        {
            modifiedCost = 0m;
            return true;
        }
        modifiedCost = originalCost;
        return false;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner) return;

        // ShadowSlashCard: return to hand when played as first card of turn
        if (cardPlay.Card is ShadowSlashCard && CardsPlayedThisTurn == 0)
        {
            CardsPlayedThisTurn++;
            Flash();
            await CardPileCmd.Add(cardPlay.Card, PileType.Hand, CardPilePosition.Bottom, this, false);
            return;
        }

        CardsPlayedThisTurn++;

        // Consume the free-card flag if active
        if (_nextCardFree)
        {
            _nextCardFree = false;
            Flash();
            await TrishaCritSystem.ClearShadowStacks(Owner);

            if (ShadowCurtainPending)
            {
                ShadowCurtainPending = false;
                await PlayerCmd.GainEnergy(ShadowCurtainEnergyBonus, Owner);
            }
            return;
        }

        // Normal play: add 1 shadow stack (capped at 5)
        await TrishaCritSystem.AddShadowStacks(Owner, 1, choiceContext);

        // Trigger free-next-card if stacks reached 5
        int stacks = Owner.Creature.GetPower<ShadowStacksPower>()?.Amount ?? 0;
        if (stacks >= 5 && !_nextCardFree)
        {
            _nextCardFree = true;
        }
    }

    public override Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side == CombatSide.Player)
        {
            CardsPlayedThisTurn = 0;
            ShadowCurtainPending = false;
        }
        return Task.CompletedTask;
    }
}
