using System.Collections.Generic;
using Palermo.BlazorMvc;
using Sample.Shared.Events;

namespace Sample.Shared.Features.Notifications
{
    /// <summary>Collects <see cref="ToastNotificationEvent"/>s raised anywhere and
    /// renders them as toasts. Demonstrates a cross-cutting concern via the bus.</summary>
    public class ToastCenterController : ControllerComponentBase<ToastCenterView>, IListener<ToastNotificationEvent>
    {
        private readonly List<ToastNotificationEvent> _toasts = new();

        protected override void OnViewInitialized() => View.Toasts = _toasts.ToArray();

        public void Handle(ToastNotificationEvent theEvent)
        {
            _toasts.Add(theEvent);
            if (_toasts.Count > 5) _toasts.RemoveAt(0);
            View.Toasts = _toasts.ToArray();
            StateHasChanged();
        }
    }
}
