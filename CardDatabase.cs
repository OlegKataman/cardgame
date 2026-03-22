using UnityEngine;

namespace CardGame
{
    [CreateAssetMenu(menuName = "Card Game/CardDatabase")]
    public sealed class CardDatabase : ScriptableObject
    {
        public static CardDatabase Instance { get; private set; }
        [SerializeField] private CardData[] cards;

        public CardData Get(string id) => System.Array.Find(cards, c => c.id == id);

        [RuntimeInitializeOnLoadMethod]
        private static void Init()
        {
            Instance = Resources.Load<CardDatabase>("CardDatabase");
            Debug.Log(Instance);
        }
    }
}