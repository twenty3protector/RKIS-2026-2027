namespace TodoListApp
{
    public class ProfileCommand : ICommand
    {
        public Profile Profile { get; set; } = null!;

        public void Execute()
        {
            FileManager.SaveProfile(Profile, FileManager.ProfileFilePath);
            Console.WriteLine(Profile.GetInfo());
        }
    }
}