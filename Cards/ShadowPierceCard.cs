using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TrishaV2.CardPools;
using TrishaV2.Systems;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowPierceCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Attack,
    rarity: CardRarity.Uncommon,
    target: TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10m, ValueProp.Move), new DynamicVar("AoeDmg", 4m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowPierceCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowPierceCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowPierceCard.png");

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

        // Draw 2 cards, check if any drawn card is an Attack
        var handPile = player.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
        var cardsBefore = handPile?.Cards.ToHashSet() ?? [];

        await CardPileCmd.Draw(choiceContext, 2m, player, false);

        var handPileAfter = player.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
        bool drewAttack = handPileAfter?.Cards.Any(c => !cardsBefore.Contains(c) && c.Type == CardType.Attack) ?? false;

        if (drewAttack)
        {
            decimal aoeDmg = base.DynamicVars["AoeDmg"].BaseValue;
            foreach (var enemy in base.CombatState!.HittableEnemies)
            {
                await DamageCmd.Attack(aoeDmg).FromCard(this).Targeting(enemy).Execute(choiceContext);
            }
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(4m);       // 10 → 14
        base.DynamicVars["AoeDmg"].UpgradeValueBy(2m);    // 4 → 6
    }
}
