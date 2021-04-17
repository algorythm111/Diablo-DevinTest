namespace EM.BusinessLogic.Merge.Tags
{
    public class RetirementEligibilityDateTag : MergeTag
    {
        public RetirementEligibilityDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            var date = Context.EquityHolder.Value.RetirementEligibilityDate;
            return Format(date);
        }
    }
}
