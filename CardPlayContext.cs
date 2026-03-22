using System.Collections.Generic;

namespace CardGame
{
    public sealed class CardPlayContext
    {
        public readonly CardData card;
        public readonly DefenseSystem defenseSystem;
        public readonly Dictionary<uint, PlayerState> players;

        public CardPlayContext(CardData card, DefenseSystem defenseSystem, Dictionary<uint, PlayerState> players)
        {
            this.card = card;
            this.defenseSystem = defenseSystem;
            this.players = players;
        }
    }
}