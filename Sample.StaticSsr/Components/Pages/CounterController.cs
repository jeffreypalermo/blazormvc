using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;

namespace Sample.StaticSsr.Components.Pages;

[Route("/counter")]
public class CounterController : ControllerComponentBase<CounterView>
{
    protected override void OnViewInitialized()
    {
        View.Model = 0;
    }
}
