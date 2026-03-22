using System.Collections.Generic;
using UnityEngine;

namespace CardGame.Visual
{
    [CreateAssetMenu(menuName = "Card Game/HandLayout")]
    public sealed class HandLayout : ScriptableObject
    {
        [Header("Fan Layout Settings")]
        [SerializeField] private float fanAngle = 15f;
        [SerializeField] private float cardSpacing = 150f;
        [SerializeField] private float verticalCurve = 50f;
        [SerializeField] private float fanRadius = 800f;
    
        [Header("Animation Settings")]
        [SerializeField] private float layoutAnimationDuration = 0.5f;
        
        public void UpdateCardLayout(List<CardController> list)
        {
            var cardCount = list.Count;
            if (cardCount == 0) return;

            var centerPoint = Vector2.zero;
        
            for (var i = 0; i < cardCount; i++)
            {
                var view = list[i].View;
                
                var normalizedIndex = (cardCount == 1) ? 0.5f : (float)i / (cardCount - 1);
                var t = normalizedIndex - 0.5f;
            
                var angle = t * fanAngle;
                var xPos = t * cardSpacing * cardCount * 0.5f;
                var yPos = -Mathf.Abs(t) * verticalCurve;
            
                var radians = angle * Mathf.Deg2Rad;
                var arcOffset = new Vector2(
                    Mathf.Sin(radians) * (fanRadius - Mathf.Abs(xPos)),
                    -fanRadius + Mathf.Cos(radians) * fanRadius
                );
            
                var targetPos = centerPoint + new Vector2(xPos, yPos + arcOffset.y * 0.1f);
                var targetRot = Quaternion.Euler(0, 0, -angle);

                var duration = layoutAnimationDuration;
                view.SetTargetPosition(targetPos, duration);
                view.SetTargetRotation(targetRot, duration);
                view.SetTargetScale(Vector3.one, duration);
            }
        }
    }
}