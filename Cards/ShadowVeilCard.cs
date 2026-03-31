using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using TrishaV2.CardPools;
using TrishaV2.Systems;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowVeilCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Rare,
    target: TargetType.None)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowVeilCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowVeilCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowVeilCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        await TrishaCritSystem.ClearShadowStacks(player);
        await PowerCmd.Apply<IntangiblePower>(player.Creature, 1m, player.Creature, null);
        if (base.IsUpgraded)
            await CardPileCmd.Draw(choiceContext, 1m, player, false);
    }

    protected override void OnUpgrade()
    {
        // Upgrade adds draw 1 card (handled in OnPlay via IsUpgraded check)
        EnergyCost.UpgradeBy(-1); // 1 → 0
    }
}
