using System;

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
    public string EquityHolderCode { get; set; }
    public string AccountingMethodCode { get; set; }
    public DateTime? RetEligibilityDate { get; set; }
    public string AmortizationMethodCode { get; set; }
    public DateTime? AccountingCreateDate { get; set; }
    public string AccountingMethod
    {
        get
        {
            return AccountingMethodCode.ToUpper().Trim() switch
            {
                "F" => "Fixed",
                "V" => "Variable",
                _ => null 
            };
        }
    }
    public string AmortizationMethod
    {
        get
        {
            return AmortizationMethodCode.ToUpper().Trim() switch
            {
                "S" => "Straight Line",
                "G" => "Graded",
                _ => null
            };
        }
    }

    public string ExpenseStartTypeCode { get; set; }

    public string ExpenseStartType
    {
        get
        {
            return ExpenseStartTypeCode.ToUpper().Trim() switch
            {
                "G" => "GrantDate",
                "V" => "VestingStartDate",
                _ => null 
            };
        }
    }
}
