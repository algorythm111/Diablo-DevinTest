using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.Reports
{
    public class ReportFilter
    {
        public int Id { get; set; }
        public FilterType FilterType { get; set; }
        public string FilterCode { get; set; }
        public string FilterName { get; set; }
        public int SortOrder { get; set; }
        public string GridHeader { get; set; }
        public bool IsRange { get; set; }
        public List<ReportFilterItem> ReportFilterItems { get; set; }

        public ReportFilter()
        {
            ReportFilterItems = new List<ReportFilterItem>();
        }

        public void LoadFilterItemsFromSQL(string sql, int companyId, IReportRepository repo, string reportCode = "")
        {
            var results = repo.LoadFiltersFromSQL(sql, companyId, reportCode);
            FillReportFilterItems(results);
        }

        public void LoadFilterItemsFromSQLWithSearch(string filterName, int companyId, IReportRepository repo, string searchValue = null)
        {
            var results = repo.LoadFilterItemsFromSQLWithSearch(filterName, companyId, searchValue);
            FillReportFilterItems(results);
        }

        public void LoadFilterItemsFromFunction(string functionName, string reportCode, IReportRepository repo, int companyId, int roleId)
        {
            var results = repo.LoadFiltersFromFunction(functionName, reportCode, companyId, roleId);
            FillReportFilterItems(results);
        }

        private void FillReportFilterItems(Dictionary<string, string> results)
        {
            var items = new List<ReportFilterItem>();
            foreach (var kvp in results)
            {
                if (string.Equals(kvp.Value, "- None -", StringComparison.CurrentCultureIgnoreCase)) continue;

                var item = new ReportFilterItem
                {
                    Id = kvp.Key,
                    Value = kvp.Value,
                    IsSelected = string.Equals(kvp.Value, "-- All --", StringComparison.CurrentCultureIgnoreCase)
                };
                items.Add(item);
            }
            ReportFilterItems = items;
        }
        /// <summary>
        /// Loads filter items from comma separated strings. Keys and values are matched up based on array position
        /// </summary>
        /// <param name="keys">all keys in order</param>
        /// <param name="values">all values in order</param>
        public void LoadFilterItemsFromString(string keys, string values)
        {
            var keyArray = keys.Split(',');
            var valueArray = values.Split(',');
            if (keyArray.Length != valueArray.Length) throw new ArgumentException("Length mismatch between keys and values");

            var items = new List<ReportFilterItem>();
            for (int i = 0; i < keyArray.Length; i++)
            {
                var item = new ReportFilterItem();
                item.IsSelected = string.Equals(valueArray[i], "-- All --", StringComparison.InvariantCultureIgnoreCase);
                item.Id = keyArray[i].Trim();
                item.Value = valueArray[i].Trim();
                items.Add(item);
            }

            ReportFilterItems = items;
        }

    }
}
