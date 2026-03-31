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
public class ShadowExplosionCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 2,
    type: CardType.Attack,
    rarity: CardRarity.Uncommon,
    target: TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7m, ValueProp.Move)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowExplosionCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowExplosionCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowExplosionCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int stacks = player.Creature.GetPower<ShadowStacksPower>()?.Amount ?? 0;
        if (stacks <= 0) return;

        decimal dmgPerEnemy = stacks * base.DynamicVars.Damage.BaseValue;
        foreach (var enemy in base.CombatState!.HittableEnemies)
        {
            bool didCrit = TrishaCritSystem.RollCrit(player);
            decimal dmg = didCrit ? TrishaCritSystem.GetCritDamage(player, dmgPerEnemy) : dmgPerEnemy;
            await DamageCmd.Attack(dmg).FromCard(this).Targeting(enemy).Execute(choiceContext);
            if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);
        }

        await TrishaCritSystem.ClearShadowStacks(player);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m); // 7 → 10
    }
}
