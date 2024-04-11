using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLelvelRestriction
{
    public class ParentAttributeCategoryDTO
    {

        public ParentAttributeCategoryDTO()
        {
        }
        public List<PartciapantAttributeCategoryDTO> attrCategory { get; set; }
        public List<StatictAttributeCategoryDTO> staticattrCategory { get; set; }

    }
    public class PartciapantAttributeCategoryDTO
    {
        public decimal AttributeCategoryId { get; set; }
        public string AttributeCategoryName { get; set; }

    }
    public class StatictAttributeCategoryDTO
    {
        public decimal Id { get; set; }
        public string FieldName { get; set; }
        public string FieldType { get; set; }
        public int FieldSourceId { get; set; }
    }
    public class ParticipantAttributeValuesDTO
    {
        public decimal ParticpantAttributeId { get; set; }
        public string ParticpantAttributeName { get; set; }
        public string ParticpantAttributeValue { get; set; }
        public string Source { get; set; }
    }

    public class StaticAttributeValuesDTO
    {
        public int FieldId { get; set; }
        public string FieldValues { get; set; }
        public string ParticpantAttributeValue { get; set; }
        public string Source { get; set; }
    }
}

