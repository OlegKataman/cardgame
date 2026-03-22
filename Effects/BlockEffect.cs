using UnityEngine;

namespace CardGame.Effects
{
    [CreateAssetMenu(menuName = "Card Game/Effects/Block")]
    public sealed class BlockEffect : CardEffectBase
    {
        public override CardPlayResult Execute(uint casterId, uint targetId, CardPlayContext context)
        {
            var defense = new ActiveDefense(DefenseType.Block, cardId: context.card.id);
            context.players[targetId].ActiveDefenses.Add(defense);
            
            CardGameNetwork.Instance?.SyncPlayer(targetId);

            return CardPlayResult.Success("Shield activated!");
        }
    }
}