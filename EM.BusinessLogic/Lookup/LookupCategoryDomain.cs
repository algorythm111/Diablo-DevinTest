using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Interfaces;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.Lookup
{
    public class LookupCategoryDomain : BaseEntity
    {
        public string Category { get; set; }
        public List<LookupValueDomain> LookupValues { get; set; }
        public bool IsValues => LookupValues != null && LookupValues.Any();
        public LookupCategoryDomain ParentLookupCategory { get; set; }
    }
}