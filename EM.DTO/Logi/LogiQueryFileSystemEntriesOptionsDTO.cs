using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Query File System Entries Option Dto
    /// </summary>
    public class LogiQueryFileSystemEntriesOptionsDto
    {
        public IList<LogiFileSystemQueryFilterRuleDataDto> Filter { get; set; }
        public string QueryOptions { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public Guid[] QueryRootIds { get; set; }
    }
}
