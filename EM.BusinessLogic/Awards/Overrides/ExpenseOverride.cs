namespace EM.BusinessLogic.Awards.Overrides
{
    public class ExpenseOverride : BaseOverride
    {
        public decimal? ExpenseToDate { get; set; }
        public decimal? CommonEquivalentExpenseToDate { get; set; }
        public decimal? VestedExpense { get; set; }
    }
}
