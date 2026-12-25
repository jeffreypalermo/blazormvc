using Microsoft.AspNetCore.Components.Rendering;
using Palermo.BlazorMvc;
using Sample.Shared.Shared;

namespace Sample.WebAssembly.Net11
{
    /// <summary>Root controller for the WebAssembly host. Composes the heartbeat
    /// broadcaster so widgets can show live updates.</summary>
    public class AppController : ControllerComponentBase<AppView>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            base.BuildRenderTree(builder);
            AppendRenderFragment<HeartbeatController>(builder);
        }
    }
}
