namespace ToDoList.Models;

public class ToDoItem(int id, string text)
{
    public int Id { get; } = id;
    public string Text { get; } = text;
    public bool Completed { get; set; }

    public override string ToString()
    {
        return $"{Id}. {Text} - {Completed}";
    }
}
