namespace EM.DTO.Lookup
{
    public class LookupCategoryValueDTO
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public int? LookupValueId { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int? ParentLookupValueId { get; set; }
        public string ParentLookupValue { get; set; }
        public string CountryDescription { get; set; }
    }
}