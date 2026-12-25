using System;
using Microsoft.AspNetCore.Components;

namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Base class for layout views in the BlazorMvc pattern. Rendered by a
    /// <see cref="LayoutControllerComponentBase"/>, which supplies the page content
    /// through <see cref="LayoutComponentBase.Body"/>. Like
    /// <see cref="ViewComponentBase"/>, all callbacks are optional so the view can
    /// also be used standalone.
    /// </summary>
    /// <example>
    /// <code>
    /// @inherits MainLayoutView
    /// &lt;nav&gt;...&lt;/nav&gt;
    /// @Body
    /// </code>
    /// </example>
    public abstract class LayoutViewComponentBase : MvcLayoutComponentBase
    {
        /// <summary>
        /// Invoked by the owning layout controller when this view initializes.
        /// Set automatically by <see cref="LayoutControllerComponentBase"/>; null when
        /// the view is used standalone.
        /// </summary>
        [Parameter]
        public Action<LayoutViewComponentBase>? InitializedAction { get; set; }

        /// <summary>
        /// Invoked by the owning layout controller after this view's parameters are set.
        /// Set automatically by <see cref="LayoutControllerComponentBase"/>; null when
        /// the view is used standalone.
        /// </summary>
        [Parameter]
        public Action? ParametersSetAction { get; set; }

        /// <summary>
        /// Invoked by the owning layout controller after this view renders.
        /// Set automatically by <see cref="LayoutControllerComponentBase"/>; null when
        /// the view is used standalone.
        /// </summary>
        [Parameter]
        public Action<bool>? RenderedAction { get; set; }

        /// <summary>Notifies the owning layout controller, then defers to the base implementation.</summary>
        protected override void OnParametersSet()
        {
            ParametersSetAction?.Invoke();
            base.OnParametersSet();
        }

        /// <summary>Notifies the owning layout controller, then defers to the base implementation.</summary>
        protected override void OnInitialized()
        {
            InitializedAction?.Invoke(this);
            base.OnInitialized();
        }

        /// <summary>Notifies the owning layout controller, then defers to the base implementation.</summary>
        /// <param name="firstRender">True when this is the view's first render.</param>
        protected override void OnAfterRender(bool firstRender)
        {
            RenderedAction?.Invoke(firstRender);
            base.OnAfterRender(firstRender);
        }
    }
}