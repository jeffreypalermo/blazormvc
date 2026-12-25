namespace Palermo.BlazorMvc
{
    /// <summary>
    /// Marker interface for UI bus events. Implement it on a class to create a
    /// notification type that can be broadcast through the <see cref="IUiBus"/>.
    /// </summary>
    /// <example>
    /// <code>
    /// public class ForecastDaySelectedEvent : IUiBusEvent
    /// {
    ///     public DateOnly Date { get; init; }
    /// }
    /// </code>
    /// </example>
    public interface IUiBusEvent
    {
    }
}