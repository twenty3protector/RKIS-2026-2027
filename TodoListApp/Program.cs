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

            Profile profile = CreateProfile();
            TodoList todoList = new TodoList();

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

        private static Profile CreateProfile()
        {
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
            Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
            return profile;
        }
    }
}