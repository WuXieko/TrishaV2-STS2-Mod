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
public class ShadowAssaultCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 2,
    type: CardType.Attack,
    rarity: CardRarity.Uncommon,
    target: TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(14m, ValueProp.Move)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowAssaultCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowAssaultCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowAssaultCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        var player = base.Owner;

        // Check: only attack card in hand when played? (hand no longer contains this card during OnPlay)
        var handPile = player.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
        bool isOnlyAttack = handPile == null || !handPile.Cards.Any(c => c.Type == CardType.Attack);

        bool forceCrit = isOnlyAttack;
        bool didCrit   = forceCrit || TrishaCritSystem.RollCrit(player);
        decimal totalCrit = TrishaCritSystem.GetTotalCritRate(player);

        decimal dmg = base.DynamicVars.Damage.BaseValue;
        if (totalCrit >= 100m) dmg += 10m;
        if (didCrit) dmg = TrishaCritSystem.GetCritDamage(player, dmg);

        await DamageCmd.Attack(dmg).FromCard(this).Targeting(cardPlay.Target).Execute(choiceContext);
        if (didCrit) await TrishaCritSystem.NotifyCrit(player, choiceContext);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(4m); // 14 → 18
    }
}
