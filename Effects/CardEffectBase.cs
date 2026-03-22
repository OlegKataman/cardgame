using UnityEngine;

namespace CardGame.Effects
{
    public abstract class CardEffectBase : ScriptableObject
    {
        public abstract CardPlayResult Execute(uint casterId, uint targetId, CardPlayContext context);
    }
}