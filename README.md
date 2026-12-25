# BlazorMvc

**Add a familiar Model-View-Controller layer to any Blazor application.**

[![.NET](https://github.com/jeffreypalermo/blazormvc/actions/workflows/dotnet.yml/badge.svg)](https://github.com/jeffreypalermo/blazormvc/actions/workflows/dotnet.yml)
[![NuGet](https://img.shields.io/nuget/v/BlazorMvc.svg)](https://www.nuget.org/packages/BlazorMvc)

BlazorMvc is an opt-in MVC framework for Blazor. It lets you keep **UI logic in testable
controllers**, **markup in views**, and **coordinate screens through a shared event bus** —
instead of stuffing state and behavior into a single `.razor` component. It's a good fit when
you want ASP.NET MVC's structure (and muscle memory) inside Blazor Server, Blazor WebAssembly,
or hybrid apps.

> **For humans and agents:** the whole public surface is a handful of base classes and one
> interface (`IUiBus`). Everything is XML-documented, AOT- and trimming-compatible, and there are
> no reflection or `dynamic` call paths — so it behaves identically under `PublishAot` / `TrimMode`.

---

## Why BlazorMvc?

- **Separation of concerns** — controllers own state & behavior, views own markup.
- **Testable UI logic** — controllers are plain C# classes; unit-test them without a browser.
- **Composable screens** — compose a screen from child controllers as render fragments.
- **Decoupled communication** — broadcast typed UI events over `IUiBus` instead of tight coupling.
- **Familiar structure** — if you've used ASP.NET MVC, this will feel like home.

## Supported frameworks

| Target | Blazor | Notes |
|---|---|---|
| `net10.0` | Blazor Server / WebAssembly (.NET 10 LTS) | Components 10.x |
| `net11.0` | Blazor Server / WebAssembly (.NET 11 STS) | Components 11.x |
| `netstandard2.1` | Blazor on .NET Core 3.1 – .NET 9 | Legacy consumers |

The package is **AOT- and trimming-compatible** (`IsAotCompatible` / `IsTrimmable`), fully
nullable-annotated, and ships XML documentation.

## Installation

```bash
dotnet add package BlazorMvc
```

Then add `using Palermo.BlazorMvc;` where you use the types.

## Quick start

### 1. Register the UI bus

The `MvcBus` implements `IUiBus` and broadcasts typed events between controllers.

```csharp
using Microsoft.Extensions.Logging.Abstractions;
using Palermo.BlazorMvc;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddScoped<IUiBus>(_ => new MvcBus(NullLogger<MvcBus>.Instance));
builder.RootComponents.Add<AppController>("...");
```

### 2. Create a controller

A controller is a normal C# class paired with a view via `ControllerComponentBase<TView>`.

```csharp
using Palermo.BlazorMvc;

public class CounterController : ControllerComponentBase<CounterView>
{
    private int count;

    public void Increment() => count++;

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        base.BuildRenderTree(builder);
        // ...render using `count`
    }
}
```

### 3. Create the view

Views derive from `ViewComponentBase` and contain only markup.

```razor
@inherits Palermo.BlazorMvc.ViewComponentBase

<h1>Counter</h1>
<p>@Model.Count</p>
<button @onclick="...">Add</button>
```

### 4. Compose screens & broadcast events

- Compose child controllers into a view with `AppendRenderFragment<TController>()`.
- Publish/consume typed UI events via `IUiBus` to decouple screens (see `IUiBusEvent`).
- Use `MvcLayoutComponentBase` / `LayoutControllerComponentBase` for shared layouts.

## Working samples

The repository contains runnable samples for each Blazor app type:

- `Sample.BlazorServerNet6` — Blazor Server
- `Sample.WebAssemblyNet6` — Blazor WebAssembly
- plus static-server-side and pre-rendered variants

Clone the repo and run any sample to see controllers, views, layouts, and events wired end-to-end.

## License

Apache-2.0. © Jeffrey Palermo / Clear Measure. BlazorMvc originates from the team behind the
ASP.NET **MvcContrib** library.