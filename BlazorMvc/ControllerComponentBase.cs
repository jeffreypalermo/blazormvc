using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Base class for BlazorMvc controllers. A controller owns a view (see
    /// <see cref="ViewComponentBase"/>) and receives lifecycle callbacks as the view
    /// initializes, sets parameters, and renders.
    /// </summary>
    /// <remarks>
    /// Prefer the generic <see cref="ControllerComponentBase{TView}"/> form, which gives
    /// the <see cref="View"/> property a concrete type.
    /// </remarks>
    /// <example>
    /// <code>
    /// public class TodoController : ControllerComponentBase&lt;TodoView&gt;
    /// {
    ///     protected override void OnViewInitialized()
    ///     {
    ///         View.Title = "My Todos";
    ///     }
    /// }
    /// </code>
    /// </example>
    public abstract class ControllerComponentBase : MvcComponentBase
    {
        /// <summary>
        /// The view instance owned by this controller. Set when the view initializes;
        /// access it from <see cref="OnViewInitialized"/> onwards.
        /// </summary>
        protected ViewComponentBase? View { get; set; }

        /// <summary>
        /// Optional callback invoked with this controller during initialization. Used by
        /// <see cref="FragmentBuilder"/> when composing controllers dynamically.
        /// </summary>
        [Parameter] public Action<ControllerComponentBase>? OnInitialize { get; set; }

        /// <summary>
        /// Returns the <see cref="Type"/> of the view this controller renders.
        /// The generic base class provides this automatically.
        /// </summary>
        [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
        protected abstract Type GetViewType();

        /// <summary>Renders the owned view, wiring lifecycle callbacks to the controller.</summary>
        /// <param name="builder">The render tree builder being constructed.</param>
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            var fragment = (RenderFragment)(__builder =>
            {
                __builder.OpenComponent(0, GetViewType());
                __builder.AddAttribute(1, nameof(ViewComponentBase.InitializedAction),
                    new Action<ViewComponentBase>(view => OnViewInitializedPrivate(view)));
                __builder.AddAttribute(2, nameof(ViewComponentBase.ParametersSetAction),
                    new Action(OnViewParametersSetPrivate));
                __builder.AddAttribute(3, nameof(ViewComponentBase.RenderedAction),
                    new Action<bool>(OnAfterViewRenderPrivate));
                __builder.CloseComponent();
            });
            builder.AddContent(0, fragment);
        }

        /// <summary>Runs the optional <see cref="OnInitialize"/> hook, then base initialization.</summary>
        protected sealed override void OnInitialized()
        {
            OnInitialize?.Invoke(this);
            base.OnInitialized();
        }

        private void OnViewInitializedPrivate(ViewComponentBase view)
        {
            View = view;
            OnViewInitialized();
        }

        /// <summary>Called after the view has initialized. Safe place to touch <see cref="View"/>.</summary>
        protected virtual void OnViewInitialized()
        {
        }

        private void OnViewParametersSetPrivate()
        {
            OnViewParametersSet();
        }

        /// <summary>Called after the view's parameters are set (every render).</summary>
        protected virtual void OnViewParametersSet()
        {
        }

        private void OnAfterViewRenderPrivate(bool firstRender)
        {
            OnAfterViewRender(firstRender);
        }

        /// <summary>Called after the view renders. <paramref name="firstRender"/> is true on the first render.</summary>
        /// <param name="firstRender">True when this is the view's first render.</param>
        protected virtual void OnAfterViewRender(bool firstRender)
        {
        }
    }

    /// <summary>
    /// Controller base class with a typed view. The <see cref="View"/> property is of
    /// type <typeparamref name="TView"/>.
    /// </summary>
    /// <typeparam name="TView">The view type this controller renders.</typeparam>
    public class ControllerComponentBase<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TView> : ControllerComponentBase where TView : ViewComponentBase
    {
        /// <summary>
        /// The typed view instance. Throws <see cref="InvalidOperationException"/> if
        /// accessed before the view has initialized (use the controller's
        /// <c>OnViewInitialized</c> callback).
        /// </summary>
        /// <exception cref="InvalidOperationException">The view has not initialized yet.</exception>
        protected new TView View => base.View as TView
            ?? throw new InvalidOperationException(
                $"The view of type '{typeof(TView).Name}' has not initialized yet. " +
                $"Access View from OnViewInitialized or later.");

        /// <summary>Returns the view type (<typeparamref name="TView"/>) rendered by this controller.</summary>
        [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
        protected override Type GetViewType()
        {
            return typeof(TView);
        }
    }
}