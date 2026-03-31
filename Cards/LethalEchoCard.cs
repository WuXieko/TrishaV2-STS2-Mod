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
public class LethalEchoCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Power,
    rarity: CardRarity.Rare,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "LethalEchoCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "LethalEchoCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "LethalEchoCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        await PowerCmd.Apply<LethalEchoPower>(player.Creature, 1m, player.Creature, null);
    }

    protected override void OnUpgrade()
    {
        // Upgrade is handled by description — draw triggers twice (not implementable via UpgradeValueBy)
        // Mark as upgraded to show visual distinction only
    }
}
