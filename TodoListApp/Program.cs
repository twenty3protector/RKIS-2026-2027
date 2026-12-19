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

            Console.Write("Введите имя: ");
            string firstName = (Console.ReadLine() ?? "").Trim();

            Console.Write("Введите фамилию: ");
            string lastName = (Console.ReadLine() ?? "").Trim();

            Console.Write("Введите год рождения: ");
            int birthYear;
            if (!int.TryParse(Console.ReadLine(), out birthYear) || birthYear < 1900 || birthYear > DateTime.Now.Year)
            {
                Console.WriteLine("Введите корректный год рождения.");
                return;
            }

            int age = DateTime.Now.Year - birthYear;
            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

            string[] todos = new string[2];
            int count = 0;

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
                    Console.WriteLine("Доступные команды:");
                    Console.WriteLine("  help - список команд");
                    Console.WriteLine("  profile - данные пользователя");
                    Console.WriteLine("  add \"текст\" - добавить задачу");
                    Console.WriteLine("  view - показать задачи");
                    Console.WriteLine("  exit - выход");
                }
                else if (command == "profile")
                {
                    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
                }
                else if (command.StartsWith("add "))
                {
                    string[] parts = command.Split('"');
                    if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
                    {
                        Console.WriteLine("Формат: add \"текст задачи\"");
                        continue;
                    }

                    if (count == todos.Length)
                    {
                        string[] newTodos = new string[todos.Length * 2];
                        for (int i = 0; i < todos.Length; i++)
                        {
                            newTodos[i] = todos[i];
                        }
                        todos = newTodos;
                    }

                    todos[count] = parts[1];
                    count++;
                    Console.WriteLine("Задача добавлена.");
                }
                else if (command == "view")
                {
                    if (count == 0)
                    {
                        Console.WriteLine("Список задач пуст.");
                        continue;
                    }

                    for (int i = 0; i < count; i++)
                    {
                        if (!string.IsNullOrEmpty(todos[i]))
                        {
                            Console.WriteLine($"{i + 1}. {todos[i]}");
                        }
                    }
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
    }
}