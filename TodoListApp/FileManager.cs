using System.Globalization;
using System.Text;

namespace TodoListApp
{
    public static class FileManager
    {
        private const string TodoHeader = "Index;Text;Status;LastUpdate";
        private const string IsoDateFormat = "yyyy-MM-ddTHH:mm:ss";

        public static string DataDirectory
        {
            get { return "data"; }
        }

        public static string ProfileFilePath
        {
            get { return Path.Combine(DataDirectory, "profile.txt"); }
        }

        public static string TodoFilePath
        {
            get { return Path.Combine(DataDirectory, "todo.csv"); }
        }

        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            string[] lines =
            {
                profile.FirstName,
                profile.LastName,
                profile.BirthYear.ToString(CultureInfo.InvariantCulture)
            };

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public static Profile? LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length < 3
                || string.IsNullOrWhiteSpace(lines[0])
                || string.IsNullOrWhiteSpace(lines[1])
                || !int.TryParse(lines[2], out int birthYear)
                || birthYear <= 1900
                || birthYear > DateTime.Now.Year)
            {
                return null;
            }

            return new Profile(lines[0], lines[1], birthYear);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            List<string> lines = new List<string>();
            lines.Add(TodoHeader);

            int index = 0;
            foreach (TodoItem item in todos)
            {
                string escapedText = EscapeCsv(item.Text);
                string statusText = item.Status.ToString();
                string dateText = item.LastUpdate.ToString(IsoDateFormat, CultureInfo.InvariantCulture);

                lines.Add($"{index};\"{escapedText}\";{statusText};{dateText}");
                index++;
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList todos = new TodoList();
            if (!File.Exists(filePath))
            {
                return todos;
            }

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            for (int i = 1; i < lines.Length; i++)
            {
                TodoItem? item = ParseTodoLine(lines[i]);
                if (item != null)
                {
                    todos.Add(item);
                }
            }

            return todos;
        }

        private static TodoItem? ParseTodoLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            int firstSep = line.IndexOf(';');
            int lastSep = line.LastIndexOf(';');
            if (firstSep < 0 || lastSep <= firstSep)
            {
                return null;
            }

            int statusSep = line.LastIndexOf(';', lastSep - 1);
            if (statusSep <= firstSep)
            {
                return null;
            }

            string textPart = line.Substring(firstSep + 1, statusSep - firstSep - 1);
            string statusPart = line.Substring(statusSep + 1, lastSep - statusSep - 1);
            string datePart = line.Substring(lastSep + 1);

            if (textPart.Length < 2 || !textPart.StartsWith("\"") || !textPart.EndsWith("\""))
            {
                return null;
            }

            if (int.TryParse(statusPart, out _))
            {
                return null;
            }

            TodoStatus status;
            try
            {
                status = Enum.Parse<TodoStatus>(statusPart, true);
                if (!Enum.IsDefined(typeof(TodoStatus), status))
                {
                    return null;
                }
            }
            catch (ArgumentException)
            {
                return null;
            }

            if (!DateTime.TryParseExact(datePart, IsoDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastUpdate))
            {
                return null;
            }

            string text = UnescapeCsv(textPart.Substring(1, textPart.Length - 2));
            return new TodoItem(text, status, lastUpdate);
        }

        private static string EscapeCsv(string text)
        {
            return text.Replace("\r", "").Replace("\"", "\"\"").Replace("\n", "\\n");
        }

        private static string UnescapeCsv(string text)
        {
            return text.Replace("\\n", "\n").Replace("\"\"", "\"");
        }
    }
}