namespace LearningOOP10.Classes
{
    internal class Company
    {
        public virtual string Name { get; }
    }

    internal class Company2 : Company
    {
        public sealed override string Name => "子公司1";
    }

    internal class Company3 : Company2
    {
        // public override string Name => "子公司1的子公司";
    }
}