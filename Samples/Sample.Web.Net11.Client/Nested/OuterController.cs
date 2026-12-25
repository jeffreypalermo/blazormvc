using Palermo.BlazorMvc;

namespace Sample.Web.Net11.Client.Nested
{
    /// <summary>Level 1. Composes the Middle controller and listens for pings raised
    /// by the Inner controller two levels down.</summary>
    public class OuterController : ControllerComponentBase<OuterView>, IListener<NestedPingEvent>
    {
        protected override void OnViewInitialized()
        {
            View.MiddlePanel = FragmentBuilder.GetRenderFragment<MiddleController>();
        }

        public void Handle(NestedPingEvent theEvent)
        {
            View.LastPing = theEvent.Message;
            StateHasChanged();
        }
    }
}
