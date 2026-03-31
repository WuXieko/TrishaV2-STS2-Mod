using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TrishaV2.CardPools;
using TrishaV2.Powers;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowGuardInstinctCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Power,
    rarity: CardRarity.Uncommon,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Amount", 1m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowGuardInstinctCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowGuardInstinctCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowGuardInstinctCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int amount = (int)base.DynamicVars["Amount"].BaseValue;
        await PowerCmd.Apply<ShadowGuardInstinctPower>(player.Creature, (decimal)amount, player.Creature, null);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Amount"].UpgradeValueBy(1m); // 1 → 2
    }
}
