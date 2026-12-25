using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;

namespace Sample.Server.Net8.Pages
{
    [Route("/")]
    public class HomeController : ControllerComponentBase<HomeView>, IListener<Heartbeat>
    {
        private int _count;
        protected override void OnViewInitialized()
        {
            View.OnIncrement = () => { _count++; View.Model = _count; StateHasChanged(); };
            View.Model = _count;
        }
        public void Handle(Heartbeat theEvent)
        {
            View.Time = theEvent.Time.ToLongTimeString();
            StateHasChanged();
        }
    }
}
