namespace TodoListApp
{
    public class Profile
    {
        private string firstName;
        private string lastName;
        private int birthYear;

        public Profile(string firstName, string lastName, int birthYear)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.birthYear = birthYear;
        }

        public string FirstName
        {
            get { return firstName; }
        }

        public string LastName
        {
            get { return lastName; }
        }

        public int BirthYear
        {
            get { return birthYear; }
        }

        public string GetInfo()
        {
            int age = DateTime.Now.Year - birthYear;
            return $"{firstName} {lastName}, возраст {age}";
        }
    }
}