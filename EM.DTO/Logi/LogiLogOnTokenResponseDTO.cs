using System;
using System.Collections.Generic;

namespace EM.DTO.LOGI
{
    /// <summary>
    /// Log On Token DTO
    /// </summary>
    public class LogiLogOnTokenResponseDTO
    {
        public string AdditionalDetails { get; set; }
        public IDictionary<string, string> Data { get; set; }
        public LogiLogOnFailureReasonDTO LogOnFailureReason { get; set; }
        public Guid LogOnToken { get; set; }
        public string Message { get; set; }
    }

}
