
namespace EM.DTO.LOGI
{
    /// <summary>
    /// Custom Attribute
    /// </summary>
    public  class CustomAttributeDTO
    {
        public string Key { get; set; }
        public string UIClassName { get; set; }
        public CustomAttributeValue Value { get; set; }
    }
    public class CustomAttributeValue 
    {
        public string Description { get; set; }
        public string Id { get; set; }
        public bool IsBuiltIn { get; set; }
        public bool IsMultiValue { get; set; }
        public bool IsSecure { get; set; }
        public string Name { get; set; }
        public string TenantId { get; set; }
    }
}
