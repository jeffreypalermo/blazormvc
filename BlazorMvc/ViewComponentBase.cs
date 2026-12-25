using System;
using Microsoft.AspNetCore.Components;

namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Base class for BlazorMvc views. A view is typically rendered by a
    /// <see cref="ControllerComponentBase"/> and receives lifecycle callbacks from it.
    /// All view parameters (state, bindings) live here; all logic lives in the controller.
    /// </summary>
    /// <example>
    /// <code>
    /// @inherits TodoView
    /// &lt;h3&gt;@Title&lt;/h3&gt;
    /// @code {
    ///     [Parameter] public string Title { get; set; } = "";
    /// }
    /// </code>
    /// </example>
    public abstract class ViewComponentBase : MvcComponentBase
    {
        /// <summary>
        /// Invoked by the owning controller when this view initializes.
        /// Set automatically by <see cref="ControllerComponentBase"/>; null when the
        /// view is used standalone.
        /// </summary>
        [Parameter]
        public Action<ViewComponentBase>? InitializedAction { get; set; }

        /// <summary>
        /// Invoked by the owning controller after this view's parameters are set.
        /// Set automatically by <see cref="ControllerComponentBase"/>; null when the
        /// view is used standalone.
        /// </summary>
        [Parameter]
        public Action? ParametersSetAction { get; set; }

        /// <summary>
        /// Invoked by the owning controller after this view renders.
        /// Set automatically by <see cref="ControllerComponentBase"/>; null when the
        /// view is used standalone.
        /// </summary>
        [Parameter]
        public Action<bool>? RenderedAction { get; set; }

        /// <summary>Notifies the owning controller, then defers to the base implementation.</summary>
        protected sealed override void OnParametersSet()
        {
            ParametersSetAction?.Invoke();
            base.OnParametersSet();
        }

        /// <summary>Notifies the owning controller, then defers to the base implementation.</summary>
        protected sealed override void OnInitialized()
        {
            InitializedAction?.Invoke(this);
            base.OnInitialized();
        }

        /// <summary>Notifies the owning controller, then defers to the base implementation.</summary>
        /// <param name="firstRender">True when this is the view's first render.</param>
        protected sealed override void OnAfterRender(bool firstRender)
        {
            RenderedAction?.Invoke(firstRender);
            base.OnAfterRender(firstRender);
        }
    }
}