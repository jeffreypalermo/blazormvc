using Palermo.BlazorMvc;
using Sample.Shared.Events;

namespace Sample.Shared.Features.Theme
{
    /// <summary>Toggles light/dark and broadcasts <see cref="ThemeChangedEvent"/>;
    /// the layout and any widget can react.</summary>
    public class ThemeToggleController : ControllerComponentBase<ThemeToggleView>
    {
        private bool _isDark;

        protected override void OnViewInitialized()
        {
            View.IsDark = _isDark;
            View.OnToggle = Toggle;
        }

        private void Toggle()
        {
            _isDark = !_isDark;
            View.IsDark = _isDark;
            StateHasChanged();
            Bus.Notify(new ThemeChangedEvent(_isDark));
        }
    }
}
