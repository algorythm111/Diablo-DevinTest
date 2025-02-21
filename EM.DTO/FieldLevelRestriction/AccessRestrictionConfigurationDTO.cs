using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLevelRestriction
{
    public class AccessRestrictionConfigurationDTO
    {
        public long Id { get; set; }
        public string ComponentType { get; set; }
        public string RestrictionType { get; set; }
    }
}
