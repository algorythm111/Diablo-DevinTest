using System.Collections.Generic;
namespace EM.DTO.Accounting
{
    public class AccountingOptionsDTO
    {
        public List<Dictionary<int, string>> ExperienceGroups { get; set; }
        public List<Dictionary<decimal, string>> VestingPeriods { get; set; }
        public List<Dictionary<string, string>> AwardTypes { get; set; }
        public List<Dictionary<int, string>> Securities { get; set; }
        public List<Dictionary<int, string>> GrantPackageCodes { get; set; }
        public List<Dictionary<decimal, string>> ExpectedTerms { get; set; }
        public List<Dictionary<string, string>> StockExchanges { get; set; }
        public List<Dictionary<string, string>> TickerStockExchanges { get; set; }
    }
}
