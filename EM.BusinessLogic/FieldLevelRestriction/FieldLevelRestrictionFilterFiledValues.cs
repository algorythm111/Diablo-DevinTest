using System;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterFieldValues
    {
        public long Id { get; set; }
        public long FieldId { get; set; }
        public bool ISSelected { get; set; }
        public long FieldValueId { get; set; }
    }
}