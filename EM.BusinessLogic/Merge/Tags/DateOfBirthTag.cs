namespace EM.BusinessLogic.Merge.Tags
{
    public class DateOfBirthTag : MergeTag
    {
        public DateOfBirthTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            var date = Context.EquityHolder.Value.DateOfBirth;
            return Format(date);
        }
    }
}
