using Microsoft.AspNetCore.Components;
using Palermo.BlazorMvc;

namespace Sample.InteractiveWebAssembly.Client.Pages;

[Route("/counter")]
public class CounterController : ControllerComponentBase<CounterView>
{
    private int _currentCount;

    protected override void OnViewInitialized()
    {
        View.OnIncrement = IncrementCount;
        View.Model = _currentCount;
    }

    private void IncrementCount()
    {
        _currentCount++;
        View.Model = _currentCount;
    }
}
