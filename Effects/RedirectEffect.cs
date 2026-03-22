using UnityEngine;

namespace CardGame.Effects
{
    [CreateAssetMenu(menuName = "Card Game/Effects/Redirect")]
    public sealed class RedirectEffect : CardEffectBase
    {
        [Header("Кто получит следующую атаку вместо цели")]
        public uint redirectToPlayerId = 0;

        public override CardPlayResult Execute(uint casterId, uint targetId, CardPlayContext context)
        {
            var defense = new ActiveDefense(
                type: DefenseType.Redirect,
                redirectTargetId: redirectToPlayerId,
                cardId: context.card.id
            );
            
            context.players[casterId].ActiveDefenses.Add(defense);
            CardGameNetwork.Instance?.SyncPlayer(casterId);

            return CardPlayResult.Success($"Next attack → Player {redirectToPlayerId}");
        }
    }
}