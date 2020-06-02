using System;
using System.Collections.Generic;

namespace EM.DTO.Documents
{
    public abstract class PackageBaseDTO
    {
        public decimal? Id { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string PackageType { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public DateTime? EffectiveDate { get; set; }
    }

    public class PackageDetailDTO : PackageBaseDTO
    {
        public List<RecipientDTO> Recipients { get; set; }

        public PackageDetailDTO()
        {
            Recipients = new List<RecipientDTO>();
        }
    }

    public class PackageDTO : PackageBaseDTO
    {
        public string Status { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalReleased { get; set; }
        public string LinkedType { get; set; }
        public int TemplateDocumentCounts { get; set; }
        public int TotalErrors { get; set; }
    }
}
