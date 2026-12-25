using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.Logging;

namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Base class for all BlazorMvc components (controllers and views).
    /// Registers the component with the <see cref="IUiBus"/> on initialization and
    /// unregisters it on disposal, so any controller or view can participate in
    /// broadcasted UI events without boilerplate.
    /// </summary>
    /// <remarks>
    /// Register the bus in dependency injection before using BlazorMvc components:
    /// <code>
    /// builder.Services.AddSingleton&lt;IUiBus, MvcBus&gt;();
    /// </code>
    /// </remarks>
    public abstract class MvcComponentBase : ComponentBase, IDisposable, IListener
    {
        /// <summary>Logger available to derived controllers and views.</summary>
        [Inject] protected ILogger<MvcComponentBase> Logger { get; set; } = null!;

        /// <summary>The UI event bus this component is registered with.</summary>
        [Inject] protected IUiBus Bus { get; set; } = null!;

        /// <summary>
        /// Unregisters this component from the UI bus. Blazor calls this when the
        /// component is removed from the render tree.
        /// </summary>
        public virtual void Dispose()
        {
            Bus?.UnRegister(this);
            GC.SuppressFinalize(this);
        }

        /// <summary>Logs an informational message from this component.</summary>
        /// <param name="message">The message to log.</param>
        protected void Log(object? message)
        {
            Logger.Log(LogLevel.Information, message?.ToString() ?? string.Empty);
        }

        /// <summary>Async initialization hook. Logs and defers to the base implementation.</summary>
        /// <returns>A task that completes when initialization finishes.</returns>
        protected override Task OnInitializedAsync()
        {
            Logger.LogDebug("{Component} OnInitializedAsync", ToString());
            return base.OnInitializedAsync();
        }

        /// <summary>Registers this component with the <see cref="IUiBus"/>.</summary>
        protected override void OnInitialized()
        {
            Bus.Register(this);
            base.OnInitialized();
            Logger.LogDebug("{Component} OnInitialized", ToString());
        }

        /// <summary>Async parameters-set hook. Logs and defers to the base implementation.</summary>
        /// <returns>A task that completes when parameter processing finishes.</returns>
        protected override Task OnParametersSetAsync()
        {
            Logger.LogDebug("{Component} OnParametersSetAsync", ToString());
            return base.OnParametersSetAsync();
        }

        /// <summary>Parameters-set hook. Logs and defers to the base implementation.</summary>
        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            Logger.LogDebug("{Component} OnParametersSet", ToString());
        }

        /// <summary>Async post-render hook. Logs and defers to the base implementation.</summary>
        /// <param name="firstRender">True when this is the component's first render.</param>
        /// <returns>A task that completes when post-render processing finishes.</returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            Logger.LogDebug("{Component} OnAfterRenderAsync(firstRender:{FirstRender})", ToString(), firstRender);
            return base.OnAfterRenderAsync(firstRender);
        }

        /// <summary>Post-render hook. Logs and defers to the base implementation.</summary>
        /// <param name="firstRender">True when this is the component's first render.</param>
        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
            Logger.LogDebug("{Component} OnAfterRender(firstRender:{FirstRender})", ToString(), firstRender);
        }

        /// <summary>
        /// Returns a <see cref="RenderFragment"/> that renders <typeparamref name="TComponent"/>,
        /// enabling dynamic screen composition.
        /// </summary>
        /// <typeparam name="TComponent">The component type to render.</typeparam>
        public RenderFragment GetRenderFragment<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>()
        {
            return FragmentBuilder.GetRenderFragment<TComponent>();
        }

        /// <summary>
        /// Appends the render fragment of <typeparamref name="TComponent"/> to the given builder.
        /// Call from <c>BuildRenderTree</c> to compose child controllers into the current screen.
        /// </summary>
        /// <typeparam name="TComponent">The controller type to compose.</typeparam>
        /// <param name="builder">The render tree builder being constructed.</param>
        public void AppendRenderFragment<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(RenderTreeBuilder builder)
        {
            GetRenderFragment<TComponent>()(builder);
        }

        /// <summary>
        /// Returns a <see cref="RenderFragment"/> that renders <typeparamref name="TComponent"/>
        /// and runs <paramref name="OnInitializedAction"/> on the controller as it initializes.
        /// </summary>
        /// <typeparam name="TComponent">The controller type to compose.</typeparam>
        /// <param name="OnInitializedAction">Callback invoked with the controller instance during initialization.</param>
        public RenderFragment GetRenderFragment<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(Action<TComponent> OnInitializedAction) where TComponent : ControllerComponentBase
        {
            return FragmentBuilder.GetRenderFragment<TComponent>(OnInitializedAction);
        }
    }
}