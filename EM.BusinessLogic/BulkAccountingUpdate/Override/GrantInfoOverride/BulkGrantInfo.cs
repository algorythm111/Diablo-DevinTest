using EM.BusinessLogic.Enums;
using System;
namespace EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride
{
    /// <summary>
    /// Business Object for Bulk Grant Info
    /// </summary>

    public class BulkGrantInfo
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(OwnerName)) return OwnerName;
                if (string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName)) return "N/A";
                return LastName + ", " + FirstName + " " + MiddleName;
            }
        }

        public string OwnerName { get; set; }
        public string GrantNumber { get; set; }
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }
        public string EquityHolderCode { get; set; }
        public string AccountingMethodCode { get; set; }
        public string ForfeitureMethod { get; set; }
        public DateTime? ReEligibilityDate { get; set; }
        public string AmortizationMethodCode { get; set; } = string.Empty;
        public DateTime? AccountingCreateDate { get; set; }
        public string AccountingMethod
        {
            get
            {
                var methodCode = AccountingMethodCode?.ToUpper().Trim();

                if (methodCode == "F")
                {
                    return "Fixed";
                }
                else if (methodCode == "V")
                {
                    return "Variable";
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public string AmortizationMethod
        {
            get
            {

                var methodCode = AmortizationMethodCode?.ToUpper().Trim();

                if (methodCode == "S")
                {
                    return "Straight Line";
                }
                else if (methodCode == "G")
                {
                    return "Graded";
                }
                else
                {
                    return string.Empty;
                }
            }
        }


        public string ExpenseStartTypeCode { get; set; } = string.Empty;

        public string ExpenseStartType
        {
            get
            {
                var typeCode = ExpenseStartTypeCode?.ToUpper().Trim();

                if (typeCode == "G")
                {
                    return "Grant Date";
                }
                else if (typeCode == "V")
                {
                    return "Vesting Start Date";
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }

}
