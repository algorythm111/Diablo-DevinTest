using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Error Response
    /// </summary>
    public class LogiAPIErrorResponseDto
    {
        public string ExceptionMessage { get; set; }
        public string ExceptionType { get; set; }
        public string StackTrace { get; set; }
        public LogiAPIErrorResponseDto InnerException { get; set; } = null;
        public IList<string> Errors { get; set; } = new List<string>();
    }

}
