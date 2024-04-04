using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class MaskEntitiesResult
    {
        public int MaskId { get; set; }
        public string MaskName { get; set; }
        public int CompanyId { get; set; }
        public string IsDeleted { get; set; }
        public int LastModUserId { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
