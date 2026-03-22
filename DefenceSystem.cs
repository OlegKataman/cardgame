using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardGame
{
    public enum DefenseType { Block, Redirect }

    [Serializable]
    public readonly struct ActiveDefense
    {
        public readonly DefenseType Type;
        public readonly uint? RedirectTargetId;
        public readonly string CardId;

        public ActiveDefense(DefenseType type, uint? redirectTargetId = null, string cardId = null)
        {
            Type = type;
            RedirectTargetId = redirectTargetId;
            CardId = cardId ?? "";
        }
    }

    public sealed class DefenseSystem
    {
        private readonly Dictionary<uint, PlayerState> _players;
        public DefenseSystem(Dictionary<uint, PlayerState> players) => _players = players;

        public uint? Resolve(uint attackerId, uint initialTarget, int depth = 0)
        {
            if (depth > 10)
            {
                Debug.LogWarning("[Defense] Redirect loop detected!");
                return null;
            }

            var current = initialTarget;

            while (true)
            {
                if (!_players.TryGetValue(current, out var state) || 
                    state.ActiveDefenses.Count == 0)
                    return current;

                var defense = state.ActiveDefenses[^1];
                state.ActiveDefenses.RemoveAt(state.ActiveDefenses.Count - 1);

                if (defense.Type == DefenseType.Block)
                    return null;

                if (defense.Type == DefenseType.Redirect && defense.RedirectTargetId.HasValue)
                {
                    current = defense.RedirectTargetId.Value;
                    continue;
                }

                return current;
            }
        }
    }
}