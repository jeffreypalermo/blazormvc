using Palermo.BlazorMvc;
using Sample.Shared.Events;

namespace Sample.Shared.Features.Shop
{
    /// <summary>Lives in the layout header. Counts cart items purely by listening
    /// to <see cref="CartItemAddedEvent"/> — fully decoupled from the catalog.</summary>
    public class CartBadgeController : ControllerComponentBase<CartBadgeView>, IListener<CartItemAddedEvent>
    {
        private int _count;

        protected override void OnViewInitialized() => View.Count = _count;

        public void Handle(CartItemAddedEvent theEvent)
        {
            _count += theEvent.Quantity;
            View.Count = _count;
            StateHasChanged();
        }
    }
}
