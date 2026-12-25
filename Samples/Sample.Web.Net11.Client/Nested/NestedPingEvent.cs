using Palermo.BlazorMvc;

namespace Sample.Web.Net11.Client.Nested
{
    /// <summary>Broadcast by the innermost controller; outer/middle levels listen
    /// to prove the UI bus crosses nesting boundaries.</summary>
    public class NestedPingEvent : IUiBusEvent
    {
        public NestedPingEvent(string message) { Message = message; }
        public string Message { get; }
    }
}
