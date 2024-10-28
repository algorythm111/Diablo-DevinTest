using System.Collections.Generic;
using System.Net;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Service response Base
    /// </summary>
    public abstract class LogiResponseBase
    {
        public bool IsSuccess { get; set; }

        public IList<string> ValidationMessages { get; set; } = new List<string>();

        public IList<string> WarningMessages { get; set; } = new List<string>();

        public IList<string> InfoMessages { get; set; } = new List<string>();

    }
}
