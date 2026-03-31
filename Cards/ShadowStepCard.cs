using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TrishaV2.CardPools;
using TrishaV2.Systems;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowStepCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Power,
    rarity: CardRarity.Uncommon,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("CritRate", 10m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowStepCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowStepCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowStepCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int critRate = (int)base.DynamicVars["CritRate"].BaseValue;
        await TrishaCritSystem.AddCritRate(player, choiceContext, critRate);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["CritRate"].UpgradeValueBy(5m); // 10 → 15
    }
}
