using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Builds <see cref="RenderFragment"/> instances for components so screens can be
    /// composed dynamically: a parent controller can append the render fragment of any
    /// child controller (which renders its own view) into its render tree.
    /// </summary>
    /// <example>
    /// <code>
    /// public class AppController : ControllerComponentBase&lt;AppView&gt;
    /// {
    ///     protected override void BuildRenderTree(RenderTreeBuilder builder)
    ///     {
    ///         base.BuildRenderTree(builder);
    ///         AppendRenderFragment&lt;HeartbeatController&gt;(builder);
    ///     }
    /// }
    /// </code>
    /// </example>
    public static class FragmentBuilder
    {
        /// <summary>
        /// Returns a render fragment that renders <typeparamref name="TComponent"/> with no parameters.
        /// </summary>
        /// <typeparam name="TComponent">The component type to render.</typeparam>
        public static RenderFragment GetRenderFragment<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>()
        {
            return __builder =>
            {
                __builder.OpenComponent(0, typeof(TComponent));
                __builder.CloseComponent();
            };
        }

        /// <summary>
        /// Returns a render fragment that renders <typeparamref name="TComponent"/> and runs
        /// <paramref name="OnInitializedAction"/> on the controller instance as it initializes.
        /// Use this to pass state or wire up subscriptions when composing controllers dynamically.
        /// </summary>
        /// <typeparam name="TComponent">The controller type to render.</typeparam>
        /// <param name="OnInitializedAction">Callback invoked with the controller instance during its initialization.</param>
        public static RenderFragment GetRenderFragment<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(Action<TComponent> OnInitializedAction) where TComponent : ControllerComponentBase
        {
            if (OnInitializedAction == null) throw new ArgumentNullException(nameof(OnInitializedAction));

            return __builder =>
            {
                __builder.OpenComponent<TComponent>(0);
                __builder.AddAttribute(1, nameof(ControllerComponentBase.OnInitialize),
                    new Action<ControllerComponentBase>(controller => OnInitializedAction((TComponent)controller)));
                __builder.CloseComponent();
            };
        }
    }
}