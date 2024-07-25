using System.Collections.Generic;

namespace EM.DTO.LOGI
{
    /// <summary>
    /// Base Logi API response
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    public class LogiAPIResponseDTO<TResult>
    {
        public bool IsSuccess { get; set; }

        public IList<string> Errors { get; set; }

        public TResult Result { get; set; }
        public LogiErrorResponseDto LogiServerError { get; set; }
    }
}
