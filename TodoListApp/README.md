# TodoListApp

Консольное приложение для работы со списком задач на C#.
Выполнили: Гущин Е.А. и Антонян А.В., группа 2122.

## Архитектура
- Модели: `Profile.cs`, `TodoItem.cs`, `TodoList.cs`
- Команды (`ICommand`): `AddCommand`, `ViewCommand`, `ReadCommand`, `DoneCommand`, `DeleteCommand`, `UpdateCommand`, `ProfileCommand`, `HelpCommand`, `ExitCommand`
- Разбор команд: `CommandParser.cs`

## Команды
- `help` — список доступных команд
- `profile` — вывод данных пользователя
- `add "текст"` — добавить задачу
- `add -m` / `add --multiline` — многострочный ввод задачи (завершение `!end`)
- `view` — показать задачи таблицей (флаги: `-i`/`--index`, `-s`/`--status`, `-d`/`--update-date`, `-a`/`--all`)
- `read <номер>` — показать полный текст задачи
- `done <номер>` — отметить задачу выполненной
- `delete <номер>` — удалить задачу
- `update <номер> "новый текст"` — изменить текст задачи
- `exit` — выход из программы