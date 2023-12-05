using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Lookup
{
    public class LookupValueDomain : BaseEntity
    {
        public string Value { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public LookupValueDomain ParentLookupValue { get; set; }
    }
}