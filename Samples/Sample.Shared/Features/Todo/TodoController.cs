using System;
using System.Collections.Generic;
using System.Linq;
using Palermo.BlazorMvc;
using Sample.Shared.Events;
using Sample.Shared.Models;

namespace Sample.Shared.Features.Todo
{
    /// <summary>Todo list. Completing an item broadcasts a
    /// <see cref="TodoItemCompletedEvent"/> and raises a toast.</summary>
    public class TodoController : ControllerComponentBase<TodoView>
    {
        private readonly List<TodoItem> _items = new()
        {
            new TodoItem(1, "Read the BlazorMvc README"),
            new TodoItem(2, "Build a controller + view"),
            new TodoItem(3, "Broadcast an event on the bus"),
        };

        protected override void OnViewInitialized()
        {
            View.OnAdd = Add;
            View.OnToggle = Toggle;
            Refresh();
        }

        private void Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return;
            _items.Add(new TodoItem(_items.Count + 1, title.Trim()));
            Refresh();
            StateHasChanged();
        }

        private void Toggle(int id)
        {
            var item = _items.FirstOrDefault(t => t.Id == id);
            if (item is null) return;
            item.IsComplete = !item.IsComplete;
            Refresh();
            StateHasChanged();
            if (item.IsComplete)
            {
                Bus.Notify(new TodoItemCompletedEvent(item));
                Bus.Notify(new ToastNotificationEvent($"Completed: {item.Title}", "success"));
            }
        }

        private void Refresh()
        {
            View.Items = _items.ToArray();
            View.DoneCount = _items.Count(t => t.IsComplete);
            View.TotalCount = _items.Count;
        }
    }
}
