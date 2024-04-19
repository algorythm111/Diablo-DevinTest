using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.ReportRestriction
{
    public class ReportRestrictionUpdateDto
    {
        public string RestrictionId { get; set; }
        public string RestrictionName { get; set; }
        public ReportRestrictionCategoryDto Categories { get; set; }
    }
}
