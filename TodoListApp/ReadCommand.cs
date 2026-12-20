namespace TodoListApp
{
    public class ReadCommand : ICommand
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

            Console.WriteLine(item.GetFullInfo());
        }
    }
}