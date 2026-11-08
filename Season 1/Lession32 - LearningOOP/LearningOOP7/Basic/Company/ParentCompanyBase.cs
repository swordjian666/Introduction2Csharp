namespace LearningOOP7.Basic.Company
{
    internal abstract class ParentCompanyBase : CompanyBase
    {
        // public new string CompanyName { get; set; }
        // public new abstract string CompanyName { get; }
        public override string CompanyName => "母公司";
    }
}