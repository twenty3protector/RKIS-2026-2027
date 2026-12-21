namespace TodoListApp
{
    public class TodoItem
    {
        private const int MaxShortTextLength = 30;
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        private string text;
        private bool isDone;
        private DateTime lastUpdate;

        public TodoItem(string text)
        {
            this.text = text;
            this.isDone = false;
            this.lastUpdate = DateTime.Now;
        }

        public TodoItem(string text, bool isDone, DateTime lastUpdate)
        {
            this.text = text;
            this.isDone = isDone;
            this.lastUpdate = lastUpdate;
        }

        public string Text
        {
            get { return text; }
        }

        public bool IsDone
        {
            get { return isDone; }
        }

        public DateTime LastUpdate
        {
            get { return lastUpdate; }
        }

        public void MarkDone()
        {
            isDone = true;
            lastUpdate = DateTime.Now;
        }

        public void UpdateText(string newText)
        {
            text = newText;
            lastUpdate = DateTime.Now;
        }

        public string GetShortText()
        {
            string singleLine = text.Replace("\r", "").Replace("\n", " ").Replace("\t", " ");
            if (singleLine.Length <= MaxShortTextLength)
            {
                return singleLine;
            }

            return singleLine.Substring(0, MaxShortTextLength) + "...";
        }

        public string GetStatusText()
        {
            return isDone ? "сделано" : "не сделано";
        }

        public string GetDateText()
        {
            return lastUpdate.ToString(DateFormat);
        }

        public string GetShortInfo()
        {
            return $"{GetShortText()} | {GetStatusText()} | {GetDateText()}";
        }

        public string GetFullInfo()
        {
            return $"Задача:\n{text}\nСтатус: {GetStatusText()}\nДата изменения: {GetDateText()}";
        }
    }
}