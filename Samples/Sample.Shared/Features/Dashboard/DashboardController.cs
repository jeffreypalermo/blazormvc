using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;
using Sample.Shared.Features.Counter;
using Sample.Shared.Features.Theme;
using Sample.Shared.Features.Todo;

namespace Sample.Shared.Features.Dashboard
{
    /// <summary>A routed page (/dashboard) that composes independent child
    /// controllers as render fragments — the core BlazorMvc composition pattern.</summary>
    [Route("/dashboard")]
    public class DashboardController : ControllerComponentBase<DashboardView>
    {
        protected override void OnViewInitialized()
        {
            View.CounterWidget = FragmentBuilder.GetRenderFragment<CounterController>();
            View.TodoWidget = FragmentBuilder.GetRenderFragment<TodoController>();
            View.ThemeWidget = FragmentBuilder.GetRenderFragment<ThemeToggleController>();
        }
    }
}
