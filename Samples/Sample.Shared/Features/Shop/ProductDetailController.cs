using Palermo.BlazorMvc;
using Sample.Shared.Events;
using Sample.Shared.Models;

namespace Sample.Shared.Features.Shop
{
    /// <summary>Detail pane (detail). Updates by listening to
    /// <see cref="ProductSelectedEvent"/> broadcast from the catalog.</summary>
    public class ProductDetailController : ControllerComponentBase<ProductDetailView>, IListener<ProductSelectedEvent>
    {
        protected override void OnViewInitialized() => View.Message = "Select a product to see details.";

        public void Handle(ProductSelectedEvent theEvent)
        {
            Product p = theEvent.Product;
            View.Selected = p;
            View.Message = null;
            StateHasChanged();
        }
    }
}
