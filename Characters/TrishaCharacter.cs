using System.Collections.Generic;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using TrishaV2.CardPools;
using TrishaV2.Cards;
using TrishaV2.Relics;

namespace TrishaV2.Characters;

public sealed class TrishaCharacter : PlaceholderCharacterModel
{
    public override string PlaceholderID => "ironclad";

    public override Color NameColor => new Color("1A1A3E");
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 66;

    public override CardPoolModel CardPool   => ModelDb.CardPool<TrishaCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<TrishaRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<TrishaPotionPool>();

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<TrishaStrikeCard>(),
        ModelDb.Card<TrishaStrikeCard>(),
        ModelDb.Card<TrishaStrikeCard>(),
        ModelDb.Card<TrishaStrikeCard>(),
        ModelDb.Card<TrishaStrikeCard>(),
        ModelDb.Card<TrishaDefendCard>(),
        ModelDb.Card<TrishaDefendCard>(),
        ModelDb.Card<TrishaDefendCard>(),
        ModelDb.Card<TrishaDefendCard>(),
        ModelDb.Card<TrishaDefendCard>(),
        ModelDb.Card<ShadowSlashCard>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
        [ModelDb.Relic<ShadowCloneRelic>()];
}
