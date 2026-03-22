using System.Collections.Generic;
using System.Linq;
using Mirror;
using UnityEngine;

namespace CardGame.Visual
{
    public sealed class UIFragment : MonoBehaviour
    {
        [SerializeField] 
        private Transform _root;
        [SerializeField] 
        private HandLayout _handLayout;

        private readonly Dictionary<string, CardController> _instanceToController = new();

        private void Awake()
        {
            var owner = FindObjectsOfType<CardPlayer>().FirstOrDefault(p => p.isLocalPlayer == true);
            owner.HandChanged += OnHandChanged;
            owner.DefensesChanged += OnDefensesChanged;
            
            foreach (var card in owner.Hand)
                CreateVisualCard(card);

            HandUpdate();
        }

        private void OnDisable()
        {
            var owner = FindObjectsOfType<CardPlayer>().FirstOrDefault(p => p.isLocalPlayer == true);
            owner.HandChanged -= OnHandChanged;
            owner.DefensesChanged -= OnDefensesChanged;
        }

        private void OnHandChanged(SyncList<CardInstance>.Operation op, int index, CardInstance oldItem, CardInstance newItem)
        {
            switch (op)
            {
                case SyncList<CardInstance>.Operation.OP_ADD:
                    CreateVisualCard(newItem);
                    break;
                case SyncList<CardInstance>.Operation.OP_REMOVEAT:
                    RemoveVisualCard(oldItem);
                    break;
                case SyncList<CardInstance>.Operation.OP_CLEAR:
                    ClearVisualCards();
                    break;
            }

            Debug.Log("Hand Changed");
            HandUpdate();
        }

        private void OnDefensesChanged(SyncList<ActiveDefense>.Operation op, int index, ActiveDefense oldItem,
            ActiveDefense newItem){}

        private void HandUpdate()
        {
            var list = _instanceToController.Values.ToList();
            _handLayout.UpdateCardLayout(list);
        }
        
        private void CreateVisualCard(CardInstance instance)
        {
            var prefab = Resources.Load<GameObject>("CardView");
            var go = Instantiate(prefab, _root.transform);
            var view = go.GetComponent<CardView>();
            
            var reference = CardDatabase.Instance.Get(instance.cardId);
            var controller = new CardController(view, reference, this);

            view.InstanceId = instance.instanceId;
            _instanceToController[instance.instanceId] = controller;
            
            var delay = 0.1f * (_instanceToController.Count - 1);
            view.PlayDrawAnimation(delay);
        }
        
        private void RemoveVisualCard(CardInstance instance)
        {
            if (!_instanceToController.TryGetValue(instance.instanceId, out var controller)) return;
            
            var view = controller.View;
            view.PlayDiscardAnimation(() =>
            {
                _instanceToController.Remove(instance.instanceId);
            });
        }

        private void ClearVisualCards()
        {
            foreach (var (_, controller) in _instanceToController)
            {
                controller.View.KillAllTweens();
                
                if (controller.View != null)
                    Destroy(controller.View.gameObject);
            }
            
            _instanceToController.Clear();
        }
        
        public void OnCardHovered(CardController controller) { }
        public void OnCardUnhovered(CardController controller) { }
        public void OnCardClicked(CardController controller)
        {
            Debug.Log("Card clicked");
            
            var view = controller.View;
            var instanceId = view.InstanceId;
            var cardData = controller.Reference;
            uint targetId = 0;

            if (cardData.target == CardTarget.Enemy)
            {
                var enemy = FindObjectsOfType<CardPlayer>().FirstOrDefault(p => p.isLocalPlayer == false);
                if (enemy) targetId = enemy.netId;
            }
            
            controller.View.KillAllTweens();
            _instanceToController.Remove(instanceId);

            view.PlayCardAnimation(() =>
            {
                var player = FindObjectsOfType<CardPlayer>().FirstOrDefault(p => p.isLocalPlayer == true);
                player.CmdPlayCard(instanceId, targetId);
                
                Destroy(view.gameObject);
            });
        }
    }
}