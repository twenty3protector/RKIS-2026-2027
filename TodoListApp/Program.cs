using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        private const int InitialCapacity = 2;
        private const int ResizeMultiplier = 2;
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        private static string firstName = "";
        private static string lastName = "";
        private static int birthYear;

        private static string[] todos = new string[InitialCapacity];
        private static bool[] statuses = new bool[InitialCapacity];
        private static DateTime[] dates = new DateTime[InitialCapacity];
        private static int count = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Работу выполнили Гущин Е.А. и Антонян А.В.");
            ReadProfile();

            while (true)
            {
                Console.Write("Введите команду: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    break;
                }

                string command = input.Trim();
                if (command == "")
                {
                    continue;
                }

                if (command == "help")
                {
                    ShowHelp();
                }
                else if (command == "profile")
                {
                    ShowProfile();
                }
                else if (command.StartsWith("add "))
                {
                    AddTask(command);
                }
                else if (command == "view")
                {
                    ViewTasks();
                }
                else if (command == "exit")
                {
                    Console.WriteLine("До свидания!");
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите help.");
                }
            }
        }

        private static void ReadProfile()
        {
            while (true)
            {
                Console.Write("Введите имя: ");
                firstName = (Console.ReadLine() ?? "").Trim();
                if (firstName != "")
                {
                    break;
                }
                Console.WriteLine("Имя не может быть пустым.");
            }

            while (true)
            {
                Console.Write("Введите фамилию: ");
                lastName = (Console.ReadLine() ?? "").Trim();
                if (lastName != "")
                {
                    break;
                }
                Console.WriteLine("Фамилия не может быть пустой.");
            }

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

            int age = DateTime.Now.Year - birthYear;
            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        }

        private static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help - список команд");
            Console.WriteLine("  profile - данные пользователя");
            Console.WriteLine("  add \"текст\" - добавить задачу");
            Console.WriteLine("  view - показать задачи");
            Console.WriteLine("  exit - выход");
        }

        private static void ShowProfile()
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        private static void AddTask(string command)
        {
            string[] parts = command.Split('"');
            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine("Формат: add \"текст задачи\"");
                return;
            }

            if (count == todos.Length)
            {
                ExpandArrays();
            }

            todos[count] = parts[1];
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
            Console.WriteLine("Задача добавлена.");
        }

        private static void ViewTasks()
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                string statusText = statuses[i] ? "сделано" : "не сделано";
                Console.WriteLine($"{i + 1} {todos[i]} {statusText} {dates[i].ToString(DateFormat)}");
            }
        }

        private static void ExpandArrays()
        {
            int newSize = todos.Length * ResizeMultiplier;
            string[] newTodos = new string[newSize];
            bool[] newStatuses = new bool[newSize];
            DateTime[] newDates = new DateTime[newSize];

            for (int i = 0; i < count; i++)
            {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;
        }
    }
}