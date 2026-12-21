using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Работу выполнили Гущин Е.А. и Антонян А.В.");

            FileManager.EnsureDataDirectory(FileManager.DataDirectory);

            Profile profile = LoadOrCreateProfile();
            TodoList todoList = LoadOrCreateTodoList();

            while (true)
            {
                Console.Write("Введите команду: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    break;
                }

                ICommand? command = CommandParser.Parse(input, todoList, profile);
                if (command == null)
                {
                    continue;
                }

                command.Execute();
                if (command is ExitCommand)
                {
                    break;
                }
            }
        }

        private static Profile LoadOrCreateProfile()
        {
            Profile? loaded = FileManager.LoadProfile(FileManager.ProfileFilePath);
            if (loaded != null)
            {
                Console.WriteLine($"Загружен профиль: {loaded.GetInfo()}");
                return loaded;
            }

            string firstName;
            while (true)
            {
                Console.Write("Введите имя: ");
                string? rawFirst = Console.ReadLine();
                if (rawFirst == null)
                {
                    firstName = "";
                    break;
                }

                firstName = rawFirst.Trim();
                if (firstName != "")
                {
                    break;
                }

                Console.WriteLine("Имя не может быть пустым.");
            }

            string lastName;
            while (true)
            {
                Console.Write("Введите фамилию: ");
                string? rawLast = Console.ReadLine();
                if (rawLast == null)
                {
                    lastName = "";
                    break;
                }

                lastName = rawLast.Trim();
                if (lastName != "")
                {
                    break;
                }

                Console.WriteLine("Фамилия не может быть пустой.");
            }

            int birthYear;
            while (true)
            {
                Console.Write("Введите год рождения: ");
                string? yearInput = Console.ReadLine();
                if (int.TryParse(yearInput, out birthYear) && birthYear > 1900 && birthYear <= DateTime.Now.Year)
                {
                    break;
                }

                Console.WriteLine("Введите корректный год рождения.");
            }

            Profile profile = new Profile(firstName, lastName, birthYear);
            FileManager.SaveProfile(profile, FileManager.ProfileFilePath);
            Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
            return profile;
        }

        private static TodoList LoadOrCreateTodoList()
        {
            if (!File.Exists(FileManager.TodoFilePath))
            {
                TodoList emptyList = new TodoList();
                FileManager.SaveTodos(emptyList, FileManager.TodoFilePath);
                return emptyList;
            }

            TodoList loaded = FileManager.LoadTodos(FileManager.TodoFilePath);
            Console.WriteLine($"Загружено задач: {loaded.Count}");
            return loaded;
        }
    }
}