using System;
using Datadog.Trace.Annotations;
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
        public static ExpenseStartType? MapExpenseStartType(string expenseStartType)
        {
            if (string.IsNullOrWhiteSpace(expenseStartType))
            {
                return null; 
            }

            return expenseStartType.GetValueFromDescription<ExpenseStartType>();
        }

        [Trace]
        public static AccountingMethod? MapAccountingMethod(string accountingMethod)
        {
            if (string.IsNullOrWhiteSpace(accountingMethod))
            {
                return null; 
            }

            return accountingMethod.GetValueFromDescription<AccountingMethod>();
        }

        [Trace]
        public static AmortizationMethod? MapAmortizationMethod(string amortizationMethod)
        {
            if (string.IsNullOrWhiteSpace(amortizationMethod))
            {
                return null; 
            }

            return amortizationMethod.GetValueFromDescription<AmortizationMethod>();
        }

    }
}
