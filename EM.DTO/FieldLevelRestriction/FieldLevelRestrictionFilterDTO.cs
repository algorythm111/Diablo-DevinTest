using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterDTO
    {
        //filterid
        public string FilterName { get; set; }
        public decimal CompanyId { get; set; }
        public string IsDeleted { get; set; }
        public DateTime CreationDate { get; set; }
        public decimal CreatedUserId { get; set; }
        public decimal LastModUserId { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public List<FieldLevelRestrictionFilterParAttributesDTO> LstPartcipantattributeval { get; set; }
        public List<FieldLevelRestrictionFilterFieldValuesDTO> LstFieldValues { get; set; }
    }
    public class FieldLevelRestrictionFilterParAttributesDTO
    {
        public decimal ID { get; set; }
        public decimal PARTICIPANTATTRIBUTEID { get; set; }
        public bool ISSelected { get; set; }
        public decimal FILTERID { get; set; }
        public string PARTICIPANYATTRIBUTEVALUE { get; set; }
        public System.DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
    }
    public class FieldLevelRestrictionFilterFieldValuesDTO
    {
        public decimal ID { get; set; }
        public decimal FIELDID { get; set; }
        public decimal FILTERID { get; set; }
        public bool ISSelected { get; set; }
        public decimal FIELDVALUEID { get; set; }
        public DateTime CREATIONDATE { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
    }


}
