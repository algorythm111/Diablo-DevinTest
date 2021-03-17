using System.Collections.Generic;

namespace EM.Imports.Common.DataAccess.Models
{
    public class ErrorLogInfo
    {
        public int ErrorCount { get; set; }
        public int ErrorRecords { get; set; }
        public IEnumerable<string> ErrorTypes { get; set; }
    }
}
