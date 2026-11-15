using System;

namespace LearningOOP8
{
    internal class NewVideoProtocol : VideoProtocol,
        IVideoProtocol
    {
        public NewVideoProtocol(DeviceType deviceType)
            : base(deviceType)
        {
        }

        string IVideoProtocol.GetInput(string inputSource)
        {
            Console.WriteLine($"正在从输入源 {inputSource} 获取信号");
            
            return "当前正在输入 xx 画面，新版信号源，高清画质";
        }

        public new string GetInput(string inputSource)
        {
            Console.WriteLine($"正在从输入源 {inputSource} 获取信号");

            return "当前正在输入 xx 画面，新版信号源";
        }
    }
}