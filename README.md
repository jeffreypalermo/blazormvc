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
> The `Samples/` folder is a working reference for every pattern below.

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
| `net11.0` | Blazor Server / WebAssembly (.NET 11 STS) | Components 11.x |
| `net10.0` | Blazor Server / WebAssembly (.NET 10 LTS) | Components 10.x |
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

The `MvcBus` implements `IUiBus` and broadcasts typed events between controllers. Register it
scoped (one per Blazor circuit / client app).

```csharp
using Palermo.BlazorMvc;

builder.Services.AddScoped<IUiBus, MvcBus>();
builder.RootComponents.Add<AppController>("#app");
```

### 2. Create a controller

A controller is a normal C# class paired with a view via `ControllerComponentBase<TView>`.
It owns state and wires the view's callbacks.

```csharp
[Route("/counter")]
public class CounterController : ControllerComponentBase<CounterView>, IListener<ApplicationHeartbeat>
{
    private int _count;

    protected override void OnViewInitialized()
    {
        View.OnIncrement = () => { _count++; View.Model = _count; StateHasChanged(); };
        View.Model = _count;
    }

    public void Handle(ApplicationHeartbeat e) { View.Time = e.Time.ToLongTimeString(); StateHasChanged(); }
}
```

### 3. Create the view

Views derive from `ViewComponentBase` and contain only markup + bindable properties.

```razor
@inherits Palermo.BlazorMvc.ViewComponentBase

<h1>Counter</h1>
<p>Count: @Model (live: @Time)</p>
<button @onclick="OnIncrement">Increment</button>

@code {
    public Action OnIncrement { get; set; } = null!;
    public int Model { get; set; }
    public string Time { get; set; } = "";
}
```

### 4. Compose screens & broadcast events

- Compose child controllers into a view with `AppendRenderFragment<TController>(builder)` or
  `FragmentBuilder.GetRenderFragment<TController>()`.
- Publish/consume typed UI events via `IUiBus.Notify(...)` / `IListener<T>` to decouple screens.
- Use `LayoutControllerComponentBase<TLayoutView>` + `LayoutViewComponentBase` for shared chrome.

## Creative patterns (demonstrated in `Samples/`)

| Pattern | What it shows | Where |
|---|---|---|
| **Event-driven shop** | A product catalog broadcasts `ProductSelectedEvent` (master→detail) and `CartItemAddedEvent`; a detail pane and a cart badge in the layout header react **without referencing each other**. | `Features/Shop` |
| **Composed dashboard** | One controller composes independent child controllers (Counter, Todo, Theme) as render fragments. | `Features/Dashboard` |
| **Theme toggle** | Toggling broadcasts `ThemeChangedEvent`; the layout listens and switches dark mode. | `Features/Theme` + `Shared/MainLayout*` |
| **Toast notifications** | Any component raises `ToastNotificationEvent`; a toast center renders them (cross-cutting concern via the bus). | `Features/Notifications` |
| **Todo list** | Controller-managed state; completing an item broadcasts an event + a toast. | `Features/Todo` |
| **Heartbeat** | A view-less component broadcasts a clock tick that widgets display live. | `Shared/HeartbeatController` |
| **Layout composition** | The main layout composes the theme toggle, cart badge, and toast center into its header/overlay. | `Shared/MainLayoutController` |
| **Nested controllers + every render mode** | A three-level controller hierarchy (outer→middle→inner) composed with `FragmentBuilder`; the innermost broadcasts on the UI bus and the outer/middle levels react. `/nested` runs under **Auto** (server prerender → WebAssembly hand-off); `/modes` renders the same tree under **Static/prerender, InteractiveServer, InteractiveWebAssembly, and Auto** side by side. | `Samples/Sample.Web.Net11` |

## Sample gallery

The `Samples/` folder holds runnable apps across frameworks and hosting styles. The modern
samples share a common feature library (`Samples/Sample.Shared`) so the same creative showcase
runs on every modern host.

| Sample | Framework | Hosting style | Demonstrates |
|---|---|---|---|
| `Samples/Sample.Server.Net11` | .NET 11 (STS) | Blazor Server (interactive + **prerendered**) | Full creative showcase |
| `Samples/Sample.Server.Net10` | .NET 10 (LTS) | Blazor Server | Same showcase on the LTS band |
| `Samples/Sample.Server.Net8` | .NET 8 | Blazor Server | BlazorMvc's **netstandard2.1** asset on .NET 8 |
| `Samples/Sample.WebAssembly.Net11` | .NET 11 | Blazor WebAssembly | The showcase running fully client-side |
| `Samples/Sample.Web.Net11` | .NET 11 | Unified Blazor Web App (all render modes) | Nested controllers under `/nested` (**Auto**) + a `/modes` matrix comparing Static / Server / WASM / Auto |
| `Samples/Sample.Shared` | net10 / net11 | Razor Class Library | The reusable controllers/views/events |
| `Sample.BlazorServerNet6` | .NET 6 | Blazor Server | Legacy counter / fetch-data / weather |
| `Sample.WebAssemblyNet6` | .NET 6 | Blazor WebAssembly | Legacy WASM |
| `Sample.WebAssembly` | .NET 5 | Blazor WebAssembly | Legacy |
| `Sample.WebAssemblyNet31` | .NET Core 3.1 | Blazor WebAssembly | Oldest supported target (netstandard2.1) |

## Running the samples

```bash
git clone https://github.com/jeffreypalermo/blazormvc.git
cd blazormvc

# Blazor Server (.NET 11) — open the printed URL
dotnet run --project Samples/Sample.Server.Net11

# Blazor WebAssembly (.NET 11) — dev server
dotnet run --project Samples/Sample.WebAssembly.Net11

# Unified Blazor Web App (.NET 11) — /nested is Auto (server prerender → WASM hand-off);
# /modes shows the same nested tree under Static, InteractiveServer, InteractiveWebAssembly, Auto
dotnet run --project Samples/Sample.Web.Net11

# .NET 8 compatibility sample (uses BlazorMvc's netstandard2.1 asset)
dotnet run --project Samples/Sample.Server.Net8
```

Each sample targets a specific framework, so you need the matching .NET SDK/runtime installed
(newer runtimes can run older targets with `DOTNET_ROLL_FORWARD=LatestMajor`).

## Blazor hosting models & render modes

BlazorMvc is built for Blazor's **interactive** component model (the classic
`Router` / `RouteView` / `LayoutView` routing pipeline):

- **Blazor Server** — interactive server circuit. Fully supported.
- **Prerendering** — supported via `render-mode="ServerPrerendered"` (the Server samples use it;
  pages render on the server first, then become interactive).
- **Blazor WebAssembly** — standalone client-side apps. Fully supported.
- **Unified Blazor Web App (render modes)** — BlazorMvc controllers and views are ordinary Blazor
  components, so they work under every render mode. `Samples/Sample.Web.Net11` proves this:
  `/nested` renders a three-level controller tree under **InteractiveAuto** (the server prerenders
  it, then hands off to WebAssembly), and `/modes` renders the same tree four times under
  **Static/prerender**, **InteractiveServer**, **InteractiveWebAssembly**, and **InteractiveAuto**,
  each as an independent interactive root. The wiring is verified headlessly by the Blazor
  render-mode markers in the prerendered HTML (see `IntegrationTests.Web`). Pure **Static SSR**
  pages have no circuit, so the UI bus and interactivity don't apply — reach for BlazorMvc on
  interactive screens and static rendering for non-interactive pages.

## Testing

- **`UnitTests`** — NUnit tests for the library (event bus, composition helpers).
- **`IntegrationTests`** — boots `Sample.Server.Net11` in-memory with `WebApplicationFactory` and
  asserts the showcase prerenders correctly (routing, layout composition, event-driven widgets).
- **`IntegrationTests.Web`** — bUnit + `WebApplicationFactory` tests for the unified render-mode
  sample: the nested controllers render and their methods broadcast/react on the UI bus across
  nesting levels, the server prerender + WebAssembly hand-off assets are served, and the `/modes`
  matrix emits the correct render-mode marker (`server` / `webassembly` / `auto`) for each section.
- **`AcceptanceTests`** — Selenium/Chrome-driven (requires a browser; not run in CI by default).

```bash
dotnet test UnitTests
dotnet test IntegrationTests
dotnet test IntegrationTests.Web
```

## License

Apache-2.0. © Jeffrey Palermo / Clear Measure. BlazorMvc originates from the team behind the
ASP.NET **MvcContrib** library.