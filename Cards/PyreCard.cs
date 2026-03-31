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
public class PyreCard() : BaseLib.Abstracts.CustomCardModel(
    baseCost: 2,
    type: CardType.Skill,
    rarity: CardRarity.Rare,
    target: TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("StatusAmount", 2m), new DynamicVar("CritRate", 15m)];

    public override string PortraitPath       => Path.Join("TrishaV2", "images", "card_portraits", "PyreCard.png");
    public override string CustomPortraitPath => Path.Join("TrishaV2", "images", "card_portraits", "big", "PyreCard.png");
    public override string BetaPortraitPath   => Path.Join("TrishaV2", "images", "card_portraits", "PyreCard.png");

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        int statusAmount = (int)base.DynamicVars["StatusAmount"].BaseValue;
        foreach (var enemy in base.CombatState!.HittableEnemies)
        {
            await PowerCmd.Apply<VulnerablePower>(enemy, statusAmount, player.Creature, null);
            await PowerCmd.Apply<WeakPower>(enemy, statusAmount, player.Creature, null);
        }
        int critRate = (int)base.DynamicVars["CritRate"].BaseValue;
        await TrishaCritSystem.AddCritRate(player, choiceContext, critRate);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["StatusAmount"].UpgradeValueBy(1m); // 2 → 3
        base.DynamicVars["CritRate"].UpgradeValueBy(5m);    // 15 → 20
    }
}
