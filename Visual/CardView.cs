using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CardGame.Visual
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class CardView : MonoBehaviour, 
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Animation Settings")]
        [SerializeField] private float hoverScale = 1.3f;
        [SerializeField] private float hoverDuration = 0.3f;
        [SerializeField] private Ease hoverEase = Ease.OutBack;
    
        [Header("Visual Components")]
        [SerializeField] private Image cardImage;
        [SerializeField] private TMP_Text cardName;
        [SerializeField] private CanvasGroup canvasGroup;
    
        private RectTransform rectTransform;
        private CardController controller;
        private int originalSiblingIndex;
        
        private Vector2 targetPosition;
        private Quaternion targetRotation;
        private Vector3 targetScale = Vector3.one;
        
        private Vector3 originalScale = Vector3.one;
        private Quaternion originalRotation = Quaternion.identity;
        
        private Tween scaleTween;
        private Tween rotationTween;
        private Tween positionTween;
    
        public string InstanceId { get; set; }
        public RectTransform RectTransform => rectTransform;
        public bool IsHovered { get; private set; }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            cardImage = GetComponent<Image>();

            originalSiblingIndex = rectTransform.GetSiblingIndex();
        }

        public void Initialize(CardController cardController)
        {
            controller = cardController;
            cardName.text = controller.Reference.cardName;
        }
        
        public void SetTargetPosition(Vector2 position, float duration = 0.5f)
        {
            targetPosition = position;
        
            positionTween?.Kill();
            positionTween = rectTransform.DOAnchorPos(position, duration)
                .SetEase(Ease.OutQuad);
        }
        
        public void SetTargetRotation(Quaternion rotation, float duration = 0.5f)
        {
            targetRotation = rotation;
            originalRotation = rotation;
        
            rotationTween?.Kill();
            rotationTween = rectTransform.DORotateQuaternion(rotation, duration)
                .SetEase(Ease.OutQuad);
        }
        
        public void SetTargetScale(Vector3 scale, float duration = 0.5f)
        {
            targetScale = scale;
            originalScale = scale;
        
            scaleTween?.Kill();
            scaleTween = rectTransform.DOScale(scale, duration)
                .SetEase(Ease.OutQuad);
        }
        
        void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
        {
            if (!enabled) return;
        
            IsHovered = true;
            controller?.OnCardHoverEnter(this);
            PlayHoverAnimation();
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
        {
            if (!enabled) return;
        
            IsHovered = false;
            controller?.OnCardHoverExit(this);
            PlayUnhoverAnimation();
        }
        
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            
            enabled = false;
            controller?.OnCardClicked(this);
        }
        
        private void PlayHoverAnimation()
        {
            rectTransform.SetAsLastSibling();
            
            scaleTween?.Kill();
            scaleTween = rectTransform.DOScale(originalScale * hoverScale, hoverDuration)
                .SetEase(hoverEase);
            
            rotationTween?.Kill();
            rotationTween = rectTransform.DORotateQuaternion(Quaternion.identity, hoverDuration)
                .SetEase(hoverEase);
        }
        
        private void PlayUnhoverAnimation()
        {
            rectTransform.SetSiblingIndex(originalSiblingIndex);
            
            scaleTween?.Kill();
            scaleTween = rectTransform.DOScale(originalScale, hoverDuration)
                .SetEase(Ease.OutQuad);
            
            rotationTween?.Kill();
            rotationTween = rectTransform.DORotateQuaternion(originalRotation, hoverDuration)
                .SetEase(Ease.OutQuad);
        }
        
        public void PlayDrawAnimation(float delay = 0f)
        {
            rectTransform.localScale = Vector3.zero;
            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
            
            var drawSequence = DOTween.Sequence();
            drawSequence.SetDelay(delay);
            drawSequence.Append(rectTransform.DOScale(targetScale, 0.3f).SetEase(Ease.OutBack));
            drawSequence.Join(canvasGroup.DOFade(1f, 0.3f));
            drawSequence.SetAutoKill(true);
        }
        
        public void PlayDiscardAnimation(System.Action onComplete = null)
        {
            var discardSequence = DOTween.Sequence();
            discardSequence.Append(rectTransform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack));
            discardSequence.Join(canvasGroup.DOFade(0f, 0.3f));
            discardSequence.SetAutoKill(true);
        
            discardSequence.OnComplete(() => onComplete?.Invoke());
        }
        
        public void PlayCardAnimation(System.Action onComplete = null)
        {
            rectTransform.SetAsLastSibling();

            var sequence = DOTween.Sequence();
            
            sequence.Append(rectTransform.DOScale(Vector3.one * 1.6f, 0.25f).SetEase(Ease.OutBack));
            sequence.Join(rectTransform.DORotateQuaternion(Quaternion.identity, 0.25f));
            
            var targetWorldPos = new Vector3(Screen.width * 0.5f, Screen.height * 0.75f, 10f);
            var targetScreenPos = Camera.main.ScreenToWorldPoint(targetWorldPos);
    
            sequence.Append(rectTransform.DOMove(targetScreenPos, 0.6f).SetEase(Ease.InOutQuad));
            sequence.Join(rectTransform.DOScale(Vector3.one * 2.2f, 0.6f));
            sequence.Join(canvasGroup.DOFade(0f, 0.5f).SetDelay(0.3f));
            sequence.SetAutoKill(true);

            sequence.OnComplete(() =>
            {
                onComplete?.Invoke();
            });
        }
        
        public void SetColor(Color color)
        {
            if (cardImage != null)
                cardImage.color = color;
        }
        
        public void KillAllTweens()
        {
            scaleTween?.Kill();
            rotationTween?.Kill();
            positionTween?.Kill();

            DOTween.Kill(rectTransform);
            DOTween.Kill(this);
        }

        private void OnDisable()
        {
            KillAllTweens();
        }
    }
}