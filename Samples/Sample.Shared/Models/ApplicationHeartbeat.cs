namespace Sample.Shared.Models
{
    /// <summary>Broadcast periodically so widgets can show a live clock.</summary>
    public class ApplicationHeartbeat : Palermo.BlazorMvc.IUiBusEvent
    {
        public ApplicationHeartbeat(System.DateTime time) { Time = time; }
        public System.DateTime Time { get; }
    }
}
