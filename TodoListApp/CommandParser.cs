namespace TodoListApp
{
    public static class CommandParser
    {
        public static ICommand? Parse(string inputString, TodoList todoList, Profile profile)
        {
            string input = (inputString ?? "").Trim();
            if (input == "")
            {
                return null;
            }

            int spaceIndex = input.IndexOf(' ');
            string commandName = (spaceIndex < 0 ? input : input.Substring(0, spaceIndex)).ToLower();
            string args = spaceIndex < 0 ? "" : input.Substring(spaceIndex + 1).Trim();

            switch (commandName)
            {
                case "help":
                    return new HelpCommand();
                case "exit":
                    return new ExitCommand();
                case "profile":
                    return new ProfileCommand { Profile = profile };
                case "add":
                    return ParseAdd(args, todoList);
                case "view":
                    return ParseView(args, todoList);
                case "read":
                    return ParseRead(args, todoList);
                case "status":
                    return ParseStatus(args, todoList);
                case "delete":
                    return ParseDelete(args, todoList);
                case "update":
                    return ParseUpdate(args, todoList);
                default:
                    Console.WriteLine("Неизвестная команда. Введите help.");
                    return null;
            }
        }

        private static ICommand? ParseAdd(string args, TodoList todoList)
        {
            if (args == "--multiline" || args == "-m" || args == "--multi-line")
            {
                return new AddCommand
                {
                    IsMultiline = true,
                    TodoList = todoList
                };
            }

            string? text = ExtractQuotedText(args);
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Формат: add \"текст задачи\" или add -m");
                return null;
            }

            return new AddCommand
            {
                IsMultiline = false,
                Text = text,
                TodoList = todoList
            };
        }

        private static ICommand? ParseView(string args, TodoList todoList)
        {
            ViewCommand command = new ViewCommand { TodoList = todoList };
            string[] tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string rawToken in tokens)
            {
                string token = rawToken.ToLower();
                if (token == "--index")
                {
                    command.ShowIndex = true;
                }
                else if (token == "--status")
                {
                    command.ShowStatus = true;
                }
                else if (token == "--update-date")
                {
                    command.ShowDate = true;
                }
                else if (token == "--all")
                {
                    command.ShowIndex = true;
                    command.ShowStatus = true;
                    command.ShowDate = true;
                }
                else if (token.StartsWith("-") && !token.StartsWith("--") && token.Length > 1)
                {
                    for (int i = 1; i < token.Length; i++)
                    {
                        char ch = token[i];
                        if (ch == 'i') command.ShowIndex = true;
                        else if (ch == 's') command.ShowStatus = true;
                        else if (ch == 'd') command.ShowDate = true;
                        else if (ch == 'a')
                        {
                            command.ShowIndex = true;
                            command.ShowStatus = true;
                            command.ShowDate = true;
                        }
                        else
                        {
                            Console.WriteLine($"Неизвестный флаг: -{ch}");
                            return null;
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Неизвестный флаг: {token}");
                    return null;
                }
            }

            return command;
        }

        private static ICommand? ParseRead(string args, TodoList todoList)
        {
            if (!TryParseIndex(args, out int index))
            {
                Console.WriteLine("Формат: read <номер>");
                return null;
            }

            return new ReadCommand { Index = index, TodoList = todoList };
        }

        private static ICommand? ParseStatus(string args, TodoList todoList)
        {
            string[] parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !TryParseIndex(parts[0], out int index))
            {
                Console.WriteLine("Формат: status <номер> <NotStarted|InProgress|Completed|Postponed|Failed>");
                return null;
            }

            if (int.TryParse(parts[1], out _)
                || !Enum.TryParse<TodoStatus>(parts[1], true, out TodoStatus status)
                || !Enum.IsDefined(typeof(TodoStatus), status))
            {
                Console.WriteLine("Неизвестный статус. Доступные: NotStarted, InProgress, Completed, Postponed, Failed.");
                return null;
            }

            return new StatusCommand
            {
                Index = index,
                Status = status,
                TodoList = todoList
            };
        }

        private static ICommand? ParseDelete(string args, TodoList todoList)
        {
            if (!TryParseIndex(args, out int index))
            {
                Console.WriteLine("Формат: delete <номер>");
                return null;
            }

            return new DeleteCommand { Index = index, TodoList = todoList };
        }

        private static ICommand? ParseUpdate(string args, TodoList todoList)
        {
            int firstQuote = args.IndexOf('"');
            if (firstQuote <= 0)
            {
                Console.WriteLine("Формат: update <номер> \"новый текст\"");
                return null;
            }

            string numberPart = args.Substring(0, firstQuote).Trim();
            string? newText = ExtractQuotedText(args.Substring(firstQuote));
            if (string.IsNullOrWhiteSpace(newText) || !TryParseIndex(numberPart, out int index))
            {
                Console.WriteLine("Формат: update <номер> \"новый текст\"");
                return null;
            }

            return new UpdateCommand
            {
                Index = index,
                Text = newText,
                TodoList = todoList
            };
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

        private static bool TryParseIndex(string text, out int index)
        {
            index = -1;
            if (!int.TryParse(text.Trim(), out int number) || number < 1)
            {
                return false;
            }

            index = number - 1;
            return true;
        }
    }
}