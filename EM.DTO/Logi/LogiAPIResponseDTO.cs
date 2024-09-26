using System.Collections.Generic;
using System.Net;

namespace EM.DTO.Logi
{
    public class LogiServiceResponseDTO : LogiResponseBase
    {

    }
    public class LogiServiceResponseDTO<TResult> : LogiResponseBase
    {
        public TResult Result { get; set; }
    }

    public class LogiAPIResponseDTO<TResult> : LogiResponseBase
    {
        public HttpStatusCode StatusCode { get; set; }

        public IList<LogiAPIErrorResponseDto> Errors { get; set; } = new List<LogiAPIErrorResponseDto>();

        public TResult Result { get; set; }

    }
}
