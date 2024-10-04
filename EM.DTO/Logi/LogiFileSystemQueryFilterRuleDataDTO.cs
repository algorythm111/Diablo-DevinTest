using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi File System Query Filter Rule Data Dto
    /// </summary>
    public class LogiFileSystemQueryFilterRuleDataDto
    {
        public string Field { get; set; }
        public string Operator { get; set; }
        public string Options { get; set; }
        public string Value { get; set; }
    }
}
