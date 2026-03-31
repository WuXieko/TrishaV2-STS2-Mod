using BaseLib.Abstracts;
using Godot;

namespace TrishaV2.CardPools;

public class TrishaCardPool : CustomCardPoolModel
{
    public override string Title => "trisha";
    public override bool IsColorless => false;
    public override string CardFrameMaterialPath => "card_frame_blue";
    public override Color ShaderColor => new Color("1A1A3EFF");
    public override Color DeckEntryCardColor => new Color("1A1A3EFF");
}
