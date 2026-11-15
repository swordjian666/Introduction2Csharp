namespace LearningOOP8
{
    internal abstract class TestProtocolBase
    {
        /// <summary>
        /// 设备是否处于保护状态
        /// </summary>
        public abstract bool IsDeviceInProtectionMode { get; }
    }
}