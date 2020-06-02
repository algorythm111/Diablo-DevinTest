using System;
using System.Collections.Generic;

namespace EM.DTO.Documents
{
    public class PackageDetailDTO : PackageBaseDTO
    {
        public List<RecipientDTO> Recipients { get; set; }

        public PackageDetailDTO()
        {
            Recipients = new List<RecipientDTO>();
        }
    }
}
