using System.Collections;

namespace TodoListApp
{
    public class TodoList : IEnumerable<TodoItem>
    {
        private List<TodoItem> items = new List<TodoItem>();

        public int Count
        {
            get { return items.Count; }
        }

        public TodoItem? this[int index]
        {
            get
            {
                if (index < 0 || index >= items.Count)
                {
                    return null;
                }

                return items[index];
            }
        }

        public IEnumerator<TodoItem> GetEnumerator()
        {
            foreach (TodoItem item in items)
            {
                yield return item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(TodoItem item)
        {
            items.Add(item);
        }

        public bool Delete(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                return false;
            }

            items.RemoveAt(index);
            return true;
        }

        public TodoItem? GetItem(int index)
        {
            return this[index];
        }

        public bool SetStatus(int index, TodoStatus status)
        {
            TodoItem? item = this[index];
            if (item == null)
            {
                return false;
            }

            item.SetStatus(status);
            return true;
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            int indexWidth = 2;
            int textWidth = "Задача".Length;
            int statusWidth = "Статус".Length;
            int dateWidth = "Дата изменения".Length;

            int number = 1;
            foreach (TodoItem item in this)
            {
                string numStr = number.ToString();
                string shortText = item.GetShortText();
                string statusText = item.GetStatusText();
                string dateText = item.GetDateText();

                if (numStr.Length > indexWidth) indexWidth = numStr.Length;
                if (shortText.Length > textWidth) textWidth = shortText.Length;
                if (statusText.Length > statusWidth) statusWidth = statusText.Length;
                if (dateText.Length > dateWidth) dateWidth = dateText.Length;
                number++;
            }

            string header = BuildRow(showIndex, showStatus, showDate,
                "№", "Задача", "Статус", "Дата изменения",
                indexWidth, textWidth, statusWidth, dateWidth);

            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));

            number = 1;
            foreach (TodoItem item in this)
            {
                string row = BuildRow(showIndex, showStatus, showDate,
                    number.ToString(), item.GetShortText(), item.GetStatusText(), item.GetDateText(),
                    indexWidth, textWidth, statusWidth, dateWidth);
                Console.WriteLine(row);
                number++;
            }
        }

        private string BuildRow(
            bool showIndex, bool showStatus, bool showDate,
            string indexCol, string textCol, string statusCol, string dateCol,
            int indexWidth, int textWidth, int statusWidth, int dateWidth)
        {
            List<string> cols = new List<string>();
            if (showIndex)
            {
                cols.Add(indexCol.PadRight(indexWidth));
            }

            cols.Add(textCol.PadRight(textWidth));

            if (showStatus)
            {
                cols.Add(statusCol.PadRight(statusWidth));
            }

            if (showDate)
            {
                cols.Add(dateCol.PadRight(dateWidth));
            }

            return string.Join(" | ", cols);
        }
    }
}