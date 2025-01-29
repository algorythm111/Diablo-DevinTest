using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Awards
{
    public class BulkAccountingDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.ExperienceGroup)]
        public Dictionary<int,string> ExperienceGroups { get; set; }
    }
}
