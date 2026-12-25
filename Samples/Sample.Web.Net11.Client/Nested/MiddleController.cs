using Palermo.BlazorMvc;

namespace Sample.Web.Net11.Client.Nested
{
    /// <summary>Level 2. Composes the Inner controller and also listens for pings.</summary>
    public class MiddleController : ControllerComponentBase<MiddleView>, IListener<NestedPingEvent>
    {
        protected override void OnViewInitialized()
        {
            View.InnerPanel = FragmentBuilder.GetRenderFragment<InnerController>();
        }

        public void Handle(NestedPingEvent theEvent)
        {
            View.LastPing = theEvent.Message;
            StateHasChanged();
        }
    }
}
