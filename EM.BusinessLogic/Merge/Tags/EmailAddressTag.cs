namespace EM.BusinessLogic.Merge.Tags
{
    public class EmailAddressTag : MergeTag
    {
        public EmailAddressTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EmailAddress;
        }
    }
}
