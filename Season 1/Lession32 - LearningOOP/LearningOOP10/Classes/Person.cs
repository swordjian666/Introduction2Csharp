namespace LearningOOP10.Classes
{
    internal class Person
    {
        public Person()
        {
        }

        public Person(string name, int age, char sex)
        {
            Name = name;
            Age = age;
            Sex = sex;
        }

        public string Name { get; set; }

        public int Age { get; set; }

        public char Sex { get; set; }
    }
}