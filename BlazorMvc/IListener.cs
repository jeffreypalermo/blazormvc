namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Marker interface identifying a component (or any object) that participates
    /// in the UI bus. Components deriving from <see cref="MvcComponentBase"/> are
    /// registered automatically.
    /// </summary>
    public interface IListener
    {
    }

    /// <summary>
    /// A listener that handles a specific UI bus event type. Implement this
    /// interface on a controller or view to receive notifications of type
    /// <typeparamref name="T"/> broadcast through the <see cref="IUiBus"/>.
    /// </summary>
    /// <typeparam name="T">The event type this listener handles.</typeparam>
    /// <example>
    /// <code>
    /// public class WeatherSummaryController : ControllerComponentBase&lt;WeatherSummaryView&gt;,
    ///     IListener&lt;ForecastDaySelectedEvent&gt;
    /// {
    ///     public void Handle(ForecastDaySelectedEvent @event)
    ///     {
    ///         SelectedDate = @event.Date;
    ///     }
    /// }
    /// </code>
    /// </example>
    public interface IListener<T> : IListener where T : IUiBusEvent
    {
        /// <summary>Handles a notification broadcast on the bus.</summary>
        /// <param name="theEvent">The broadcast event.</param>
        void Handle(T theEvent);
    }
}