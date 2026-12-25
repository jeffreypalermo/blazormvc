using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;

namespace Sample.Web.Net11.Client.Nested
{
    /// <summary>Root page controller (/nested). Composes the Outer controller, which
    /// nests Middle, which nests Inner — a three-level controller hierarchy rendered
    /// under the Auto render mode (server prerender, then WebAssembly hand-off).</summary>
    [Route("/nested")]
    public class NestedDemoController : ControllerComponentBase<NestedDemoView>
    {
        protected override void OnViewInitialized()
        {
            View.OuterPanel = FragmentBuilder.GetRenderFragment<OuterController>();
        }
    }
}
