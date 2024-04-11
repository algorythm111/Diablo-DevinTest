using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class MaskEntitiesResult
    {
        public decimal MaskId { get; set; }
        public string MaskName { get; set; }
        public decimal CompanyId { get; set; }
        public string IsDeleted { get; set; }
        public decimal LastModUserId { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
