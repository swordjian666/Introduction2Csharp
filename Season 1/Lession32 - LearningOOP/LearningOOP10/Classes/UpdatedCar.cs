namespace LearningOOP10.Classes
{
    internal sealed class UpdatedCar : Car
    {
        /// <summary>
        /// 额外轮胎 A
        /// </summary>
        public Wheel ExtraWheelA { get; set; }
        
        /// <summary>
        /// 额外轮胎 B
        /// </summary>
        public Wheel ExtraWheelB { get; set; }
    }

    // internal sealed class SuperCar : UpdatedCar
    // {
    //     
    // }
}