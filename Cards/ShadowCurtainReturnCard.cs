using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TrishaV2.CardPools;
using TrishaV2.Relics;

namespace TrishaV2.Cards;

[Pool(typeof(TrishaCardPool))]
public class ShadowCurtainReturnCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Uncommon,
    target: TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(3m, ValueProp.Move), new DynamicVar("EnergyBonus", 2m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "ShadowCurtainReturnCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "ShadowCurtainReturnCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "ShadowCurtainReturnCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        await CreatureCmd.GainBlock(player.Creature, base.DynamicVars.Block.BaseValue, ValueProp.Move, null);

        // If a free card was played this turn via ShadowClone, gain energy
        var shadowClone = player.GetRelic<ShadowCloneRelic>();
        if (shadowClone != null)
        {
            int energyBonus = (int)base.DynamicVars["EnergyBonus"].BaseValue;
            shadowClone.ShadowCurtainPending = true;
            shadowClone.ShadowCurtainEnergyBonus = energyBonus;
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(2m);          // 3 → 5
        base.DynamicVars["EnergyBonus"].UpgradeValueBy(1m); // 2 → 3
    }
}
