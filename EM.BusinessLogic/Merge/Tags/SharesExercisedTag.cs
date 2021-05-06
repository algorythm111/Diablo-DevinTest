namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesExercisedTag : MergeTag
    {
        public SharesExercisedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;
        
        protected override string GetValue(params string[] parameters)
        {
            decimal value = Context.StockOption.Value.ExercisedShares;
            return FormatNumber(value);
        }
    }
}
