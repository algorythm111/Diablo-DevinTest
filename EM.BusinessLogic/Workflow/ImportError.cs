using EM.BusinessLogic.Workflow.Enums;

namespace EM.BusinessLogic.Workflow
{
    public class ImportError
    {
        public int Id { get; set; }
        public string ClientKeyValue { get; set; }
        public int FileRowNumber { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
        public ImportErrorType ImportErrorType { get; set; }
        public string BasicErrorMessage { get; set; }
        public int ErrorCode { get; set; }
        public int? FileRecNum { get; set; }
    }
}
