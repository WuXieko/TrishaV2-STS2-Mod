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
public class ExtremeKillingIntentCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 2,
    type: CardType.Power,
    rarity: CardRarity.Rare,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("StrengthPerOverflow", 2m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ExtremeKillingIntentCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ExtremeKillingIntentCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ExtremeKillingIntentCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int spo = (int)base.DynamicVars["StrengthPerOverflow"].BaseValue;
        await PowerCmd.Apply<ExtremeKillingIntentPower>(player.Creature, 1m, player.Creature, null);
        var power = player.Creature.GetPower<ExtremeKillingIntentPower>();
        if (power != null)
            power.StrengthPerOverflow = spo;
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["StrengthPerOverflow"].UpgradeValueBy(1m); // 2 → 3
    }
}
