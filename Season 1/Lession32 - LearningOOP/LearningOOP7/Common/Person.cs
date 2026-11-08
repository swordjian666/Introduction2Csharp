using System;

namespace LearningOOP7.Common
{
    internal class Person
    {
        public string Name { get; set; }
        
        public virtual int Age { get; internal set; }
        
        public virtual char Sex  { get; set; }

        public virtual void SayHello()
        {
            Console.WriteLine($"你好，我是{Name}。");
        }
    }
}