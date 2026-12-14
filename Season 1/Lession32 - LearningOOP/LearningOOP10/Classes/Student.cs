namespace LearningOOP10.Classes
{
    internal class Student : Person
    {
        public Student(string studentId, string schoolName)
        {
            StudentId = studentId;
            SchoolName = schoolName;
        }

        public Student(string name, string studentId, string schoolName)
            : this(studentId, schoolName)
        {
            base.Name = name;
        }

        public Student(string name, int age, char sex, string studentId)
            : base(name, age, sex)
        {
            StudentId = studentId;
        }
        
        public string StudentId { get; set; }
        
        public string SchoolName { get; set; }
    }
}