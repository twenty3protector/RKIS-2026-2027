namespace TodoListApp
{
    public class UpdateCommand : ICommand
    {
        public int Index { get; set; }
        public string Text { get; set; } = "";
        public TodoList TodoList { get; set; } = null!;

        public void Execute()
        {
            TodoItem? item = TodoList.GetItem(Index);
            if (item == null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            item.UpdateText(Text);
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine($"Задача №{Index + 1} обновлена.");
        }
    }
}