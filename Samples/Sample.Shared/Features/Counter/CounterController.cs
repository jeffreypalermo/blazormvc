using System;
using Palermo.BlazorMvc;
using Sample.Shared.Models;

namespace Sample.Shared.Features.Counter
{
    /// <summary>Classic counter that also reacts to the application heartbeat.</summary>
    public class CounterController : ControllerComponentBase<CounterView>, IListener<ApplicationHeartbeat>
    {
        private int _count;

        protected override void OnViewInitialized()
        {
            View.OnIncrement = Increment;
            View.Model = _count;
        }

        private void Increment()
        {
            _count++;
            View.Model = _count;
            StateHasChanged();
        }

        public void Handle(ApplicationHeartbeat theEvent)
        {
            View.Time = theEvent.Time.ToLongTimeString();
            StateHasChanged();
        }
    }
}
