using System;
using EM.BusinessLogic.Enums;
using EM.DTO.BulkAccountingUpdate.Enum;
using EM.Utilities.Extensions;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.Entities.Helpers
{
    public static class BulkAccountingEnumTranslator
    {
        public static string TranslateAccountingMethod(AccountingMethod method)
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

        public static string TranslateExpenseStartType(ExpenseStartType method)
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

        public static string TranslateAmortizationMethod(AmortizationMethod method)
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
        public static ExpenseStartType MapExpenseStartType(string expenseStartType)
        {
            return expenseStartType.GetValueFromDescription<ExpenseStartType>();
        }
        public static AccountingMethod MapAccountingMethod(string accountingMethod)
        {
            return accountingMethod.GetValueFromDescription<AccountingMethod>();
        }
        public static AmortizationMethod MapAmortizationMethod(string amortizationMethod)
        {
            return amortizationMethod.GetValueFromDescription<AmortizationMethod>();
        }
    }
}
