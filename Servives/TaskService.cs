using System.Collections.Immutable;
using ToDoList.Models;

namespace ToDoList.Services;

public class TaskService
{
    private readonly List<ToDoItem> _tasks = new();

    public ToDoItem? GetTask(int id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public IReadOnlyList<ToDoItem> GetTasks() => _tasks.ToImmutableList();

    public ToDoItem CreateTask(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Invalid text for task");
        var task = new ToDoItem(_tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1, text);
        _tasks.Add(task);
        return task;
    }

    public bool RemoveTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
            return false;
        return _tasks.Remove(task);
    }

    public bool UpdateTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
            return false;

        task.Completed = !task.Completed;
        return true;
    }
}
