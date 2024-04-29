using System;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterFieldValues
    {
        public decimal Id { get; set; }
        public decimal FieldId { get; set; }
        public bool ISSelected { get; set; }
        public decimal FieldValueId { get; set; }
    }
}