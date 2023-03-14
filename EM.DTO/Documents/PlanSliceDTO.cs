using System;

namespace EM.DTO.Documents
{
    public class PlanSliceDTO
    {
        public int Id { get; set; }
        public string PlanName { get; set; }
        public int CompanyId { get; set; }
        public int SequenceNumber { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal CurrentReserveShares { get; set; }
        public int? PackageId { get; set; }
        public string PackageName { get; set; }
        public string SecurityName { get; set; }
    }
}
