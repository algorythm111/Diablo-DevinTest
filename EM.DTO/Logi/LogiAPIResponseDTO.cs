using System.Collections.Generic;

namespace EM.DTO.LOGI
{
    public class LogiAPIResponseDTO<TResult>
    {
        public bool IsSuccess { get; set; }

        public IList<string> Errors { get; set; }

        public TResult Result { get; set; }
        public LogiErrorResponseDto LogiServerError { get; set; }
    }
}
