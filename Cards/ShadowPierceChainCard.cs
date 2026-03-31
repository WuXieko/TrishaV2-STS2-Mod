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
public class ShadowPierceChainCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 2,
    type: CardType.Attack,
    rarity: CardRarity.Rare,
    target: TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(18m, ValueProp.Move)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowPierceChainCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowPierceChainCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowPierceChainCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        var player = base.Owner;
        decimal dmg = base.DynamicVars.Damage.BaseValue;

        bool didCrit = TrishaCritSystem.RollCrit(player);
        decimal finalDmg = didCrit ? TrishaCritSystem.GetCritDamage(player, dmg) : dmg;
        await DamageCmd.Attack(finalDmg).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);

        // Draw 1 card; if it's a Skill, repeat the attack
        var handPile = player.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
        var cardsBefore = handPile?.Cards.ToHashSet() ?? [];

        await CardPileCmd.Draw(choiceContext, 1m, player, false);

        var handPileAfter = player.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
        bool drewSkill = handPileAfter?.Cards.Any(c => !cardsBefore.Contains(c) && c.Type == CardType.Skill) ?? false;

        if (drewSkill)
        {
            bool didCrit2 = TrishaCritSystem.RollCrit(player);
            decimal finalDmg2 = didCrit2 ? TrishaCritSystem.GetCritDamage(player, dmg) : dmg;
            await DamageCmd.Attack(finalDmg2).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
            if (didCrit2) await TrishaCritSystem.NotifyCrit(player, choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(6m); // 18 → 24
    }
}
