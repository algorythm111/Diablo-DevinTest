using System;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Enums;
using EM.DTO.BulkAccountingUpdate.Enum;
using EM.Utilities.Extensions;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;
using EM.DTO.Plans.Enums;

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
        public static string TranslateAccountingStandard(AccountingStandard? accountingStandard)
        {
            switch(accountingStandard)
            {
                case AccountingStandard.FAS:
                    return "F";
                case AccountingStandard.IFRS:
                    return "I";
                default:
                    return null;
            }
        }

        [Trace]
        public static AccountingStandard? TranslateAccountingStandard(string accountingStandard)
        {
            switch(accountingStandard)
            {
                case "F":
                    return AccountingStandard.FAS;
                case "I":
                    return AccountingStandard.IFRS;
                default:
                    return null;
            }
        }

        [Trace]
        public static string TranslateExpenseTreatment(CancellationExpenseTreatment method)
        {
            switch (method)
            {
                case CancellationExpenseTreatment.Accelerate:
                    return "CANA";
                case CancellationExpenseTreatment.Reverse:
                    return "CANC";
                case CancellationExpenseTreatment.ContinuetoExpense:
                    return AwardEnumTranslator.CANCELLATION_REASON_CANE;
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
        public static AccountingStandard? MapAccountingStandard(string accountingStandard)
        {
            return accountingStandard?.GetValueFromDescription<AccountingStandard>();
        }

    }
}
