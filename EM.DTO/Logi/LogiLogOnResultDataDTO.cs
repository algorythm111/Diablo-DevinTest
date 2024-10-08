namespace EM.DTO.Logi
{
    /// <summary>
    /// LogOn Result Data Dto
    /// </summary>
    public class LogiLogOnResultDataDTO
    {
        public string AdditionalDetails { get; set; }
        public LogiLogOnFailureReasonDTO LogOnFailureReason { get; set; }
        public string SessionId { get; set; }
        public string Message { get; set; }
    }

}
