using Microsoft.AspNetCore.Components.Rendering;
using Palermo.BlazorMvc;
using Sample.Shared.Shared;

namespace Sample.Server.Net10
{
    /// <summary>Root controller. Renders the app shell (router + layout) and composes
    /// the heartbeat broadcaster so widgets can show live updates.</summary>
    public class AppController : ControllerComponentBase<AppView>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            base.BuildRenderTree(builder);
            AppendRenderFragment<HeartbeatController>(builder);
        }
    }
}
