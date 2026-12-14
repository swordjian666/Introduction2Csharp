using System;
using LearningOOP10.Classes;

namespace LearningOOP10
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // IAudioMixedProtocol protocol = new AudioMixedProtocol();
            //
            // object audioMixedProtocol = new AudioMixedProtocol();
            // var convertedProtocol = (AudioMixedProtocol)audioMixedProtocol;
            //
            // protocol.SelfTest();

            HotPotBase hotPot = new HotPot();
            hotPot.PlugIn();
            hotPot.UnPlugIn();
        }
    }

    internal class AudioMixedProtocol : IAudioMixedProtocol
    {
        public void Test()
        {
            Console.WriteLine("综合测试启动中 。 。 。");

            // this.Name
            IVideoProtocol current = this;
            current.SelfTest();
        }

        void IVideoProtocol.SelfTest()
        {
            Console.WriteLine("启动自检程序 。 。 。");
        }
    }

    public interface IVideoProtocol
    {
        /// <summary>
        /// 测试方法
        /// </summary>
        void Test();

        /// <summary>
        /// 自检方法
        /// </summary>
        void SelfTest();
    }

    public interface IAudioMixedProtocol : IVideoProtocol
    {
    }
}