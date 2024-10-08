
using System;

namespace EM.DTO.Logi
{
    public class LogiGetSessionOptionsDTO
    {
        public bool IncludeSecureAttributes { get; set; }
        public Guid SessionId { get; set; }
    }
}
