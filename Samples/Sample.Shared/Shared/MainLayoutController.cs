using Palermo.BlazorMvc;
using Sample.Shared.Events;
using Sample.Shared.Features.Notifications;
using Sample.Shared.Features.Shop;
using Sample.Shared.Features.Theme;

namespace Sample.Shared.Shared
{
    /// <summary>Application chrome. Composes the theme toggle, cart badge and toast
    /// center into its view, and reacts to <see cref="ThemeChangedEvent"/> broadcasts.</summary>
    public class MainLayoutController : LayoutControllerComponentBase<MainLayoutView>, IListener<ThemeChangedEvent>
    {
        protected override void OnViewInitialized()
        {
            View.ThemeFragment = FragmentBuilder.GetRenderFragment<ThemeToggleController>();
            View.CartFragment = FragmentBuilder.GetRenderFragment<CartBadgeController>();
            View.ToastFragment = FragmentBuilder.GetRenderFragment<ToastCenterController>();
        }

        public void Handle(ThemeChangedEvent theEvent)
        {
            View.IsDark = theEvent.IsDark;
            StateHasChanged();
        }
    }
}
