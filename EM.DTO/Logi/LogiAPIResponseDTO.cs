using System.Collections.Generic;

namespace EM.DTO.LOGI
{
    public class LogiAPIResponseDTO : LogiAPIResponseBase
    {
        public object Result { get; set; }
    }

    public class LogiAPIResponseDTO<TResult> : LogiAPIResponseBase
    {
        public TResult Result { get; set; }

    }
}
