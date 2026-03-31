using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TrishaV2.CardPools;
using TrishaV2.Powers;
using TrishaV2.Systems;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowSwordDanceCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 2,
    type: CardType.Attack,
    rarity: CardRarity.Rare,
    target: TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3m, ValueProp.Move), new DynamicVar("HitCount", 3m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowSwordDanceCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowSwordDanceCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowSwordDanceCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        var player = base.Owner;
        int hitCount  = (int)base.DynamicVars["HitCount"].BaseValue;
        decimal dmgPerHit = base.DynamicVars.Damage.BaseValue;

        for (int i = 0; i < hitCount; i++)
        {
            bool didCrit = TrishaCritSystem.RollCrit(player);
            decimal dmg  = didCrit ? TrishaCritSystem.GetCritDamage(player, dmgPerHit) : dmgPerHit;
            await DamageCmd.Attack(dmg).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);
            await TrishaCritSystem.AddShadowStacks(player, 1, choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);              // 3 → 5
        base.DynamicVars["HitCount"].UpgradeValueBy(2m);         // 3 → 5
    }
}
