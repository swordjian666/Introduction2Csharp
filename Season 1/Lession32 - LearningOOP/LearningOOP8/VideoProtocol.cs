using System;

namespace LearningOOP8
{
    internal class VideoProtocol : TestProtocolBase,
        IVideoProtocol
    {
        public string Name => "实例视频协议";
        public bool IsConnected { get; private set; }
        public DeviceType DeviceType { get; }

        public VideoProtocol(DeviceType deviceType) => DeviceType = deviceType;

        public string GetInput(string inputSource)
        {
            Console.WriteLine($"正在从输入源 {inputSource} 获取信号。。。");

            return "当前正在输入 xx 画面";
        }

        string IVideoProtocol.GetOutput(string outputSource)
        {
            Console.WriteLine($"正在从输出源 {outputSource} 获取信号。。。");
        
            return "当前正在输出 xx 画面";
        }
        
        public string GetOutput(string outputSource)
        {
            Console.WriteLine($"正在从输出源 {outputSource} 获取信号。。。");
        
            return "当前正在输出 xx 画面，画质提升";
        }

        public void Test(string inputSource, string outputSource)
        {
            // 获得输入源画面
            string input = GetInput(inputSource);

            // 如果为空
            if (string.IsNullOrEmpty(input))
            {
                // 测试失败
                IsConnected = false;
                return;
            }

            // 获得输出画面
            string output = GetOutput(outputSource);

            // 如果为空，测试失败
            IsConnected = !string.IsNullOrEmpty(output);
        }

        public override bool IsDeviceInProtectionMode { get; }
    }
}