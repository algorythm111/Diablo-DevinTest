using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLevelRestriction
{
    public class MaskEntitiesDTO
    {
        public int MaskId { get; set; }
        public string MaskName { get; set; }
        public int CompanyId { get; set; }
        public string IsDeleted { get; set; }
        public int LastModUserId { get; set; }
        public DateTime LastModDateTime { get; set; }

    }
}
