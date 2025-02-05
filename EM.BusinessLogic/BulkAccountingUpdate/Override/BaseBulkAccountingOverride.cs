using EM.BusinessLogic.Awards.Overrides;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for base override.
    /// </summary>
    public abstract class BaseBulkAccountingOverride : BaseOverride
    {
        public string EquityHolderCode { get; set; }
        public string GrantNumber { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OwnerName { get; set; }
        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(OwnerName)) return OwnerName;
                if (string.IsNullOrWhiteSpace(FirstName) && string.IsNullOrWhiteSpace(LastName)) return "N/A";
                return LastName + ", " + FirstName + " " + MiddleName;
            }
        }
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }

    }
}
