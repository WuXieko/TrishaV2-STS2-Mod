using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TrishaV2.CardPools;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowLayoutCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Uncommon,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("DrawCount", 2m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowLayoutCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowLayoutCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowLayoutCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int drawCount = (int)base.DynamicVars["DrawCount"].BaseValue;
        await CardPileCmd.Draw(choiceContext, (decimal)drawCount, player, false);

        // Select 1 card from hand to place on top of draw pile
        var selected = await CardSelectCmd.FromHand(
            choiceContext, player,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1),
            null, this);

        foreach (var card in selected)
        {
            await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top, this, false);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["DrawCount"].UpgradeValueBy(1m); // 2 → 3
    }
}
