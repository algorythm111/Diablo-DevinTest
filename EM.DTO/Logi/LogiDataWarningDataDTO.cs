using EM.DTO.Logi.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Data Warnin Data Post Dto
    /// </summary>
    public class LogiDataWarningDataDto
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
    }
}
