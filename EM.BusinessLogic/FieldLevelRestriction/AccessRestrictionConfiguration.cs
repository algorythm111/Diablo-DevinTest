using EM.BusinessLogic.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class AccessRestrictionConfiguration
    {
        public long Id { get; set; }
        public AccessRestrictionComponentType ComponentType { get; set; }
        public AccessRestrictionType RestrictionType { get; set; }
    }
}
