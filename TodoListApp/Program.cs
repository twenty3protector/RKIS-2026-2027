using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        private const string MultilineEndMarker = "!end";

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
                    Console.WriteLine(profile.GetInfo());
                }
                else if (command == "add" || command.StartsWith("add "))
                {
                    AddTask(command, todoList);
                }
                else if (command == "view" || command.StartsWith("view "))
                {
                    ViewTasks(command, todoList);
                }
                else if (command.StartsWith("read "))
                {
                    ReadTask(command, todoList);
                }
                else if (command.StartsWith("done "))
                {
                    MarkDone(command, todoList);
                }
                else if (command.StartsWith("delete "))
                {
                    DeleteTask(command, todoList);
                }
                else if (command.StartsWith("update "))
                {
                    UpdateTask(command, todoList);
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

        private static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help - список команд");
            Console.WriteLine("  profile - данные пользователя");
            Console.WriteLine("  add \"текст\" - добавить задачу");
            Console.WriteLine("  add --multiline (-m) - добавить многострочную задачу (завершение: !end)");
            Console.WriteLine("  view [--index|-i] [--status|-s] [--update-date|-d] [--all|-a] - показать задачи");
            Console.WriteLine("  read <номер> - прочитать полный текст задачи");
            Console.WriteLine("  done <номер> - отметить задачу выполненной");
            Console.WriteLine("  delete <номер> - удалить задачу");
            Console.WriteLine("  update <номер> \"новый текст\" - изменить текст задачи");
            Console.WriteLine("  exit - выход");
        }

        private static void AddTask(string command, TodoList todoList)
        {
            string args = command.Length > 3 ? command.Substring(3).Trim() : "";
            string taskText;

            if (args == "--multiline" || args == "-m" || args == "--multi-line")
            {
                taskText = ReadMultilineText();
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Пустая задача не добавлена.");
                    return;
                }
            }
            else
            {
                string? extracted = ExtractQuotedText(args);
                if (string.IsNullOrWhiteSpace(extracted))
                {
                    Console.WriteLine("Формат: add \"текст задачи\" или add -m");
                    return;
                }

                taskText = extracted;
            }

            todoList.Add(new TodoItem(taskText));
            Console.WriteLine("Задача добавлена.");
        }

        private static string ReadMultilineText()
        {
            Console.WriteLine($"Многострочный режим. Введите {MultilineEndMarker} для завершения:");
            StringBuilder sb = new StringBuilder();

            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line == null || line.Trim() == MultilineEndMarker)
                {
                    break;
                }

                if (sb.Length > 0)
                {
                    sb.Append('\n');
                }
                sb.Append(line);
            }

            return sb.ToString();
        }

        private static string? ExtractQuotedText(string text)
        {
            string trimmed = text.Trim();
            if (trimmed.Length < 2 || !trimmed.StartsWith("\"") || !trimmed.EndsWith("\""))
            {
                return null;
            }

            return trimmed.Substring(1, trimmed.Length - 2);
        }

        private static void ViewTasks(string command, TodoList todoList)
        {
            bool showIndex = false;
            bool showStatus = false;
            bool showDate = false;

            string args = command.Length > 4 ? command.Substring(4).Trim() : "";
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string rawToken in tokens)
            {
                string token = rawToken.ToLower();
                if (token == "--index")
                {
                    showIndex = true;
                }
                else if (token == "--status")
                {
                    showStatus = true;
                }
                else if (token == "--update-date")
                {
                    showDate = true;
                }
                else if (token == "--all")
                {
                    showIndex = true;
                    showStatus = true;
                    showDate = true;
                }
                else if (token.StartsWith("-") && !token.StartsWith("--") && token.Length > 1)
                {
                    for (int i = 1; i < token.Length; i++)
                    {
                        char ch = token[i];
                        if (ch == 'i') showIndex = true;
                        else if (ch == 's') showStatus = true;
                        else if (ch == 'd') showDate = true;
                        else if (ch == 'a') { showIndex = true; showStatus = true; showDate = true; }
                        else
                        {
                            Console.WriteLine($"Неизвестный флаг: -{ch}");
                            return;
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Неизвестный флаг: {token}");
                    return;
                }
            }

            todoList.View(showIndex, showStatus, showDate);
        }

        private static void ReadTask(string command, TodoList todoList)
        {
            string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !TryParseIndex(parts[1], out int index))
            {
                Console.WriteLine("Формат: read <номер>");
                return;
            }

            TodoItem? item = todoList.GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            Console.WriteLine(item.GetFullInfo());
        }

        private static void MarkDone(string command, TodoList todoList)
        {
            string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !TryParseIndex(parts[1], out int index))
            {
                Console.WriteLine("Формат: done <номер>");
                return;
            }

            TodoItem? item = todoList.GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            item.MarkDone();
            Console.WriteLine($"Задача №{index + 1} отмечена выполненной.");
        }

        private static void DeleteTask(string command, TodoList todoList)
        {
            string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !TryParseIndex(parts[1], out int index))
            {
                Console.WriteLine("Формат: delete <номер>");
                return;
            }

            if (todoList.Delete(index))
            {
                Console.WriteLine($"Задача №{index + 1} удалена.");
            }
            else
            {
                Console.WriteLine("Задача не найдена.");
            }
        }

        private static void UpdateTask(string command, TodoList todoList)
        {
            string args = command.Substring(6).Trim();
            int firstQuote = args.IndexOf('"');
            if (firstQuote <= 0)
            {
                Console.WriteLine("Формат: update <номер> \"новый текст\"");
                return;
            }

            string numberPart = args.Substring(0, firstQuote).Trim();
            string? newText = ExtractQuotedText(args.Substring(firstQuote));
            if (string.IsNullOrWhiteSpace(newText) || !TryParseIndex(numberPart, out int index))
            {
                Console.WriteLine("Формат: update <номер> \"новый текст\"");
                return;
            }

            TodoItem? item = todoList.GetItem(index);
            if (item == null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            item.UpdateText(newText);
            Console.WriteLine($"Задача №{index + 1} обновлена.");
        }

        private static bool TryParseIndex(string text, out int index)
        {
            index = -1;
            if (!int.TryParse(text, out int number) || number < 1)
            {
                return false;
            }

            index = number - 1;
            return true;
        }
    }
}