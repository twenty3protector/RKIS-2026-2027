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