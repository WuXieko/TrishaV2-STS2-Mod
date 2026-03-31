using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using TrishaV2.Systems;

namespace TrishaV2.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class MagicStrawberryRelic : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;
    public override bool ShouldReceiveCombatHooks => true;
    public override bool IsAllowed(IRunState runState) => true;

    public override string PackedIconPath           => "TrishaV2/images/relics/MagicStrawberryRelic.png";
    protected override string PackedIconOutlinePath => "TrishaV2/images/relics/MagicStrawberryRelic_outline.png";
    protected override string BigIconPath           => "TrishaV2/images/relics/big/MagicStrawberryRelic.png";

    public override async Task BeforeCombatStart()
    {
        Flash();
        await TrishaCritSystem.AddCritRate(Owner, new ThrowingPlayerChoiceContext(), 5);
    }
}
