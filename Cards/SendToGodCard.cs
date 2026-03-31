using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TrishaV2.CardPools;
using TrishaV2.Systems;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class SendToGodCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 3,
    type: CardType.Attack,
    rarity: CardRarity.Rare,
    target: TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(20m, ValueProp.Move)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "SendToGodCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "SendToGodCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "SendToGodCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        var player = base.Owner;
        bool didCrit = TrishaCritSystem.RollCrit(player);
        decimal dmg = didCrit
            ? TrishaCritSystem.GetCritDamage(player, base.DynamicVars.Damage.BaseValue)
            : base.DynamicVars.Damage.BaseValue;

        var cmd = DamageCmd.Attack(dmg).FromCard(this).Targeting(cardPlay.Target);
        await cmd.Execute(choiceContext);
        if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);

        int unblocked = 0;
        foreach (var result in cmd.Results)
            unblocked += result.UnblockedDamage;

        int heal = Math.Max(1, unblocked / 10);
        await CreatureCmd.Heal(player.Creature, heal);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(5m); // 20 → 25
    }
}
