namespace CardGame.Visual
{
    public sealed class CardController
    {
        private readonly CardView _view;
        private readonly UIFragment _uiFragment;
        
        public CardData Reference { get; private set; }
        public CardView View => _view;

        public CardController(CardView cardView, CardData reference, UIFragment uiFragment)
        {
            _view = cardView;
            _uiFragment = uiFragment;
            Reference = reference;
            
            _view.Initialize(this);
        }
        
        public void OnCardHoverEnter(CardView cardView)
        {
            _uiFragment.OnCardHovered(this);
        }
        
        public void OnCardHoverExit(CardView cardView)
        {
            _uiFragment.OnCardUnhovered(this);
        }
        
        public void OnCardClicked(CardView cardView)
        {
            _uiFragment.OnCardClicked(this);
        }
    }
}