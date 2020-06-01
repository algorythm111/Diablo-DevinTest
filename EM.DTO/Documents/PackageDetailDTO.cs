using System.Collections.Generic;

namespace EM.DTO.Documents
{
    public class PackageDetailDTO
    {
        public string Description { get; set; }
        public List<DocumentDTO> Documents { get; set; }
        public decimal? Id { get; set; }
        public string Name { get; set; }
        public List<RecipientDTO> Recipients { get; set; }
        public string Type { get; set; }

        public PackageDetailDTO()
        {
            Documents = new List<DocumentDTO>();
            Recipients = new List<RecipientDTO>();
        }
    }
}
