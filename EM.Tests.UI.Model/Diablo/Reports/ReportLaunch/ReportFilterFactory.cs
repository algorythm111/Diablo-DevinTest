using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public static class ReportFilterFactory
    {
        public static ReportFilter ReportType(string reportResponseFormat) => CreateDropDown(reportResponseFormat, "ReportType", "Report Type:");
        public static ReportFilter ReportType(ReportResponseFormat reportResponseFormat) => ReportType(reportResponseFormat.GetDescription());
        public static ReportFilter ReportDateRange(DateTime from, DateTime to) => CreateDateRange(from, to, "ReportDateRange", "Report Date Range:");
        public static ReportFilter MonthQuarter(string value) => CreateDropDown(value, "MonthQuarter", "Monthly/Quarterly/Yearly:");
        public static ReportFilter PlanAwardDates(DateTime from, DateTime to) => CreateDateRange(from, to, "PlanAwardDates", "Award Date Range:");
        public static ReportFilter AwardNumber(params string[] values) => CreateSearchAndAdd(values, "AwardNumber", "Grant Number:");
        public static ReportFilter Grantee(params string[] values) => CreateSearchAndAdd(values, "Grantee", "Participant Name:", "NAME (PARTICIPANT ID)");
        public static ReportFilter ForfeitPercent(string value) => CreateText(value, "ForfeitPercent", "Forfeiture Percentage:txt");
        public static ReportFilter TaxRate(string value) => CreateText(value, "TaxRate", "Tax Rate (e.g. 35.2):txt");
        public static ReportFilter HypoMarketPrice(string value) => CreateText(value, "HypoMarketPrice", "Hypothetical Market Price:txt");
        public static ReportFilter AcctStandard(string value) => CreateDropDown(value, "AcctStandard", "Accounting Standard:");
        public static ReportFilter TwoClass(string value) => CreateRadioList(value, "TwoClass", "Two Class Method:");
        public static ReportFilter EmployeeStatus(string value, bool isRadioList) => isRadioList ? CreateRadioList(value, "EmployeeStatus", "Participant Status:") : CreateDropDown(value, "EmployeeStatus", "Participant Status:");
        public static ReportFilter Dividends(string value) => CreateDropDown(value, "Dividends", "Dividends:");
        public static ReportFilter FairValue(string value) => CreateRadioList(value, "FairValue", "Fair Value:");
        public static ReportFilter PlanName(params string[] values) => CreateCheckboxDropDown(values, "PlanName", "Plan:");
        public static ReportFilter AwardType(params string[] values) => CreateCheckboxDropDown(values, "AwardType", "Grant Type:");
        public static ReportFilter AwardType(params AwardType[] values) => CreateCheckboxDropDown(values.Select(x => x.GetDescription()), "AwardType", "Grant Type:");
        public static ReportFilter Department(params string[] values) => CreateCheckboxDropDown(values, "Department", "Department:");
        public static ReportFilter Title(params string[] values) => CreateCheckboxDropDown(values, "Title", "Title:");
        public static ReportFilter Branch(params string[] values) => CreateCheckboxDropDown(values, "Branch", "Branch/Location:");
        public static ReportFilter Section(params string[] values) => CreateCheckboxDropDown(values, "Section", "Section:");
        public static ReportFilter AwardLabel(params string[] values) => CreateCheckboxDropDown(values, "AwardLabel", "Award Labels:");
        public static ReportFilter ExperienceGroup(params string[] values) => CreateCheckboxDropDown(values, "ExperienceGroup", "Experience Group:");
        public static ReportFilter Subsidiary(params string[] values) => CreateCheckboxDropDown(values, "Subsidiary", "Subsidiary:");
        public static ReportFilter Country(params string[] values) => CreateCheckboxDropDown(values, "Country", "Country:");
        public static ReportFilter State(params string[] values) => CreateCheckboxDropDown(values, "State", "State:");
        public static ReportFilter TaxEntity(params string[] values) => CreateCheckboxDropDown(values, "TaxEntity", "Tax Entity:");
        public static ReportFilter GranteeType(params string[] values) => CreateCheckboxDropDown(values, "GranteeType", "Participant Employment Info:");

        public static ReportFilter EsppPlanName(params string[] values) => CreateCheckboxDropDown(values, "EsppPlanName", "Espp Plan:");

        private static ReportFilter CreateText(string value, string FilterCode, string FilterName)
        {
            var reportFilter = new ReportFilter() { FilterCode = FilterCode, FilterName = FilterName, FilterType = FilterType.Text };
            reportFilter.ReportFilterItems.Add(new ReportFilterItem() { Value = value, });
            return reportFilter;
        }

        private static ReportFilter CreateDropDown(string value, string FilterCode, string FilterName)
        {
            var reportFilter = new ReportFilter() { FilterCode = FilterCode, FilterName = FilterName, FilterType = FilterType.DropDown };
            reportFilter.ReportFilterItems.Add(new ReportFilterItem() { Value = value, });
            return reportFilter;
        }

        private static ReportFilter CreateDateRange(DateTime from, DateTime to, string FilterCode, string FilterName)
        {
            var reportFilter = new ReportFilter() { FilterCode = FilterCode, FilterName = FilterName, FilterType = FilterType.DateRange };
            reportFilter.ReportFilterItems.Add(new ReportFilterItem() { Value = DiabloHelper.Date(from) });
            reportFilter.ReportFilterItems.Add(new ReportFilterItem() { Value = DiabloHelper.Date(to) });
            return reportFilter;
        }

        private static ReportFilter CreateRadioList(string value, string FilterCode, string FilterName)
        {
            var reportFilter = new ReportFilter() { FilterCode = FilterCode, FilterName = FilterName, FilterType = FilterType.RadioList };
            reportFilter.ReportFilterItems.Add(new ReportFilterItem() { Value = value, });
            return reportFilter;
        }

        private static ReportFilter CreateCheckboxDropDown(IEnumerable<string> values, string FilterCode, string FilterName)
        {
            var reportFilter = new ReportFilter() { FilterCode = FilterCode, FilterName = FilterName, FilterType = FilterType.CheckboxDropDown };
            var reportFilterItems = values.Select(x => new ReportFilterItem() { Value = x });
            reportFilter.ReportFilterItems.AddRange(reportFilterItems);
            return reportFilter;
        }

        private static ReportFilter CreateSearchAndAdd(IEnumerable<string> values, string FilterCode, string FilterName, string GridHeader = null)
        {
            var reportFilter = new ReportFilter() { FilterCode = FilterCode, FilterName = FilterName, GridHeader = GridHeader, FilterType = FilterType.SearchAndAdd };
            var reportFilterItems = values.Select(x => new ReportFilterItem() { Value = x });
            reportFilter.ReportFilterItems.AddRange(reportFilterItems);
            return reportFilter;
        }
    }
}
