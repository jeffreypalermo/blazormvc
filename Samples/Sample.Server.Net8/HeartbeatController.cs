using System;
using System.Threading;
using System.Threading.Tasks;
using Palermo.BlazorMvc;

namespace Sample.Server.Net8
{
    /// <summary>Broadcasts a heartbeat every second so the counter can show a live clock.</summary>
    public class HeartbeatController : MvcComponentBase
    {
        private Timer? _timer;
        protected override Task OnInitializedAsync()
        {
            _timer = new Timer(_ => InvokeAsync(() => Bus.Notify(new Heartbeat(DateTime.Now))),
                                  null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
            return base.OnInitializedAsync();
        }
        public override void Dispose() { _timer?.Dispose(); base.Dispose(); }
    }

    public class Heartbeat : IUiBusEvent
    {
        public Heartbeat(System.DateTime time) { Time = time; }
        public System.DateTime Time { get; }
    }
}
