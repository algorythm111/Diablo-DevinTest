using EM.DTO.Logi;

namespace EM.DTO.LOGI
{
    /// <summary>
    /// LogOn Result Data Dto
    /// </summary>
    public class LogOnResultDataDto
    {
        public string AdditionalDetails { get; set; }
        public LogOnFailureReasonDto LogOnFailureReason { get; set; }
        public string SessionId { get; set; }
        public string Message { get; set; }
    }

}
