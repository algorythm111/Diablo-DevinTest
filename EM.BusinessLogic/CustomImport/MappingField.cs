namespace EM.BusinessLogic.CustomImport
{
    public class MappingField
    {
        public int Id { get; set; }
        public string FieldName { get; set; }
        public string Type { get; set; }
        public string RequirementType { get; set; }
        public bool IsEquityHolderAttribute { get; set; }
        public bool IsEquityHolderAttributeAsOfDate { get; set; }
        public bool IsGrantAttribute { get; set; }
    }
}