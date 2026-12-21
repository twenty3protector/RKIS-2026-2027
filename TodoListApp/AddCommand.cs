namespace TodoListApp
{
    public class AddCommand : ICommand
    {
        private const string MultilineEndMarker = "!end";

        public bool IsMultiline { get; set; }
        public string Text { get; set; } = "";
        public TodoList TodoList { get; set; } = null!;

        public void Execute()
        {
            string? taskText = IsMultiline ? ReadMultilineText() : Text;
            if (taskText == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Пустая задача не добавлена.");
                return;
            }

            TodoList.Add(new TodoItem(taskText));
            FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
            Console.WriteLine("Задача добавлена.");
        }

        private string? ReadMultilineText()
        {
            Console.WriteLine($"Многострочный режим. Введите {MultilineEndMarker} для завершения:");
            List<string> lines = new List<string>();

            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line == null)
                {
                    return null;
                }

                if (line.Trim() == MultilineEndMarker)
                {
                    return string.Join("\n", lines);
                }

                lines.Add(line);
            }
        }
    }
}