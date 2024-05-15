using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class FieldLevelRestrictionFilter
    {

        public Decimal FilterId { get; set; }
        public string FilterName { get; set; }
        public int CompanyId { get; set; }
        public List<FieldLevelRestrictionFilterParticipantAttributes> LstPartcipantattributeval { get; set; }
        public List<FieldLevelRestrictionFilterFieldValues> LstFieldValues { get; set; }

    }
    public class ParentAttributeCategory
    {
        public List<FieldLevelFilters> Filters { get; set; }
        public List<PartciapantAttributeCategory> AttrCategory { get; set; }
        public List<StatictAttributeCategory> StaticAttrCategory { get; set; }

    }
    public class PartciapantAttributeCategory
    {
        public decimal AttributeCategoryId { get; set; }
        public string AttributeCategoryName { get; set; }
        public List<decimal> AttributeFilterIds { get; set; }
    }
    public class FieldLevelFilters
    {
        public decimal FilterId { get; set; }
        public string FilterName { get; set; }
    }
    public class StatictAttributeCategory
    {
        public decimal Id { get; set; }
        public string FieldName { get; set; }
        public string FieldType { get; set; }
        public int FieldSourceId { get; set; }
        public List<decimal> FieldFilterIds { get; set; }
    }
    public class ParticipantAttributeValues
    {
        public decimal ParticpantAttributeId { get; set; }
        public string ParticpantAttributeName { get; set; }
        public string ParticpantAttributeValue { get; set; }
         
        public bool  IsSelecetd { get; set; }
    }
    public class StaticAttributeValues
    {
        public decimal FieldId { get; set; }
        public decimal FieldValue { get; set; }
        public string FieldName { get; set; }
        public bool IsSelecetd { get; set; }
    }
}
