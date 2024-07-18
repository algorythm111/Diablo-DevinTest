using EM.DTO.FieldLevelRestriction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class UserRestrictionsToGet
    {
        public decimal UserId { get; set; }
        public string LoginId { get; set; }
        public string Name { get; set; }
        public decimal? MaskId { get; set; }
        public decimal? FilterId { get; set; }
        public decimal? ReportRestrictionId { get; set; }
    }
}
