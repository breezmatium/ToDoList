using ToDoList.Models;
using ToDoList.Services;

var taskService = new TaskService();

while (true)
{
    Console.Clear();
    Console.Write("""
        1. Create task
        2. Get tasks
        3. Update task
        4. Delete task
        : 
        """);
    string input = Console.ReadLine() ?? "";
    Console.WriteLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    switch (input)
    {
        case "0":
            return;

        case "1":
            Console.Write("Enter name: ");
            string name = Console.ReadLine() ?? "";
            Console.WriteLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name must be filled");
                break;
            }

            taskService.CreateTask(name);
            Console.WriteLine($"Task '{name}' created");
            break;

        case "2":
            PrintTasks(taskService.GetTasks());
            break;

        case "3":
            Console.Write("Enter id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Incorrect id");
                break;
            }
            Console.WriteLine();
            if (!taskService.UpdateTask(id))
            {
                Console.WriteLine("Task not exist");
                break;
            }
            Console.WriteLine("Value changed");
            break;
        case "4":
            Console.Write("Enter id: ");
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Incorrect id");
                break;
            }
            Console.WriteLine();
            if (!taskService.RemoveTask(id))
            {
                Console.WriteLine("Task not exist");
                break;
            }
            Console.WriteLine("Task removed");
            break;
        default:
            Console.WriteLine("Unknown command");
            break;
    }

    Console.Write("\nEnter any key to continue...");
    Console.ReadLine();
}

static void PrintTasks(IReadOnlyList<ToDoItem> tasks)
{
    var output = tasks.Any() ? string.Join("\t\n", tasks) : "Tasks list empty";
    Console.WriteLine(output);
}




