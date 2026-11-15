using System;

namespace LearningOOP8
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // 不允许创建接口实例
            // IVideoProtocol protocol = new IVideoProtocol();

            // var protocol = new VideoProtocol(DeviceType.InputDevice);
            // string result = protocol.GetOutput("测试显示设备");
            // Console.WriteLine(result);
            
            // IVideoProtocol protocol = new NewVideoProtocol(DeviceType.InputDevice);
            // string result = protocol.GetInput("机顶盒");
            // Console.WriteLine(result);
            
            var protocol = new NewVideoProtocol(DeviceType.InputDevice);
            string result = protocol.GetInput("机顶盒");
            Console.WriteLine(result);
            
            VideoProtocol protocol2 = new NewVideoProtocol(DeviceType.InputDevice);
            string result2 = protocol2.GetInput("机顶盒");
            Console.WriteLine(result2);
            
            Console.ReadKey();
        }
    }
}