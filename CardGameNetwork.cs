using System.Linq;
using Mirror;
using UnityEngine;

namespace CardGame
{
    public sealed class CardGameNetwork : NetworkBehaviour
    {
        public static CardGameNetwork Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        [Server]
        public void RegisterPlayer(CardPlayer player)
            => CardGameServer.Instance.Register(player.netId);

        [Server]
        public void UnregisterPlayer(uint netId)
            => CardGameServer.Instance.Unregister(netId);

        // Вызывается из CmdDraw и CmdPlayCard
        [Server]
        public void DrawCard(uint playerId, string cardId)
            => CardGameServer.Instance.DrawCard(playerId, cardId);

        [Server]
        public void PlayCard(uint playerId, string instanceId, uint targetId)
        {
            var card = CardGameServer.Instance.GetCardInstance(playerId, instanceId);
            var result = CardGameServer.Instance.PlayCard(playerId, instanceId, targetId);
            
            RpcCardPlayed(playerId, card.cardId, targetId, result);
            
            var conn = NetworkServer.connections.Values
                .FirstOrDefault(c => c.identity?.netId == playerId);
            if (conn != null)
                TargetResult(conn, result);
        }
        
        [Server]
        public void SyncPlayer(uint playerId)
        {
            foreach (var player in FindObjectsOfType<CardPlayer>())
            {
                if (player.netId == playerId)
                {
                    player.SyncWithServerState();
                    return;
                }
            }
        }

        [TargetRpc]
        private void TargetResult(NetworkConnection conn, CardPlayResult r)
            => Debug.Log($"[YOU] {r.Message}");
        
        [ClientRpc]
        private void RpcCardPlayed(uint playerId, string cardId, uint targetId, CardPlayResult result)
        {
            var cardData = CardDatabase.Instance.Get(cardId);
            string cardName = cardData?.cardName ?? "unknown";

            Debug.Log($"[GAME] {playerId} played → {result.Message}");
        }
    }
}