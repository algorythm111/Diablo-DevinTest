using System;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPLookupDTO
    {
        public int LookupId { get; set; }
        public int LookupCategoryId { get; set; }
        public int CompanyId { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int ParentLookupId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
    }
}
