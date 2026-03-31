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
public class TrishaStrikeCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Attack,
    rarity: CardRarity.Basic,
    target: TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6m, ValueProp.Move)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "TrishaStrikeCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "TrishaStrikeCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "TrishaStrikeCard.png");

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
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m); // 6 → 9
    }
}
