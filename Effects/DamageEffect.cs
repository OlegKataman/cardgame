using UnityEngine;

namespace CardGame.Effects
{
    [CreateAssetMenu(menuName = "Card Game/Effects/Damage")]
    public sealed class DamageEffect : CardEffectBase
    {
        public int damage = 6;
        public override CardPlayResult Execute(uint casterId, uint targetId, CardPlayContext context)
        {
            Debug.Log($"[SERVER] {casterId} deals {damage} damage → {targetId}");
            // Здесь будет реальный урон по HP
            return CardPlayResult.Success($"{context.card.cardName} hits {targetId} for {damage}!");
        }
    }
}