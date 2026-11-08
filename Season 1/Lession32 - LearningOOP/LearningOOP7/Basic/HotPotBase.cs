using System;

namespace LearningOOP7.Basic
{
    internal abstract class HotPotBase
    {
        /// <summary>
        /// 插电方法
        /// </summary>
        public abstract void PlugIn();

        /// <summary>
        /// 断电方法
        /// </summary>
        public virtual void PowerOff()
        {
            Console.WriteLine("按下火锅电源开关，切断电源");
        }
        
        /// <summary>
        /// 启动方法
        /// </summary>
        /// <param name="level">工作档位</param>
        public void Run(int level)
        {
            Console.WriteLine($"启动火锅，调节至{level}档");
        }

        public void Test()
        {
            
        }
    }
}