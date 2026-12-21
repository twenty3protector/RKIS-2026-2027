namespace TodoListApp
{
    public class DeleteCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; } = null!;

        public void Execute()
        {
            if (TodoList.Delete(Index))
            {
                FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
                Console.WriteLine($"Задача №{Index + 1} удалена.");
            }
            else
            {
                Console.WriteLine("Задача не найдена.");
            }
        }
    }
}