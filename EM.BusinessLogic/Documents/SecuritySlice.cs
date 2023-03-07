using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.Documents
{
    public class SecuritySlice : BaseEntity
    {
        public string SecurityName { get; set; }
        public int CompanyId { get; set; }
        public int SequenceNumber { get; set; }
        public string TickerSymbol { get; set; }
        public DateTime? DateCreated { get; set; }
        public string Series { get; set; }
        public string PackageName { get; set; }
        public int? PackageId { get; set; }
        public bool GeneratedStockCert { get; set; }
    }
}
