using System;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterFieldValues
    {
        public decimal ID { get; set; }
        public decimal FIELDID { get; set; }
        public bool ISSelected { get; set; }
        public decimal FILTERID { get; set; }
        public decimal FIELDVALUEID { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
    }
}