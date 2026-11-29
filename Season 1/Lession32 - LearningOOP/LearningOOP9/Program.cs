using System;

namespace LearningOOP9
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            #region 对象的引用拷贝

            // var person1 = new Person
            // {
            //     Name = "张三"
            // };
            //
            // Person person2 = person1;
            //
            // person2.Name = "王五";
            //
            // Console.WriteLine(person1.Name);
            // Console.WriteLine(person2.Name);

            #endregion 对象的引用拷贝

            #region 对象浅拷贝

            // Person[] children =
            // {
            //     new Person { Name = "王多米", Age = 3, Sex = '男' },
            //     new Person { Name = "王小鱼", Age = 1, Sex = '女' }
            // };
            //
            // var family = new Family
            // {
            //     Name = "王多鱼的幸福之家",
            //     Dad = new Person { Name = "王多鱼", Age = 34, Sex = '男' },
            //     Mum = new Person { Name = "韩小美", Age = 32, Sex = '女' },
            //     Children = children
            // };
            //
            // // var familyCopy = new Family
            // // {
            // //     Name = family.Name,
            // //     Dad = family.Dad,
            // //     Mum = family.Mum,
            // //     Children = family.Children
            // // };
            //
            // Family familyCopy = family.ShallowCopy();
            //
            // Console.WriteLine($"重新赋值前，Name 是否为同一对象引用：{ReferenceEquals(family.Name, familyCopy.Name)}");
            //
            // familyCopy.Name = "王多鱼的幸福之家（多余版）";
            //
            // Console.WriteLine($"重新赋值后，Name 是否为同一对象引用：{ReferenceEquals(family.Name, familyCopy.Name)}");
            //
            // Console.WriteLine(family.Name);
            // Console.WriteLine(familyCopy.Name);
            //
            // // familyCopy.Dad.Name
            // familyCopy.Dad.Name = "王多鱼多鱼";
            //
            // Console.WriteLine(family.Dad.Name);
            // Console.WriteLine(familyCopy.Dad.Name);

            #endregion 对象浅拷贝

            #region 对象比较（初步）

            // var str1 = "Test";
            // var str2 = "Test";
            //
            // Console.WriteLine($"str1 和 str2 的对象是否相同：{str1.Equals(str2)}");
            // Console.WriteLine($"str1 和 str2 的对象引用是否相同：{ReferenceEquals(str1, str2)}");
            //
            // var str3 = "st";
            // var str4 = $"Te{str3}";
            //
            // Console.WriteLine($"str1 和 str4 的对象是否相同：{str1.Equals(str4)}");
            // Console.WriteLine($"str1 和 str4 的对象引用是否相同：{ReferenceEquals(str1, str4)}");
            // Console.WriteLine($"str2 和 str4 的对象是否相同：{str2.Equals(str4)}");
            // Console.WriteLine($"str2 和 str4 的对象引用是否相同：{ReferenceEquals(str2, str4)}");

            #endregion 对象比较（初步）

            var person1 = new Person
            {
                Name = "张三",
                Age = 18,
                Sex = '男'
            };

            var person2 = new Person
            {
                Name = "小红",
                Age = 20,
                Sex = '女'
            };

            Console.WriteLine($"两个 Person 对象是否相同：{person1.Equals(person2)}");
            Console.WriteLine($"两个 Person 对象引用是否相同：{ReferenceEquals(person1, person2)}");

            var person3 = new Person
            {
                Name = "小红",
                Age = 20,
                Sex = '女'
            };

            // bool result = person3.Equals(person1);

            Console.WriteLine($"两位小红的 Person 对象是否相同：{person2 == person3}");
            Console.WriteLine($"两位小红的 Person 对象引用是否相同：{ReferenceEquals(person2, person3)}");
            Console.WriteLine($"两位小红的 HashCode：{person2.GetHashCode()} 以及 {person3.GetHashCode()}");

            Console.WriteLine($"两个字符串是否相同：{"Test" == "Test"}");

            Console.ReadKey();
        }
    }
}