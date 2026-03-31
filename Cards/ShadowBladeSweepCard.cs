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
public class ShadowBladeSweepCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Attack,
    rarity: CardRarity.Common,
    target: TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5m, ValueProp.Move), new DynamicVar("ExtraDamage", 2m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowBladeSweepCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowBladeSweepCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowBladeSweepCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        decimal totalDmg = base.DynamicVars.Damage.BaseValue + base.DynamicVars["ExtraDamage"].BaseValue;
        foreach (var enemy in base.CombatState!.HittableEnemies)
        {
            bool didCrit = TrishaCritSystem.RollCrit(player);
            decimal dmg = didCrit ? TrishaCritSystem.GetCritDamage(player, totalDmg) : totalDmg;
            await DamageCmd.Attack(dmg).FromCard(this).Targeting(enemy).Execute(choiceContext);
            if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);            // 5 → 7
        base.DynamicVars["ExtraDamage"].UpgradeValueBy(1m);    // 2 → 3
    }
}
