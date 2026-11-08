using System;
using LearningOOP7.Basic;
using LearningOOP7.Basic.Behavior;
using LearningOOP7.Common;
using LearningOOP7.Concrete;
using LearningOOP7.Concrete.Behavior;

namespace LearningOOP7
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            #region 上节课的

            // var worker = new Worker
            // {
            //     Name = "王工",
            //     Age = 17,
            //     Sex = '男'
            // };
            //
            // worker.SayHello();
            
            // var pureWorker2 = new Worker2();
            // pureWorker2.SayHello();
            //
            // Worker worker = pureWorker2;
            // worker.SayHello();
            //
            // Person workerPerson = pureWorker2;
            // workerPerson.SayHello();
            //
            // Console.ReadKey();

            #endregion 上节课的

            #region 吃火锅
            // var hotPotBase = new HotPotBase();
            // HotPotBase hotPot = new HotPot();
            // hotPot.PlugIn();

            // 搞个火锅 Party（蹭别人的，别告诉他们，嘻嘻）
            // EatHotPotBase hotPotParty = new EatHotPot("王多鱼");
            //
            // // 搞个火锅
            // HotPotBase hotPot = new HotPot();
            // // 带上火锅
            // hotPotParty.TakeAHotPot(hotPot);
            //
            // // 整点蔬菜
            // string[] vegetables = { "小白菜", "娃娃菜", "韭菜", "香菜", "金针菇", "生菜" };
            // // 带上蔬菜
            // hotPotParty.TakeVegetables(vegetables);
            //
            // // 整点肉
            // string[] meats = { "猪肉卷", "牛肉卷", "鱼丸", "牛肉丸" };
            // // 把肉带上
            // hotPotParty.TakeMeats(meats);
            //
            // // 整点蘸料
            // string[] dippingSauce = { "牛油火锅底料", "菌汤火锅底料", "芝麻酱", "孜然火锅底料" };
            // // 拿上蘸料
            // hotPotParty.TakeDippingSauce(dippingSauce);
            //
            // hotPotParty.Eat();
            //
            // // Console.WriteLine(hotPotParty.ToString());
            // // Console.WriteLine(hotPotParty);
            //
            // string text = $"{hotPotParty}";
            // Console.WriteLine(text);
            //
            // Console.ReadKey();
            #endregion 吃火锅
            
            
        }
    }
}