using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Base class for layout controllers. Owns a layout view (see
    /// <see cref="LayoutViewComponentBase"/>) and passes its own
    /// <see cref="LayoutComponentBase.Body"/> content through to the view, so the
    /// layout view can render surrounding chrome (nav, header) around page content.
    /// </summary>
    /// <remarks>
    /// Targets the classic Blazor routing model (Router/RouteView/LayoutView).
    /// Prefer the generic <see cref="LayoutControllerComponentBase{TView}"/> form.
    /// </remarks>
    public abstract class LayoutControllerComponentBase : MvcLayoutComponentBase
    {
        /// <summary>
        /// The layout view instance owned by this controller. Set when the view
        /// initializes; access it from <see cref="OnViewInitialized"/> onwards.
        /// </summary>
        protected virtual LayoutViewComponentBase? View { get; set; }

        /// <summary>
        /// Returns the <see cref="Type"/> of the layout view this controller renders.
        /// The generic base class provides this automatically.
        /// </summary>
        [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
        protected abstract Type GetViewType();

        /// <summary>Renders the owned layout view, wiring lifecycle callbacks to the controller.</summary>
        /// <param name="builder">The render tree builder being constructed.</param>
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            var fragment = (RenderFragment)(__builder =>
            {
                __builder.OpenComponent(0, GetViewType());
                __builder.AddAttribute(1, nameof(ViewComponentBase.InitializedAction),
                    new Action<LayoutViewComponentBase>(view => OnViewInitializedPrivate(view)));
                __builder.AddAttribute(2, nameof(ViewComponentBase.ParametersSetAction),
                    new Action(OnViewParametersSetPrivate));
                __builder.AddAttribute(3, nameof(ViewComponentBase.RenderedAction),
                    new Action<bool>(OnAfterViewRenderPrivate));
                __builder.CloseComponent();
            });
            builder.AddContent(0, fragment);
        }

        private void OnViewInitializedPrivate(LayoutViewComponentBase view)
        {
            View = view;
            View.Body = Body;
            OnViewInitialized();
        }

        /// <summary>Called after the layout view has initialized. Safe place to touch <see cref="View"/>.</summary>
        protected virtual void OnViewInitialized()
        {
        }

        private void OnViewParametersSetPrivate()
        {
            OnViewParametersSet();
        }

        /// <summary>Called after the layout view's parameters are set (every render).</summary>
        protected virtual void OnViewParametersSet()
        {
        }

        private void OnAfterViewRenderPrivate(bool firstRender)
        {
            OnAfterViewRender(firstRender);
        }

        /// <summary>Called after the layout view renders. <paramref name="firstRender"/> is true on the first render.</summary>
        /// <param name="firstRender">True when this is the view's first render.</param>
        protected virtual void OnAfterViewRender(bool firstRender)
        {
        }
    }

    /// <summary>
    /// Layout controller base class with a typed layout view.
    /// </summary>
    /// <typeparam name="TView">The layout view type this controller renders.</typeparam>
    public class LayoutControllerComponentBase<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TView> : LayoutControllerComponentBase
        where TView : LayoutViewComponentBase
    {
        /// <summary>
        /// The typed layout view instance. Throws <see cref="InvalidOperationException"/>
        /// if accessed before the view has initialized (use the controller's
        /// <c>OnViewInitialized</c> callback).
        /// </summary>
        /// <exception cref="InvalidOperationException">The view has not initialized yet.</exception>
        protected new TView View => base.View as TView
            ?? throw new InvalidOperationException(
                $"The layout view of type '{typeof(TView).Name}' has not initialized yet. " +
                $"Access View from OnViewInitialized or later.");

        /// <summary>Returns the layout view type (<typeparamref name="TView"/>) rendered by this controller.</summary>
        [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
        protected override Type GetViewType()
        {
            return typeof(TView);
        }
    }
}