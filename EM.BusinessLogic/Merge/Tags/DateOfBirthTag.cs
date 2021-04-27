namespace EM.BusinessLogic.Merge.Tags
{
    public class DateOfBirthTag : StringTag
    {
        public DateOfBirthTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.EquityHolder.Value.DateOfBirth;
            return Format(date);
        }
    }
}
