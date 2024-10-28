using EM.DTO.Logi.Enums;
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiGetGroupsOptionsDto
    {
        public Guid[] GroupIds { get; set; }
        public QueryGroupsOptions QueryGroupsOptions { get; set; }
    }

    public class QueryGroupsOptions
    {
        public QueryGroupsOptions()
        {
            Filter = new List<GroupQueryFilterRuleData>();
            OrderBy = new List<GroupOrderByData>();
        }
        public IList<GroupQueryFilterRuleData> Filter { get; set; }
        public IList<GroupOrderByData> OrderBy { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class GroupOrderByData
    {
        public GroupQueryField GroupQueryField { get; set; }
        public SortDirection SortDirection { get; set; }
    }
    public class GroupQueryFilterRuleData
    {
        public GroupQueryField Field { get; set; }
        public QueryFilterOperator Operator { get; set; }
        public QueryFilterOptions Options { get; set; }
        public Object Value { get; set; }
    }
}
