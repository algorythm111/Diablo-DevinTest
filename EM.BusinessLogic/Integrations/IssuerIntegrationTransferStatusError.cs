namespace EM.BusinessLogic.Integrations
{
    public class IssuerIntegrationTransferStatusError
    {
        public string RunId { get; set; }
        public int RowNumber { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
        public string ErrorMessage { get; set; }
    }
}
