using System;
using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;
using Sample.Shared.Events;
using Sample.Shared.Features.Shop;

namespace Sample.Shared.Pages
{
    /// <summary>The home page (/). Demonstrates master/detail via events and a
    /// button that raises toast notifications on the bus.</summary>
    [Route("/")]
    public class ShowcaseController : ControllerComponentBase<ShowcaseView>
    {
        protected override void OnViewInitialized()
        {
            View.ProductList = FragmentBuilder.GetRenderFragment<ProductListController>();
            View.ProductDetail = FragmentBuilder.GetRenderFragment<ProductDetailController>();
            View.OnNotify = Notify;
        }

        private void Notify() =>
            Bus.Notify(new ToastNotificationEvent("Hello from the UI bus!", "info"));
    }
}
