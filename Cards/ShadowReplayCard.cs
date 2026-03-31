using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using TrishaV2.CardPools;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowReplayCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Uncommon,
    target: TargetType.None)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowReplayCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowReplayCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowReplayCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;

        // Use the canonical Glam instance to filter only cards it can enchant
        var glamCanonical = ModelDb.Enchantment<Glam>();

        var selected = await CardSelectCmd.FromHand(
            choiceContext, player,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1),
            c => !ReferenceEquals(c, this) && glamCanonical.CanEnchant(c), this);

        foreach (var card in selected)
            CardCmd.Enchant<Glam>(card, 1m);
    }
}
