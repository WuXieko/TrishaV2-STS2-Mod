using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TrishaV2.CardPools;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class BandageCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Common,
    target: TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5m, ValueProp.Move), new DynamicVar("Draw", 1m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "BandageCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "BandageCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "BandageCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await CardPileCmd.Draw(choiceContext, base.DynamicVars["Draw"].BaseValue, base.Owner, false);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(1m);  // 5 → 6
        base.DynamicVars["Draw"].UpgradeValueBy(1m); // 1 → 2
    }
}
