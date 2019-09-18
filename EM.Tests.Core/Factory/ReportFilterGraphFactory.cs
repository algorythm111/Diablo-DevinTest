using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.Core.Factory
{
    public static class ReportFilterGraphFactory
    {
        public static ReportFilter FindOrAddFilter(this ReportFilterGraph reportFilterGraph, string code)
        {
            var filter = reportFilterGraph.Filters.FirstOrDefault(x => x.FilterCode == code);
            if (filter == null)
            {
                filter = new ReportFilter { FilterCode = code };
                reportFilterGraph.Filters.Add(filter);
            }
            return filter;
        }

        public static ReportFilterGraph SetDateRangeFilter(this ReportFilterGraph reportFilterGraph, string code, DateTime beginDate, DateTime endDate)
        {
            var filter = reportFilterGraph.FindOrAddFilter(code);

            filter.FilterType = FilterType.DateRange;
            filter.ReportFilterItems = new List<ReportFilterItem>
            {
                new ReportFilterItem {Value = beginDate.ToString("MM/dd/yyyy")},
                new ReportFilterItem {Value = endDate.ToString("MM/dd/yyyy")}
            };

            return reportFilterGraph;
        }

        public static ReportFilterGraph SetDropDownFilter(this ReportFilterGraph reportFilterGraph, string code, string id, string value)
        {
            var filter = reportFilterGraph.FindOrAddFilter(code);

            filter.FilterType = FilterType.DropDown;
            filter.ReportFilterItems = new List<ReportFilterItem>
            {
                new ReportFilterItem {Id = id, Value = value}
            };

            return reportFilterGraph;
        }

        public static ReportFilterGraph SetCheckBoxDropDownFilter(this ReportFilterGraph reportFilterGraph, string code, string id, string value)
        {
            var filter = reportFilterGraph.FindOrAddFilter(code);

            filter.FilterType = FilterType.CheckboxDropDown;
            filter.ReportFilterItems = new List<ReportFilterItem>
            {
                new ReportFilterItem {Id = id, Value = value}
            };

            return reportFilterGraph;
        }

        public static ReportFilterGraph SetExactDates(this ReportFilterGraph reportFilterGraph, DateTime beginDate, DateTime endDate)
        {
            reportFilterGraph.SetDropDownFilter("MonthQuarter", "E", "Exact Dates");
            reportFilterGraph.SetDateRangeFilter("ReportDateRange", beginDate, endDate);
            return reportFilterGraph;
        }

        public static ReportFilterGraph SetSecurityFilter(this ReportFilterGraph reportFilterGraph, int id, string name)
        {
            return reportFilterGraph.SetDropDownFilter("Security", id.ToString(), name);
        }

        public static ReportFilterGraph SetPlanFilter(this ReportFilterGraph reportFilterGraph, int id, string name)
        {
            return reportFilterGraph.SetDropDownFilter("PlanName", id.ToString(), name);
        }

        public static ReportFilterGraph CreateReportFilterGraph(string code)
        {
            var filters = new ReportFilterGraph { ReportCode = code };
            filters.SetExactDates(DateTime.Today.AddYears(-50), DateTime.Today.AddYears(50));
            return filters;
        }
    }
}
