using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Equityholders;

namespace EM.Entities.Results
{
    public class ReportResult : ISaveResult
    {
        public bool Successful => Errors.Count == 0;
        public IList<string> Errors { get; set; }
        public IList<string> Messages { get; set; }
        public IList<string> Warnings { get; set; }
        public int RecordsChanged { get; set; }
        public List<int> CreatedIds { get; set; }

        // report save specific
        public string StringData { get; set; }
        public string ReportData { get; set; }
        public DataSet ReportDataSet { get; set; }
        public Report Report { get; set; }
        public ReportSupport ReportSupport { get; set; }
        public List<ReportColumnInformation> ColumnInformation { get; set; }

        public EquityholderStatementHeader HeaderInfo { get; set; }
        /// <summary>
        /// List used to insert into temp table (EMS_REPORT_XML_PARAMS)
        /// </summary>
        public List<ReportParameter> ReportParameters { get; set; }

        /// <summary>
        /// Is used for the LOG table
        /// </summary>
        public string Conditions { get; set; }

        /// <summary>
        /// Is used for the Report Header
        /// </summary>
        public string SelectedParameters { get; set; }

        //Commented by Shravan 20-Sep-18
        public InteractiveData InteractiveData { get; set; }

        public FormReport FormReport { get; set; }

        //Max length to Param Value
        private static readonly int MaxLengthParamValue = 2000;

        public ReportResult()
        {
            Errors = new List<string>();
            Warnings = new List<string>();
            Messages = new List<string>();
            CreatedIds = new List<int>();
            ColumnInformation = new List<ReportColumnInformation>();
            ReportParameters = new List<ReportParameter>();
        }

        /// <summary>
        /// Loop through the FilterGraph building the following:
        ///- ReportParameters -> later saved into EMS_REPORT_XML_PARAMS
        ///- conditions -> is saved in the logs
        ///- selectedParams -> is saved as string and will be shown in report header
        ///- ReportSupport -> has information on which filters have been selected. It is later used when building the final SQL query.
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="companyId"></param>
        public void BuildReportResultWithFilterGraph(ReportFilterGraph filterGraph, int companyId, bool skipSupport = false, List<string> validFilters = null, string userName = null)
        {
            // will be used in the Report Header (SelectedParameters)
            var selectedParameters = new StringBuilder();

            // will be used when inserting in the LOG table
            var conditions = new StringBuilder();
            conditions.Append($"[CompanyID -{companyId}]");

            if (!string.IsNullOrEmpty(userName))
                selectedParameters.Append($"User Name = {userName};");

            #region Loop Filters
            if (Report.Type == ReportingType.Online) // FilterCollection.vb ln 1623
            {
                ReportParameters = AddParametersForOnlineReport(Report);
                //ReportSupport.PageVars.Add("ReportCompanyId", companyId.ToString());
                //ReportSupport.PageVars.Add("RequesterCompanyID", companyId.ToString());
                //ReportSupport.PageVars.Add("rptid", filterGraph.ReportCode);
            }
            //ReportSupport.PageVars.Add("reporttype", _report.Type.ToString());

            filterGraph.Filters.Add(new ReportFilter
            {
                FilterCode = "IsHideFormulasInExcel",
                FilterType = FilterType.Checkbox,
                ReportFilterItems = new List<ReportFilterItem>
                {
                    new ReportFilterItem
                    {
                        Value = filterGraph.IsHideFormulasInExcel.ToString().ToLower(),
                        IsSelected = true
                    }
                }

            });
            //Add Default report date range
            if (!filterGraph.Filters.Any(x => x.FilterCode == "ReportDateRange"))
            {
                filterGraph.Filters.Add(new ReportFilter()
                {
                    FilterCode = "ReportDateRange",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Value = "1/1/1900"
                        },
                        new ReportFilterItem
                        {
                            Value = DateTime.Today.ToString("MM/dd/yyyy")
                        }
                    }
                });
            }

            var currencyDateList = filterGraph.Filters.Where(x => x.FilterCode == "CurrencyDate").ToList();

            foreach (var filter in currencyDateList)
            {
                filterGraph.Filters.Add(new ReportFilter()
                {
                    Id = filter.Id,
                    FilterCode = filter.FilterCode,
                    FilterType = filter.FilterType,
                    FilterName = filter.FilterName,
                    SortOrder = filter.SortOrder,
                    GridHeader =filter.GridHeader,
                    IsRange = filter.IsRange,
                    DateSpan = filter.DateSpan,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Value = filter.DateSpan[filter.DateSpan.Count-1].ToString("dd-MMM-yyyy")
                        }
                    }
                });
            }

            var varKeyword = "";
            //Updated so as vestingtranche should insert data in same format as in legacy for SP to work 
            foreach (var filter in filterGraph.Filters.Where(x => x.ReportFilterItems.Any() && x.FilterCode.ToLower() != "vestingtranche"))
            {
                varKeyword = GetVarKeyword(filter.FilterCode);
                if (filter.FilterType == FilterType.Text)
                {
                    if (string.IsNullOrWhiteSpace(filter.ReportFilterItems.First().Value))
                        continue;
                    var filterValue = filter.ReportFilterItems.First().Value;
                    if (filter.IsRange && !string.IsNullOrEmpty(filterValue))
                    {
                        filter.ReportFilterItems = new List<ReportFilterItem>();
                        filterValue.Split(',')
                            .ToList()
                            .Where(x => !string.IsNullOrEmpty(x))
                            .ForEach(
                                x => filter.ReportFilterItems.Add(new ReportFilterItem() { Value = x.TrimIfNotNull() }));
                    }
                }

                var isMultiSelect = filter.ReportFilterItems.Count > 1;
                var allSelected = false;
                if (filter.ReportFilterItems.First().Value != null)
                    allSelected = filter.ReportFilterItems.First().Value.ToString().ToLower().Contains("all");

                if (!skipSupport && !allSelected)
                    ReportSupport.UpdateWithFilter(filter.FilterCode, isMultiSelect);
                //ReportSupport.prmGranteeName == "y" selectedParameters.Append($";Name={gname}"); // where does gname come from

                switch (filter.FilterCode.ToLower()) // ems_reports_launch_page.aspx.vb ln 1024 => Drop Down filter for ReportType breaks away without writing into conditions string
                {
                    case "reporttype": // for excluding it from the [Conditions - ] and SelectedParams
                        Report.ReportType = filter.ReportFilterItems.First().Value;
                        continue;
                    case "taxrateasof": // for excluding it from the [Conditions - ] 
                        ReportParameters.Add(filter.ReportFilterItems.First().Id.IsNumeric()
                         ? new ReportParameter(filter.FilterCode, filter.ReportFilterItems.First().Value, Convert.ToInt32(filter.ReportFilterItems.First().Id), paramName: filter.FilterName)
                         : new ReportParameter(filter.FilterCode, filter.ReportFilterItems.First().Id, paramName: filter.FilterName));
                        continue;
                    case "monthquarter":
                    case "reportperiodtype":
                        Report.ReportDateRangeType = filter.ReportFilterItems.First().Value;
                        selectedParameters.Append($"Fiscal Period Size={filter?.ReportFilterItems?.First()?.Value};");
                        break;
                    case "securitysingle":
                        filter.FilterCode = "Security";
                        conditions.Append($"[{filter.FilterCode}-");
                        break;
                    case "div_aw_nonforf":
                    case "div_aw_ff_nonff":
                        conditions.Append($"[Dividends-");
                        break;
                    default:
                        conditions.Append($"[{filter.FilterCode}-");
                        break;
                }

                if (filter.FilterType == FilterType.DateRange && filter.FilterCode == "ReportDateRange")
                {
                    var isSingleDate = filter.ReportFilterItems.Count < 2;
                    if (!isSingleDate)
                    {
                        var fromDate = filter.ReportFilterItems.Count > 1
                            ? filter.ReportFilterItems.ElementAt(0).Value.ToDateTime()
                            : new DateTime(1900, 1, 1);
                        var toDate = filter.ReportFilterItems.Count > 1
                            ? filter.ReportFilterItems.ElementAt(1).Value.ToDateTime()
                            : DateTime.Now;

                        Report.ReportFromDate = $"{fromDate:d}"; //fromDate.ToString("d");
                        Report.ReportToDate = $"{toDate:d}"; // toDate.ToString("d");

                        conditions.Append($"{Report.ReportFromDate} to {Report.ReportToDate}");

                        ReportParameters.Add(new ReportParameter("ReportFromDate", Report.ReportFromDate));
                        ReportParameters.Add(new ReportParameter("ReportToDate", Report.ReportToDate));
                        ReportParameters.Add(new ReportParameter("ReportDates",
                            $"{Report.ReportFromDate}-{Report.ReportToDate}", paramFromDate: fromDate,
                            paramToDate: toDate));

                        selectedParameters.Append($"{filter?.FilterName?.Replace(':', '=')} {Report?.ReportFromDate}-{Report?.ReportToDate};");
                    }
                }
                else
                {

                    // default condition string
                    conditions.Append(string.Join(",", filter.ReportFilterItems.Select(x => x.Value)));

                    if (validFilters != null && validFilters.Contains(filter.FilterCode.ToLower()))
                    {
                        var headerCode = GetHeaderCode(filter.FilterCode);
                        // if we want to print, for example, the COUNTRY and not the abbreviation or code of the country, we need to get the code and make a query into the lookup tables.
                        // this behavior is done in Report_Support.vb line 1111 method GetFilterDisplay()
                        if (isMultiSelect)
                        {
                            string itens = headerCode + "=";
                            foreach (ReportFilterItem item in filter.ReportFilterItems)
                            {
                                itens += filter.ReportFilterItems.LastOrDefault().Value != item.Value ? item.Value + "," : item.Value + ";";
                            }

                            selectedParameters.Append(itens);
                        }
                        else
                        {
                            selectedParameters.Append(filter.ReportFilterItems.First().Value != "-- All --"
                                ? $"{headerCode}={filter.ReportFilterItems.First().Value};"
                                : "");
                        }
                    }

                    // filter where the value is not -- All --, this do not need to be inserted into the temp tables.
                    var filterItems = filter.ReportFilterItems.Where(x => x.Value != "-- All --").ToList();
                    if (!filterItems.Any()) continue;
                    switch (filter.FilterType)
                    {
                        case FilterType.Text:
                            foreach (var item in filterItems)
                            {
                                //ReportSupport.PageVars.Add(varKeyword, item.Value);
                                ReportParameters.Add(new ReportParameter(filter.FilterCode, item.Value, paramName: filter.FilterName));
                            }
                            break;
                        case FilterType.DropDown:
                            //ReportSupport.PageVars.Add(varKeyword, filterItems.First().Identifier.IsNumeric() ? filterItems.First().Value : filterItems.First().Identifier);

                            ReportParameters.Add(filterItems.First().Id.IsNumeric()
                                ? new ReportParameter(filter.FilterCode, filterItems.First().Value, Convert.ToInt32(filterItems.First().Id), paramName: filter.FilterName)
                                : new ReportParameter(filter.FilterCode, filterItems.First().Id, paramName: filter.FilterName));
                            break;
                        case FilterType.RadioList:
                        case FilterType.SearchAndAdd:
                        case FilterType.CheckboxDropDown:
                            foreach (var item in filterItems)
                            {
                                //ReportSupport.PageVars.Add(varKeyword, item.Identifier.IsNumeric() ? item.Value : item.Identifier);
                                ReportParameters.Add(item.Id.IsNumeric()
                                    ? new ReportParameter(filter.FilterCode, item.Value, Convert.ToInt32(item.Id), paramName: filter.FilterName)
                                    : new ReportParameter(filter.FilterCode, item.Id, paramName: filter.FilterName));
                            }
                            break;
                        case FilterType.Checkbox:
                            foreach (var item in filterItems.Where(o => o.IsSelected))
                            {
                                ReportParameters.Add(new ReportParameter(filter.FilterCode, item.Value, paramName: filter.FilterName));
                            }
                            break;
                        case FilterType.DatePicker:
                            ReportParameters.Add(new ReportParameter(filter.FilterCode, filterItems[0].Value, paramName: filter.FilterName));
                            break;
                        case FilterType.DateRange:
                            var fromDate = filter.ReportFilterItems.Count > 1
                                ? filter.ReportFilterItems.ElementAt(0).Value.ToDateTime()
                                : new DateTime(1900, 1, 1);
                            var toDate = filter.ReportFilterItems.Count > 1
                                ? filter.ReportFilterItems.ElementAt(1)?.Value.ToDateTime()
                                : null;

                            var dateHelper = GetDateHelper(filter.FilterCode);

                            ReportParameters.Add(new ReportParameter(paramCode: dateHelper.FromKey, paramValue: $"{fromDate:d}", paramId: null, paramFromDate: fromDate, paramToDate: null, paramName: filter.FilterName));
                            if (toDate.HasValue)
                            {
                                ReportParameters.Add(new ReportParameter(paramCode: dateHelper.ToKey, paramValue: $"{toDate:d}", paramId: null, paramFromDate: null, paramToDate: toDate, paramName: filter.FilterName));
                                ReportParameters.Add(new ReportParameter(paramCode: !string.IsNullOrEmpty(dateHelper.AllKey) ? dateHelper.AllKey : filter.FilterCode, paramValue: $"{fromDate:d}-{toDate:d}", paramId: null, paramFromDate: fromDate, paramToDate: toDate, paramName: filter.FilterName));

                                selectedParameters.Append($"{filter.FilterName} {fromDate:d}-{toDate:d};");
                            }
                            break;
                    }
                }
                conditions.Append("]");
            }

            if (selectedParameters.Length > 0)
            {
                ReportParameters.Add(new ReportParameter("headerText",
                    selectedParameters.ToString().Substring(0, selectedParameters.Length < MaxLengthParamValue ? selectedParameters.Length  -1 : MaxLengthParamValue - 1), paramName: ""));
            }

            ReportParameters = ReportParameters;
            Conditions = conditions.ToString();
            SelectedParameters = selectedParameters.ToString();
            #endregion
        }

        /// <summary>
        /// Loop through the FilterGraph building the following:
        ///- ReportParameters -> later saved into EMS_REPORT_XML_PARAMS
        ///- conditions -> is saved in the logs
        ///- selectedParams -> is saved as string and will be shown in report header
        ///- ReportSupport -> has information on which filters have been selected. It is later used when building the final SQL query.
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="companyId"></param>
        public void BuildReportResultWithFilterGraphV1(ReportFilterGraph filterGraph, int companyId, bool skipSupport = false, List<string> validFilters = null)
        {
            // will be used in the Report Header (SelectedParameters)
            var selectedParameters = new StringBuilder();

            // will be used when inserting in the LOG table
            var conditions = new StringBuilder();
            conditions.Append($"[CompanyID -{companyId}]");

            #region Loop Filters
            if (Report.Type == ReportingType.Online) // FilterCollection.vb ln 1623
            {
                ReportParameters = AddParametersForOnlineReport(Report);
                //ReportSupport.PageVars.Add("ReportCompanyId", companyId.ToString());
                //ReportSupport.PageVars.Add("RequesterCompanyID", companyId.ToString());
                //ReportSupport.PageVars.Add("rptid", filterGraph.ReportCode);
            }
            //ReportSupport.PageVars.Add("reporttype", _report.Type.ToString());

            //Add Default report date range
            if (!filterGraph.Filters.Any(x => x.FilterCode == "ReportDateRange"))
            {
                filterGraph.Filters.Add(new ReportFilter()
                {
                    FilterCode = "ReportDateRange",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Value = "1/1/1900"
                        },
                        new ReportFilterItem
                        {
                            Value = DateTime.Today.ToString("MM/dd/yyyy")
                        }
                    }
                });
            }
            var varKeyword = "";

            foreach (var filter in filterGraph.Filters.Where(x => x.ReportFilterItems.Any()))
            {
                varKeyword = GetVarKeyword(filter.FilterCode);

                // VestingTranche & PostForfRate must both keep the comma (,) separated list as a param in order to function the way Legacy used to
                if (filter.FilterType == FilterType.Text
                    && !"vestingtranche".Equals(filter.FilterCode, StringComparison.OrdinalIgnoreCase)
                    && !"postforfrate".Equals(filter.FilterCode, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(filter.ReportFilterItems.First().Value))
                        continue;
                    var filterValue = filter.ReportFilterItems.First().Value;
                    if (filter.IsRange && !string.IsNullOrEmpty(filterValue))
                    {
                        filter.ReportFilterItems = new List<ReportFilterItem>();
                        filterValue.Split(',')
                            .ToList()
                            .Where(x => !string.IsNullOrEmpty(x))
                            .ForEach(
                                x => filter.ReportFilterItems.Add(new ReportFilterItem() { Value = x.TrimIfNotNull() }));
                    }
                }

                var isMultiSelect = filter.ReportFilterItems.Count > 1;
                var allSelected = false;
                if (filter.ReportFilterItems.First().Value != null)
                    allSelected = filter.ReportFilterItems.First().Value.ToString().ToLower().Contains("all");

                if (!skipSupport && !allSelected && filter.FilterType != FilterType.Checkbox) ReportSupport.UpdateWithFilter(filter.FilterCode, isMultiSelect);

                if (!skipSupport && filter.FilterType == FilterType.Checkbox && filter.ReportFilterItems[0].Value == "True")
                {
                    ReportSupport.UpdateWithFilter(filter.FilterCode, isMultiSelect);
                }
                //ReportSupport.prmGranteeName == "y" selectedParameters.Append($";Name={gname}"); // where does gname come from

                switch (filter.FilterCode.ToLower()) // ems_reports_launch_page.aspx.vb ln 1024 => Drop Down filter for ReportType breaks away without writing into conditions string
                {
                    case "reporttype": // for excluding it from the [Conditions - ] and SelectedParams
                        Report.ReportType = filter.ReportFilterItems.First().Value;
                        continue;
                    case "taxrateasof": // for excluding it from the [Conditions - ] 
                        ReportParameters.Add(filter.ReportFilterItems.First().Id.IsNumeric()
                         ? new ReportParameter(filter.FilterCode, filter.ReportFilterItems.First().Value, Convert.ToInt32(filter.ReportFilterItems.First().Id), paramName: filter.FilterName)
                         : new ReportParameter(filter.FilterCode, filter.ReportFilterItems.First().Id, paramName: filter.FilterName));
                        continue;
                    case "monthquarter":
                    case "reportperiodtype":
                        Report.ReportDateRangeType = filter.ReportFilterItems.First().Value;
                        //conditions.Append("[MonthQuarter-");
                        break;
                    case "securitysingle":
                        filter.FilterCode = "Security";
                        conditions.Append($"[{filter.FilterCode}-");
                        break;
                    case "div_aw_nonforf":
                    case "div_aw_ff_nonff":
                        conditions.Append($"[Dividends-");
                        break;
                    default:
                        conditions.Append($"[{filter.FilterCode}-");
                        break;
                }

                if (filter.FilterType == FilterType.DateRange && filter.FilterCode == "ReportDateRange")
                {
                    var isSingleDate = filter.ReportFilterItems.Count < 2;
                    if (!isSingleDate)
                    {                        
                        var fromDate = filter.ReportFilterItems.Count > 1
                            ? DateTimeOffset.Parse(filter.ReportFilterItems.ElementAt(0).Value, null).DateTime
                            : new DateTime(1900, 1, 1);
                        var toDate = filter.ReportFilterItems.Count > 1
                            ? DateTimeOffset.Parse(filter.ReportFilterItems.ElementAt(1).Value, null).DateTime
                            : DateTime.Now;

                        Report.ReportFromDate = $"{fromDate:d}"; //fromDate.ToString("d");
                        Report.ReportToDate = $"{toDate:d}"; // toDate.ToString("d");

                        conditions.Append($"{Report.ReportFromDate} to {Report.ReportToDate}");

                        ReportParameters.Add(new ReportParameter("ReportFromDate", Report.ReportFromDate));
                        ReportParameters.Add(new ReportParameter("ReportToDate", Report.ReportToDate));
                        ReportParameters.Add(new ReportParameter("ReportDates",
                            $"{Report.ReportFromDate}-{Report.ReportToDate}", paramFromDate: fromDate,
                            paramToDate: toDate));

                        selectedParameters.Append($"{filter?.FilterName?.Replace(':', '=')} {Report.ReportFromDate}-{Report.ReportToDate};");
                    }
                }
                else
                {

                    // default condition string
                    conditions.Append(string.Join(",", filter.ReportFilterItems.Select(x => x.Value)));

                    if (validFilters != null && validFilters.Contains(filter.FilterCode.ToLower()))
                    {
                        var headerCode = GetHeaderCode(filter.FilterCode);
                        // if we want to print, for example, the COUNTRY and not the abbreviation or code of the country, we need to get the code and make a query into the lookup tables.
                        // this behavior is done in Report_Support.vb line 1111 method GetFilterDisplay()
                        if (isMultiSelect)
                        {
                            string itens = headerCode + "=";
                            foreach (ReportFilterItem item in filter.ReportFilterItems)
                            {
                                itens += filter.ReportFilterItems.LastOrDefault().Value != item.Value ? item.Value + "," : item.Value + ";";
                            }

                            selectedParameters.Append(itens);
                        }
                        else
                        {
                            selectedParameters.Append(filter.ReportFilterItems.First().Value != "-- All --"
                                ? $" {headerCode}={filter.ReportFilterItems.First().Value};"
                                : "");
                        }
                    }

                    // filter where the value is not -- All --, this do not need to be inserted into the temp tables.
                    var filterItems = filter.ReportFilterItems.Where(x => x.Value != "-- All --").ToList();
                    if (!filterItems.Any()) continue;
                    switch (filter.FilterType)
                    {
                        case FilterType.Text:
                            foreach (var item in filterItems)
                            {
                                //ReportSupport.PageVars.Add(varKeyword, item.Value);
                                ReportParameters.Add(new ReportParameter(filter.FilterCode, item.Value, paramName: filter.FilterName));
                            }
                            break;
                        case FilterType.DropDown:
                            //ReportSupport.PageVars.Add(varKeyword, filterItems.First().Identifier.IsNumeric() ? filterItems.First().Value : filterItems.First().Identifier);

                            ReportParameters.Add(filterItems.First().Id.IsNumeric()
                                ? new ReportParameter(filter.FilterCode, filterItems.First().Value, Convert.ToInt32(filterItems.First().Id), paramName: filter.FilterName)
                                : new ReportParameter(filter.FilterCode, filterItems.First().Id, paramName: filter.FilterName));
                            break;
                        case FilterType.RadioList:
                        case FilterType.SearchAndAdd:
                        case FilterType.Checkbox:
                        case FilterType.CheckboxDropDown:
                            foreach (var item in filterItems)
                            {
                                //ReportSupport.PageVars.Add(varKeyword, item.Identifier.IsNumeric() ? item.Value : item.Identifier);
                                ReportParameters.Add(item.Id.IsNumeric()
                                    ? new ReportParameter(filter.FilterCode, item.Value, Convert.ToInt32(item.Id), paramName: filter.FilterName)
                                    : new ReportParameter(filter.FilterCode, item.Id, paramName: filter.FilterName));
                            }
                            break;
                        case FilterType.DateRange:
                            var fromDate = filter.ReportFilterItems.Count > 1
                                ? filter.ReportFilterItems.ElementAt(0).Value.ToDateTime()
                                : new DateTime(1900, 1, 1);
                            var toDate = filter.ReportFilterItems.Count > 1
                                ? filter.ReportFilterItems.ElementAt(1)?.Value.ToDateTime()
                                : null;

                            var dateHelper = GetDateHelper(filter.FilterCode);

                            ReportParameters.Add(new ReportParameter(paramCode: dateHelper.FromKey, paramValue: $"{fromDate:d}", paramId: null, paramFromDate: fromDate, paramToDate: null, paramName: filter.FilterName));
                            if (toDate.HasValue)
                            {
                                ReportParameters.Add(new ReportParameter(paramCode: dateHelper.ToKey, paramValue: $"{toDate:d}", paramId: null, paramFromDate: null, paramToDate: toDate, paramName: filter.FilterName));
                                ReportParameters.Add(new ReportParameter(paramCode: !string.IsNullOrEmpty(dateHelper.AllKey) ? dateHelper.AllKey : filter.FilterCode, paramValue: $"{fromDate:d}-{toDate:d}", paramId: null, paramFromDate: fromDate, paramToDate: toDate, paramName: filter.FilterName));

                                selectedParameters.Append($"{filter.FilterName} {fromDate:d}-{toDate:d};");
                            }
                            break;
                    }
                }
                conditions.Append("]");
            }

            if (selectedParameters.Length > 0)
            {
                ReportParameters.Add(new ReportParameter("headerText",
                    selectedParameters.ToString().Substring(0, selectedParameters.Length < MaxLengthParamValue ? selectedParameters.Length - 1 : MaxLengthParamValue - 1), paramName: ""));
            }

            ReportParameters = ReportParameters;
            Conditions = conditions.ToString();
            SelectedParameters = selectedParameters.ToString();
            #endregion
        }

        private string GetHeaderCode(string filterCode)
        {
            switch (filterCode.ToLower())
            {
                case "grantee":
                    return "Name";
                case "employeestatus":
                case "employeestatus1":
                    return "Status";
                case "acctstandard":
                    return "Accounting Standard";
                case "diveqpaytype":
                    return "Dividend Equivalent Payment Type";
                case "vestdates":
                    return "Vest Date Range";
                case "perfcycledates":
                    return "Performance Cycle Date Range";
                case "securitysingle":
                    return "Security";
                case "espp_ops":
                    return "Offering Period";
                case "espp_pps":
                    return "Purchase Period";
                case "div_aw_nonforf":
                case "div_aw_ff_nonff":
                    return "Dividends";
                default:
                    return filterCode;
            }
        }

        private DateHelper GetDateHelper(string filterCode)
        {
            var dh = new DateHelper();
            switch (filterCode)
            {
                case "PlanAwardDates":
                    dh.FromKey = "AwardFromDate";
                    dh.ToKey = "AwardToDate";
                    dh.AllKey = "AwardDates";
                    break;
                case "ESPP_XferDtRnge":
                    dh.FromKey = "TransferFromDate";
                    dh.ToKey = "TransferToDate";
                    dh.AllKey = "";
                    break;
                case "PerfDateRange":
                    dh.FromKey = "VestFromDate";
                    dh.ToKey = "VestToDate";
                    dh.AllKey = "VestDate";
                    break;
                case "sysEntryDtRange":
                    dh.FromKey = "SysEntryFromDate";
                    dh.ToKey = "SysEntryToDate";
                    dh.AllKey = "";
                    break;
                case "VestDateRange":
                    dh.FromKey = "PerfCycleFromDate";
                    dh.ToKey = "PerfCycleToDate";
                    dh.AllKey = "PerfCycleDates";
                    break;
                case "EsppPurchDt":
                    dh.FromKey = "EsppPurchDtFrom";
                    dh.ToKey = "EsppPurchDtTo";
                    dh.AllKey = "";
                    break;
                case "ESPPEnrolDates":
                    dh.FromKey = "ESPPEnrolFromDate";
                    dh.ToKey = "ESPPEnrolToDate";
                    dh.AllKey = "";
                    break;
                case "SysDelDateRange":
                    dh.FromKey = "DeleteFromDate";
                    dh.ToKey = "DeleteToDate";
                    dh.AllKey = "";
                    break;
            }
            return dh;
        }

        private List<ReportParameter> AddParametersForOnlineReport(Report report)
        {
            var reportParameters = new List<ReportParameter>
            {
                new ReportParameter("ReportType", report.ReportType),
                new ReportParameter("ReportCompanyID", report.CompanyId.ToString()),
                new ReportParameter("ReportCode", report.ReportCode),
                new ReportParameter("GUID", report.GUID.ToString()),
                new ReportParameter("UserID", report.UserId.ToString()),
                new ReportParameter("RoleID", null, Convert.ToInt32(report.Role)),
                new ReportParameter("DeploymentContext", "easi") //report.DeployContext.GetDescription())
            };
            if (report.RequesterCompanyId != 0)
                reportParameters.Add(new ReportParameter("RequesterCompanyID", report.RequesterCompanyId.ToString()));

            return reportParameters;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        private string GetVarKeyword(string keyword)
        {
            switch (keyword)
            {
                case "PriceRange":
                    return "prcrng";
                case "ReportDates":
                    return "rptper";
                case "GranteeName":
                    return "gname";
                case "GranteeType":
                    return "gtype";
                case "SummaryLevel":
                    return "cat";
                case "Security":
                    return "sec";
                case "CertificateChainPrefix":
                    return "certpfx";
                case "CertificateChainNumber":
                    return "cn";
                case "TotalAssets":
                    return "t";
                case "StockOptions":
                    return "iop";
                case "PercentageThreshold":
                    return "pt";
                case "DividendDate":
                    return "DivDt";
                case "FairValue":
                    return "rptfv";
                case "EquityholderCd":
                    return "eqhcode";
                case "SecuritySingle":
                    return "security";
                default:
                    return keyword;
            }
        }


    }

    public class DateHelper
    {
        public string FromKey { get; set; }
        public string ToKey { get; set; }
        public string AllKey { get; set; }
        public string FilterCode { get; set; }
    }
}
