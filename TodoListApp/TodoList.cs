namespace TodoListApp
{
    public class TodoList
    {
        private const int InitialCapacity = 2;
        private const int ResizeMultiplier = 2;

        private TodoItem[] items = new TodoItem[InitialCapacity];
        private int count = 0;

        public int Count
        {
            get { return count; }
        }

        public void Add(TodoItem item)
        {
            if (count == items.Length)
            {
                IncreaseArray();
            }

            items[count] = item;
            count++;
        }

        public bool Delete(int index)
        {
            if (index < 0 || index >= count)
            {
                return false;
            }

            for (int i = index; i < count - 1; i++)
            {
                items[i] = items[i + 1];
            }

            count--;
            items[count] = null!;
            return true;
        }

        public TodoItem? GetItem(int index)
        {
            if (index < 0 || index >= count)
            {
                return null;
            }

            return items[index];
        }

        public void View(bool showIndex, bool showStatus, bool showDate)
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            int indexWidth = 2;
            int textWidth = "Задача".Length;
            int statusWidth = "Статус".Length;
            int dateWidth = "Дата изменения".Length;

            for (int i = 0; i < count; i++)
            {
                string numStr = (i + 1).ToString();
                string shortText = items[i].GetShortText();
                string statusText = items[i].GetStatusText();
                string dateText = items[i].GetDateText();

                if (numStr.Length > indexWidth) indexWidth = numStr.Length;
                if (shortText.Length > textWidth) textWidth = shortText.Length;
                if (statusText.Length > statusWidth) statusWidth = statusText.Length;
                if (dateText.Length > dateWidth) dateWidth = dateText.Length;
            }

            string header = BuildRow(showIndex, showStatus, showDate,
                "№", "Задача", "Статус", "Дата изменения",
                indexWidth, textWidth, statusWidth, dateWidth);

            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));

            for (int i = 0; i < count; i++)
            {
                string row = BuildRow(showIndex, showStatus, showDate,
                    (i + 1).ToString(), items[i].GetShortText(), items[i].GetStatusText(), items[i].GetDateText(),
                    indexWidth, textWidth, statusWidth, dateWidth);
                Console.WriteLine(row);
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

        private void IncreaseArray()
        {
            int newSize = items.Length * ResizeMultiplier;
            TodoItem[] newItems = new TodoItem[newSize];

            for (int i = 0; i < count; i++)
            {
                newItems[i] = items[i];
            }

            items = newItems;
        }
    }
}