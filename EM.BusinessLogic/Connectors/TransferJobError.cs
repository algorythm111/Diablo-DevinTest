namespace EM.BusinessLogic.Connectors
{
    public class TransferJobError
    {
        public string Field { get; set; }
        public string ErrorType { get; set; }
        public string ErrorKey { get; set; }
        public string Message { get; set; }
        public decimal? FileRecNum { get; set; }
        public string FieldName { get; set; }
        public string RecordType { get; set; }
    }
}
