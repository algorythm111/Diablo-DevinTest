using System;
using System.Collections.Generic;

namespace EM.DTO.Documents
{
    public class PackageDetailDTO : PackageBaseDTO
    {
        public List<RecipientDTO> Recipients { get; set; }
        public List<DocumentDTO> Documents { get; set; }

        public PackageDetailDTO()
        {
            Documents = new List<DocumentDTO>();
            Recipients = new List<RecipientDTO>();
        }
    }
}
