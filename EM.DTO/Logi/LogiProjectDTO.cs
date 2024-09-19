using EM.DTO.Logi.Enums;
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Project Dto
    /// </summary>
    public class LogiProjectDTO
    {
        public LogiProjectDTO(Guid projectId, List<Guid> excludedIds = null, List<FileSystemQueryFilterRuleData> filter = null,
            int pageNumber = 1, int pageSize = 100, string searchTerm = null)
        {
            ProjectId = projectId;
            ExcludedIds = excludedIds;
            Filter = filter;
            PageNumber = pageNumber;
            PageSize = pageSize;
            SearchTerm = searchTerm;
        }

        public Guid ProjectId { get; set; }
        public List<Guid> ExcludedIds { get; set; }
        public List<FileSystemQueryFilterRuleData> Filter { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchTerm { get; set; }
    }

    public class FileSystemQueryFilterRuleData
    {
        public FileSystemQueryField Fields { get; set; }
        public QueryFilterOperator Operator { get; set; }
        public QueryFilterOptions Options { get; set; }
        public Object Value { get; set; }
    }
}
