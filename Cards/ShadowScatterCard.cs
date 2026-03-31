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
public class ShadowScatterCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Attack,
    rarity: CardRarity.Common,
    target: TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(4m, ValueProp.Move), new DynamicVar("EnhancedDamage", 8m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowScatterCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowScatterCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowScatterCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        var relic = player.GetRelic<ShadowCloneRelic>();
        // 3+ cards played means counter was >= 3 BEFORE this card was counted (counter increments in AfterCardPlayed)
        bool enhanced = relic != null && relic.CardsPlayedThisTurn >= 3;
        decimal baseDmg = enhanced
            ? base.DynamicVars["EnhancedDamage"].BaseValue
            : base.DynamicVars.Damage.BaseValue;

        foreach (var enemy in base.CombatState!.HittableEnemies)
        {
            bool didCrit = TrishaCritSystem.RollCrit(player);
            decimal dmg = didCrit ? TrishaCritSystem.GetCritDamage(player, baseDmg) : baseDmg;
            await DamageCmd.Attack(dmg).FromCard(this).Targeting(enemy).Execute(choiceContext);
            if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);             // 4 → 5
        base.DynamicVars["EnhancedDamage"].UpgradeValueBy(2m);  // 8 → 10
    }
}
