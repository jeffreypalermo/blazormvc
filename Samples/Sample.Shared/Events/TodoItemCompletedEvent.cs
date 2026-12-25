namespace Sample.Shared.Events
{
    /// <summary>Published when a todo is completed; other widgets can react.</summary>
    public class TodoItemCompletedEvent : Palermo.BlazorMvc.IUiBusEvent
    {
        public TodoItemCompletedEvent(Models.TodoItem item) { Item = item; }
        public Models.TodoItem Item { get; }
    }
}
