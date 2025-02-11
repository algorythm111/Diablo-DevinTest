using System;
using System.Collections.Generic;
using System.Text;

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

        public enum CancellationReason
        {
            Termination,
            Performance,
            Expiration,
            Modification,
            Cancellation,
            Transfer
        }
        public enum ExpenseTreatment
        {
            Accelerate,
            Reverse
        }
    }
}
