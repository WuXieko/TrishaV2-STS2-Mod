using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using TrishaV2.CardPools;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class AccelerateCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Uncommon,
    target: TargetType.None)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("DrawCount", 3m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "AccelerateCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "AccelerateCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "AccelerateCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int drawCount = (int)base.DynamicVars["DrawCount"].BaseValue;

        var handPileBefore = player.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
        var cardsBefore = handPileBefore?.Cards.ToHashSet() ?? [];

        await CardPileCmd.Draw(choiceContext, (decimal)drawCount, player, false);

        var handPileAfter = player.Piles.FirstOrDefault(p => p.Type == PileType.Hand);
        var newCards = handPileAfter?.Cards.Where(c => !cardsBefore.Contains(c)).ToList() ?? [];

        foreach (var card in newCards)
        {
            card.EnergyCost.AddThisTurn(-1);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["DrawCount"].UpgradeValueBy(1m); // 3 → 4
    }
}
