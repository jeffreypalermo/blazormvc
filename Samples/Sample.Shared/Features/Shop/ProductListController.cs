using System;
using System.Collections.Generic;
using System.Linq;
using Palermo.BlazorMvc;
using Sample.Shared.Events;
using Sample.Shared.Models;

namespace Sample.Shared.Features.Shop
{
    /// <summary>Product catalog (master). Adds to cart and selects products by
    /// broadcasting events — it knows nothing about the cart badge or detail pane.</summary>
    public class ProductListController : ControllerComponentBase<ProductListView>
    {
        private readonly Product[] _products =
        {
            new Product(1, "Mechanical Keyboard", 89.00m, "Peripherals"),
            new Product(2, "27-inch Monitor", 249.00m, "Displays"),
            new Product(3, "USB-C Hub", 39.00m, "Peripherals"),
            new Product(4, "Noise-Cancelling Headset", 199.00m, "Audio"),
            new Product(5, "Desk Lamp", 45.00m, "Office"),
        };

        protected override void OnViewInitialized()
        {
            View.Products = _products;
            View.OnAddToCart = AddToCart;
            View.OnSelect = Select;
        }

        private void AddToCart(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null) return;
            Bus.Notify(new CartItemAddedEvent(product, 1));
            Bus.Notify(new ToastNotificationEvent($"Added {product.Name} to cart", "success"));
        }

        private void Select(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is not null) Bus.Notify(new ProductSelectedEvent(product));
        }
    }
}
