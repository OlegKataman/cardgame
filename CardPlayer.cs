using System;
using System.Collections.Generic;
using System.Linq;
using CardGame.Visual;
using Mirror;
using UnityEngine;

namespace CardGame
{
    public sealed class CardPlayer : NetworkBehaviour
    {
        private readonly SyncList<CardInstance> _hand = new();
        private readonly SyncList<ActiveDefense> _defenses = new();
        
        public event Action<SyncList<CardInstance>.Operation, int, CardInstance, CardInstance> HandChanged;
        public event Action<SyncList<ActiveDefense>.Operation, int, ActiveDefense, ActiveDefense> DefensesChanged;

        public IReadOnlyList<CardInstance> Hand => _hand;
        
        private bool _dirty = false;

        public override void OnStartServer()
        {
            base.OnStartServer();
            CardGameNetwork.Instance.RegisterPlayer(this);
        }
        
        public override void OnStopServer()
        {
            CardGameNetwork.Instance.UnregisterPlayer(netId);
            base.OnStopServer();
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            LocalPlayerEvents.OnLocalPlayerSpawned?.Invoke(netIdentity);
        }

        private void Awake()
        {
            _hand.Callback += OnHandChanged;
            _defenses.Callback += OnDefensesChanged;
        }

        private void OnDisable()
        {
            _hand.Callback -= OnHandChanged;
            _defenses.Callback -= OnDefensesChanged;
        }

        private void OnHandChanged(SyncList<CardInstance>.Operation op, int index, CardInstance oldItem,
            CardInstance newItem)
        {
            HandChanged?.Invoke(op, index, oldItem, newItem);
            _dirty = true;
        }

        private void OnDefensesChanged(SyncList<ActiveDefense>.Operation op, int index, ActiveDefense oldItem,
            ActiveDefense newItem)
        {
            DefensesChanged?.Invoke(op, index, oldItem, newItem);
            _dirty = true;
        }
        
        [Server]
        public void SyncWithServerState()
        {
            var state = CardGameServer.Instance.GetState(netId);
            if (state == null) return;
            
            var serverHand = state.Hand.ToList();
            
            for (var i = _hand.Count - 1; i >= 0; i--)
            {
                if (serverHand.All(s => s.instanceId != _hand[i].instanceId))
                    _hand.RemoveAt(i);
            }
            
            foreach (var serverCard in serverHand.Where(serverCard => 
                         _hand.All(c => c.instanceId != serverCard.instanceId)))
            {
                _hand.Add(serverCard);
            }
        }

        [Command]
        private void CmdDraw(string cardId) => 
            CardGameNetwork.Instance.DrawCard(netId, cardId);

        [Command]
        public void CmdPlayCard(string instanceId, uint targetId) => 
            CardGameNetwork.Instance.PlayCard(netId, instanceId, targetId);
        
        private void LateUpdate()
        {
            if (!_dirty) return;
            Debug.Log($"[Client {netId}] Hand: {_hand.Count} Defenses: {_defenses.Count}");
            _dirty = false;
        }

        private void Update()
        {
            if (!isLocalPlayer) return;
            
            if (Input.GetKeyDown(KeyCode.F)) CmdDraw("fireball");
            if (Input.GetKeyDown(KeyCode.S)) CmdDraw("shield");
            if (Input.GetKeyDown(KeyCode.R)) CmdDraw("shieldredirect");
            if (Input.GetKeyDown(KeyCode.M)) CmdDraw("fireballall");
            if (Input.GetKeyDown(KeyCode.N)) CmdDraw("fireballlly");
        }
    }
}