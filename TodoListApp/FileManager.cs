using System.Globalization;
using System.Text;

namespace TodoListApp
{
    public static class FileManager
    {
        private const string TodoHeader = "Index;Text;IsDone;LastUpdate";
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

            for (int i = 0; i < todos.Count; i++)
            {
                TodoItem? item = todos.GetItem(i);
                if (item == null)
                {
                    continue;
                }

                string escapedText = EscapeCsv(item.Text);
                string isDoneText = item.IsDone ? "true" : "false";
                string dateText = item.LastUpdate.ToString(IsoDateFormat, CultureInfo.InvariantCulture);

                lines.Add($"{i};\"{escapedText}\";{isDoneText};{dateText}");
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

            if (!bool.TryParse(statusPart, out bool isDone))
            {
                return null;
            }

            if (!DateTime.TryParseExact(datePart, IsoDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastUpdate))
            {
                return null;
            }

            string text = UnescapeCsv(textPart.Substring(1, textPart.Length - 2));
            return new TodoItem(text, isDone, lastUpdate);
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