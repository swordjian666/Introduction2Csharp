using System;

namespace Test
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // string str1 = null;
            // var str2 = "Test";
            // var isEqual = str1.Equals(str2);
            // var isReferenceEqual = ReferenceEquals(str1, str2);
            //
            // Console.WriteLine(isEqual);
            // Console.WriteLine(isReferenceEqual);

            string str1 = null;
            var isEqual = "Test".Equals(str1);
            // var isReferenceEqual = ReferenceEquals(str1, "test");
            //
            // Console.WriteLine(isEqual);
            // Console.WriteLine(isReferenceEqual);

            object objStr = null;
            string str = objStr as string;
        }
    }
}