using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TrishaV2.CardPools;
using TrishaV2.Relics;
using TrishaV2.Systems;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowSlashCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Attack,
    rarity: CardRarity.Basic,
    target: TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(9m, ValueProp.Move)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowSlashCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowSlashCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowSlashCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        var player = base.Owner;
        bool didCrit = TrishaCritSystem.RollCrit(player);
        decimal dmg = didCrit
            ? TrishaCritSystem.GetCritDamage(player, base.DynamicVars.Damage.BaseValue)
            : base.DynamicVars.Damage.BaseValue;
        await DamageCmd.Attack(dmg).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);
        await TrishaCritSystem.AddCritRate(player, choiceContext, 5);
        // NOTE: Returning to hand is handled by ShadowCloneRelic.AfterCardPlayed
        // when CardsPlayedThisTurn == 0 at the time AfterCardPlayed fires.
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m); // 9 → 12
    }
}
