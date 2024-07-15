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

        public long FilterId { get; set; }
        public string FilterName { get; set; }
        public long CompanyId { get; set; }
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
        public long AttributeCategoryId { get; set; }
        public string AttributeCategoryName { get; set; }
        public List<long> AttributeFilterIds { get; set; }
    }
    public class FieldLevelFilters
    {
        public long FilterId { get; set; }
        public string FilterName { get; set; }
    }
    public class StatictAttributeCategory
    {
        public long Id { get; set; }
        public string FieldName { get; set; }
        public string FieldType { get; set; }
        public long FieldSourceId { get; set; }
        public List<long> FieldFilterIds { get; set; }
    }
    public class ParticipantAttributeValues
    {
        public long ParticpantAttributeId { get; set; }
        public string ParticpantAttributeName { get; set; }
        public string ParticpantAttributeValue { get; set; }
         
        public bool  IsSelecetd { get; set; }
    }
    public class StaticAttributeValues
    {
        public long FieldId { get; set; }
        public long FieldValue { get; set; }
        public string FieldName { get; set; }
    }
}
