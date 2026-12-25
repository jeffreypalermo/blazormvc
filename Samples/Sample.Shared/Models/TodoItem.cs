namespace Sample.Shared.Models
{
    public class TodoItem
    {
        public TodoItem(int id, string title) { Id = id; Title = title; }
        public int Id { get; }
        public string Title { get; }
        public bool IsComplete { get; set; }
    }
}
