using System;
using Mirror;
using UnityEngine;

namespace CardGame.Visual
{
    public sealed class Entry : MonoBehaviour
    {
        private void Awake() 
            => LocalPlayerEvents.OnLocalPlayerSpawned += OnLocalPlayerAppeared;
        
        private void OnDisable() 
            => LocalPlayerEvents.OnLocalPlayerSpawned -= OnLocalPlayerAppeared;

        private void OnLocalPlayerAppeared(NetworkIdentity networkIdentity)
        {
            var canvas = GameObject.Find("Canvas");
            var prefab = Resources.Load<GameObject>("UIFragment");
            var instance = Instantiate(prefab, canvas.transform);
        }
    }
    
    public static class LocalPlayerEvents
    {
        public static Action<NetworkIdentity> OnLocalPlayerSpawned;
    }
}