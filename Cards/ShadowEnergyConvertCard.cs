using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TrishaV2.CardPools;
using TrishaV2.Systems;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowEnergyConvertCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Uncommon,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Stacks", 2m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowEnergyConvertCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowEnergyConvertCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowEnergyConvertCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int stacks = (int)base.DynamicVars["Stacks"].BaseValue;

        var selected = await CardSelectCmd.FromHand(
            choiceContext, player,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1),
            null, this);

        foreach (var card in selected)
        {
            await CardPileCmd.Add(card, PileType.Discard, CardPilePosition.Top, this, false);
            await TrishaCritSystem.AddShadowStacks(player, stacks, choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Stacks"].UpgradeValueBy(1m); // 2 → 3
    }
}
