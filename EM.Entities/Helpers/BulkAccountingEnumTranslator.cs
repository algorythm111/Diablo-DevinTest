using System;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.DTO.BulkAccountingUpdate.Enum;
using EM.Utilities.Extensions;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.Entities.Helpers
{
    /// <summary>
    ///Added enums for GrantInfo
    /// </summary> 
    public static class BulkAccountingEnumTranslator
    {
        [Trace]
        public static string TranslateAccountingMethod(AccountingMethod? method)
        {
            switch (method)
            {
                case AccountingMethod.Fixed:
                    return "F";
                case AccountingMethod.Variable:
                    return "V";
                default:
                    return null;
            }
        }

        [Trace]
        public static string TranslateExpenseStartType(ExpenseStartType? method)
        {
            switch (method)
            {
                case ExpenseStartType.GrantDate:
                    return "G";
                case ExpenseStartType.VestingStartDate:
                    return "V";
                default:
                    return null;
            }
        }

        [Trace]
        public static string TranslateAmortizationMethod(AmortizationMethod? method)
        {
            switch (method)
            {
                case AmortizationMethod.StraightLine:
                    return "S";
                case AmortizationMethod.Graded:
                    return "G";
                default:
                    return null;
            }
        }

        [Trace]
        public static string TranslateExpenseTreatment(ExpenseTreatment? method)
        {
            switch (method)
            {
                case ExpenseTreatment.Accelerate:
                    return "CANA";
                case ExpenseTreatment.Reverse:
                    return "CANC";
                default:
                    return null;
            }
        }


        [Trace]
        public static ExpenseStartType? MapExpenseStartType(string expenseStartType)
        {
            return expenseStartType?.GetValueFromDescription<ExpenseStartType>();
        }

        [Trace]
        public static AccountingMethod? MapAccountingMethod(string accountingMethod)
        {
            return accountingMethod?.GetValueFromDescription<AccountingMethod>();
        }

        [Trace]
        public static AmortizationMethod? MapAmortizationMethod(string amortizationMethod)
        {
            return amortizationMethod?.GetValueFromDescription<AmortizationMethod>();
        }

        [Trace]
        public static ExpenseTreatment? MapExpenseTreatment(string expenseTreatment)
        {
            return expenseTreatment?.GetValueFromDescription<ExpenseTreatment>();
        }

    }
}
