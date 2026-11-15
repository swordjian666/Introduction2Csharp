namespace LearningOOP8
{
    /// <summary>
    /// 代表视频设备的类型
    /// </summary>
    public enum DeviceType
    {
        /// <summary>
        /// 视频输入设备类型
        /// </summary>
        InputDevice,

        /// <summary>
        /// 视频输出设备类型
        /// </summary>
        OutputDevice
    }

    public interface IVideoProtocol
    {
        /// <summary>
        /// 协议名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 连接状态
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 设备类型
        /// </summary>
        DeviceType DeviceType { get; }

        /// <summary>
        /// 获取输入内容
        /// </summary>
        /// <param name="inputSource">输入源</param>
        /// <returns>输入内容</returns>
        string GetInput(string inputSource);

        /// <summary>
        /// 获取输出内容
        /// </summary>
        /// <param name="outputSource">输出源</param>
        /// <returns>输出内容</returns>
        string GetOutput(string outputSource);

        /// <summary>
        /// 测试方法
        /// </summary>
        /// <param name="inputSource">输入源</param>
        /// <param name="outputSource">输出源</param>
        void Test(string inputSource, string outputSource);
    }
}