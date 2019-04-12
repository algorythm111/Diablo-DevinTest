namespace EM.DTO.Workflow
{
    public class ImportErrorDTO
    {
        public int Id { get; set; }
        public string ClientKeyValue { get; set; }
        public int FileRowNumber { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
        public string ImportErrorType { get; set; } // enum
        public string BasicErrorMessage { get; set; }
        public int ErrorCode { get; set; }
    }
}
