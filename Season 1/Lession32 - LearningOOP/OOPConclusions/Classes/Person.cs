namespace OOPConclusions.Classes
{
    internal abstract class Person
    {
        public virtual string FirstName { get; set; }
        public virtual string LastName { get; set; }
        public abstract int Age { get;  }
    }
}