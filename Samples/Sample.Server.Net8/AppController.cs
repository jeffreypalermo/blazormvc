using Microsoft.AspNetCore.Components.Rendering;
using Palermo.BlazorMvc;

namespace Sample.Server.Net8
{
    public class AppController : ControllerComponentBase<AppView>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            base.BuildRenderTree(builder);
            AppendRenderFragment<HeartbeatController>(builder);
        }
    }
}
