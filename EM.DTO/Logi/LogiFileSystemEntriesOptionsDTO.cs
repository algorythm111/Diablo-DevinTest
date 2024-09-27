using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Project Dto
    /// </summary>
    public class LogiFileSystemEntriesOptionsDto
    {
        public LogiFileSystemEntriesOptionsDto(QueryFileSystemEntriesOptions queryFileSystemEntriesOptions = null)
        {
            QueryFileSystemEntriesOptions = queryFileSystemEntriesOptions;
        }
        public QueryFileSystemEntriesOptions QueryFileSystemEntriesOptions { get; set; }
    }

    public class QueryFileSystemEntriesOptions
    {
        public IList<FileSystemQueryFilterRuleData> Filter { get; set; }
        public string QueryOptions { get; set; }
        public Guid[] QueryRootIds { get; set; }
    }

    public class FileSystemQueryFilterRuleData
    {
        public string Field { get; set; }
        public string Operator { get; set; }
        public string Options { get; set; }
        public Object Value { get; set; }
    }
}
