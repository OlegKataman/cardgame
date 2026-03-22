using CardGame.Effects;
using UnityEngine;

namespace CardGame
{
    [CreateAssetMenu(menuName = "Card Game/Card")]
    public sealed class CardData : ScriptableObject
    {
        public string id;
        public string cardName;
        public CardType type;
        public CardTarget target;
        [TextArea] public string description;
        public CardEffectBase effect;
    }
    
    public enum CardType
    {
        Attack,
        Defense,
        Heal,
        Buff,
        Debuff,
        Utility
    }

    public enum CardTarget
    {
        Self,   // только себя
        Enemy,  // один враг
        Ally,   // все остальные (не себя)
        All     // абсолютно все, включая себя
    }
}