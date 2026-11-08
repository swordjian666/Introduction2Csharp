namespace LearningOOP7.Basic.Company
{
    internal abstract class CompanyBase
    {
        /// <summary>
        /// 公司的名称
        /// </summary>
        public abstract string CompanyName { get; }
        
        /// <summary>
        /// 创立的品牌名称
        /// </summary>
        public abstract string Brand { get; }
        
        public string CommonBrand { get; }

        public virtual string VirtualBrand => "虚拟品牌";
    }
}