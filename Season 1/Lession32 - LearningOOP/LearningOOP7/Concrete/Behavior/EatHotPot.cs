using System;
using LearningOOP7.Basic;
using LearningOOP7.Basic.Behavior;

namespace LearningOOP7.Concrete.Behavior
{
    internal class EatHotPot : EatHotPotBase
    {
        public EatHotPot(string founderName)
            : base(founderName)
        {
        }

        /// <summary>
        /// 大家用的火锅
        /// </summary>
        private HotPotBase _current;

        public override void TakeAHotPot(HotPotBase hotPotBase)
        {
            if (hotPotBase == null)
            {
                Console.WriteLine("火锅都没有，吃了个寂寞！");
                return;
            }

            Console.WriteLine("小刘拿来了火锅");
            _current = hotPotBase;
        }

        public override void TakeVegetables(string[] vegetables)
        {
            if (vegetables == null ||
                vegetables.Length < 1)
            {
                Console.WriteLine("一边去，啥都不拿，你来吃啥了！？");
                return;
            }

            Console.WriteLine("张三拿来了蔬菜：");

            foreach (var vegetable in vegetables)
            {
                Console.Write($"{vegetable}  ");
            }

            Console.WriteLine();
        }

        public override void TakeMeats(string[] meats)
        {
            if (meats == null ||
                meats.Length < 1)
            {
                Console.WriteLine("一边去，啥都不拿，你的胆子真大！");
                return;
            }

            Console.WriteLine("王五拿来了肉卷和火锅丸子：");

            foreach (var meat in meats)
            {
                Console.Write($"{meat}  ");
            }

            Console.WriteLine();
        }

        public override void TakeDippingSauce(string[] dippingSauce)
        {
            if (dippingSauce == null ||
                dippingSauce.Length < 1)
            {
                Console.WriteLine("啥也不说了，待会儿喝汤都是白开水的味道～");
                return;
            }

            Console.WriteLine("张小美拿来了火锅底料与蘸料：");

            foreach (var dipping in dippingSauce)
            {
                Console.Write($"{dipping}  ");
            }

            Console.WriteLine();
        }

        public override void Eat()
        {
            if (_current == null)
            {
                Console.WriteLine("散了散了，没锅怎么吃？？？！！！");
                return;
            }

            // 给火锅通电
            _current.PlugIn();

            // 启动火锅，调到 3 档火力
            _current.Run(3);

            // 下菜。。。。。。

            Console.WriteLine($"大家：感谢{FounderName}举办的火锅 Party");
            Console.WriteLine("（内心 OS：白吃我们的，还得感谢你，呵呵了）");
        }

        public override string ToString() => $"{FounderName}组的火锅局";

        // public string Test()
        // {
        //     string input = Console.ReadLine();
        //
        //     if (input == "ex")
        //     {
        //         throw new System.NotImplementedException();
        //     }
        //
        //     // return string.Empty;
        //
        //     throw new System.NotImplementedException();
        // }
    }
}