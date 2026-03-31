using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using TrishaV2.Powers;
using TrishaV2.Relics;

namespace TrishaV2.Systems;

public static class TrishaCritSystem
{
    // ── Query helpers ──────────────────────────────────────────────

    public static decimal GetTotalCritRate(Player player)
    {
        decimal crit   = player.Creature.GetPower<CritRatePower>()?.Amount      ?? 0m;
        decimal turn   = player.Creature.GetPower<TurnCritRatePower>()?.Amount   ?? 0m;
        decimal shadow = (player.Creature.GetPower<ShadowStacksPower>()?.Amount ?? 0m) * 2m;
        return Math.Clamp(crit + turn + shadow, 0m, 100m);
    }

    public static bool RollCrit(Player player)
    {
        decimal rate = GetTotalCritRate(player);
        if (rate <= 0m) return false;
        return Random.Shared.NextDouble() * 100.0 < (double)rate;
    }

    /// <summary>Calculates final crit damage. Returns baseDamage * 1.75 with EndlessScabbard, else * 1.5.</summary>
    public static decimal GetCritDamage(Player player, decimal baseDamage)
    {
        bool hasEndless = player.GetRelic<EndlessScabbardRelic>() != null;
        return Math.Floor(baseDamage * (hasEndless ? 1.75m : 1.5m));
    }

    // ── Crit-rate modifiers ────────────────────────────────────────

    public static async Task AddCritRate(Player player, PlayerChoiceContext ctx, int delta)
    {
        if (delta > 0)
        {
            // If ExtremeKillingIntent is active and already at cap, convert to Strength
            var extremePower = player.Creature.GetPower<ExtremeKillingIntentPower>();
            if (extremePower != null && GetTotalCritRate(player) >= 100m)
            {
                await PowerCmd.Apply<StrengthPower>(player.Creature, extremePower.StrengthPerOverflow, player.Creature, null);
                await NotifyCritCallback(player, ctx, delta);
                return;
            }
            await PowerCmd.Apply<CritRatePower>(player.Creature, (decimal)delta, player.Creature, null);
        }
        else if (delta < 0)
        {
            var power = player.Creature.GetPower<CritRatePower>();
            if (power != null)
                await PowerCmd.ModifyAmount(power, (decimal)delta, null, null);
        }
        await NotifyCritCallback(player, ctx, delta);
    }

    public static async Task AddTurnCritRate(Player player, PlayerChoiceContext ctx, int delta)
    {
        if (delta > 0)
        {
            // Check overflow → Strength conversion
            var extremePower = player.Creature.GetPower<ExtremeKillingIntentPower>();
            if (extremePower != null && GetTotalCritRate(player) >= 100m)
            {
                await PowerCmd.Apply<StrengthPower>(player.Creature, extremePower.StrengthPerOverflow, player.Creature, null);
                await NotifyCritCallback(player, ctx, delta);
                return;
            }
            await PowerCmd.Apply<TurnCritRatePower>(player.Creature, (decimal)delta, player.Creature, null);
        }
        else if (delta < 0)
        {
            var power = player.Creature.GetPower<TurnCritRatePower>();
            if (power != null)
                await PowerCmd.ModifyAmount(power, (decimal)delta, null, null);
        }
        await NotifyCritCallback(player, ctx, delta);
    }

    // ── Shadow Stack helpers ───────────────────────────────────────

    public static async Task AddShadowStacks(Player player, int amount, PlayerChoiceContext? ctx = null)
    {
        int current = player.Creature.GetPower<ShadowStacksPower>()?.Amount ?? 0;
        int canAdd  = Math.Max(0, 5 - current);
        int actualAdd = Math.Min(amount, canAdd);
        if (actualAdd > 0)
        {
            await PowerCmd.Apply<ShadowStacksPower>(player.Creature, actualAdd, player.Creature, null);
            if (ctx != null)
                await NotifyCritCallback(player, ctx, actualAdd);
        }
    }

    public static async Task ClearShadowStacks(Player player)
    {
        var power = player.Creature.GetPower<ShadowStacksPower>();
        if (power != null)
            await PowerCmd.Remove(power);
    }

    // ── Event callbacks ────────────────────────────────────────────

    /// <summary>Called after crit rate changes; fires reactive powers (ShadowGuardInstinct, Hearpiercer).</summary>
    public static async Task NotifyCritCallback(Player player, PlayerChoiceContext ctx, int delta)
    {
        if (delta > 0)
        {
            // ShadowGuardInstinct: gain 1 block per crit rate gain event
            if (player.Creature.HasPower<ShadowGuardInstinctPower>())
            {
                await CreatureCmd.GainBlock(player.Creature, 1m, ValueProp.Move, null);
            }
        }

        // HearpiercerEffectPower: deal damage to all enemies whenever crit rate changes
        var hearpiercerPower = player.Creature.GetPower<HearpiercerEffectPower>();
        if (hearpiercerPower != null)
        {
            await hearpiercerPower.TriggerOnCritRateChange(ctx);
        }
    }

    /// <summary>Called when a crit lands; fires LethalEchoPower (draw a card).</summary>
    public static async Task NotifyCrit(Player player, PlayerChoiceContext ctx)
    {
        if (player.Creature.HasPower<LethalEchoPower>())
        {
            await CardPileCmd.Draw(ctx, 1m, player, false);
        }
    }
}
