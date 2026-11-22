namespace OOPConclusions.Classes
{
    internal class Student : Person
    {
        private string _firstName;

        public override string FirstName
        {
            get => _firstName;
            set => _firstName = value;
        }
        
        public override string LastName { get; set; }

        public override int Age { get; }
    }
}