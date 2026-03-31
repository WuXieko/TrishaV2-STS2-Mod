using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace TrishaV2.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class EndlessScabbardRelic : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override bool ShouldReceiveCombatHooks => false;
    public override bool IsAllowed(IRunState runState) => true;

    public override string PackedIconPath           => "TrishaV2/images/relics/EndlessScabbardRelic.png";
    protected override string PackedIconOutlinePath => "TrishaV2/images/relics/EndlessScabbardRelic_outline.png";
    protected override string BigIconPath           => "TrishaV2/images/relics/big/EndlessScabbardRelic.png";
}
