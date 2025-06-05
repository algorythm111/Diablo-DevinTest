namespace EM.DTO.BulkAccountingUpdate.Enum
{
    public class BulkAccountingEnum
    {
        public enum AccountingMethod
        {
            Variable,
            Fixed
        }

        public enum ExpenseStartType
        {
            GrantDate,
            VestingStartDate
        }

        public enum AmortizationMethod
        {
            StraightLine,
            Graded
        }

        public enum AccountingStandard
        {
            FAS,
            IFRS
        }
        public enum ExpenseTreatmentCode
        {
            A,
            R,
            C
        }
    }
}
