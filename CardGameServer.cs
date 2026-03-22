using System.Collections.Generic;
using System.Linq;

namespace CardGame
{
    public sealed class CardGameServer
    {
        public static CardGameServer Instance { get; } = new();
        private readonly Dictionary<uint, PlayerState> _players = new();
        private readonly DefenseSystem _defenseSystem;

        private CardGameServer()
        {
            _defenseSystem = new DefenseSystem(_players);
        }

        public void Register(uint playerId)
        {
            _players[playerId] = new PlayerState();
            GiveStartingHand(playerId);
        }

        public void Unregister(uint playerId)
        {
            _players.Remove(playerId);
        }

        private void GiveStartingHand(uint playerId)
        {
            var hand = _players[playerId].Hand;
            hand.Add(CreateInstance("fireball", playerId));
            hand.Add(CreateInstance("shield", playerId));
            hand.Add(CreateInstance("shieldredirect", playerId));
            hand.Add(CreateInstance("fireballall", playerId));
            hand.Add(CreateInstance("fireballally", playerId));
            
            CardGameNetwork.Instance.SyncPlayer(playerId);
        }

        public CardPlayResult DrawCard(uint playerId, string cardId)
        {
            if (!_players.TryGetValue(playerId, out var state)) 
                return CardPlayResult.Fail("No player");
            
            state.Hand.Add(CreateInstance(cardId, playerId));
            
            CardGameNetwork.Instance.SyncPlayer(playerId);
            
            return CardPlayResult.Success("Card drawn");
        }

        public CardPlayResult PlayCard(uint playerId, string instanceId, uint requestedTargetId)
        {
            if (!_players.TryGetValue(playerId, out var state))
                return CardPlayResult.Fail("Player not found");

            if (state.Hand.All(c => c.instanceId != instanceId))
                return CardPlayResult.Fail("Card not in hand");

            var instance = state.Hand.First(c => c.instanceId == instanceId);

            var cardData = CardDatabase.Instance.Get(instance.cardId);
            if (cardData == null) return CardPlayResult.Fail("Unknown card");

            state.Hand.Remove(instance);

            var context = new CardPlayContext(cardData, _defenseSystem, _players);
            var targets = GetTargets(playerId, requestedTargetId, cardData.target);

            var results = new List<CardPlayResult>();
            var hitCount = 0;

            foreach (var initialTarget in targets)
            {
                uint? finalTarget = initialTarget;
                
                if (cardData.type == CardType.Attack)
                    finalTarget = _defenseSystem.Resolve(playerId, initialTarget);
                
                if (finalTarget.HasValue)
                {
                    var result = cardData.effect.Execute(playerId, finalTarget.Value, context);
                    results.Add(result);
                    hitCount++;
                    
                    if (finalTarget.Value != initialTarget)
                    {
                        results.Add(CardPlayResult.Success($"Redirected → {finalTarget.Value}"));
                    }
                }
                else
                {
                    results.Add(CardPlayResult.Blocked(initialTarget));
                }
            }
            
            CardGameNetwork.Instance.SyncPlayer(playerId);
            
            var msg = cardData.target switch
            {
                CardTarget.Self => $"{cardData.cardName} → self",
                CardTarget.Enemy => $"{cardData.cardName} → {requestedTargetId} (hits: {hitCount})",
                CardTarget.Ally => $"{cardData.cardName} hits {hitCount}/{targets.Count()} allies",
                CardTarget.All => $"{cardData.cardName} hits {hitCount}/{targets.Count()} everyone",
                _ => $"{cardData.cardName} played"
            };
            
            var detailedResults = string.Join(" | ", results.Select(r => r.Message));

            return CardPlayResult.Success($"{msg} → {detailedResults}");
        }

        private IEnumerable<uint> GetTargets(uint casterId, uint requestedTarget, CardTarget type)
        {
            var all = _players.Keys.ToList();
            return type switch
            {
                CardTarget.Self => new[] { casterId },
                CardTarget.Enemy => new[] { requestedTarget },
                CardTarget.Ally => all.Where(id => id != casterId),
                CardTarget.All => all,
                _ => Enumerable.Empty<uint>()
            };
        }
        
        public PlayerState GetState(uint playerId) => _players.GetValueOrDefault(playerId);

        public CardInstance GetCardInstance(uint playerId, string instanceId)
        {
            var state = GetState(playerId);
            var instance = state.Hand.FirstOrDefault(c => c.instanceId == instanceId);
            return instance;
        }

        private static CardInstance CreateInstance(string cardId, uint ownerId) 
            => new CardInstance(cardId, ownerId);
    }
}