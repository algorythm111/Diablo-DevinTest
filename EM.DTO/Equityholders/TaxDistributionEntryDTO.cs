using System;

namespace EM.DTO.Equityholders
{
    public class TaxDistributionEntryDTO
    {
        public decimal Id { get; set; }
        public decimal DistributionAmount { get; set; }
        public DateTime DistributionDate { get; set; }
    }
}
