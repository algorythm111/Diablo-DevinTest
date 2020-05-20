using System;
using System.Collections.Generic;

namespace EM.DTO.Documents
{
    public class PackageDTO
    {
        public string Description { get; set; }
        public List<DocumentDTO> Documents { get; set; }
        public decimal? Id { get; set; }
        public string Name { get; set; }
        public List<RecipientDTO> Recipients { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalReleased { get; set; }
        public string LinkedType { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }

        public PackageDTO()
        {
            Documents = new List<DocumentDTO>();
            Recipients = new List<RecipientDTO>();
        }
    }
}
