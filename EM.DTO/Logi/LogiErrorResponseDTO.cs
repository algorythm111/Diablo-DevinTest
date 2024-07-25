using EM.DTO.Logi;
using System.Collections.Generic;

namespace EM.DTO.LOGI
{
    /// <summary>
    /// Logi Error Response
    /// </summary>
    public class LogiErrorResponseDto
    {
        public string ExceptionMessage { get; set; }
        public string ExceptionType { get; set; }
        public string StackTrace { get; set; }
        public LogiErrorResponseDto InnerException { get; set; } = null;
        public IList<string> Errors { get; set; } = new List<string>();
    }

}
