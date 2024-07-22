using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilterDTO
    {
        //filterid
        public Decimal FilterId { get; set; }
        public string FilterName { get; set; }        
        public List<FieldLevelRestrictionFilterParAttributesDTO> LstPartcipantattributeval { get; set; }
        public List<FieldLevelRestrictionFilterFieldValuesDTO> LstFieldValues { get; set; }
    }
    public class FieldLevelRestrictionFilterParAttributesDTO
    {
        public decimal Id { get; set; }
        public decimal ParticipantAttributeId { get; set; }
        public bool IsSelected { get; set; }       
        public string ParticipantAttributeValue { get; set; }
       
    }
    public class FieldLevelRestrictionFilterFieldValuesDTO
    {
        public decimal Id { get; set; }
        public decimal FieldId { get; set; }    
        public bool IsSelected { get; set; }
        public decimal FieldValueId { get; set; }
       
    }


}
