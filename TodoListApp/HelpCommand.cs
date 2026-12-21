namespace TodoListApp
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help - список команд");
            Console.WriteLine("  profile - данные пользователя");
            Console.WriteLine("  add \"текст\" - добавить задачу");
            Console.WriteLine("  add --multiline (-m) - добавить многострочную задачу (завершение: !end)");
            Console.WriteLine("  view [--index|-i] [--status|-s] [--update-date|-d] [--all|-a] - показать задачи");
            Console.WriteLine("  read <номер> - прочитать полный текст задачи");
            Console.WriteLine("  status <номер> <статус> - изменить статус (NotStarted, InProgress, Completed, Postponed, Failed)");
            Console.WriteLine("  delete <номер> - удалить задачу");
            Console.WriteLine("  update <номер> \"новый текст\" - изменить текст задачи");
            Console.WriteLine("  exit - выход");
        }
    }
}