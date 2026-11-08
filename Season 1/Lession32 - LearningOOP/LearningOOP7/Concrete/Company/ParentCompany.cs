using LearningOOP7.Basic.Company;

namespace LearningOOP7.Concrete.Company
{
    internal class ParentCompany : ParentCompanyBase
    {
        public override string CompanyName => "母公司2";
        public override string Brand { get; }
    }
}