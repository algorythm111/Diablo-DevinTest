namespace EM.DTO.Users
{
    public class FederationMapDTO
    {
        public int Id { get; set; }
        public string FederationId { get; set; }
        public int ProviderId { get; set; }
        public int? CompanyId { get; set; }
        public string MapFieldType { get; set; }
        public string TableName { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }

    }
}