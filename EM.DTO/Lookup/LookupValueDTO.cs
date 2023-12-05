namespace EM.DTO.Lookup
{
    public class LookupValueDTO
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public LookupValueDTO ParentLookupValue { get; set; }
    }
}