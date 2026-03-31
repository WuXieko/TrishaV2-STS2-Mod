using System;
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
public class ShadowShieldConvertCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 2,
    type: CardType.Skill,
    rarity: CardRarity.Common,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Multiplier", 1m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowShieldConvertCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowShieldConvertCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowShieldConvertCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        decimal critRate = TrishaCritSystem.GetTotalCritRate(player);
        if (critRate <= 0m) return;
        decimal multiplier = base.DynamicVars["Multiplier"].BaseValue;
        decimal blockAmount = Math.Floor(critRate * multiplier);
        await CreatureCmd.GainBlock(player.Creature, blockAmount, ValueProp.Move, null);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Multiplier"].UpgradeValueBy(0.5m); // 1.0 → 1.5×
        EnergyCost.UpgradeBy(-1); // 2 → 1
    }
}
