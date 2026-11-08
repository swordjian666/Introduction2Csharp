namespace LearningOOP7.Basic.Behavior
{
    internal abstract class EatHotPotBase
    {
        /// <summary>
        /// 吃火锅活动的发起人
        /// </summary>
        private string _founderName;

        protected EatHotPotBase(string founderName)
        {
            _founderName = founderName;
        }

        protected string FounderName => _founderName;

        /// <summary>
        /// 记得带上火锅
        /// </summary>
        /// <param name="hotPotBase">一口锅</param>
        public abstract void TakeAHotPot(HotPotBase hotPotBase);

        /// <summary>
        /// 记得带上蔬菜
        /// </summary>
        /// <param name="vegetables">一筐子蔬菜</param>
        public abstract void TakeVegetables(string[] vegetables);

        /// <summary>
        /// 记得带上肉类
        /// </summary>
        /// <param name="meats">肉卷和火锅丸</param>
        public abstract void TakeMeats(string[] meats);

        /// <summary>
        /// 记得带上火锅蘸料
        /// </summary>
        /// <param name="dippingSauce">各种酱料</param>
        public abstract void TakeDippingSauce(string[] dippingSauce);

        /// <summary>
        /// 开动
        /// </summary>
        public abstract void Eat();
    }
}