namespace LearningOOP9
{
    internal class Family
    {
        /// <summary>
        /// 小家的名称
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 妈妈
        /// </summary>
        public Person Mum { get; set; }
        
        /// <summary>
        /// 爸爸
        /// </summary>
        public Person Dad { get; set; }
        
        /// <summary>
        /// 孩子（们）
        /// </summary>
        public Person[] Children { get; set; }

        public Family ShallowCopy() => (Family)MemberwiseClone();

        public Family DeepCopy()
        {
            // 先进行浅拷贝
            var target = (Family)MemberwiseClone();

            // 然后，对内层嵌套对象手动赋值
            target.Dad = new Person
            {
                Name = target.Dad.Name,
                Age = target.Dad.Age,
                Sex = target.Dad.Sex
            };
            
            // . . .

            return target;
        }
    }
}