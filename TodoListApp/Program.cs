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
        }
    }
}