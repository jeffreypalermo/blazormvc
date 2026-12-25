namespace Sample.Shared.Events
{
    /// <summary>Published from anywhere to raise a toast notification.</summary>
    public class ToastNotificationEvent : Palermo.BlazorMvc.IUiBusEvent
    {
        public ToastNotificationEvent(string message, string kind = "info") { Message = message; Kind = kind; }
        public string Message { get; }
        public string Kind { get; }
    }
}
