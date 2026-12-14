using System;

namespace LearningOOP10.Classes
{
    internal abstract class HotPotBase
    {
        /// <summary>
        /// 插电方法
        /// </summary>
        public abstract void PlugIn();

        /// <summary>
        /// 拔电方法
        /// </summary>
        public virtual void UnPlugIn()
        {
           Console.WriteLine("播放安全用电小贴士 。 。 。"); 
        }
    }

    internal class HotPot : HotPotBase
    {
        public sealed override void PlugIn()
        {
            // base.PlugIn();
        }

        public override void UnPlugIn()
        {
            base.UnPlugIn();
            
            Console.WriteLine("安全地拔掉电源插头");
        }
    }
}