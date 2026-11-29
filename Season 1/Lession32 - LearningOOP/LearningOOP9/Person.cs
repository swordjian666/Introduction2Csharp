namespace LearningOOP9
{
    internal class Person
    {
        public string Name { get; set; }

        public int Age { get; set; }

        public char Sex { get; set; }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            // if (obj == null)
            // {
            //     return false;
            // }

            var target = obj as Person;
            if (target == null)
            {
                return false;
            }

            if (Age != target.Age ||
                Sex != target.Sex)
            {
                return false;
            }

            return ReferenceEquals(Name, target.Name) ||
                   (Name != null && Name.Equals(target.Name));
        }

        // public bool Equals(Person person) => Equals((object)person);
        // public bool Equals(Person person) => Equals(person as object);

        public bool Equals(Person person)
        {
            if (ReferenceEquals(this, person))
            {
                return true;
            }

            if (person == null)
            {
                return false;
            }

            if (Age != person.Age ||
                Sex != person.Sex)
            {
                return false;
            }

            return ReferenceEquals(Name, person.Name) ||
                   (Name != null && Name.Equals(person.Name));
        }

        public override int GetHashCode()
        {
            int result = 0;

            if (Name == null)
            {
                result += 3;
            }
            else
            {
                var splitChars = Name.ToCharArray();
                foreach (char splitChar in splitChars)
                {
                    result += splitChar + 3;
                }
            }

            result += Age + 10;
            result += Sex == '男' ? 1 : 0;

            return result;
        }

        public static bool operator ==(Person person1, Person person2)
        {
            if (ReferenceEquals(person1, person2))
            {
                return true;
            }

            if ((object)person1 == null ||
                (object)person2 == null)
            {
                return false;
            }

            return person1.Equals(person2);
        }

        public static bool operator !=(Person person1, Person person2)
            => !(person1 == person2);
    }
}