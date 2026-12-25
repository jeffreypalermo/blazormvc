namespace Sample.Shared.Events
{
    /// <summary>Broadcast when the user toggles light/dark; layout and widgets listen.</summary>
    public class ThemeChangedEvent : Palermo.BlazorMvc.IUiBusEvent
    {
        public ThemeChangedEvent(bool dark) { IsDark = dark; }
        public bool IsDark { get; }
    }
}
