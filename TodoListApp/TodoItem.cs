namespace TodoListApp
{
    public class TodoItem
    {
        private const int MaxShortTextLength = 30;
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        private string text;
        private TodoStatus status;
        private DateTime lastUpdate;

        public TodoItem(string text)
        {
            this.text = text;
            this.status = TodoStatus.NotStarted;
            this.lastUpdate = DateTime.Now;
        }

        public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
        {
            this.text = text;
            this.status = status;
            this.lastUpdate = lastUpdate;
        }

        public string Text
        {
            get { return text; }
        }

        public TodoStatus Status
        {
            get { return status; }
        }

        public DateTime LastUpdate
        {
            get { return lastUpdate; }
        }

        public void SetStatus(TodoStatus newStatus)
        {
            status = newStatus;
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
            switch (status)
            {
                case TodoStatus.NotStarted:
                    return "Не начато";
                case TodoStatus.InProgress:
                    return "В процессе";
                case TodoStatus.Completed:
                    return "Выполнено";
                case TodoStatus.Postponed:
                    return "Отложено";
                case TodoStatus.Failed:
                    return "Провалено";
                default:
                    return status.ToString();
            }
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