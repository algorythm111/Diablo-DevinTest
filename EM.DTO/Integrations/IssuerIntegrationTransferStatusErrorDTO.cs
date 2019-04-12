namespace EM.DTO.Integrations
{
    public class IssuerIntegrationTransferStatusErrorDTO
    {
        public string RunId { get; set; }
        public int RowNumber { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
        public string ErrorMessage { get; set; }
    }
}
