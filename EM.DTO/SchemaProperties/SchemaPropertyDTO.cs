namespace EM.DTO.SchemaProperties
{
    public class SchemaPropertyDTO
    {
        public int MasterId { get; set; }
        public int? ValueId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string DefaultValue { get; set; }
        public string DisplayValue { get; set; }
    }
}
