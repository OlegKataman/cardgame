using System;
using System.Collections.Generic;

namespace CardGame
{
    [Serializable]
    public sealed class PlayerState
    {
        public readonly List<CardInstance> Hand = new();
        public readonly List<ActiveDefense> ActiveDefenses = new(); // если захочешь видеть на клиенте
    }

    public readonly struct CardInstance
    {
        public readonly string cardId;
        public readonly string instanceId;
        public readonly uint ownerId;

        public CardInstance(string cardId, uint ownerId)
        {
            instanceId = Guid.NewGuid().ToString("N")[..8];
            
            this.cardId = cardId;
            this.ownerId = ownerId;
        }
    }
}