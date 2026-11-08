using System;

namespace LearningOOP7.Common
{
    internal class Worker : Person
    {
        private int _age;

        public override int Age
        {
            get => _age;
            internal set
            {
                if (value < 18 || value > 60)
                {
                    _age = 18;
                    return;
                }

                _age = value;
            }
        }

        private char _sex;

        public override char Sex
        {
            get => _sex;
            set
            {
                if (value != '男' && value != '女')
                {
                    return;
                }

                _sex = value;
            }
        }

        internal new virtual void SayHello()
        {
            Console.WriteLine("这是工人类。");
            Console.WriteLine($"我是{Name}，今年{Age}岁了。");
        }
    }
}