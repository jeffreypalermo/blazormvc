using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;

namespace Sample.Web.Net11.Client.Nested
{
    /// <summary>Root nested-demo controller. Composes the Outer controller, which
    /// nests Middle, which nests Inner — a three-level controller hierarchy. It is
    /// rendered by <c>NestedPage</c> under the Auto render mode (server prerender,
    /// then WebAssembly hand-off); the render mode is applied by the page, not here,
    /// so this controller stays render-mode agnostic.</summary>
    public class NestedDemoController : ControllerComponentBase<NestedDemoView>
    {
        protected override void OnViewInitialized()
        {
            View.OuterPanel = FragmentBuilder.GetRenderFragment<OuterController>();
        }
    }
}
