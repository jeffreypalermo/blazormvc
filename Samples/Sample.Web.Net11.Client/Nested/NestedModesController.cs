using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;

namespace Sample.Web.Net11.Client.Nested
{
    /// <summary>Render-mode matrix page (/modes). Renders the same nested BlazorMvc
    /// controller tree under every render mode Blazor supports, so you can see the
    /// controllers + UI bus behave identically whether they run statically, on the
    /// server circuit, on WebAssembly, or under the Auto server-to-WASM hand-off.</summary>
    [Route("/modes")]
    public class NestedModesController : ControllerComponentBase<NestedModesView>
    {
    }
}
