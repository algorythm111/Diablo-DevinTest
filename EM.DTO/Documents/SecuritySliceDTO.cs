using System;

namespace EM.DTO.Documents
{
    public class SecuritySliceDTO
    {
        public int Id { get; set; }
        public string SecurityName { get; set; }
        public int CompanyId { get; set; }
        public int SequenceNumber { get; set; }
        public string TickerSymbol { get; set; }
        public DateTime? DateCreated { get; set; }
        public string Series { get; set; }
        public string PackageName { get; set; }
        public int? PackageId { get; set; }
        public bool GeneratedStockCert { get; set; }

        public string DisplaySecurityName
        {
            get
            {
                var securityName = string.IsNullOrEmpty(SecurityName) ? TickerSymbol : SecurityName;

                if (string.IsNullOrEmpty(Series))
                {
                    return securityName;
                }

                return securityName + " - " + Series;
            }
        }
    }
}
