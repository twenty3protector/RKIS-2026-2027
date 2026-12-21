namespace TodoListApp
{
    public class DoneCommand : ICommand
    {
        public int Index { get; set; }
        public TodoList TodoList { get; set; } = null!;

        public void Execute()
        {
            TodoItem? item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            item.MarkDone();
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine($"Задача №{Index + 1} отмечена выполненной.");
        }
    }
}