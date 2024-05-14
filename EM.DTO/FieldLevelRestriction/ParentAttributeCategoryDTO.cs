using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLelvelRestriction
{
    public class ParentAttributeCategoryDTO
    {
        public List<FieldLevelFiltersDTO> Filters { get; set; }
        public List<PartciapantAttributeCategoryDTO> AttrCategory { get; set; }
        public List<StatictAttributeCategoryDTO> StaticattrCategory { get; set; }

    }
    public class PartciapantAttributeCategoryDTO
    {
        public decimal AttributeCategoryId { get; set; }
        public string AttributeCategoryName { get; set; }
        public List<decimal> AttributeFilterIds { get; set; }

    }
    public class FieldLevelFiltersDTO
    {
        public decimal FilterId { get; set; }
        public string FilterName { get; set; }
    }
    public class StatictAttributeCategoryDTO
    {
        public decimal Id { get; set; }
        public string FieldName { get; set; }
        public string FieldType { get; set; }
        public int FieldSourceId { get; set; }
        public List<decimal> FieldFilterIds { get; set; }
    }
    public class ParticipantAttributeValuesDTO
    {
        public decimal ParticpantAttributeId { get; set; }
        public string ParticpantAttributeName { get; set; }
        public string ParticpantAttributeValue { get; set; }
      
        public bool IsSelecetd { get; set; }
    }

    public class StaticAttributeValuesDTO
    {
        public decimal FieldId { get; set; }
        public decimal FieldValue { get; set; }
        public string FieldName { get; set; }
        public bool IsSelecetd { get; set; }
    }
}

