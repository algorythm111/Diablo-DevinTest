using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Project Dto
    /// </summary>
    public class LogiFileSystemEntriesOptionsDto
    {
        public LogiFileSystemEntriesOptionsDto(Guid[] entryIds, string getEntryOptions = null, QueryFileSystemEntriesOptions queryFileSystemEntriesOptions = null)
        {
            EntryIds = entryIds;
            GetEntryOptions = getEntryOptions;
            QueryFileSystemEntriesOptions = queryFileSystemEntriesOptions;
        }

        public Guid[] EntryIds { get; set; }
        public string GetEntryOptions { get; set; }
        public QueryFileSystemEntriesOptions QueryFileSystemEntriesOptions { get; set; }
    }

    public class QueryFileSystemEntriesOptions
    {
        public Guid? AccountId { get; set; }
        public IList<FileSystemQueryFilterRuleData> Filter { get; set; }
        public Guid? ObjectPrivilegeId { get; set; }
        public IList<FileSystemEntryOrderByData> OrderBy { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string QueryOptions { get; set; }
        public Guid[] QueryRootIds { get; set; }
    }

    public class FileSystemQueryFilterRuleData
    {
        public string Fields { get; set; }
        public string Operator { get; set; }
        public string Options { get; set; }
        public Object Value { get; set; }
    }

    public class FileSystemEntryOrderByData
    {
        public string FileSystemQueryField { get; set; }
        public string SortDirection { get; set; }

    }
}
