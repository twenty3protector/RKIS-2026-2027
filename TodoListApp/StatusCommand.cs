namespace TodoListApp
{
    public class StatusCommand : ICommand
    {
        public int Index { get; set; }
        public TodoStatus Status { get; set; }
        public TodoList TodoList { get; set; } = null!;

        public void Execute()
        {
            if (TodoList.SetStatus(Index, Status))
            {
                FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
                Console.WriteLine($"Статус задачи №{Index + 1} изменён.");
            }
            else
            {
                Console.WriteLine("Задача не найдена.");
            }
        }
    }
}