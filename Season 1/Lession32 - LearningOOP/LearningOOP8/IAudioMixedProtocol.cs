namespace LearningOOP8
{
    public interface IAudioMixedProtocol : IVideoProtocol
    {
        new string Name { get; set; }
    }
}