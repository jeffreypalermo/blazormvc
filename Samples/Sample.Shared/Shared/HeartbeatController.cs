using System;
using System.Threading;
using System.Threading.Tasks;
using Palermo.BlazorMvc;
using Sample.Shared.Events;
using Sample.Shared.Models;

namespace Sample.Shared.Shared
{
    /// <summary>A component with no view that periodically broadcasts an
    /// <see cref="ApplicationHeartbeat"/> so other widgets can show live updates.</summary>
    public class HeartbeatController : MvcComponentBase
    {
        private Timer? _timer;

        protected override Task OnInitializedAsync()
        {
            _timer = new Timer(_ => InvokeAsync(() => Bus.Notify(new ApplicationHeartbeat(DateTime.Now))),
                                  null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
            return base.OnInitializedAsync();
        }

        public override void Dispose()
        {
            _timer?.Dispose();
            base.Dispose();
        }
    }
}
