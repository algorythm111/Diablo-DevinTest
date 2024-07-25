using EM.DTO.LOGI;
using System;
using System.Collections.Generic;
using System.Net;

namespace EM.DTO.LOGI
{
    public abstract class LogiAPIResponseBase
    {
        public bool IsSuccess { get; set; }

        public IList<string> ValidationMessages { get; set; } = new List<string>();

        public IList<string> WarningMessages { get; set; } = new List<string>();

        public HttpStatusCode StatusCode { get; set; }

        public IList<LogiErrorResponseDto> Errors { get; set; } = new List<LogiErrorResponseDto>();
    }
}
