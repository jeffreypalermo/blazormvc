using System;
using Palermo.BlazorMvc;

namespace Sample.Web.Net11.Client.Nested
{
    /// <summary>Level 3 (innermost). Owns interactive state and broadcasts a
    /// NestedPingEvent that outer/middle controllers react to.</summary>
    public class InnerController : ControllerComponentBase<InnerView>
    {
        private int _count;

        protected override void OnViewInitialized()
        {
            View.OnPing = Ping;
            View.Model = _count;
        }

        private void Ping()
        {
            _count++;
            View.Model = _count;
            StateHasChanged();
            Bus.Notify(new NestedPingEvent($"ping #{_count} from Inner"));
        }
    }
}
