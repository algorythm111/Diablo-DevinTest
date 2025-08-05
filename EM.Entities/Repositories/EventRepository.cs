using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Data.Entity;
using System.Diagnostics;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Accounting;
using EM.Entities.Awards;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;
using EM.Entities.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Awards;
using static EM.BusinessLogic.Securities.StockExchange;
using EM.BusinessLogic.Termination;
using System.Web.Util;
using EM.BusinessLogic.Interfaces;

namespace EM.Entities.Repositories
{
    public class EventRepository : SessionInfoRepository, IEventRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<EventRepository>();
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private readonly ICustomAttributeFilterRepository _customAttributeFilterRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;
        private readonly IFeatureRepository _featureRepository;
        private readonly IAwardRepository _awardRepository;
        private const string PSUAward = "PSU";

        public EventRepository(IOracleContext dbContext, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository,
            IFeatureRepository featureRepository, IAwardRepository awardRepository, ICustomAttributeFilterRepository customAttributeFilterRepository) : base(dbContext)
        {
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
            _featureRepository = featureRepository;
            _awardRepository = awardRepository;
            _customAttributeFilterRepository = customAttributeFilterRepository;
        }

        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }

        #region Process Transaction Awards

        #region General

        /// <summary>
        /// get filter graph to process restricted awards and performance awards/options events
        /// </summary>
        /// <param name="processAward"></param>
        [Trace]
        private ReportFilterGraph GetOverridesForProcessFilterGraph<T>(T processAward) where T : ProcessOverride
        {
            var filterGraph = new ReportFilterGraph { Filters = new List<ReportFilter>() };

            if (processAward.OverrideEventDate.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "OVERRIDEEVENTDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processAward.OverrideEventDate != null ? processAward.OverrideEventDate.GetValueOrDefault().ToString("d") : null
                        },
                        new ReportFilterItem {Id = string.Empty, Value = null},
                    }
                });
            }

            if (processAward.OverrideTaxCompensationFmv.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "OVERRIDEMARKETPRICEATEVENT",
                    FilterType = FilterType.Checkbox,
                    ReportFilterItems =
                        new List<ReportFilterItem>
                        {
                            new ReportFilterItem
                            {
                                Id =
                                    processAward.OverrideTaxCompensationFmv != null ? processAward.OverrideTaxCompensationFmv.GetValueOrDefault()
                                        .ToString(CultureInfo.InvariantCulture) : null,
                                Value = string.Empty
                            }
                        }
                });

            }

            if (processAward.OverrideWhtcFmv.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "OVERRIDEWHTCFMV",
                    FilterType = FilterType.Checkbox,
                    ReportFilterItems =
                        new List<ReportFilterItem>
                        {
                            new ReportFilterItem
                            {
                                Id =
                                    processAward.OverrideWhtcFmv.GetValueOrDefault()
                                        .ToString(CultureInfo.InvariantCulture),
                                Value = string.Empty
                            }
                        }
                });
            }

            return filterGraph;
        }

        /// <summary>
        /// insert data into the xml parameter table
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        [Trace]
        private void InsertXmlParams(string code, float? id, string value, DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            //sql
            var sql = new StringBuilder();
            sql.AppendLine(
                "insert into EMS_REPORT_XML_Params(PARAMCODE, PARAMID, PARAMVALUE, PARAMFROMDATE, PARAMTODATE) ");
            sql.AppendLine("Values(:PARAMCODE, :PARAMID, :PARAMVALUE, :PARAMFROMDATE, :PARAMTODATE)");

            //parameters
            var paramCode = new OracleParameter("PARAMCODE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = code
            };
            var paramId = new OracleParameter("PARAMID", OracleDbType.Decimal, ParameterDirection.Input) { Value = id };
            var paramValue = new OracleParameter("PARAMVALUE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = !string.IsNullOrEmpty(value) ? value : null
            };
            var paramFromDate = new OracleParameter("PARAMFROMDATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = fromDate
            };
            var paramToDate = new OracleParameter("PARAMTODATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = toDate
            };

            //execute
            context.Database.ExecuteSqlCommand(sql.ToString(), paramCode, paramId, paramValue, paramFromDate, paramToDate);
        }

        /// <summary>
        /// save report parameters
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="trucateTempTables"></param>
        [Trace]
        private void SaveReportParameters(ReportFilterGraph filterGraph, bool trucateTempTables = true)
        {
            //open a transaction
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    //truncate temporary tables
                    if (trucateTempTables) TruncateTemporaryTablesForRsAwards();

                    if (filterGraph.Filters.Any())
                    {
                        // get report Parameters
                        var reportParameters = GetReportParameters(filterGraph);

                        //iterate through repot parameters list and insert int the filter tables (global temporary tables)
                        foreach (var reportParameter in reportParameters)
                        {
                            InsertXmlParams(reportParameter.ParamCode,
                                reportParameter.ParamNumeric.HasValue
                                    ? (float?)reportParameter.ParamNumeric
                                    : reportParameter.ParamId, reportParameter.ParamValue, reportParameter.ParamFromDate,
                                reportParameter.ParamToDate);
                        }
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to Save Filters within a transaction");
                    trans.Rollback();
                }
            }
        }

        private List<ReportParameter> AddReportFilterItems(ReportFilter filter)
        {
           var reportParameters = new List<ReportParameter>();
            if (filter.FilterName != "AWARDNUMBER")
            {
                reportParameters.AddRange(
                     filter.ReportFilterItems.Select(
                         filterReportFilterItem =>
                             new ReportParameter(filter.FilterName, filterReportFilterItem.Value)));
            }
            else
            {
                foreach (var item in filter.ReportFilterItems)
                {
                    var awardNumbers = item.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var awardNumber in awardNumbers)
                    {
                        if (!string.IsNullOrEmpty(awardNumber))
                        {
                            reportParameters.Add(new ReportParameter(filter.FilterName, awardNumber.Trim()));
                        }
                    }
                }
            }
            return reportParameters;
        }

        /// <summary>
        /// get report parameters
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [Trace]
        private List<ReportParameter> GetReportParameters(ReportFilterGraph filterGraph)
        {

            // reportParameters
            var reportParameters = new List<ReportParameter>();

            //iterate through each filter and create a list of report parameters  for filters
            foreach (var filter in filterGraph.Filters.Where(a => a.ReportFilterItems.Any()))
            {
                switch (filter.FilterType)
                {
                    case FilterType.Text:
                        reportParameters.AddRange(AddReportFilterItems(filter));
                        break;
                    case FilterType.DateRange:
                        var isSingleDate = filter.ReportFilterItems.Count < 2;
                        if (!isSingleDate)
                        {
                            var fromDate = filter.ReportFilterItems.Count > 1
                                ? filter.ReportFilterItems.ElementAt(0).Value.ToDateTime()
                                : new DateTime(1900, 1, 1);
                            var toDate = filter.ReportFilterItems.Count > 1
                                ? (DateTime?)filter.ReportFilterItems.ElementAt(1).Value.ToDateTime()
                                : null;

                            reportParameters.Add(new ReportParameter(filter.FilterName, null, null, fromDate, toDate));
                        }
                        break;
                    case FilterType.DropDown:
                    case FilterType.Checkbox:
                    case FilterType.CheckboxDropDown:
                    case FilterType.RadioList:
                    case FilterType.SearchAndAdd:
                        filter.ReportFilterItems.ForEach(
                            x =>
                                reportParameters.Add(x.Id.IsNumeric()
                                    ? new ReportParameter(filter.FilterName, x.Value, paramNumeric: !string.IsNullOrEmpty(x.Id) ? Convert.ToDecimal(x.Id) : (decimal?)null)
                                    : new ReportParameter(filter.FilterName, x.Id)));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return reportParameters;
        }

        #endregion General

        #region process restricted awards

        #region Get

        /// <summary>
        /// generate restricted awards temporary table data
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="processEventsFilters"></param>
        /// <param name="isPiuDistribution"></param>
        [Trace]
        private void GenerateRestrictedAwardsTemporaryData(int companyId, ProcessEventsFilters processEventsFilters, bool isPiuDistribution = false)
        {
            var restrictedStockTypeCodeFilter = new ReportFilter
            {
                FilterName = "RESTRICTEDSTOCKTYPECODE",
                FilterType = FilterType.DropDown,
                ReportFilterItems = isPiuDistribution
                    ? new List<ReportFilterItem> { new ReportFilterItem { Id = "PIU", Value = "PIU" } }
                    : new List<ReportFilterItem>
                    {
                        new ReportFilterItem {Id = "A", Value = "RSA"}, new ReportFilterItem {Id = "P", Value = "RSP"},
                        new ReportFilterItem {Id = "U", Value = "RSU"},
                        new ReportFilterItem {Id = "CRSU", Value = "CRSU"}
                    }
            };

            var filterGraph = new ReportFilterGraph
            {
                Filters = new List<ReportFilter>
                {
                    restrictedStockTypeCodeFilter //, vestDateFilter
                }
            };

            if (!string.IsNullOrEmpty(processEventsFilters.GrantNumber))
            {
                var grantNumbers = new ReportFilter
                {
                    FilterName = "AWARDNUMBER",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = processEventsFilters.GrantNumber.Trim().ToLower() } }
                };
                filterGraph.Filters.Add(grantNumbers);
            }

            if (processEventsFilters.VestDateStart.HasValue || processEventsFilters.VestDateEnd.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "VESTDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.VestDateStart.HasValue ? processEventsFilters.VestDateStart.GetValueOrDefault().ToString("d") : new DateTime(1900, 1, 1).ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.VestDateEnd.HasValue ? processEventsFilters.VestDateEnd.GetValueOrDefault().ToString("d") : new DateTime(2100, 1, 1).ToString("d")
                        }
                    }
                });
            }

            if (processEventsFilters.GrantDateStart.HasValue || processEventsFilters.GrantDateEnd.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "AWARDDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.GrantDateStart.HasValue ? processEventsFilters.GrantDateStart.GetValueOrDefault().ToString("d") : new DateTime(1900, 1, 1).ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.GrantDateEnd.HasValue ? processEventsFilters.GrantDateEnd.GetValueOrDefault().ToString("d") : new DateTime(2100, 1, 1).ToString("d")
                        }
                    }
                });
            }

            if (processEventsFilters.DeferredReleaseDateStart.HasValue || processEventsFilters.DeferredReleaseDateEnd.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "RELEASEDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.DeferredReleaseDateStart.HasValue ? processEventsFilters.DeferredReleaseDateStart.GetValueOrDefault().ToString("d") : new DateTime(1900, 1, 1).ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.DeferredReleaseDateEnd.HasValue ? processEventsFilters.DeferredReleaseDateEnd.GetValueOrDefault().ToString("d") : new DateTime(2100, 1, 1).ToString("d")
                        }
                    }
                });
            }

            if (processEventsFilters.RetirementEligibilityDateStart.HasValue || processEventsFilters.RetirementEligibilityDateEnd.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "REDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.RetirementEligibilityDateStart.HasValue ? processEventsFilters.RetirementEligibilityDateStart.GetValueOrDefault().ToString("d") : new DateTime(1900, 1, 1).ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.RetirementEligibilityDateEnd.HasValue ? processEventsFilters.RetirementEligibilityDateEnd.GetValueOrDefault().ToString("d") : new DateTime(2100, 1, 1).ToString("d")
                        }
                    }
                });
            }

            if (processEventsFilters.TaxationRetirementEligibilityDateStart.HasValue || processEventsFilters.TaxationRetirementEligibilityDateEnd.HasValue)
            {
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "TAXATIONREDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.TaxationRetirementEligibilityDateStart.HasValue ? processEventsFilters.TaxationRetirementEligibilityDateStart.GetValueOrDefault().ToString("d") : new DateTime(1900, 1, 1).ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = processEventsFilters.TaxationRetirementEligibilityDateEnd.HasValue ? processEventsFilters.TaxationRetirementEligibilityDateEnd.GetValueOrDefault().ToString("d") : new DateTime(2100, 1, 1).ToString("d")
                        }
                    }
                });
            }

            SaveReportParameters(filterGraph);
            PreviewTaxableEvents(companyId, processEventsFilters.TaxEventTypeCode, processEventsFilters.IsUnsuspended ? "Unsuspended" : "Standard");
        }

        /// <summary>
        /// call stored procedure to create temp data which will be used to dispaly and process RS events
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="taxEventTypeCode"></param>
        /// <param name="processingType"></param>
        [Trace]
        private void PreviewTaxableEvents(int companyId, string taxEventTypeCode, string processingType)
        {
            var p1 = new OracleParameter("InCompanyID", companyId);
            var p2 = new OracleParameter("InRSTaxEventTypeCode", taxEventTypeCode);
            var p3 = new OracleParameter("InProcessingType", processingType);

            var parameters = new object[] { p1, p2, p3 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_GET_TAXABLE_EVENTS.SP_EMS_PREVIEW_START(InCompanyID => :InCompanyID, InRSTaxEventTypeCode => :InRSTaxEventTypeCode, InProcessingType => :InProcessingType); END;",
                parameters);
        }

        /// <summary>
        /// Get Restricted Awards for processing
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="processEventsFilters"></param>
        /// <param name="isPiuDistribution"></param>
        /// <returns></returns>
        [Trace]
        public ProcessInterimAward GetRestrictedAwards(int userId, int companyId, int pageSize, int page, ProcessEventsFilters processEventsFilters, bool isPiuDistribution = false)
        {
            //create process award
            var processAward = new ProcessInterimAward();

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();

                GenerateRestrictedAwardsTemporaryData(companyId, processEventsFilters, isPiuDistribution);

                //get the market price data from the temp table for validation
                var sql = "SELECT DISTINCT DATEITEM FROM EMS_TEMP_DATE_LIST";
                var marketPriceZeroDates = context.Database.SqlQuery<DateTime>(sql).ToList();

                //get main query
                sql = GetRsAwardsQueryString();

                //get the awards to be processed
                //var awards = context.Database.SqlQuery<InterimAward>(sql).Skip(3000 * (2 - 1)).Take(3000).ToList();
                var awards = context.Database.SqlQuery<InterimAward>(sql).ToList();
                awards = FilterPreviews(awards, userId, companyId);
                if (processEventsFilters.GrantAttributeFilters?.Any() == true)
                {
                    var filteredAwardIds = _customAttributeFilterRepository.GetAwardsForCustomAttribute(processEventsFilters.GrantAttributeFilters, companyId).GetAwaiter().GetResult();
                    awards = awards.Where(award => filteredAwardIds.Contains(award.Id)).ToList();
                }
                if (processEventsFilters.ParticipantAttributeFilters?.Any() == true)
                {
                    var filteredEquityHolderIds = _customAttributeFilterRepository.GetFilteredEquityHolders(processEventsFilters.ParticipantAttributeFilters, companyId).GetAwaiter().GetResult();
                    awards = awards.Where(award => filteredEquityHolderIds.Contains(award.EquityholderId)).ToList();
                }


                //check whether plans without fmv record exists of not
                var plansWithoutFmvRecordsExist = IsPlansWithoutFmvRecords(companyId);

                //modify process awards
                processAward.Awards = awards;
                processAward.MarketPriceZeros = marketPriceZeroDates;
                processAward.IsPlansWithoutFmvRecords = plansWithoutFmvRecordsExist;
                processAward.RsTaxEventTypeCode = processEventsFilters.TaxEventTypeCode;


            }

            //return awards to process
            return processAward;
        }

        private List<InterimAward> FilterPreviews(List<InterimAward> transactions, int userId, int companyId)
        {
            var filterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            var equityHolderIds = transactions.Where(dt => dt.EquityholderId != 0).Select(dt => dt.EquityholderId).Distinct().ToList();

            var combinedPredicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            combinedPredicate = combinedPredicate.And(x => equityHolderIds.Contains((int)x.EQUITYHOLDERID));
            combinedPredicate = combinedPredicate.And(x => x.COMPANYID == companyId).And(filterPredicate);

            var matchingEquityHolders = context.EMS_EQUITYHOLDERS.AsExpandable()
                .Where(combinedPredicate)
                .Select(x => (int)x.EQUITYHOLDERID)
                .Distinct()
                .ToList();

            var filteredTransactions = transactions.Where(dt => matchingEquityHolders.Contains(dt.EquityholderId)).ToList();

            return filteredTransactions;
        }



        /// <summary>
        /// get restriced awards options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ProcessAwardOptions GetRestictedAwardOptions(int companyId)
        {
            //get options for user accounts
            var options = new ProcessAwardOptions
            {
                EventTypes = GetEventTypes(companyId),
                GrantPackageCodes = GetGrantPackageCodesForRsEvents(companyId)
            };

            //return options
            return options;
        }

        /// <summary>
        /// get sql query string  to display restricted awards to process events
        /// </summary>
        /// <returns></returns>
        [Trace]
        private string GetRsAwardsQueryString()
        {

            var sql = @"
              select rsawardid id, awardnumber, equityholderid, name, eventtype, eventdate, equityholdercode, awardtype, restrictedstocktypecode, awarddate, sharesgranted,
                     vestdate, suspensionreleasedate, grantacceptancereleasedate, retirementeligibilitydate, taxationretirementeligibilitydate, stockoptionplanname,
                     relationship, equityholderstatus, releasedate, country, subsidiary, branch, labels, grantpackagecode, numberofeventshares, deusharesawarded, marketpricedate, divequivalentsid, fmv
                from (
                  select award.rsawardid, award.awardnumber, award.equityholderid, f_ems_equityholder_name(award.equityholderid,'F') name, DECODE(LOWER(TE.RSTAXEVENTTYPECODE), '83b', '83b Election', 'dr', 'Releases', 'Vesting')  AS eventtype, eventdate, equityholder.equityholdercode,
                         case
                           when upper(award.restrictedstocktypecode) = 'A' then 'RSA'
                           when upper(award.restrictedstocktypecode) = 'P' then 'RSP'
                           when upper(award.restrictedstocktypecode) = 'PSS' then 'PSS'
                           when upper(award.restrictedstocktypecode) = 'CRSU' then 'CRSU'
                           when upper(award.restrictedstocktypecode) = 'PIU' then 'PIU'
                           else 'RSU'
                         end awardtype,
                         award.restrictedstocktypecode, award.awarddate, award.sharesorunitsissued sharesgranted, trunc(te.eventdate) vestdate,
                         trunc(award.suspendreleasedate) suspensionreleasedate, trunc(award.grantactionchangedatetime) grantacceptancereleasedate,
                         award.reteligibilitydate retirementeligibilitydate, award.taxationredate taxationretirementeligibilitydate,  plan.stockoptionplanname, ed.relationship, ed.equityholderstatus, null releasedate,
                         nvl(ed.country, '') country, nvl(subsidiary.subsidiary, '') subsidiary, nvl(branch.branch, '') branch, (
                              select listagg(l.value, ', ') within group (order by l.value) 
                                from bs__lookup_value l, ems_award_label lb 
                               where l.lookupid = lb.lookupid
                                 and award.rsawardid = lb.grantorawardid
                                 and award.companyid = l.companyid
                                 and lb.awardtype = 'R'
                               group by lb.grantorawardid
                         ) labels, (
                              select l.value
                                from bs__lookup_value l
                               where l.lookupid = award.grantpackagecodeid
                         ) grantpackagecode, decode(lower(te.rstaxeventtypecode), 'deuvestnotrel', te.desharestaxed, (te.sharestaxed + te.desharestaxed)) numberofeventshares,  pkg_ems_deu.f_ems_deu_total_shares_awarded(award.rsawardid, te.eventdate) as deusharesawarded,
                         pkg_ems_securities.f_get_market_price_date(trunc(te.eventdate), plan.stockoptionplanid, decode(lower(award.restrictedstocktypecode), 'crsu', 'CRSUGROSSCASHVALUE', 'RTAXCOMP')) as marketpricedate,
                         te.divequivalentsid,
                         f_ems_get_market_price_fmv(te.eventdate, plan.stockoptionplanid) as fmv
                    from ems_rs_award award, ems_equityholder equityholder, bs__ems_stock_option_plan plan, (
                             select ed.equityholderid,
                                   case
                                    when upper(ed.relationshiptocompanycode) = 'E' then 'Employee'
                                    when upper(ed.relationshiptocompanycode) = 'N' then 'Non Employee'
                                    else ed.relationshiptocompanycode
                                   end relationship,
                                   case
                                    when upper(ed.statuscode) = 'A' then 'Active'
                                    when upper(ed.statuscode) = 'T' then 'Terminated'
                                    else upper(ed.statuscode)
                                   end equityholderstatus, (select description from bs__lookup_value where lookupid = ed.homecountrylookupid) country
                              from ems_equityholder_data ed
                             where ed.asofdate = (
                                     select max(ed1.asofdate)
                                       from ems_equityholder_data ed1
                                      where ed.equityholderid = ed1.equityholderid
                                      group by ed1.equityholderid
                                 )
                       ) ed, (
                          select category.equityholderid, lv.value subsidiary
                            from ems_equityholder_lookup_categ category, bs__lookup_value lv
                           where  category.lookupid = lv.lookupid
                           and category.lookupcategoryid = 23
                             and category.asofdate = (
                                 select max(category1.asofdate)
                                   from ems_equityholder_lookup_categ category1
                                  where category1.equityholderid = category.equityholderid
                                  and category1.lookupcategoryid = category.lookupcategoryid
                                  group by category1.equityholderid, category1.lookupcategoryid
                               ) 
                       ) subsidiary, (
                          select category.equityholderid, (select value from bs__lookup_value where lookupid = category.lookupid) branch
                            from ems_equityholder_lookup_categ category
                           where category.lookupcategoryid = 4
                             and category.asofdate = (
                                 select max(category1.asofdate)
                                   from ems_equityholder_lookup_categ category1
                                  where category.equityholderid = category1.equityholderid
                                  group by category1.equityholderid
                               ) 
                       ) branch, ems_temp_rs_taxable_event te, ems_temp_security_issue si
                   where award.equityholderid = equityholder.equityholderid
                     and award.companyid = equityholder.companyid
                     and award.stockoptionplanid = plan.stockoptionplanid
                     and equityholder.equityholderid = ed.equityholderid
                     and equityholder.equityholderid = subsidiary.equityholderid (+)
                     and equityholder.equityholderid = branch.equityholderid (+)
                     and award.rsawardid = te.rsawardid
                     and te.securityissueid = si.securityissueid (+)
                     and lower(te.rstaxeventtypecode) in ('nv', 'dv', 'dr', '83b', 'crsupayout', 'rsuredate', 'rsurevestwrel', 'rsurevestwdef', 'piu', 'deuvestnotrel', 'vr83b', 'rsaredate', 'rsarevestwrel', 'rsarevestwdef')
                   union all
                  select award.rsawardid, award.awardnumber, award.equityholderid, f_ems_equityholder_name(award.equityholderid,'F') name, 'Deferral' AS eventtype, DEFERREDDATE AS eventdate, equityholder.equityholdercode,
                         case
                           when upper(award.restrictedstocktypecode) = 'A' then 'RSA'
                           when upper(award.restrictedstocktypecode) = 'P' then 'RSP'
                           when upper(award.restrictedstocktypecode) = 'PSS' then 'PSS'
                           when upper(award.restrictedstocktypecode) = 'CRSU' then 'CRSU'
                           when upper(award.restrictedstocktypecode) = 'PIU' then 'PIU'
                           else 'RSU'
                         end awardtype,
                         award.restrictedstocktypecode, award.awarddate, award.sharesorunitsissued sharesgranted, trunc(te.eventdate) vestdate,
                         trunc(award.suspendreleasedate) suspensionreleasedate, trunc(award.grantactionchangedatetime) grantacceptancereleasedate,
                         award.reteligibilitydate retirementeligibilitydate, award.taxationredate taxationretirementeligibilitydate, plan.stockoptionplanname, ed.relationship, ed.equityholderstatus, award.releasedate,
                         nvl(ed.country, '') country, nvl(subsidiary.subsidiary, '') subsidiary, nvl(branch.branch, '') branch, (
                              select listagg(l.value, ', ') within group (order by l.value) 
                                from bs__lookup_value l, ems_award_label lb 
                               where l.lookupid = lb.lookupid
                                 and award.rsawardid = lb.grantorawardid
                                 and award.companyid = l.companyid
                                 and lb.awardtype = 'R'
                               group by lb.grantorawardid
                         ) labels, (
                              select l.value
                                from bs__lookup_value l
                               where l.lookupid = award.grantpackagecodeid
                         ) grantpackagecode, decode(lower(te.rstaxeventtypecode), 'deuvestnotrel', df.desharesdeferred, (df.sharesdeferred + df.desharesdeferred)) numberofeventshares,  pkg_ems_deu.f_ems_deu_total_shares_awarded(award.rsawardid, te.eventdate) as deusharesawarded,
                         pkg_ems_securities.f_get_market_price_date(trunc(te.eventdate), plan.stockoptionplanid, decode(lower(award.restrictedstocktypecode), 'crsu', 'CRSUGROSSCASHVALUE', 'RTAXCOMP')) as marketpricedate,
                         te.divequivalentsid,
                         f_ems_get_market_price_fmv(te.eventdate, plan.stockoptionplanid) as fmv
                    from ems_rs_award award, ems_equityholder equityholder, bs__ems_stock_option_plan plan, (
                             select ed.equityholderid,
                                   case
                                    when upper(ed.relationshiptocompanycode) = 'E' then 'Employee'
                                    when upper(ed.relationshiptocompanycode) = 'N' then 'Non Employee'
                                    else ed.relationshiptocompanycode
                                   end relationship,
                                   case
                                    when upper(ed.statuscode) = 'A' then 'Active'
                                    when upper(ed.statuscode) = 'T' then 'Terminated'
                                    else upper(ed.statuscode)
                                   end equityholderstatus, (select description from bs__lookup_value where lookupid = ed.homecountrylookupid) country
                              from ems_equityholder_data ed
                             where ed.asofdate = (
                                     select max(ed1.asofdate)
                                       from ems_equityholder_data ed1
                                      where ed.equityholderid = ed1.equityholderid
                                      group by ed1.equityholderid
                                 )
                       ) ed, (
                          select category.equityholderid, lv.value subsidiary
                            from ems_equityholder_lookup_categ category, bs__lookup_value lv
                           where  category.lookupid = lv.lookupid
                           and category.lookupcategoryid = 23
                             and category.asofdate = (
                                 select max(category1.asofdate)
                                   from ems_equityholder_lookup_categ category1
                                  where category1.equityholderid = category.equityholderid
                                  and category1.lookupcategoryid = category.lookupcategoryid
                                  group by category1.equityholderid, category1.lookupcategoryid
                               ) 
                       ) subsidiary, (
                          select category.equityholderid, (select value from bs__lookup_value where lookupid = category.lookupid) branch
                            from ems_equityholder_lookup_categ category
                           where category.lookupcategoryid = 4
                             and category.asofdate = (
                                 select max(category1.asofdate)
                                   from ems_equityholder_lookup_categ category1
                                  where category.equityholderid = category1.equityholderid
                                  group by category1.equityholderid
                               ) 
                       ) branch, ems_temp_rsu_deferral df, ems_temp_rs_taxable_event te, ems_temp_security_issue si
                   where award.equityholderid = equityholder.equityholderid
                     and award.companyid = equityholder.companyid
                     and award.stockoptionplanid = plan.stockoptionplanid
                     and equityholder.equityholderid = ed.equityholderid
                     and equityholder.equityholderid = subsidiary.equityholderid (+)
                     and equityholder.equityholderid = branch.equityholderid (+)
                     and award.rsawardid = df.rsawardid
                     and df.rsudeferralid = te.rsudeferralid
                     and df.securityissueid = si.securityissueid (+)
                   )
               order by vestdate, name, numberofeventshares";

            return sql;

        }

        /// <summary>
        /// Get RS Event Types
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> GetEventTypes(int companyId)
        {
            bool retirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
            var data = new Dictionary<string, string>
            {
                {"NV", "Vest with Release"},
                {"DV", "Vest with Deferral"},
                {"DR", "Deferred Release"},
                {"CRSUPayout", "Cash Payout Time Based"},
                {"83b", "83b"},
                { "RSUREDate", "RSU/DSU – Retirement Eligibility Date"},
                { "RSUREVestWRel", "RSU/DSU – Vest with Release after Retirement Eligibility Date"},
                { "RSUREVestWDef", "RSU/DSU – Vest with Deferral after Retirement Eligibility Date"},
                {"DEUVestNotRel", "DEU Vested Not Released"},
                {"VR83b", "Vest with Release after 83b"}
            };

            // Add RSA retirement eligibility taxation rules if flag is enabled
            if (retirementEligibilityRuleEnabled)
                data.AddRange(new Dictionary<string,string> {
                    { "RSAREDate", "RSA – Retirement Eligibility Date"},
                    { "RSAREVestWRel", "RSA – Vest with Release after Retirement Eligibility Date"}
                });
            return data;
        }

        /// <summary>
        /// Get Grant package codes for the company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<int, string> GetGrantPackageCodesForRsEvents(int companyId)
        {
            var result =
                context.BS__LOOKUP_VALUES.Where(a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == 29)
                    .Select(a => new { LookupId = (int)a.LOOKUPID, GrantPackageCode = a.VALUE })
                    .ToDictionary(a => a.LookupId, a => a.GrantPackageCode);

            return !result.Any() ? new Dictionary<int, string>() : result;
        }

        #endregion Get

        #region Process

        /// <summary>
        /// process rs events for selected records
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="processAward"></param>
        /// <param name="isPiuDistribution"></param>
        /// <returns></returns>
        [Trace]
        public ISaveAwardsProcessingResult ProcessRestrictedAwards(int companyId, int userId, ProcessInterimSelectedAward processAward, bool isPiuDistribution = false)
        {
            var result = new SaveAwardsProcessingResult();

            using (var ctx = context.Database.Connection)
            {
                try
                {
                    ctx.Open();


                    GenerateRestrictedAwardsTemporaryData(companyId, processAward.EventsFilters, isPiuDistribution);
                    var countTempEvents = context.Database.SqlQuery<int?>("select count(1) from EMS_TEMP_RS_TAXABLE_EVENT").FirstOrDefault();

                    //get filter graph for processing the restricted awards
                    var filterGraph = GetOverridesForProcessFilterGraph(processAward);
                    SaveReportParameters(filterGraph, false);



                    var pageSize = 500;
                    var page = 1;

                    if (countTempEvents != null && countTempEvents > 0 && countTempEvents != processAward.Awards.Count)
                    {
                        List<ProcessSelectedRsAward> awards;

                        if (processAward.EventsFilters.TaxEventTypeCode == "DEUVestNotRel")
                        {
                            DeleteNonSelectedDEUVestNotRelFromTempTaxableEvents(processAward.Awards);
                        }

                        if (processAward.Awards.Count <= 500)
                        {
                            awards = processAward.Awards;
                            DeleteFromTemporaryTaxableEvents(awards, false);
                        }
                        else
                        {

                            var awardTempTaxableEvents = context.Database.SqlQuery<AwardTempTaxableEvent>("select * from EMS_TEMP_RS_TAXABLE_EVENT").ToList();


                            var awardsToBeDeleted =
                                awardTempTaxableEvents.Where(
                                        a =>
                                            !processAward.Awards.Any(
                                                b => a.RsAwardId == b.Id && a.EventDate == b.EventDate))
                                    .Select(a => new ProcessSelectedRsAward
                                    {
                                        Id = a.RsAwardId.ToInt(),
                                        EventDate = a.EventDate.GetValueOrDefault()
                                    }).ToList();


                            awards = awardsToBeDeleted.Select(a => a).OrderBy(a => a.Id).ThenBy(a => a.EventDate).Skip(pageSize * (page - 1)).Take(pageSize).ToList();
                            while (awards.Count > 0)
                            {
                                DeleteFromTemporaryTaxableEvents(awards, true);
                                page++;
                                awards = awardsToBeDeleted.Select(a => a).OrderBy(a => a.Id).ThenBy(a => a.EventDate).Skip(pageSize * (page - 1)).Take(pageSize).ToList();
                            }
                        }

                    }

                    //get the counts for tax events, rsu deferrals, and security issues
                    var taxEventCount = context.EMS_RS_TAXABLE_EVENTS.Count();
                    var rsuDeferralCount = context.EMS_RSU_DEFERRALS.Count();
                    var securityIssueCount = context.BS__EMS_SECURITY_ISSUES.Count(); 
                    
                    //build the sql
                    var sql = new StringBuilder();
                    sql.AppendLine("BEGIN");
                    sql.Append("   PKG_EMS_RS_TAXABLE_EVENT.");
                    switch (processAward.EventsFilters.TaxEventTypeCode)
                    {
                        case "83b":
                        case "PIU83b":
                            sql.Append("SP_EMS_PROCESS_RS_83B(in_companyid => :in_companyid, in_userid => :in_userid);");
                            break;
                        case "NV":
                        case "CRSUPayout":
                        case "RSUREDate":
                        case "RSUREVestWRel":
                        case "RSAREDate":
                        case "RSAREVestWRel":
                        case "PIU": 
                        case "VR83b":
                            sql.Append(
                                "SP_EMS_PROCESS_RS_VEST_W_REL(in_companyid => :in_companyid, InRSTaxEventTypeCode => :InRsTaxEventTypeCode, in_userid => :in_userid);");
                            break;
                        case "DV":
                        case "RSUREVestWDef":
                        case "DEUVestNotRel":
                            sql.Append(
                                "SP_EMS_PROCESS_RS_VEST_W_DEF(in_companyid => :in_companyid, InRSTaxEventTypeCode => :InRsTaxEventTypeCode, in_userid => :in_userid);");
                            break;
                        case "DR":
                            sql.Append(
                                "SP_EMS_PROCESS_RS_DEF_REL(in_companyid => :in_companyid, InRSTaxEventTypeCode => :InRsTaxEventTypeCode, in_userid => :in_userid);");
                            break;
                    }
                    sql.AppendLine("END;");


                    if (new[] { "83b", "PIU83b" }.Contains(processAward.EventsFilters.TaxEventTypeCode))
                    {
                        var p1 = new OracleParameter("in_companyid", companyId);
                        var p2 = new OracleParameter("in_userid", userId);
                        var parameters = new object[] { p1, p2 };
                        context.Database.ExecuteSqlCommand(sql.ToString(), parameters);
                    }
                    else
                    {
                        var p1 = new OracleParameter("in_companyid", companyId);
                        var p2 = new OracleParameter("InRsTaxEventTypeCode", processAward.EventsFilters.TaxEventTypeCode);
                        var p3 = new OracleParameter("in_userid", userId);
                        var parameters = new object[] { p1, p2, p3 };

                        var awardKeys = processAward.Awards.Select(b => b.Id).ToList();

                        var awardEntities = context.EMS_RS_AWARDS.Where(x => awardKeys.Contains((int)x.RSAWARDID) && x.RETELIGIBILITYDATE == null && x.EMS_EQUITYHOLDER != null && x.EMS_EQUITYHOLDER.RETELIGIBILITYDATE != null).Include(a => a.EMS_EQUITYHOLDER).ToList();

                        if (processAward.EventsFilters.TaxEventTypeCode == "RSUREDate" && awardEntities.Any())
                        {
                            using (var trans = context.Database.BeginTransaction())
                            {
                                try
                                {
                                    foreach (var award in awardEntities)
                                    {
                                        award.RETELIGIBILITYDATE = award.EMS_EQUITYHOLDER.RETELIGIBILITYDATE;
                                    }
                                    context.SaveChanges();
                                    context.Database.ExecuteSqlCommand(sql.ToString(), parameters);
                                    trans.Commit();
                                }
                                catch (Exception ex)
                                {
                                    Log.Error(ex, "Unable to Save Filters within a transaction");
                                    trans.Rollback();
                                }
                            }
                        }
                        else
                        {
                            context.Database.ExecuteSqlCommand(sql.ToString(), parameters);
                        }
                    }

                    result.RecordsChanged += processAward.Awards.Count;
                    result.TaxEventsProcessed = context.EMS_RS_TAXABLE_EVENTS.Count() - taxEventCount;
                    result.RsuDeferralsProcessed = context.EMS_RSU_DEFERRALS.Count() - rsuDeferralCount;
                    result.SecurityIssuesProcessed = context.BS__EMS_SECURITY_ISSUES.Count() - securityIssueCount;

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to execute procedure to process restricted awards");
                    result.Errors.Add("Unable to process awards");
                }
            }

            return result;

        }

        /// <summary>
        /// execute query to delete temp tax data
        /// </summary>
        /// <param name="awards"></param>
        /// <param name="exists"></param>
        [Trace]
        private void DeleteFromTemporaryTaxableEvents(List<ProcessSelectedRsAward> awards, bool exists)
        {
            var index = 0;
            var unionSql = new StringBuilder();
            var deleteSQl = new StringBuilder();

            awards.ForEach(award =>
            {
                unionSql.AppendLine($"select {award.Id} Id, to_date('{award.EventDate:d}', 'mm/dd/yyyy') eventDate from dual");
                    index++;
                if (awards.Count != index) unionSql.AppendLine("union all");
            });

            deleteSQl.AppendLine("delete from ems_temp_rs_taxable_event e1");
            deleteSQl.AppendLine(exists ? "where exists (" : "where not exists (");

            deleteSQl.AppendLine("select null from (");
            deleteSQl.AppendLine($"{unionSql}");
            deleteSQl.AppendLine(") e2");
            deleteSQl.AppendLine("where e1.rsawardid = e2.id");
            deleteSQl.AppendLine("and e1.eventdate = e2.eventdate");

            deleteSQl.AppendLine(")");
            context.Database.ExecuteSqlCommand(deleteSQl.ToString());
        }

        /// <summary>
        /// execute query to delete temp tax data
        /// </summary>
        /// <param name="awards"></param>
        /// <param name="exists"></param>
        [Trace]
        private void DeleteNonSelectedDEUVestNotRelFromTempTaxableEvents(List<ProcessSelectedRsAward> awards)
        {
            var deleteSQl = new StringBuilder();

            var unionSql = string.Join(" union all ", awards.Select(a => $"select {a.Id} Id, to_date('{a.EventDate:MM/dd/yyyy}', 'MM/dd/yyyy') eventDate from dual"));
            var divEquivalentsIds = "(" + string.Join(",", awards.SelectMany(a => a.DivEquivalentsIds)) + ")";

            deleteSQl.AppendLine("delete from ems_temp_rs_taxable_event e1");
            deleteSQl.AppendLine("where not exists (");
            deleteSQl.AppendLine("select null from (");
            deleteSQl.AppendLine($"{unionSql}");
            deleteSQl.AppendLine(") e2");
            deleteSQl.AppendLine("where e1.rsawardid = e2.id");
            deleteSQl.AppendLine("and e1.eventdate = e2.eventdate");
            deleteSQl.AppendLine($"and e1.divequivalentsid in {divEquivalentsIds}");
            deleteSQl.AppendLine(")");
            context.Database.ExecuteSqlCommand(deleteSQl.ToString());
        }

        /// <summary>
        /// truncate temporary tables
        /// </summary>
        [Trace]
        private void TruncateTemporaryTablesForRsAwards()
        {
            context.Database.Truncate("EMS_TEMP_RS_TAXABLE_EVENT");
            context.Database.Truncate("EMS_REPORT_XML_Params");
            context.Database.Truncate("EMS_TEMP_RSU_DEFERRAL");
            context.Database.Truncate("EMS_TEMP_SECURITY_ISSUE");
        }

        /// <summary>
        /// get stock plan option validation status for records without FMV entries
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private bool IsPlansWithoutFmvRecords(int companyId)
        {
            //get plan definition count
            var plans = (from security in context.BS__EMS_SECURITIES.Where(a => a.COMPANYID == companyId)
                         join plan in context.BS__EMS_STOCK_OPTION_PLANS on security.SECURITYID equals plan.SECURITYID
                         from fmvType in context.EMS_PLAN_FMV_DEFINITION_TYPES.Where(a => !new[] { "A", "E" }.Contains(a.CATEGORY) && (plan.PIUDISTRIBUTIONMETHOD != null || (plan.PIUDISTRIBUTIONMETHOD == null && a.CATEGORY != "I")))
                         join fmvDefinition in context.EMS_PLAN_FMV_DEFINITIONS on
                         new { A = plan.STOCKOPTIONPLANID, B = fmvType.FMVTYPE } equals
                         new { A = fmvDefinition.STOCKOPTIONPLANID, B = fmvDefinition.FMVTYPE } into def
                         from fd in def.DefaultIfEmpty()
                         select new { plan.STOCKOPTIONPLANID, fmvType.FMVTYPE, fd }).Where(a => a.fd == null);

            return plans.Any();
        }
        #endregion Process

        #region Delete
        /// <summary>
        /// Delete taxable events
        /// </summary>
        [Trace]
        public ISaveResult DeleteTaxableEvents(int companyId, int userId, int taxableEventId)
        {

            var result = new SaveResult();

            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inuserid", userId);
            var p3 = new OracleParameter("intaxableeventid", taxableEventId);

            var parameters = new object[] { p1, p2, p3 };

            //get taxableeventtypecode 
            var rstypecode = context.EMS_RS_TAXABLE_EVENTS.Where(x=> x.RSTAXABLEEVENTID == taxableEventId).Select(x => new { x.RSTAXEVENTTYPECODE, x.VESTINGSCHEDULEASOFDATE, x.RSAWARDID}).FirstOrDefault();
            var isRetirementFeatureFlagEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
            //if rstypecode is RSUREDate or RSUREDate, then delete the associated vesting schedule
            if (isRetirementFeatureFlagEnabled && (rstypecode.RSTAXEVENTTYPECODE == nameof(TransactionType.RSUREDate)|| rstypecode.RSTAXEVENTTYPECODE == nameof(TransactionType.RSAREDate)))
            {
                var vestingScheduleid = context.EMS_RS_AWARDS.Where(x=> x.RSAWARDID == rstypecode.RSAWARDID).Select(x => x.VESTINGSCHEDULEID).FirstOrDefault();
                var ismultipleVestingScheduleExist = context.BS__EMS_VESTING_SCHEDULES
                                                        .Where(x => x.VESTINGSCHEDULEID == vestingScheduleid)
                                                        .OrderBy(x => x.ASOFDATE)
                                                        .Skip(1).Any();
                if (vestingScheduleid != null && rstypecode.VESTINGSCHEDULEASOFDATE != null && ismultipleVestingScheduleExist)
                {
                    _awardRepository.DeleteVestingSchedule((int)vestingScheduleid, (DateTime)rstypecode.VESTINGSCHEDULEASOFDATE, userId);
                }
                else
                {
                    //get vestingscheduleid for deus of the award
                    var deuvestingscheduleids = context.EMS_DIV_EQUIVALENTS.Where(x => x.RSAWARDID == rstypecode.RSAWARDID).Select(x => x.VESTINGSCHEDULEID).ToList();
                   
                    // Append vestingScheduleid to deuvestingscheduleids
                    if (vestingScheduleid != null && int.TryParse(vestingScheduleid.ToString(), out int parsedId))
                    {
                        deuvestingscheduleids.Add(parsedId);
                    }

                    var updatesql = $@"update BS__EMS_VESTING_SCHED_SEGMENT
                                       set retirementeligibleshares = null
                                     where vestingScheduleid in ({string.Join(",", deuvestingscheduleids)})";

                    context.Database.ExecuteSqlCommand(updatesql);
                }
            }

            var sql = @"begin
                          SP_EMS_DEL_TAXABLE_EVENTS(incompanyid => :incompanyid, inuserid => :inuserid, intaxableeventid => :intaxableeventid);
                        end;";

            try
            {

                result.RecordsChanged = context.Database.ExecuteSqlCommand(sql, parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting Taxable Events.");
                result.Errors.Add("Error deleting Taxable Events");
            }

            return result;
        }
        #endregion Delete

        #endregion process restricted awards

        #region Process Performance Awards

        #region Get

        /// <summary>
        /// Get Records to Process Performance Awards
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="perfAwardFilters"></param>
        /// <returns></returns>
        [Trace]
        public ProcessInterimPerformanceAward GetPerformanceAwards(int companyId, int userId, ProcessPerfAwardFilters perfAwardFilters)
        {
            var result = new ProcessInterimPerformanceAward();
            List<InterimPerformanceAward> awards;
            var awardTrans = new AwardEnumTranslator();

            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            var optionPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            var performanceEventType = perfAwardFilters.PerformanceEventType;
            var performanceFactor = perfAwardFilters.PerformanceFactor;
            var performanceAwardType = perfAwardFilters.PerformanceModel;
            var vestBeginDate = perfAwardFilters.VestBeginDate;
            var vestEndDate = perfAwardFilters.VestEndDate;
            var beginDate = perfAwardFilters.BeginDate;
            var endDate = perfAwardFilters.EndDate;
            var grantTypes = perfAwardFilters.GrantTypes;
            var grantNumber = perfAwardFilters.PerfGrantNumber;

            if (perfAwardFilters.ParticipantAttributeFilters.Count > 0)
            {
                var filteredEquityHolderIds = _customAttributeFilterRepository.GetFilteredEquityHolders(
                    perfAwardFilters.ParticipantAttributeFilters, companyId).GetAwaiter().GetResult();

                // With the following, which actually updates the predicates:
                predicate = predicate.And(a => filteredEquityHolderIds.Contains(a.EQUITYHOLDERID ?? 0));
                optionPredicate = optionPredicate.And(a => filteredEquityHolderIds.Contains(a.EQUITYHOLDERID ?? 0));
            }

            var translatedGrantTypes = new List<string>();
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                optionPredicate = optionPredicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            foreach (var grantType in grantTypes)
            {
                var code = awardTrans.TranslateAwardType(grantType, "");
                translatedGrantTypes.Add(code);
            }

            var isPiuBased = translatedGrantTypes.Count == 1 && translatedGrantTypes.First().Equals("PIU");

            Expression<Func<EMS_RS_AWARD, bool>> awardAcceptedOrNotRequiredPredicate = a =>
                a.GRANTACTIONSETUPCODE != (int)GrantActionSetup.AcceptanceRequired ||
                a.GRANTACTIONSETUPCODE == (int)GrantActionSetup.AcceptanceRequired && a.GRANTACTIONSTATUSCODE == (int)GrantActionStatus.Accepted && a.GRANTACTIONCHANGEDATETIME != null;

            if (!string.IsNullOrEmpty(grantNumber))
            {
                predicate = predicate.And(a => a.AWARDNUMBER == grantNumber);
                optionPredicate = optionPredicate.And(a => a.GRANTNUMBER == grantNumber);
            }

            predicate = predicate.And(a => a.COMPANYID == companyId);
            optionPredicate = optionPredicate.And(a => a.COMPANYID == companyId);

            optionPredicate = optionPredicate.And(a => a.STATUS.Equals("A"));

            switch (performanceEventType)
            {
                case PerformanceEventType.PerformanceBanking:
                    predicate = predicate.And(a => a.STATUS.Equals("A"));
                    if (isPiuBased)
                    {
                        predicate = predicate.And(a => a.RESTRICTEDSTOCKTYPECODE == "PIU" && a.PIUVESTINGTYPE == "P");
                        // Will always be false because options table doesn't contain PIU. This is used to filter non piu options from being showing in events list
                        optionPredicate = optionPredicate.And(a => a.OPTIONTYPECODE == "PIU");
                    }
                    else
                    {
                        predicate = predicate.And(a => translatedGrantTypes.Contains(a.RESTRICTEDSTOCKTYPECODE));
                        optionPredicate = optionPredicate.And(a => translatedGrantTypes.Contains(a.OPTIONTYPECODE));
                    }
                    awards = GetBankingAwardsToProcess(companyId, performanceFactor, beginDate, endDate, predicate, optionPredicate, PerformanceAwardType.Hybrid == performanceAwardType);
                    break;
                case PerformanceEventType.VestWithRelease:
                    predicate = predicate.And(a => a.STATUS.Equals("A") || (a.STATUS.Equals("C") && a.RESTRICTEDSTOCKTYPECODE.Equals("PIU")));
                    predicate = predicate.And(a => a.SUSPENDVESTPROCESS == 0);
                    predicate = predicate.And(awardAcceptedOrNotRequiredPredicate);

                    if (isPiuBased)
                    {
                        predicate = predicate.And(a => a.RESTRICTEDSTOCKTYPECODE.Equals("PIU") && a.PIUVESTINGTYPE.Equals("P") && a.PIUDISTRIBUTIONMETHOD.Equals("S"));
                    }
                    else
                    {

                        predicate = predicate.And(a =>
                            translatedGrantTypes.Contains(a.RESTRICTEDSTOCKTYPECODE) &&
                            ((a.RESTRICTEDSTOCKTYPECODE.Equals("PSS") &&
                              (string.IsNullOrEmpty(a.TAKE83BELECTION) || a.TAKE83BELECTION.Equals("N"))) ||
                             a.RESTRICTEDSTOCKTYPECODE.Equals("PSU") && a.RELEASEDATE == null &&
                             (string.IsNullOrEmpty(a.RELEASEATTERMINATIONFLAG) ||
                              a.RELEASEATTERMINATIONFLAG.Equals("N"))));
                    }

                    awards = performanceAwardType == PerformanceAwardType.Multiplier
                        ? GetAwardsToProcessForMultiplierOption(companyId, predicate, performanceFactor, vestBeginDate,
                            vestEndDate, performanceEventType)
                        : GetAwardsToProcessForBankingOption(companyId, predicate, vestBeginDate, vestEndDate, PerformanceAwardType.Hybrid == performanceAwardType);
                    break;
                case PerformanceEventType.VestWithDeferral:
                    predicate = predicate.And(a => a.STATUS.Equals("A"));
                    predicate = predicate.And(awardAcceptedOrNotRequiredPredicate);
                    predicate = predicate.And(
                        a =>
                            a.SUSPENDVESTPROCESS == 0 &&
                            a.RESTRICTEDSTOCKTYPECODE.Equals("PSU") &&
                            (a.RELEASEDATE != null && a.RELEASEDATE >= a.VESTINGSTOPDATE ||
                             a.RELEASEATTERMINATIONFLAG.Equals("Y")));

                    awards = performanceAwardType == PerformanceAwardType.Multiplier
                        ? GetAwardsToProcessForMultiplierOption(companyId, predicate, performanceFactor, vestBeginDate,
                            vestEndDate, performanceEventType)
                        : GetAwardsToProcessForBankingOption(companyId, predicate, vestBeginDate, vestEndDate, PerformanceAwardType.Hybrid == performanceAwardType);
                    break;

                case PerformanceEventType.DEUVestedNotReleased:
                    predicate = predicate.And(a => a.STATUS.Equals("A"));
                    predicate = predicate.And(awardAcceptedOrNotRequiredPredicate);
                    predicate =
                        predicate.And(
                            a =>
                                a.SUSPENDVESTPROCESS == 0 &&
                                a.RESTRICTEDSTOCKTYPECODE.Equals("PSU") &&
                                (a.RELEASEDATE != null && a.RELEASEDATE >= a.VESTINGSTOPDATE ||
                                 a.RELEASEATTERMINATIONFLAG.Equals("Y")));

                    awards = GetAwardsToProcessForPerformanceDeuVestNotReleasedOption(companyId, predicate, vestBeginDate, vestEndDate);
                    break;

                case PerformanceEventType.CpsuPayoutWithRelease:
                    predicate = predicate.And(a => a.STATUS.Equals("A") || (isPiuBased && a.STATUS.Equals("C")));
                    predicate = predicate.And(a => a.SUSPENDVESTPROCESS == 0);
                    predicate = predicate.And(awardAcceptedOrNotRequiredPredicate);

                    if (isPiuBased)
                    {
                        predicate = predicate.And(a =>
                            a.RESTRICTEDSTOCKTYPECODE.Equals("PIU") && a.PIUVESTINGTYPE.Equals("P") &&
                            a.PIUDISTRIBUTIONMETHOD.Equals("C"));
                    }
                    else
                    {
                        predicate = predicate.And(a => a.RESTRICTEDSTOCKTYPECODE.Equals("CPSU"));
                    }

                    awards = performanceAwardType == PerformanceAwardType.Multiplier
                        ? GetAwardsToProcessForMultiplierOption(companyId, predicate, performanceFactor, vestBeginDate,
                            vestEndDate, performanceEventType)
                        : GetAwardsToProcessForBankingOption(companyId, predicate, vestBeginDate, vestEndDate, PerformanceAwardType.Hybrid == performanceAwardType);
                    break;

                case PerformanceEventType.DeferredRelease:

                    predicate = predicate.And(a => translatedGrantTypes.Contains(a.RESTRICTEDSTOCKTYPECODE) && a.SUSPENDVESTPROCESS == 0);
                    predicate = predicate.And(awardAcceptedOrNotRequiredPredicate);

                    awards = GetAwardsToProcessForDeferredReleaseOption(companyId, predicate);
                    break;
                case PerformanceEventType.PerformanceNqVesting:
                    awards = GetAwardsToProcessForPerformanceNqVestingOption(companyId, vestBeginDate, vestEndDate, grantNumber);
                    break;
                case PerformanceEventType.PIUPerfTrueUp:
                    if (isPiuBased)
                    {
                        predicate = predicate.And(a => a.STATUS.Equals("A"));
                        predicate = predicate.And(a => a.RESTRICTEDSTOCKTYPECODE == "PIU" && a.PIUVESTINGTYPE == "P");
                    }
                    awards = GetAwardsToProcessForPIUPerformanceTrueUpBankingEvent(companyId, predicate, vestBeginDate, vestEndDate);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(performanceEventType), performanceEventType, null);
            }

            result.Awards.AddRange(awards.Where(a => !a.HideCheckBoxDueToPerformanceFactorOutsideRange).OrderBy(a => a.Name).ThenBy(a => a.AwardNumber).ThenBy(a => a.EventDate));
            result.AwardsOutsideRange.AddRange(awards.Where(a => a.HideCheckBoxDueToPerformanceFactorOutsideRange).OrderBy(a => a.Name).ThenBy(a => a.AwardNumber).ThenBy(a => a.EventDate));

            return result;
        }

        /// <summary>
        /// Get Performance Award Options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ProcessPerformanceAwardOptions GetPerformanceAwardOptions(int companyId)
        {
            bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            //get options for user accounts
            var options = new ProcessPerformanceAwardOptions
            {
                EventTypes = GetPerformanceEventTypes(),
                OverrideAcctEffectiveDateTypes = GetPerformanceOverrideAcctEffectiveDateTypes(),
                PerformanceModel = GetPerformanceModelOptions(isPerformanceHybridEnabled)
            };

            //return options
            return options;
        }

        /// <summary>
        /// Get awards to process for multiplier options
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="predicate"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="vestBeginDate"></param>
        /// <param name="vestEndDate"></param>
        /// <returns></returns>
        private List<InterimPerformanceAward> GetAwardsToProcessForMultiplierOption(int companyId, Expression<Func<EMS_RS_AWARD, bool>>
            predicate, decimal? performanceFactor, DateTime vestBeginDate, DateTime vestEndDate, PerformanceEventType performanceEvent)
        {
            var equityhoderData = from ed in (from ed in context.EMS_EQUITYHOLDER_DATA
                                              group ed by new { ed.EQUITYHOLDERID }
                    into grp
                                              select new
                                              {
                                                  grp.Key.EQUITYHOLDERID,
                                                  AsOfDate = grp.Max(a => a.ASOFDATE)
                                              })
                                  join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                                  select new { ed1.EQUITYHOLDERID, ed1.RELATIONSHIPTOCOMPANYCODE, ed1.STATUSCODE, ed.AsOfDate, ed1.HOMECOUNTRYLOOKUPID };


            var mainSchedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                               group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                into grp
                               select new
                               {
                                   grp.Key.VESTINGSCHEDULEID,
                                   grp.Key.COMPANYID,
                                   ASOFDATE = grp.Max(a => a.ASOFDATE)
                               };

            var segmentForAwardFilters = from segment in (from schedule in mainSchedule
                                                          join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on new { A = schedule.VESTINGSCHEDULEID, B = (DateTime?)schedule.ASOFDATE } equals new { A = segment.VESTINGSCHEDULEID, B = segment.ASOFDATE }
                                                          select new
                                                          {
                                                              schedule.VESTINGSCHEDULEID,
                                                              schedule.COMPANYID,
                                                              segment.VESTDATE
                                                          })
                                         group segment by new { segment.VESTINGSCHEDULEID, segment.COMPANYID }
                into grp
                                         select new
                                         {
                                             VESTINGSCHEDULEID = (decimal?)grp.Key.VESTINGSCHEDULEID,
                                             COMPANYID = (decimal?)grp.Key.COMPANYID,
                                             MaxVestDate = grp.Max(a => a.VESTDATE)
                                         };


            var awardFiltersFor100PercentReq = performanceEvent.Equals(PerformanceEventType.VestWithRelease) || performanceEvent.Equals(PerformanceEventType.CpsuPayoutWithRelease) ?
                                               from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                               join segment in segmentForAwardFilters on new { award.COMPANYID, award.VESTINGSCHEDULEID } equals
                                                   new { segment.COMPANYID, segment.VESTINGSCHEDULEID }
                                               where (award.RESTRICTEDSTOCKTYPECODE.Equals("PIU") && (!award.PIUREQ100PCTVESTING.Equals("Y") || award.PIUREQ100PCTVESTING.Equals("Y") && segment.MaxVestDate <= vestEndDate) || !award.RESTRICTEDSTOCKTYPECODE.Equals("PIU"))
                                               select new { award.RSAWARDID, award.AWARDNUMBER, award.PIUREQ100PCTVESTING }
                                               :
                                               from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                               join segment in segmentForAwardFilters on new { award.COMPANYID, award.VESTINGSCHEDULEID } equals
                                                   new { segment.COMPANYID, segment.VESTINGSCHEDULEID }
                                               select new { award.RSAWARDID, award.AWARDNUMBER, award.PIUREQ100PCTVESTING };


            var vestingschedule = from schedule in (from schedule in mainSchedule
                                                    join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on new { A = schedule.VESTINGSCHEDULEID, B = schedule.ASOFDATE } equals new { A = segment.VESTINGSCHEDULEID, B = (DateTime)segment.ASOFDATE }
                                                    join award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate) on segment.VESTINGSCHEDULEID equals award.VESTINGSCHEDULEID
                                                    join banking in context.EMS_RS_AWARD_BANKING on award.RSAWARDID equals banking.RSAWARDID
                                                    join segmentMetric in context.EMS_PERF_SEGMENT_METRICS on banking.SEGMENTMETRICID equals segmentMetric.SEGMENTMETRICID
                                                    join cancel in context.EMS_RS_AWARD_CANCELLATIONS on new { award.RSAWARDID, segment.VESTDATE } equals new { cancel.RSAWARDID, cancel.VESTDATE } into cancelJoin
                                                    from c in cancelJoin.DefaultIfEmpty()
                                                    where segment.VESTDATE == banking.CYCLEENDDATE
                                                          && segment.DATEPERFORMANCEFACTORAPPLIED == null
                                                          && vestBeginDate <= segment.VESTDATE && vestEndDate >= segment.VESTDATE
                                                    select new
                                                    {
                                                        award.RSAWARDID,
                                                        award.STOCKOPTIONPLANID,
                                                        schedule.VESTINGSCHEDULEID,
                                                        segment.VESTDATE,
                                                        segment.SHARESVESTED,
                                                        segmentMetric.SEGMENTMETRICID,
                                                        segmentMetric.METRICNAME,
                                                        CancelledShares = c != null ? c.SHARESCANCELLED : 0,
                                                        banking.MINPERFFACTOR,
                                                        banking.MAXPERFFACTOR
                                                    })
                                  group schedule by
                                      new
                                      {
                                          schedule.RSAWARDID,
                                          schedule.STOCKOPTIONPLANID,
                                          schedule.VESTINGSCHEDULEID,
                                          schedule.VESTDATE,
                                          schedule.SHARESVESTED,
                                          schedule.SEGMENTMETRICID,
                                          schedule.METRICNAME,
                                          schedule.MINPERFFACTOR,
                                          schedule.MAXPERFFACTOR
                                      }
                into grp
                                  select new
                                  {
                                      grp.Key.RSAWARDID,
                                      grp.Key.STOCKOPTIONPLANID,
                                      grp.Key.VESTINGSCHEDULEID,
                                      grp.Key.VESTDATE,
                                      grp.Key.SHARESVESTED,
                                      grp.Key.SEGMENTMETRICID,
                                      grp.Key.METRICNAME,
                                      grp.Key.MINPERFFACTOR,
                                      grp.Key.MAXPERFFACTOR,
                                      ModifiedSharesVested = grp.Key.SHARESVESTED - grp.Sum(a => a.CancelledShares)
                                  };

            var deuScheduleWithoutGroup = from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                          join deu in context.EMS_DIV_EQUIVALENTS on award.RSAWARDID equals deu.RSAWARDID
                                          join schedSegment in context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(a =>
                                                  a.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS
                                                      .Where(b => b.VESTINGSCHEDULEID == a.VESTINGSCHEDULEID)
                                                      .Max(b => b.ASOFDATE))
                                              on deu.VESTINGSCHEDULEID equals schedSegment.VESTINGSCHEDULEID
                                          join rscancel in context.EMS_RS_AWARD_CANCELLATIONS on new { AA = award.RSAWARDID, BB = schedSegment.VESTDATE, cc = schedSegment.ASOFDATE } equals
                                              new { AA = rscancel.RSAWARDID, BB = rscancel.VESTDATE, cc = rscancel.VESTASOFDATE }
                                              into cancelList
                                          from cancel in cancelList.DefaultIfEmpty()
                                          join deuCancellation in context.EMS_DEU_CANCELLATIONS on new
                                          {
                                              A = (decimal?)cancel.RSCANCELLATIONID,
                                              B = cancel.VESTDATE,
                                              C = cancel.VESTASOFDATE,
                                              D = deu.DIVEQUIVALENTSID
                                          } equals new
                                          {
                                              A = deuCancellation.RSCANCELLATIONID,
                                              B = (DateTime?)deuCancellation.VESTDATE,
                                              C = (DateTime?)deuCancellation.VESTASOFDATE,
                                              D = deuCancellation.DIVEQUIVALENTSID
                                          } into
                                              cancellation
                                          from c in cancellation.DefaultIfEmpty()
                                          where performanceEvent == PerformanceEventType.VestWithDeferral && deu.DIVDATE <= award.VESTINGSTOPDATE
                                                || performanceEvent != PerformanceEventType.VestWithDeferral && deu.ISINPREVIEW == "N"
                                          select new
                                          {
                                              award.RSAWARDID,
                                              deu.DIVEQUIVALENTSID,
                                              schedSegment.DATEPERFORMANCEFACTORAPPLIED,
                                              schedSegment.VESTDATE,
                                              schedSegment.SHARESVESTED,
                                              DeusAwarded = deu.NRSHARES,
                                              DeusCancelled =
                                                  performanceFactor < 100
                                                      ? OracleFunctions.F_EMS_ROUND_VALUE(award.STOCKOPTIONPLANID, 50,
                                                          schedSegment.SHARESVESTED * (1 - performanceFactor / 100), 0, 0)
                                                      : 0,
                                              DeusIncremental = performanceFactor > 100
                                                  ? OracleFunctions.F_EMS_ROUND_VALUE(award.STOCKOPTIONPLANID, 60,
                                                      schedSegment.SHARESVESTED * (performanceFactor / 100 - 1), 0, 0)
                                                  : 0,
                                              CancelledShares = c != null ? c.SHARESCANCELLED : 0
                                          };

            var deuSchedule =
                from deu in deuScheduleWithoutGroup
                join banking in context.EMS_RS_AWARD_BANKING on new { A = (decimal?)deu.RSAWARDID, B = deu.VESTDATE } equals new { A = banking.RSAWARDID, B = (DateTime?)banking.CYCLEENDDATE }
                group deu by new { deu.RSAWARDID, deu.DATEPERFORMANCEFACTORAPPLIED, deu.VESTDATE }
                into grp
                select new
                {
                    grp.Key.RSAWARDID,
                    grp.Key.DATEPERFORMANCEFACTORAPPLIED,
                    grp.Key.VESTDATE,
                    DeusAwarded = grp.Sum(a => a.DeusAwarded),
                    DeusVested = grp.Sum(a => a.SHARESVESTED),
                    DeusCancelled = grp.Sum(a => a.DeusCancelled),
                    DeusIncremental = grp.Sum(a => a.DeusIncremental),
                    ModifiedDeuSharesVested = grp.Sum(a => a.SHARESVESTED ?? 0) - grp.Sum(a => a.CancelledShares)
                };

            var labels = (from label in (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                         join label in context.EMS_AWARD_LABELS.Where(a => a.AWARDTYPE.Equals("R")) on new { A = award.RSAWARDID } equals new { A = label.GRANTORAWARDID }
                                         select new
                                         {
                                             award.RSAWARDID,
                                             Labels = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPID == label.LOOKUPID && a.COMPANYID == award.COMPANYID).Max(a => a.VALUE)
                                         }).ToList()
                          group label by label.RSAWARDID
                into grp
                          select new
                          {
                              Id = grp.Key,
                              Labels = string.Join(", ", grp.Select(a => a.Labels))
                          }).ToList();

            var awards =
                from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                join filteredAward in awardFiltersFor100PercentReq on award.RSAWARDID equals filteredAward.RSAWARDID
                join plan in context.BS__EMS_STOCK_OPTION_PLANS on award.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                join perfSchedule in context.EMS_PERF_SCHEDULES on award.PERFSCHEDULEID equals perfSchedule.PERFSCHEDULEID
                join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                join ed in equityhoderData on equityholder.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                where perfSchedule.AUTOGENERATED.Equals("Y")
                select new
                {
                    RsAwardId = award.RSAWARDID,
                    AwardNumber = award.AWARDNUMBER,
                    RestrictedStockTypeCode = award.RESTRICTEDSTOCKTYPECODE,
                    SraresOrUnitsIssues = award.SHARESORUNITSISSUED,
                    AwardDate = award.AWARDDATE,
                    SuspensionReleaseDate = award.SUSPENDRELEASEDATE,
                    GrantAcceptanceReleaseDate = award.GRANTACTIONCHANGEDATETIME,
                    DeferredDate = (DateTime?)null,
                    RetirementEligibilityDate = award.RETELIGIBILITYDATE,
                    PlanName = plan.STOCKOPTIONPLANNAME,
                    PlanId = plan.STOCKOPTIONPLANID,
                    SecurityId = plan.SECURITYID,
                    GrantPackageCode =
                        context.BS__LOOKUP_VALUES.Where(
                            a =>
                                a.LOOKUPID == award.GRANTPACKAGECODEID &&
                                a.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode).Max(a => a.VALUE),
                    EquityHolder = new
                    {
                        EquityHolderId = award.EQUITYHOLDERID,
                        EquityHolderCode = equityholder.EQUITYHOLDERCODE,
                        Name =
                            award.EQUITYHOLDERID.HasValue
                                ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", award.COMPANYID, null)
                                : null,
                        Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                        EquityholderStatus = ed.STATUSCODE,
                        Country =
                            context.BS__LOOKUP_VALUES.Where(
                                    a => a.LOOKUPID == ed.HOMECOUNTRYLOOKUPID && a.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                                .Max(a => a.DESCRIPTION),
                        Subsidiary =
                            context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                x.ASOFDATE ==
                                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                    y =>
                                        y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                        y.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(y => y.ASOFDATE) &&
                                x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                        Branch =
                            context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                x.ASOFDATE ==
                                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                    y =>
                                        y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                        y.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(y => y.ASOFDATE) &&
                                x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                x.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                    }
                };

            var tranches =
                from vs in vestingschedule
                join deuSegmentJoin in deuSchedule on vs.RSAWARDID equals deuSegmentJoin.RSAWARDID into deuSegmentList
                from deuSegment in deuSegmentList.DefaultIfEmpty()
                where (deuSegment == null
                       || deuSegment != null
                       && deuSegment.DATEPERFORMANCEFACTORAPPLIED == null
                       && deuSegment.VESTDATE == vs.VESTDATE
                    ) && vs.ModifiedSharesVested > 0
                select new
                {
                    RsAwardId = vs.RSAWARDID,
                    VestDate = vs.VESTDATE,
                    HasDeu = deuSegment != null,
                    vs.ModifiedSharesVested,
                    SegmentMetricId = (decimal?)vs.SEGMENTMETRICID,
                    MetricName = vs.METRICNAME,
                    MinPerformanceFactor = (decimal?)vs.MINPERFFACTOR,
                    MaxPerformanceFactor = (decimal?)vs.MAXPERFFACTOR,
                    DeuDatePerformanceFactorApplied = deuSegment != null ? deuSegment.DATEPERFORMANCEFACTORAPPLIED : null,
                    ModifiedDeuSharesVested = deuSegment != null ? deuSegment.ModifiedDeuSharesVested : (decimal?)null,
                };

            var taxableEvents = (
                from award in awards
                join tr in tranches on new { A = award.RsAwardId } equals new { A = tr.RsAwardId }
                join repurchase in context.EMS_STOCK_REPURCHASES on new { A = award.RsAwardId, B = tr.VestDate } equals new { A = repurchase.RSAWARDID, B = repurchase.VESTDATE } into repurchaseJoin
                from r in repurchaseJoin.DefaultIfEmpty()
                where r == null
                select new
                {
                    Award = award,
                    award.EquityHolder,
                    SharesGranted = award.SraresOrUnitsIssues * OracleFunctions.F_EMS_GET_SPLIT_FACTOR(award.SecurityId, award.AwardDate, (DateTime)tr.VestDate),

                    tr.VestDate,
                    tr.SegmentMetricId,
                    tr.MetricName,
                    EventTargetShares = tr.ModifiedSharesVested ?? 0,
                    EventDate = tr.VestDate,
                    tr.MinPerformanceFactor,
                    tr.MaxPerformanceFactor,

                    DeuEventDate = tr.HasDeu ? tr.VestDate : null,
                    tr.ModifiedDeuSharesVested,
                    DeuTargetShares = tr.ModifiedDeuSharesVested ?? 0,

                    CancelledShares =
                        performanceFactor < 100
                            ? OracleFunctions.F_EMS_ROUND_VALUE(award.PlanId, 5,
                                tr.ModifiedSharesVested * (1 - performanceFactor / 100), 0, 1)
                            : 0,
                    IncrementalShares =
                        performanceFactor > 100
                            ? OracleFunctions.F_EMS_ROUND_VALUE(award.PlanId, 6,
                                tr.ModifiedSharesVested * (performanceFactor / 100 - 1), 0, 1)
                            : 0,
                    DeuCancelledShares =
                        tr.HasDeu && performanceFactor < 100
                            ? OracleFunctions.F_EMS_ROUND_VALUE(award.PlanId, 5,
                                tr.ModifiedDeuSharesVested * (1 - performanceFactor / 100), 0, 1)
                            : 0,
                    DeuIncrementalShares =
                        tr.HasDeu && performanceFactor > 100
                            ? OracleFunctions.F_EMS_ROUND_VALUE(award.PlanId, 6,
                                tr.ModifiedDeuSharesVested * (performanceFactor / 100 - 1), 0, 1)
                            : 0,
                }).ToList();

            return taxableEvents.Select(te =>
                new InterimPerformanceAward
                {
                    Id = (int)te.Award.RsAwardId,
                    Name = te.EquityHolder.Name,
                    EquityholderId = (int)te.EquityHolder.EquityHolderId,
                    EquityholderCode = te.EquityHolder.EquityHolderCode,
                    AwardType = te.Award.RestrictedStockTypeCode,
                    RestrictedStockTypeCode = te.Award.RestrictedStockTypeCode,
                    AwardDate = te.Award.AwardDate,
                    AwardNumber = te.Award.AwardNumber,
                    SharesGranted = te.SharesGranted,
                    VestDate = te.VestDate,
                    SuspensionReleaseDate = te.Award.SuspensionReleaseDate,
                    GrantAcceptanceReleaseDate = te.Award.GrantAcceptanceReleaseDate,
                    DeferredDate = te.Award.DeferredDate,
                    RetirementEligibilityDate = te.Award.RetirementEligibilityDate,
                    StockOptionPlanName = te.Award.PlanName,
                    Relationship = string.IsNullOrEmpty(te.EquityHolder.Relationship) || te.EquityHolder.Relationship.ToUpper().Equals("E") ? "Employee" : te.EquityHolder.Relationship.ToUpper().Equals("N") ? "Non Employee" : te.EquityHolder.Relationship.ToUpper(),
                    EquityholderStatus = string.IsNullOrEmpty(te.EquityHolder.EquityholderStatus) || te.EquityHolder.EquityholderStatus.ToUpper().Equals("A") ? "Active" : te.EquityHolder.EquityholderStatus.ToUpper().Equals("T") ? "Terminated" : te.EquityHolder.EquityholderStatus.ToUpper(),
                    SegmentMetricId = (int?)te.SegmentMetricId,
                    MetricName = te.MetricName,
                    EventTargetShares = te.EventTargetShares,
                    EventDeuShares = te.ModifiedDeuSharesVested ?? -1,
                    EventDate = te.EventDate,
                    Labels = labels.Where(label => label.Id == te.Award.RsAwardId).Max(label => label.Labels),
                    GrantPackageCode = te.Award.GrantPackageCode,
                    CancelledShares = te.CancelledShares,
                    IncrementalShares = te.IncrementalShares,
                    DeuEventDate = te.DeuEventDate,
                    DeuEventShares = te.DeuTargetShares,
                    DeuCancelledShares = te.DeuCancelledShares,
                    DeuIncrementalShares = te.DeuIncrementalShares,
                    Country = te.EquityHolder.Country,
                    Subsidiary = te.EquityHolder.Subsidiary,
                    Branch = te.EquityHolder.Branch,
                    DeuScheduledToVested = te.DeuTargetShares,
                    SharesToEarn = te.EventTargetShares - te.CancelledShares + te.IncrementalShares,
                    DeusToEarn = te.DeuTargetShares - te.DeuCancelledShares + te.DeuIncrementalShares,
                    PerformanceFactor = performanceFactor, // If Multiplier Model, Performance Factor is the parameter entered
                    MarketPriceAtVest = GetMarketPriceForPerformanceEventPreProcess(te.VestDate, (int)te.Award.PlanId, te.Award.RestrictedStockTypeCode),
                    BankingFullyProcessed = "Y", // always Y
                    MarketPriceDate = GetMarketPriceDateForPerfEventPreProcess(te.VestDate, (int)te.Award.PlanId, te.Award.RestrictedStockTypeCode),
                    MinPerformanceFactor = te.MinPerformanceFactor,
                    MaxPerformanceFactor = te.MaxPerformanceFactor,
                    DivEquivalentsId = null,
                    NumberOfEventShares = te.EventTargetShares + te.DeuTargetShares
                }
            ).ToList();
        }

        /// <summary>
        /// Get awards to process for DEU Vest Not Released
        /// </summary>
        private List<InterimPerformanceAward> GetAwardsToProcessForPerformanceDeuVestNotReleasedOption(int companyId, Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime vestBeginDate, DateTime vestEndDate)
        {
            var equityHolderData =
                from ed in (
                    from ed in context.EMS_EQUITYHOLDER_DATA
                    group ed by new { ed.EQUITYHOLDERID }
                    into grp
                    select new
                    {
                        grp.Key.EQUITYHOLDERID,
                        AsOfDate = grp.Max(a => a.ASOFDATE)
                    })
                join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                select new { ed1.EQUITYHOLDERID, ed1.RELATIONSHIPTOCOMPANYCODE, ed1.STATUSCODE, ed.AsOfDate, ed1.HOMECOUNTRYLOOKUPID };

            var deuSegmentsAndCancellations =
                from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                join deu in context.EMS_DIV_EQUIVALENTS on award.RSAWARDID equals deu.RSAWARDID
                join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(a =>
                        a.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS
                            .Where(b => b.VESTINGSCHEDULEID == a.VESTINGSCHEDULEID)
                            .Max(b => b.ASOFDATE))
                    on deu.VESTINGSCHEDULEID equals segment.VESTINGSCHEDULEID
                join deuCancellation in context.EMS_DEU_CANCELLATIONS on new
                {
                    B = segment.VESTDATE,
                    C = segment.ASOFDATE,
                    D = deu.DIVEQUIVALENTSID
                } equals new
                {
                    B = (DateTime?)deuCancellation.VESTDATE,
                    C = (DateTime?)deuCancellation.VESTASOFDATE,
                    D = deuCancellation.DIVEQUIVALENTSID
                }
                    into cancellation
                from c in cancellation.DefaultIfEmpty()
                where deu.DIVDATE > award.VESTINGSTOPDATE && deu.ISINPREVIEW == "N"
                select new
                {
                    award.RSAWARDID,
                    deu.DIVEQUIVALENTSID,
                    segment.DATEPERFORMANCEFACTORAPPLIED,
                    segment.VESTDATE,
                    segment.SHARESVESTED,
                    DeusAwarded = deu.NRSHARES,
                    CancelledShares = c != null ? c.SHARESCANCELLED : 0
                };

            var deuSegments =
                from deu in deuSegmentsAndCancellations
                group deu by new
                {
                    deu.RSAWARDID,
                    deu.DATEPERFORMANCEFACTORAPPLIED,
                    deu.VESTDATE,
                    deu.SHARESVESTED,
                    deu.DIVEQUIVALENTSID,
                    deu.DeusAwarded,
                }
                into grp
                select new
                {
                    grp.Key.RSAWARDID,
                    grp.Key.DATEPERFORMANCEFACTORAPPLIED,
                    grp.Key.VESTDATE,
                    DivEquivalentsId = grp.Key.DIVEQUIVALENTSID,
                    grp.Key.DeusAwarded,
                    DeusVested = grp.Key.SHARESVESTED,
                    ModifiedDeuSharesVested = (grp.Key.SHARESVESTED ?? 0) - grp.Sum(a => a.CancelledShares)
                };

            var labels = (from label in (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                         join label in context.EMS_AWARD_LABELS.Where(a => a.AWARDTYPE.Equals("R")) on new { A = award.RSAWARDID } equals new { A = label.GRANTORAWARDID }
                                         select new
                                         {
                                             award.RSAWARDID,
                                             Labels = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPID == label.LOOKUPID && a.COMPANYID == award.COMPANYID).Max(a => a.VALUE)
                                         }).ToList()
                          group label by label.RSAWARDID
                into grp
                          select new
                          {
                              Id = grp.Key,
                              Labels = string.Join(", ", grp.Select(a => a.Labels))
                          }).ToList();

            var awards =
                from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                join plan in context.BS__EMS_STOCK_OPTION_PLANS on award.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                join perfSchedule in context.EMS_PERF_SCHEDULES on award.PERFSCHEDULEID equals perfSchedule.PERFSCHEDULEID
                join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                join ed in equityHolderData on equityholder.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                where perfSchedule.AUTOGENERATED.Equals("Y")
                select new
                {
                    RsAwardId = award.RSAWARDID,
                    AwardNumber = award.AWARDNUMBER,
                    RestrictedStockTypeCode = award.RESTRICTEDSTOCKTYPECODE,
                    SraresOrUnitsIssues = award.SHARESORUNITSISSUED,
                    AwardDate = award.AWARDDATE,
                    SuspensionReleaseDate = award.SUSPENDRELEASEDATE,
                    GrantAcceptanceReleaseDate = award.GRANTACTIONCHANGEDATETIME,
                    DeferredDate = (DateTime?)null,
                    RetirementEligibilityDate = award.RETELIGIBILITYDATE,
                    PlanName = plan.STOCKOPTIONPLANNAME,
                    PlanId = plan.STOCKOPTIONPLANID,
                    SecurityId = plan.SECURITYID,
                    GrantPackageCode =
                        context.BS__LOOKUP_VALUES.Where(
                            a =>
                                a.LOOKUPID == award.GRANTPACKAGECODEID &&
                                a.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode).Max(a => a.VALUE),
                    EquityHolder = new
                    {
                        EquityHolderId = award.EQUITYHOLDERID,
                        EquityHolderCode = equityholder.EQUITYHOLDERCODE,
                        Name =
                            award.EQUITYHOLDERID.HasValue
                                ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", award.COMPANYID, null)
                                : null,
                        Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                        EquityholderStatus = ed.STATUSCODE,
                        Country =
                            context.BS__LOOKUP_VALUES.Where(
                                    a => a.LOOKUPID == ed.HOMECOUNTRYLOOKUPID && a.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                                .Max(a => a.DESCRIPTION),
                        Subsidiary =
                            context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                x.ASOFDATE ==
                                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                    y =>
                                        y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                        y.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(y => y.ASOFDATE) &&
                                x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                        Branch =
                            context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                x.ASOFDATE ==
                                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                    y =>
                                        y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                        y.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(y => y.ASOFDATE) &&
                                x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                x.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                    }
                };

            var taxableEvents = (
                from award in awards
                join tr in deuSegments on new { A = award.RsAwardId } equals new { A = tr.RSAWARDID }
                join repurchase in context.EMS_STOCK_REPURCHASES on new { A = award.RsAwardId, B = tr.VESTDATE } equals new { A = repurchase.RSAWARDID, B = repurchase.VESTDATE } into repurchaseJoin
                from r in repurchaseJoin.DefaultIfEmpty()
                where r == null
                      && tr.ModifiedDeuSharesVested > 0
                      && !context.EMS_RS_TAXABLE_EVENTS.Any(x => x.RSAWARDID == tr.RSAWARDID && x.DIVEQUIVALENTSID == tr.DivEquivalentsId)
                      && tr.VESTDATE >= vestBeginDate && tr.VESTDATE <= vestEndDate
                select new
                {
                    Award = award,
                    award.EquityHolder,
                    SharesGranted = award.SraresOrUnitsIssues * OracleFunctions.F_EMS_GET_SPLIT_FACTOR(award.SecurityId, award.AwardDate, (DateTime)tr.VESTDATE),
                    VestDate = tr.VESTDATE,
                    tr.ModifiedDeuSharesVested,
                    tr.DivEquivalentsId,
                }).ToList();

            return taxableEvents.Select(te =>
                new InterimPerformanceAward
                {
                    Id = (int)te.Award.RsAwardId,
                    Name = te.EquityHolder.Name,
                    EquityholderId = (int)te.EquityHolder.EquityHolderId,
                    EquityholderCode = te.EquityHolder.EquityHolderCode,
                    AwardType = te.Award.RestrictedStockTypeCode,
                    RestrictedStockTypeCode = te.Award.RestrictedStockTypeCode,
                    AwardDate = te.Award.AwardDate,
                    AwardNumber = te.Award.AwardNumber,
                    SharesGranted = te.SharesGranted,
                    VestDate = te.VestDate,
                    SuspensionReleaseDate = te.Award.SuspensionReleaseDate,
                    GrantAcceptanceReleaseDate = te.Award.GrantAcceptanceReleaseDate,
                    DeferredDate = te.Award.DeferredDate,
                    RetirementEligibilityDate = te.Award.RetirementEligibilityDate,
                    StockOptionPlanName = te.Award.PlanName,
                    Relationship = string.IsNullOrEmpty(te.EquityHolder.Relationship) || te.EquityHolder.Relationship.ToUpper().Equals("E") ? "Employee" : te.EquityHolder.Relationship.ToUpper().Equals("N") ? "Non Employee" : te.EquityHolder.Relationship.ToUpper(),
                    EquityholderStatus = string.IsNullOrEmpty(te.EquityHolder.EquityholderStatus) || te.EquityHolder.EquityholderStatus.ToUpper().Equals("A") ? "Active" : te.EquityHolder.EquityholderStatus.ToUpper().Equals("T") ? "Terminated" : te.EquityHolder.EquityholderStatus.ToUpper(),
                    SegmentMetricId = null,
                    MetricName = null,
                    EventTargetShares = 0,
                    EventDeuShares = te.ModifiedDeuSharesVested,
                    EventDate = te.VestDate,
                    Labels = labels.Where(label => label.Id == te.Award.RsAwardId).Max(label => label.Labels),
                    GrantPackageCode = te.Award.GrantPackageCode,
                    CancelledShares = 0,
                    IncrementalShares = 0,
                    DeuEventDate = te.VestDate,
                    DeuEventShares = te.ModifiedDeuSharesVested,
                    DeuCancelledShares = 0,
                    DeuIncrementalShares = 0,
                    Country = te.EquityHolder.Country,
                    Subsidiary = te.EquityHolder.Subsidiary,
                    Branch = te.EquityHolder.Branch,
                    DeuScheduledToVested = te.ModifiedDeuSharesVested,
                    SharesToEarn = 0,
                    DeusToEarn = te.ModifiedDeuSharesVested,
                    PerformanceFactor = 100,
                    MarketPriceAtVest = GetMarketPriceForPerformanceEventPreProcess(te.VestDate, (int)te.Award.PlanId, te.Award.RestrictedStockTypeCode),
                    BankingFullyProcessed = "Y", // always Y
                    MarketPriceDate = GetMarketPriceDateForPerfEventPreProcess(te.VestDate, (int)te.Award.PlanId, te.Award.RestrictedStockTypeCode),
                    MinPerformanceFactor = null,
                    MaxPerformanceFactor = null,
                    DivEquivalentsId = (int?)te.DivEquivalentsId,
                    NumberOfEventShares = te.ModifiedDeuSharesVested
                }
            ).ToList();
        }

        /// <summary>
        /// Get awards to process for banking options
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="predicate"></param>
        /// <param name="vestBeginDate"></param>
        /// <param name="vestEndDate"></param>
        /// <returns></returns>
        [Trace]
        private List<InterimPerformanceAward> GetAwardsToProcessForPIUPerformanceTrueUpBankingEvent(int companyId, Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime vestBeginDate, DateTime vestEndDate)
        {
            var awards = new List<InterimPerformanceAward>();

            var equityhoderData = from ed in (from ed in context.EMS_EQUITYHOLDER_DATA
                                              group ed by new { ed.EQUITYHOLDERID }
                    into grp
                                              select new
                                              {
                                                  grp.Key.EQUITYHOLDERID,
                                                  AsOfDate = grp.Max(a => a.ASOFDATE)
                                              })
                                  join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals
                                  new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                                  select new { ed1.EQUITYHOLDERID, ed1.RELATIONSHIPTOCOMPANYCODE, ed1.STATUSCODE, ed.AsOfDate, ed1.HOMECOUNTRYLOOKUPID };

            var vestingschedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                                  group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                into grp
                                  select new
                                  {
                                      VESTINGSCHEDULEID = (decimal?)grp.Key.VESTINGSCHEDULEID,
                                      COMPANYID = (decimal?)grp.Key.COMPANYID,
                                      AsOfDate = grp.Max(a => a.ASOFDATE)
                                  };

            var bankingAwards = from bank in context.EMS_RS_AWARD_BANKING
                                join award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate) on new { A = (decimal)bank.RSAWARDID } equals
                                new { A = award.RSAWARDID }
                                group bank by bank.RSAWARDID
                into grp
                                select new
                                {
                                    RSAWARDID = grp.Key,
                                    INCREMENTALSHARES = grp.Sum(a => a.INCREMENTALSHARES),
                                    CANCELLEDSHARES = grp.Sum(a => a.CANCELLEDSHARES),
                                    ProcessedCount = grp.Count(a => a.DATEPROCESSED == null)
                                };


            var labels = (from label in (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                         join label in context.EMS_AWARD_LABELS.Where(a => a.AWARDTYPE.Equals("R")) on new { A = award.RSAWARDID } equals
                                         new { A = label.GRANTORAWARDID }
                                         select new
                                         {
                                             award.RSAWARDID,
                                             Labels = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPID == label.LOOKUPID && a.COMPANYID == award.COMPANYID).Max(a => a.VALUE)
                                         }).ToList()
                          group label by label.RSAWARDID
                into grp
                          select new
                          {
                              Id = grp.Key,
                              Labels = string.Join(", ", grp.Select(a => a.Labels))
                          }).ToList();

            var currentDate = DateTime.Today;

            var performanceAwards = (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                     join plan in context.BS__EMS_STOCK_OPTION_PLANS on award.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                                     join perfSchedule in context.EMS_PERF_SCHEDULES on award.PERFSCHEDULEID equals perfSchedule.PERFSCHEDULEID
                                     join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                     join ed in equityhoderData on equityholder.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                                     join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on award.VESTINGSCHEDULEID equals segment.VESTINGSCHEDULEID
                                     join vs in vestingschedule on new { award.VESTINGSCHEDULEID, award.COMPANYID } equals new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                                     join bankingAward in bankingAwards on award.RSAWARDID equals bankingAward.RSAWARDID
                                     join repurchase in context.EMS_STOCK_REPURCHASES on new { A = award.RSAWARDID, B = segment.VESTDATE } equals new { A = repurchase.RSAWARDID, B = repurchase.VESTDATE } into repurchaseJoin
                                     from r in repurchaseJoin.DefaultIfEmpty()
                                     where award.PERFAWARDTYPEID == 2
                                         && segment.ASOFDATE == vs.AsOfDate
                                         && segment.DATEPERFORMANCEFACTORAPPLIED == null
                                         && segment.DATEPERFORMANCETRUEUPPROCESSED == null
                                         && vestBeginDate <= segment.VESTDATE && vestEndDate >= segment.VESTDATE
                                         && perfSchedule.AUTOGENERATED.Equals("N")
                                         && bankingAward.ProcessedCount == 0
                                         && award.SHARESORUNITSISSUED > 0
                                         && award.SHARESORUNITSISSUED > bankingAward.CANCELLEDSHARES
                                         && r == null
                                     select new
                                     {
                                         Id = award.RSAWARDID,
                                         AwardNumber = award.AWARDNUMBER,
                                         EquityholderId = award.EQUITYHOLDERID,
                                         EquityholderCode = equityholder.EQUITYHOLDERCODE,
                                         Name =
                                             award.EQUITYHOLDERID.HasValue
                                                 ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", award.COMPANYID,
                                                     null)
                                                 : null,
                                         AwardType = award.RESTRICTEDSTOCKTYPECODE,
                                         RestrictedStockTypeCode = award.RESTRICTEDSTOCKTYPECODE,
                                         AwardDate = award.AWARDDATE,
                                         SharesGranted = award.SHARESORUNITSISSUED,
                                         VestDate = segment.VESTDATE,
                                         SuspensionReleaseDate = award.SUSPENDRELEASEDATE,
                                         GrantAcceptanceReleaseDate = award.GRANTACTIONCHANGEDATETIME,
                                         DeferredDate = (DateTime?)null,
                                         RetirementEligibilityDate = award.RETELIGIBILITYDATE,
                                         StockOptionPlanName = plan.STOCKOPTIONPLANNAME,
                                         StockOptionPlanId = plan.STOCKOPTIONPLANID,
                                         Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                                         EquityholderStatus = ed.STATUSCODE,
                                         EventTargetShares = segment.SHARESVESTED ?? 0,
                                         EventDate = segment.VESTDATE,
                                         CancelledShares = bankingAward.CANCELLEDSHARES,
                                         IncrementalShares = bankingAward.INCREMENTALSHARES,
                                         DeuEventShares = 0,
                                         DeuCancelledShares = 0,
                                         DeuIncrementalShares = 0,
                                         DeuScheduledToVested = 0,
                                         DeusToEarn = 0,
                                         GrantPackageCode = context.BS__LOOKUP_VALUES.Where(a =>
                                             a.LOOKUPID == award.GRANTPACKAGECODEID &&
                                             a.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode).Max(a => a.VALUE),
                                         Country = context.BS__LOOKUP_VALUES.Where(a =>
                                                 a.LOOKUPID == ed.HOMECOUNTRYLOOKUPID && a.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                                             .Max(a => a.DESCRIPTION),
                                         Subsidiary = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                             x.ASOFDATE ==
                                             context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                                 y => y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                                      y.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(y => y.ASOFDATE) &&
                                             x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                             x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                         Branch = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                             x.ASOFDATE ==
                                             context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                                 y => y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                                      y.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(y => y.ASOFDATE) &&
                                             x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                             x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE)
                                     }).ToList();



            performanceAwards.ForEach(a =>
            {
                var performanceAward = new InterimPerformanceAward
                {
                    Id = (int)a.Id,
                    Name = a.Name,
                    EquityholderId = (int)(a.EquityholderId ?? 0),
                    EquityholderCode = a.EquityholderCode,
                    AwardType = a.AwardType,
                    RestrictedStockTypeCode = a.RestrictedStockTypeCode,
                    AwardDate = a.AwardDate,
                    AwardNumber = a.AwardNumber,
                    SharesGranted = a.SharesGranted,
                    VestDate = a.VestDate,
                    SuspensionReleaseDate = a.SuspensionReleaseDate,
                    GrantAcceptanceReleaseDate = a.GrantAcceptanceReleaseDate,
                    DeferredDate = a.DeferredDate,
                    RetirementEligibilityDate = a.RetirementEligibilityDate,
                    StockOptionPlanName = a.StockOptionPlanName,
                    Relationship = string.IsNullOrEmpty(a.Relationship) || a.Relationship.ToUpper().Equals("E") ? "Employee" : a.Relationship.ToUpper().Equals("N") ? "Non Employee" : a.Relationship.ToUpper(),
                    EquityholderStatus = string.IsNullOrEmpty(a.EquityholderStatus) || a.EquityholderStatus.ToUpper().Equals("A") ? "Active" : a.EquityholderStatus.ToUpper().Equals("T") ? "Terminated" : a.EquityholderStatus.ToUpper(),
                    EventTargetShares = a.EventTargetShares,
                    EventDate = a.EventDate,
                    Labels = labels.Where(label => label.Id == a.Id).Max(label => label.Labels),
                    GrantPackageCode = a.GrantPackageCode,
                    CancelledShares = a.CancelledShares,
                    IncrementalShares = a.IncrementalShares,
                    DeuEventShares = a.DeuEventShares, // always 0
                    DeuCancelledShares = a.DeuCancelledShares, // always 0
                    DeuIncrementalShares = a.DeuIncrementalShares, // always 0
                    Country = a.Country,
                    Subsidiary = a.Subsidiary,
                    Branch = a.Branch,
                    DeuScheduledToVested = a.DeuScheduledToVested, // always 0
                    SharesToEarn = a.EventTargetShares - a.CancelledShares + a.IncrementalShares,
                    DeusToEarn = a.DeusToEarn, // always 0
                    MarketPriceAtVest = GetMarketPriceForPerformanceEventPreProcess(a.VestDate, (int)a.StockOptionPlanId, a.RestrictedStockTypeCode),
                    BankingFullyProcessed = VerifyAllBankingProcessed((int)a.Id),
                    MarketPriceDate = GetMarketPriceDateForPerfEventPreProcess(a.VestDate, (int)a.StockOptionPlanId, a.RestrictedStockTypeCode)
                };
                if (a.EventTargetShares != 0)
                {
                    performanceAward.PerformanceFactor =
                        decimal.Round(
                            (a.EventTargetShares - a.CancelledShares + a.IncrementalShares) / a.EventTargetShares * 100, 2);
                }

                awards.Add(performanceAward);
            });

            return awards;
        }

        /// <summary>
        /// Get awards to process for banking options
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="predicate"></param>
        /// <param name="vestBeginDate"></param>
        /// <param name="vestEndDate"></param>
        /// <returns></returns>
        [Trace]
        private List<InterimPerformanceAward> GetAwardsToProcessForBankingOption(int companyId, Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime vestBeginDate, DateTime vestEndDate, bool isHybridModel)
        {
            var awards = new List<InterimPerformanceAward>();
            var hybridModel = isHybridModel ? "Y" : "N";
            var prorationTermAction = TerminationEnumTranslator.TranslateComplexTerminationAction(ComplexTerminationAction.Prorate);

            var equityhoderData = from ed in (from ed in context.EMS_EQUITYHOLDER_DATA
                                              group ed by new { ed.EQUITYHOLDERID }
                    into grp
                                              select new
                                              {
                                                  grp.Key.EQUITYHOLDERID,
                                                  AsOfDate = grp.Max(a => a.ASOFDATE)
                                              })
                                  join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals
                                  new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                                  select new { ed1.EQUITYHOLDERID, ed1.RELATIONSHIPTOCOMPANYCODE, ed1.STATUSCODE, ed.AsOfDate, ed1.HOMECOUNTRYLOOKUPID };

            var vestingschedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                                  group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                into grp
                                  select new
                                  {
                                      VESTINGSCHEDULEID = (decimal?)grp.Key.VESTINGSCHEDULEID,
                                      COMPANYID = (decimal?)grp.Key.COMPANYID,
                                      AsOfDate = grp.Max(a => a.ASOFDATE)
                                  };

            var bankingAwards = from bank in context.EMS_RS_AWARD_BANKING
                                join award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate) on new { A = (decimal)bank.RSAWARDID } equals
                                new { A = award.RSAWARDID }
                                where (!isHybridModel && !award.EMS_RS_TERM_RVS.Any(rstr => rstr.TERMINATIONACTION == prorationTermAction)) 
                                        || ((isHybridModel || award.EMS_RS_TERM_RVS.Any(rstr => rstr.TERMINATIONACTION == prorationTermAction)) 
                                            && bank.CYCLEENDDATE == (from ab in context.EMS_RS_AWARD_BANKING
                                                                        join rsa in context.EMS_RS_AWARDS on ab.RSAWARDID equals rsa.RSAWARDID
                                                                        join vss in context.BS__EMS_VESTING_SCHED_SEGMENTS on rsa.VESTINGSCHEDULEID equals vss.VESTINGSCHEDULEID
                                                                        where ab.DATEPROCESSED != null
                                                                                && vss.DATEPERFORMANCEFACTORAPPLIED == null
                                                                                && vss.VESTDATE == ab.VESTDATE
                                                                                && ab.RSAWARDID == award.RSAWARDID
                                                                        select ab.CYCLEENDDATE).Min())
                                group bank by bank.RSAWARDID
                into grp
                                select new
                                {
                                    RSAWARDID = grp.Key,
                                    CANCELLEDDEUS = grp.Sum(a => a.CANCELLEDDEUS),
                                    INCREMENTALDEUS = grp.Sum(a => a.INCREMENTALDEUS),
                                    CYCLEENDDATE = grp.Max(a => a.CYCLEENDDATE),
                                    VESTDATE = grp.Max(a => a.VESTDATE),
                                    INCREMENTALSHARES = grp.Sum(a => a.INCREMENTALSHARES),
                                    CANCELLEDSHARES = grp.Sum(a => a.CANCELLEDSHARES),
                                    ProcessedCount = grp.Count(a => a.DATEPROCESSED == null)
                                };

            var labels = (from label in (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                         join label in context.EMS_AWARD_LABELS.Where(a => a.AWARDTYPE.Equals("R")) on new { A = award.RSAWARDID } equals
                                         new { A = label.GRANTORAWARDID }
                                         select new
                                         {
                                             award.RSAWARDID,
                                             Labels = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPID == label.LOOKUPID && a.COMPANYID == award.COMPANYID).Max(a => a.VALUE)
                                         }).ToList()
                          group label by label.RSAWARDID
                into grp
                          select new
                          {
                              Id = grp.Key,
                              Labels = string.Join(", ", grp.Select(a => a.Labels))
                          }).ToList();

            var currentDate = DateTime.Today;

            var performanceAwards = (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                     join plan in context.BS__EMS_STOCK_OPTION_PLANS on award.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                                     join perfSchedule in context.EMS_PERF_SCHEDULES on award.PERFSCHEDULEID equals perfSchedule.PERFSCHEDULEID
                                     join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                     join ed in equityhoderData on equityholder.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                                     join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on award.VESTINGSCHEDULEID equals segment.VESTINGSCHEDULEID
                                     join vs in vestingschedule on new { award.VESTINGSCHEDULEID, award.COMPANYID } equals new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                                     join bankingAward in bankingAwards on award.RSAWARDID equals bankingAward.RSAWARDID
                                     join repurchase in context.EMS_STOCK_REPURCHASES on new { A = award.RSAWARDID, B = segment.VESTDATE } equals new { A = repurchase.RSAWARDID, B = repurchase.VESTDATE } into repurchaseJoin
                                     from r in repurchaseJoin.DefaultIfEmpty()
                                     where award.PERFAWARDTYPEID == 2
                                         && perfSchedule.HYBRIDMODEL.Equals(hybridModel)
                                         && segment.ASOFDATE == vs.AsOfDate
                                         && ((segment.DATEPERFORMANCEFACTORAPPLIED == null && award.RESTRICTEDSTOCKTYPECODE != "PIU")
                                                || (award.RESTRICTEDSTOCKTYPECODE == "PIU" && segment.DATEPERFORMANCEFACTORAPPLIED == null && segment.DATEPERFORMANCETRUEUPPROCESSED != null))
                                         && vestBeginDate <= segment.VESTDATE && vestEndDate >= segment.VESTDATE
                                         && perfSchedule.AUTOGENERATED.Equals("N")
                                         && bankingAward.ProcessedCount == 0
                                     && award.SHARESORUNITSISSUED > 0
                                     && award.SHARESORUNITSISSUED > bankingAward.CANCELLEDSHARES
                                     && r == null
                                     && (bankingAward.VESTDATE != null ? segment.VESTDATE == bankingAward.VESTDATE : segment.VESTDATE >= bankingAward.CYCLEENDDATE)
                                     select new
                                     {
                                         Id = award.RSAWARDID,
                                         AwardNumber = award.AWARDNUMBER,
                                         EquityholderId = award.EQUITYHOLDERID,
                                         EquityholderCode = equityholder.EQUITYHOLDERCODE,
                                         Name =
                                             award.EQUITYHOLDERID.HasValue
                                                 ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", award.COMPANYID,
                                                     null)
                                                 : null,
                                         AwardType = award.RESTRICTEDSTOCKTYPECODE,
                                         RestrictedStockTypeCode = award.RESTRICTEDSTOCKTYPECODE,
                                         AwardDate = award.AWARDDATE,
                                         SharesGranted = award.SHARESORUNITSISSUED,
                                         VestDate = segment.VESTDATE,
                                         SuspensionReleaseDate = award.SUSPENDRELEASEDATE,
                                         GrantAcceptanceReleaseDate = award.GRANTACTIONCHANGEDATETIME,
                                         DeferredDate = (DateTime?)null,
                                         RetirementEligibilityDate = award.RETELIGIBILITYDATE,
                                         StockOptionPlanName = plan.STOCKOPTIONPLANNAME,
                                         StockOptionPlanId = plan.STOCKOPTIONPLANID,
                                         Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                                         EquityholderStatus = ed.STATUSCODE,
                                         EventTargetShares = segment.SHARESVESTED ?? 0,
                                         EventDate = segment.VESTDATE,
                                         CancelledShares = bankingAward.CANCELLEDSHARES,
                                         IncrementalShares = bankingAward.INCREMENTALSHARES,
                                         DeuEventShares = 0,
                                         DeuCancelledShares = isHybridModel && award.RESTRICTEDSTOCKTYPECODE == PSUAward ? bankingAward.CANCELLEDDEUS : 0,
                                         DeuIncrementalShares = isHybridModel && award.RESTRICTEDSTOCKTYPECODE == PSUAward ? bankingAward.INCREMENTALDEUS : 0,
                                         DeuScheduledToVested = 0,
                                         DeusToEarn = 0,
                                         GrantPackageCode = context.BS__LOOKUP_VALUES.Where(a =>
                                             a.LOOKUPID == award.GRANTPACKAGECODEID &&
                                             a.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode).Max(a => a.VALUE),
                                         Country = context.BS__LOOKUP_VALUES.Where(a =>
                                                 a.LOOKUPID == ed.HOMECOUNTRYLOOKUPID && a.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                                             .Max(a => a.DESCRIPTION),
                                         Subsidiary = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                             x.ASOFDATE ==
                                             context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                                 y => y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                                      y.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(y => y.ASOFDATE) &&
                                             x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                             x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                         Branch = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                             x.ASOFDATE ==
                                             context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                                 y => y.EQUITYHOLDERID == x.EQUITYHOLDERID &&
                                                      y.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(y => y.ASOFDATE) &&
                                             x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                             x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                         ManualOrTerminationCancels = context.EMS_RS_AWARD_CANCELLATIONS.Where(a =>
                                             a.RSAWARDID == award.RSAWARDID
                                             && a.VESTDATE == segment.VESTDATE
                                             && (a.CANCELLATIONCOMMENT == "Manual Cancellation" || (award.RESTRICTEDSTOCKTYPECODE == "PIU" &&
                                                                                                    a.CANCELLATIONCOMMENT == "System Generated Termination"))).Sum(a => a.SHARESCANCELLED),
                                         DEUsGranted = (decimal?)OracleFunctions.F_WRAP_PKG_DEU_TOTAL_AWARDED(award.RSAWARDID, currentDate)
                                     }).ToList();

            performanceAwards.ForEach(a =>
            {
                var ManualOrTerminationCancels = (a.ManualOrTerminationCancels == null ? 0 : (int)a.ManualOrTerminationCancels);

                decimal? cycleBankedDeus = null;
                decimal? numberOfEventShares = null;
                decimal? deuAdjustedTargetShares = null;
                decimal? deuCycleSharesCancelled = null;
                decimal? deusGranted = null;
                if (isHybridModel && a.AwardType.ToLower() == AwardType.PSU.ToString().ToLower())
                {
                    var perfCycles = _awardRepository.GetPerformanceCycleSegments((int)a.Id, false, AwardType.PSUH, isHybridModel);
                    cycleBankedDeus = perfCycles?.FirstOrDefault(x => x.VestDate == a.VestDate)?.DEUBankedSharesForCycle;
                    numberOfEventShares = perfCycles?.FirstOrDefault(x => x.VestDate == a.VestDate)?.BankedSharesForCycle;
                    deuAdjustedTargetShares = perfCycles?.FirstOrDefault(x => x.VestDate == a.VestDate)?.DEUAdjustedTargetShares;
                    deuCycleSharesCancelled = perfCycles?.FirstOrDefault(x => x.VestDate == a.VestDate)?.DEUCycleSharesCancelled;
                    deusGranted = a.DEUsGranted;
                }
                var performanceAward = new InterimPerformanceAward
                {
                    Id = (int)a.Id,
                    Name = a.Name,
                    EquityholderId = (int)(a.EquityholderId ?? 0),
                    EquityholderCode = a.EquityholderCode,
                    AwardType = a.AwardType,
                    RestrictedStockTypeCode = a.RestrictedStockTypeCode,
                    AwardDate = a.AwardDate,
                    AwardNumber = a.AwardNumber,
                    SharesGranted = a.SharesGranted,
                    VestDate = a.VestDate,
                    SuspensionReleaseDate = a.SuspensionReleaseDate,
                    GrantAcceptanceReleaseDate = a.GrantAcceptanceReleaseDate,
                    DeferredDate = a.DeferredDate,
                    RetirementEligibilityDate = a.RetirementEligibilityDate,
                    StockOptionPlanName = a.StockOptionPlanName,
                    Relationship = string.IsNullOrEmpty(a.Relationship) || a.Relationship.ToUpper().Equals("E") ? "Employee" : a.Relationship.ToUpper().Equals("N") ? "Non Employee" : a.Relationship.ToUpper(),
                    EquityholderStatus = string.IsNullOrEmpty(a.EquityholderStatus) || a.EquityholderStatus.ToUpper().Equals("A") ? "Active" : a.EquityholderStatus.ToUpper().Equals("T") ? "Terminated" : a.EquityholderStatus.ToUpper(),
                    EventTargetShares = a.EventTargetShares - ManualOrTerminationCancels - a.CancelledShares,
                    EventDate = a.EventDate,
                    Labels = labels.Where(label => label.Id == a.Id).Max(label => label.Labels),
                    GrantPackageCode = a.GrantPackageCode,
                    CancelledShares = a.CancelledShares,
                    IncrementalShares = a.IncrementalShares,
                    DeuEventShares = deusGranted != null ? deusGranted : a.DeuEventShares, // always 0 unless PSUH
                    DeuCancelledShares = a.DeuCancelledShares, // always 0 unless PSUH
                    DeuIncrementalShares = a.DeuIncrementalShares, // always 0 unless PSUH
                    Country = a.Country,
                    Subsidiary = a.Subsidiary,
                    Branch = a.Branch,
                    DeuScheduledToVested = deuAdjustedTargetShares != null? deuAdjustedTargetShares - deuCycleSharesCancelled : a.DeuScheduledToVested, // always 0 unless PSUH
                    SharesToEarn = a.EventTargetShares - ManualOrTerminationCancels - a.CancelledShares + a.IncrementalShares,
                    DeusToEarn = cycleBankedDeus != null ? cycleBankedDeus : a.DeusToEarn, // always 0 unless PSUH
                    MarketPriceAtVest = GetMarketPriceForPerformanceEventPreProcess(a.VestDate, (int)a.StockOptionPlanId, a.RestrictedStockTypeCode),
                    BankingFullyProcessed = VerifyAllBankingProcessed((int)a.Id, a.VestDate),
                    MarketPriceDate = GetMarketPriceDateForPerfEventPreProcess(a.VestDate, (int)a.StockOptionPlanId, a.RestrictedStockTypeCode),
                    BankedDeusForCycle = cycleBankedDeus,
                    NumberOfEventShares = numberOfEventShares
                };
                if (a.EventTargetShares != 0)
                {
                    performanceAward.PerformanceFactor =
                        decimal.Round(
                            (a.EventTargetShares - a.CancelledShares + a.IncrementalShares) / (a.EventTargetShares) * 100, 2);
                }
                if (performanceAward.RestrictedStockTypeCode == "PIU")
                {
                    if (performanceAward.EventTargetShares > 0)
                    {
                        awards.Add(performanceAward);
                    }
                }
                else
                {
                    awards.Add(performanceAward);
                }
            });

            return awards;
        }

        /// <summary>
        /// Get awards to process for Deferred Release option
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        [Trace]
        private List<InterimPerformanceAward> GetAwardsToProcessForDeferredReleaseOption(int companyId, Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            var awards = new List<InterimPerformanceAward>();

            var equityhoderData = from ed in (from ed in context.EMS_EQUITYHOLDER_DATA
                                              group ed by new { ed.EQUITYHOLDERID }
                    into grp
                                              select new
                                              {
                                                  grp.Key.EQUITYHOLDERID,
                                                  AsOfDate = grp.Max(a => a.ASOFDATE)
                                              })
                                  join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals
                                  new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                                  select new { ed1.EQUITYHOLDERID, ed1.RELATIONSHIPTOCOMPANYCODE, ed1.STATUSCODE, ed.AsOfDate, ed1.HOMECOUNTRYLOOKUPID };

            var labels = (from label in (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                         join label in context.EMS_AWARD_LABELS on new { A = award.RSAWARDID } equals
                                         new { A = label.GRANTORAWARDID }
                                         where award.COMPANYID == companyId
                                               && award.STATUS.Equals("A")
                                               && new[] { "PSU", "PSS", "CPSU" }.Contains(award.RESTRICTEDSTOCKTYPECODE)
                                         select new
                                         {
                                             award.RSAWARDID,
                                             Labels = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPID == label.LOOKUPID).Max(a => a.VALUE)
                                         }).ToList()
                          group label by label.RSAWARDID
                into grp
                          select new
                          {
                              Id = grp.Key,
                              Labels = string.Join(", ", grp.Select(a => a.Labels))
                          }).ToList();


            var performanceAwards = (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                                     join deferral in context.EMS_RSU_DEFERRALS on award.RSAWARDID equals deferral.RSAWARDID
                                     join plan in context.BS__EMS_STOCK_OPTION_PLANS on award.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                                     join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                     join ed in equityhoderData on equityholder.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                                     where award.COMPANYID == companyId
                                           && award.RESTRICTEDSTOCKTYPECODE.Equals("PSU")
                                           && !deferral.SECURITYISSUEID.HasValue
                                     select new
                                     {
                                         Id = award.RSAWARDID,
                                         AwardNumber = award.AWARDNUMBER,
                                         EquityholderId = award.EQUITYHOLDERID,
                                         EquityholderCode = equityholder.EQUITYHOLDERCODE,
                                         Name =
                                         award.EQUITYHOLDERID.HasValue
                                             ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", award.COMPANYID, null)
                                             : null,
                                         AwardType = award.RESTRICTEDSTOCKTYPECODE,
                                         RestrictedStockTypeCode = award.RESTRICTEDSTOCKTYPECODE,
                                         AwardDate = award.AWARDDATE,
                                         SharesGranted = award.SHARESORUNITSISSUED,
                                         VestDate = (DateTime?)null,
                                         SuspensionReleaseDate = award.SUSPENDRELEASEDATE,
                                         GrantAcceptanceReleaseDate = award.GRANTACTIONCHANGEDATETIME,
                                         DeferralId = deferral.RSUDEFERRALID,
                                         DeferredDate = deferral.DEFERREDDATE,
                                         RetirementEligibilityDate = award.RETELIGIBILITYDATE,
                                         StockOptionPlanName = plan.STOCKOPTIONPLANNAME,
                                         Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                                         EquityholderStatus = ed.STATUSCODE,
                                         GrantPackageCode = string.Empty,
                                         ReleaseDate = award.RELEASEDATE,
                                         ReleaseAtTerminationFlag = award.RELEASEATTERMINATIONFLAG,
                                         TermDate =
                                         ed.STATUSCODE.Equals("T")
                                             ? OracleFunctions.F_EMS_EQH_DATE_STATUS_CHANGE((int)award.EQUITYHOLDERID, ed.AsOfDate)
                                             : null,
                                         Country = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPID == ed.HOMECOUNTRYLOOKUPID && a.LOOKUPCATEGORYID == (int)LookupCategory.Country).Max(a => a.DESCRIPTION),
                                         Subsidiary = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                                 x.ASOFDATE ==
                                                 context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                                     y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(y => y.ASOFDATE) &&
                                                 x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                                 x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                         Branch = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                                 x.ASOFDATE ==
                                                 context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                                     y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(y => y.ASOFDATE) &&
                                                 x.EQUITYHOLDERID == award.EQUITYHOLDERID &&
                                                 x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                         DeuScheduledToVested = 0,
                                         CancelledShares = 0,
                                         SharesDeferred = deferral.SHARESDEFERRED ?? 0,
                                         DesharesDeferred = deferral.DESHARESDEFERRED ?? 0,
                                         DeuCancelledShares = 0,
                                         IncrementalShares = 0,
                                         DeuIncrementalShares = 0,
                                         DeusToEarn = 0,
                                         PerformanceFactor = 0,
                                         StockOptionPlanId = award.STOCKOPTIONPLANID
                                     }).ToList();

            performanceAwards.ForEach(a =>
            {
                if ((a.ReleaseDate.HasValue && a.ReleaseDate <= DateTime.Now) ||
                    (a.ReleaseAtTerminationFlag.ToLower().Equals("y") && a.TermDate.HasValue &&
                     a.TermDate <= DateTime.Now))
                {
                    DateTime? asOfDateForMarketPrice;
                    if (a.ReleaseAtTerminationFlag.ToLower() == "y" && a.TermDate != null)
                    {
                        asOfDateForMarketPrice = a.TermDate;
                    }
                    else
                    {
                        asOfDateForMarketPrice = a.ReleaseDate;
                    }
                    if (a.VestDate > asOfDateForMarketPrice)
                    {
                        asOfDateForMarketPrice = a.VestDate;
                    }
                    var performanceAward = new InterimPerformanceAward
                    {
                        Id = (int)a.Id,
                        Name = a.Name,
                        EquityholderId = (int)a.EquityholderId,
                        EquityholderCode = a.EquityholderCode,
                        AwardType = a.AwardType,
                        RestrictedStockTypeCode = a.RestrictedStockTypeCode,
                        AwardDate = a.AwardDate,
                        AwardNumber = a.AwardNumber,
                        SharesGranted = a.SharesGranted,
                        VestDate = a.VestDate,
                        SuspensionReleaseDate = a.SuspensionReleaseDate,
                        GrantAcceptanceReleaseDate = a.GrantAcceptanceReleaseDate,
                        DeferralId = (int?)a.DeferralId,
                        DeferredDate = a.DeferredDate,
                        RetirementEligibilityDate = a.RetirementEligibilityDate,
                        StockOptionPlanName = a.StockOptionPlanName,
                        Relationship = string.IsNullOrEmpty(a.Relationship) || a.Relationship.ToUpper().Equals("E") ? "Employee" : a.Relationship.ToUpper().Equals("N") ? "Non Employee" : a.Relationship.ToUpper(),
                        EquityholderStatus = string.IsNullOrEmpty(a.EquityholderStatus) || a.EquityholderStatus.ToUpper().Equals("A") ? "Active" : a.EquityholderStatus.ToUpper().Equals("T") ? "Terminated" : a.EquityholderStatus.ToUpper(),
                        Labels = labels.Where(label => label.Id == a.Id).Max(label => label.Labels),
                        GrantPackageCode = a.GrantPackageCode,
                        Country = a.Country,
                        Subsidiary = a.Subsidiary,
                        Branch = a.Branch,
                        EventTargetShares = a.SharesDeferred + a.DesharesDeferred, // SHARESDEFERRED + DESHARESDEFERRED
                        DeuScheduledToVested = a.DeuScheduledToVested, // always 0
                        SharesToEarn = a.SharesDeferred + a.DesharesDeferred, // SHARESDEFERRED + DESHARESDEFERRED
                        CancelledShares = a.CancelledShares, // always 0
                        DeuCancelledShares = a.DeuCancelledShares, // always 0
                        IncrementalShares = a.IncrementalShares, // always 0
                        DeuIncrementalShares = a.DeuIncrementalShares, // always 0
                        DeusToEarn = a.DeusToEarn, // always 0
                        PerformanceFactor = a.PerformanceFactor, // always 0
                        BankingFullyProcessed = "Y",
                        MarketPriceAtVest = GetMarketPriceForPerformanceEventPreProcess(asOfDateForMarketPrice, (int)a.StockOptionPlanId, a.RestrictedStockTypeCode),
                        MarketPriceDate = asOfDateForMarketPrice
                    };
                    awards.Add(performanceAward);
                }
            });

            return awards;
        }

        /// <summary>
        /// Get awards to process for Performance NQ Vesting option
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="vestBeginDate"></param>
        /// <param name="vestEndDate"></param>
        /// <param name="grantNumber"></param>
        /// <returns></returns>
        [Trace]
        private List<InterimPerformanceAward> GetAwardsToProcessForPerformanceNqVestingOption(int companyId, DateTime vestBeginDate, DateTime vestEndDate, string grantNumber)
        {
            var awards = new List<InterimPerformanceAward>();

            var equityhoderData = from ed in (from ed in context.EMS_EQUITYHOLDER_DATA
                                              group ed by new { ed.EQUITYHOLDERID }
                    into grp
                                              select new
                                              {
                                                  grp.Key.EQUITYHOLDERID,
                                                  AsOfDate = grp.Max(a => a.ASOFDATE)
                                              })
                                  join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals
                                  new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                                  select new { ed1.EQUITYHOLDERID, ed1.RELATIONSHIPTOCOMPANYCODE, ed1.STATUSCODE, ed1.TERMINATIONTYPELOOKUPID, ed.AsOfDate };

            var vestingschedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                                  group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                into grp
                                  select new
                                  {
                                      grp.Key.VESTINGSCHEDULEID,
                                      grp.Key.COMPANYID,
                                      AsOfDate = grp.Max(a => a.ASOFDATE)
                                  };

            var bankingRecs = from b in context.EMS_RS_AWARD_BANKING
                              join grant in context.BS__EMS_OPTION_GRANTS on b.GRANTID equals grant.GRANTID
                              where grant.COMPANYID == companyId
                              group b by b.GRANTID
                into grp
                              select new
                              {
                                  GRANTID = grp.Key,
                                  CYCLEENDDATE = grp.Max(a => a.CYCLEENDDATE),
                                  IncrementalShares = grp.Sum(a => a.INCREMENTALSHARES),
                                  CancelledShares = grp.Sum(a => a.CANCELLEDSHARES),
                                  Cycles = grp.Count(),
                                  ProcessedCount = grp.Count(a => a.DATEPROCESSED != null)
                              };

            var performanceOptions = (from grant in context.BS__EMS_OPTION_GRANTS
                                      join plan in context.BS__EMS_STOCK_OPTION_PLANS on grant.STOCKOPTIONPLANID equals
                                      plan.STOCKOPTIONPLANID
                                      join perfSchedule in context.EMS_PERF_SCHEDULES on grant.PERFSCHEDULEID equals
                                      perfSchedule.PERFSCHEDULEID
                                      join banking in bankingRecs on grant.GRANTID equals banking.GRANTID
                                      join equityholder in context.EMS_EQUITYHOLDERS on grant.EQUITYHOLDERID equals
                                      equityholder.EQUITYHOLDERID
                                      join ed in equityhoderData on equityholder.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                                      join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on grant.VESTINGSCHEDULEID equals
                                      segment.VESTINGSCHEDULEID
                                      join vs in vestingschedule on grant.VESTINGSCHEDULEID equals vs.VESTINGSCHEDULEID
                                      join ta in context.EMS_OPTION_TERM_ACTIONS on new { A = grant.GRANTID, B = ed.TERMINATIONTYPELOOKUPID } equals new { A = ta.GRANTID, B = (decimal?)ta.TERMINATIONTYPELOOKUPID } into actions
                                      from action in actions.DefaultIfEmpty()
                                      where grant.COMPANYID == companyId
                                            && (grantNumber == null || grant.GRANTNUMBER == grantNumber)
                                            && grant.OPTIONTYPECODE.Equals("PNQ")
                                            && segment.DATEPERFORMANCEFACTORAPPLIED == null
                                            && segment.ASOFDATE == vs.AsOfDate
                                            && vestBeginDate <= segment.VESTDATE && vestEndDate >= segment.VESTDATE
                                            && (perfSchedule.AUTOGENERATED == null || perfSchedule.AUTOGENERATED.Equals("N"))
                                            && banking.Cycles == banking.ProcessedCount
                                            && ((action == null) || ((action != null) && (ed.STATUSCODE != "T" || (ed.STATUSCODE == "T" && action.TERMINATIONACTION != "F"))))
                                            && grant.SHARESGRANTED > 0
                                            && grant.SHARESGRANTED > banking.CancelledShares
                                            && segment.VESTDATE >= banking.CYCLEENDDATE
                                      select new
                                      {
                                          Id = grant.GRANTID,
                                          AwardNumber = OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(grant.GRANTID), //grant.GRANTNUMBER,
                                          EquityholderId = grant.EQUITYHOLDERID,
                                          EquityholderCode = equityholder.EQUITYHOLDERCODE,
                                          Name =
                                          grant.EQUITYHOLDERID.HasValue
                                              ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)grant.EQUITYHOLDERID, "H", grant.COMPANYID,
                                                  null)
                                              : null,
                                          AwardType = grant.OPTIONTYPECODE,
                                          RestrictedStockTypeCode = grant.OPTIONTYPECODE,
                                          AwardDate = grant.GRANTDATE,
                                          BeginDate = (DateTime?)null,
                                          EndDate = (DateTime?)null,
                                          EventTargetShares =
                                          OracleFunctions.F_EMS_ROUND_VALUE(plan.STOCKOPTIONPLANID, 15, grant.SHARESGRANTED, 0, 1),
                                          SharesGranted = grant.SHARESGRANTED,
                                          EventDate = (DateTime?)null,
                                          DeuEventShares = (int?)null,
                                          Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                                          EquityholderStatus = ed.STATUSCODE,
                                          VestDate = segment.VESTDATE,
                                          banking.IncrementalShares,
                                          banking.CancelledShares
                                      }).ToList();


            performanceOptions.ForEach(o =>
            {
                var award = new InterimPerformanceAward
                {
                    Id = (int)o.Id,
                    AwardNumber = o.AwardNumber,
                    EquityholderId = (int)o.EquityholderId,
                    EquityholderCode = o.EquityholderCode,
                    Name = o.Name,
                    AwardType = o.AwardType,
                    RestrictedStockTypeCode = o.RestrictedStockTypeCode,
                    AwardDate = o.AwardDate,
                    BeginDate = o.BeginDate,
                    EndDate = o.EndDate,
                    SegmentMetricId = 0,
                    MetricName = "",
                    EventTargetShares = o.EventTargetShares,
                    SharesGranted = o.SharesGranted,
                    EventDate = o.EventDate,
                    DeuEventShares = o.DeuEventShares,
                    Relationship = o.Relationship,
                    EquityholderStatus = o.EquityholderStatus,
                    VestDate = o.VestDate,
                    CancelledShares = o.CancelledShares,
                    IncrementalShares = o.IncrementalShares
                };
                awards.Add(award);
            });

            return awards;
        }

        /// <summary>
        /// get performance awards for banking type
        /// this is for both awards and options
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <param name="grantTypes"></param>
        /// <param name="grantNumber"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        /// 
        [Trace]
        private List<InterimPerformanceAward> GetBankingAwardsToProcess(int companyId, decimal? performanceFactor, DateTime? beginDate, DateTime? endDate, Expression<Func<EMS_RS_AWARD, bool>> predicate, Expression<Func<BS__EMS_OPTION_GRANT, bool>> optionPredicate, bool isHybrid = false)
        {
            var awards = new List<InterimPerformanceAward>();
            var hybridModel = isHybrid ? "Y" : "N";
            var prorationTermAction = TerminationEnumTranslator.TranslateComplexTerminationAction(ComplexTerminationAction.Prorate);
            var equityhoderData =
                from ed in
                (from ed in context.EMS_EQUITYHOLDER_DATA.Where(a => !a.RELATIONSHIPTOCOMPANYCODE.Equals("S"))
                 group ed by new { ed.EQUITYHOLDERID }
                    into grp
                 select new
                 {
                     grp.Key.EQUITYHOLDERID,
                     AsOfDate = grp.Max(a => a.ASOFDATE)
                 })
                join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals
                new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                select new
                {
                    ed1.EQUITYHOLDERID,
                    ed1.RELATIONSHIPTOCOMPANYCODE,
                    ed1.STATUSCODE,
                    ed1.TERMINATIONTYPELOOKUPID,
                    ed.AsOfDate
                };

            bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

            var bankingAwards = from bank in (from bank in context.EMS_RS_AWARD_BANKING
                                              join award in context.EMS_RS_AWARDS on new { A = (decimal)bank.RSAWARDID } equals
                                              new { A = award.RSAWARDID }
                                              where award.COMPANYID == companyId && bank.DATEPROCESSED == null
                                              group bank by bank.RSAWARDID
                                into grp
                                              select new { RSAWARDID = grp.Key, CycleEndDate = grp.Min(a => a.CYCLEENDDATE) })
                                join bank1 in context.EMS_RS_AWARD_BANKING on new { A = bank.RSAWARDID, B = bank.CycleEndDate } equals
                                                                              new { A = bank1.RSAWARDID, B = bank1.CYCLEENDDATE }
                                where (from b1 in context.EMS_RS_AWARD_BANKING
                                       join a1 in context.EMS_RS_AWARDS on new { A = (decimal)bank1.RSAWARDID } equals new { A = a1.RSAWARDID }
                                       join s1 in context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(a => a.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(b => b.VESTINGSCHEDULEID == a.VESTINGSCHEDULEID).Max(b => b.ASOFDATE))
                                       on a1.VESTINGSCHEDULEID equals s1.VESTINGSCHEDULEID
                                       where b1.DATEPROCESSED != null &&
                                       b1.RSAWARDID == bank1.RSAWARDID &&
                                       s1.DATEPERFORMANCETRUEUPPROCESSED == null &&
                                       s1.DATEPERFORMANCEFACTORAPPLIED == null &&
                                       s1.VESTDATE < bank1.VESTDATE
                                       select 1).Any() == false
                                select
                                new
                                {
                                    bank1.RSAWARDID,
                                    bank1.CYCLEENDDATE,
                                    bank1.CYCLEBEGINDATE,
                                    bank1.MINPERFFACTOR,
                                    bank1.MAXPERFFACTOR,
                                    bank1.SEGMENTMETRICID,
                                    bank1.TARGETSHARESFORMETRIC,
                                    bank1.DATEPROCESSED,
                                    TargetSharesRemaining = (isHybrid && bank1.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE == PSUAward)
                                                             ? context.EMS_RS_AWARD_BANKING.Where(a =>
                                                                a.RSAWARDID == bank1.RSAWARDID
                                                                && a.SEGMENTMETRICID > bank1.SEGMENTMETRICID
                                                                && a.CYCLEENDDATE == bank1.CYCLEENDDATE
                                                                ).Sum(b => (decimal?)b.TARGETSHARESFORMETRIC)
                                                             : context.EMS_RS_AWARD_BANKING.Where(a =>
                                                                a.RSAWARDID == bank1.RSAWARDID
                                                                && a.SEGMENTMETRICID > bank1.SEGMENTMETRICID
                                                                //&& a.CYCLEENDDATE > bank1.CYCLEENDDATE

                                                                ).Sum(b => (decimal?)b.TARGETSHARESFORMETRIC),
                                    bank1.TARGETDEUSFORMETRIC,
                                    TargetDEUSharesRemaining = (isHybrid && bank1.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE == PSUAward)
                                                                ? context.EMS_RS_AWARD_BANKING.Where(a =>
                                                                    a.RSAWARDID == bank1.RSAWARDID
                                                                    && a.SEGMENTMETRICID > bank1.SEGMENTMETRICID
                                                                    && a.CYCLEENDDATE == bank1.CYCLEENDDATE
                                                                    ).Sum(b => (decimal?)b.TARGETDEUSFORMETRIC)
                                                                : context.EMS_RS_AWARD_BANKING.Where(a =>
                                                                    a.RSAWARDID == bank1.RSAWARDID
                                                                    && a.SEGMENTMETRICID > bank1.SEGMENTMETRICID
                                                                    ).Sum(b => (decimal?)b.TARGETDEUSFORMETRIC)
                                };

            var vestingScheduleAward = from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)


                                       join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS
                                                        .Where(a => a.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(b => b.VESTINGSCHEDULEID == a.VESTINGSCHEDULEID).Max(b => b.ASOFDATE))
                                       on award.VESTINGSCHEDULEID equals segment.VESTINGSCHEDULEID

                                       join banking in bankingAwards on award.RSAWARDID equals banking.RSAWARDID
                                       join cancel in context.EMS_RS_AWARD_CANCELLATIONS on
                                           new { award.RSAWARDID, segment.VESTDATE } equals new { cancel.RSAWARDID, cancel.VESTDATE }
                                           into cancelJoin
                                       from c in cancelJoin.DefaultIfEmpty()
                                       where segment.VESTDATE >= banking.CYCLEENDDATE
                                       && segment.DATEPERFORMANCEFACTORAPPLIED == null && segment.DATEPERFORMANCETRUEUPPROCESSED == null


                                       group new
                                       {
                                           award.RSAWARDID,
                                           award.VESTINGSCHEDULEID,
                                           banking.CYCLEENDDATE,
                                           segment.VESTDATE,
                                           segment.SHARESVESTED,
                                           segment.DATEPERFORMANCEFACTORAPPLIED
                                       } by
                                           new
                                           {
                                               award.RSAWARDID,
                                               award.VESTINGSCHEDULEID,
                                               banking.CYCLEENDDATE,
                                               segment.VESTDATE,
                                               segment.SHARESVESTED,
                                               segment.DATEPERFORMANCEFACTORAPPLIED
                                           }
                                into grp
                                       select new
                                       {
                                           grp.Key.RSAWARDID,
                                           VestingScheduleId = grp.Key.VESTINGSCHEDULEID,
                                           CycleEndDate = grp.Key.CYCLEENDDATE,
                                           VestDate = grp.Min(a => a.VESTDATE),
                                           DatePerformanceFactorApplied = grp.Key.DATEPERFORMANCEFACTORAPPLIED,
                                           ManualCancels = context.EMS_RS_AWARD_CANCELLATIONS.Where(a =>
                                               a.RSAWARDID == grp.Key.RSAWARDID
                                               && a.VESTDATE == grp.Min(b => b.VESTDATE)
                                               && a.CANCELLATIONCOMMENT == "Manual Cancellation").Sum(a => a.SHARESCANCELLED),
                                           DeuSharesManualCancels = context.EMS_RS_AWARD_CANCELLATIONS.Where(ct =>
                                                                   ct.RSAWARDID == grp.Key.RSAWARDID
                                                                   && ct.VESTDATE == grp.Min(b => b.VESTDATE)
                                                                   && ct.CANCELLATIONCOMMENT == "Manual Cancellation")
                                                                    .Join(context.EMS_DEU_CANCELLATIONS,
                                                                        ct => ct.RSCANCELLATIONID,
                                                                        ctdeu => ctdeu.RSCANCELLATIONID,
                                                                        (ct, ctdeu) => new
                                                                        {
                                                                            deusharescancelled = (decimal?)ctdeu.SHARESCANCELLED
                                                                        })
                                                                    .Sum(a => a.deusharescancelled)
                                       };
            var vestingScheduleMinVestList = vestingScheduleAward.Where(v => v.VestDate >= v.CycleEndDate && v.DatePerformanceFactorApplied == null)
                .GroupBy(v => new { v.RSAWARDID, v.VestingScheduleId })
                .Select(g => new
                {
                    RSAWARDID = g.Key.RSAWARDID,
                    VestingScheduleId = g.Key.VestingScheduleId,
                    MinVestDate = g.Min(s => s.VestDate)
                });



            var performanceAwards =
                from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                join plan in context.BS__EMS_STOCK_OPTION_PLANS on award.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                join banking in bankingAwards on award.RSAWARDID equals banking.RSAWARDID

                join segmentMetric in context.EMS_PERF_SEGMENT_METRICS on banking.SEGMENTMETRICID equals
                segmentMetric.SEGMENTMETRICID
                join schedule in context.EMS_PERF_SCHEDULES on award.PERFSCHEDULEID equals schedule.PERFSCHEDULEID
                join vestingSchedule in vestingScheduleAward on new { A = award.RSAWARDID, B = award.VESTINGSCHEDULEID }
                equals
                new { A = vestingSchedule.RSAWARDID, B = vestingSchedule.VestingScheduleId }
                join vestingScheduleVestList in vestingScheduleMinVestList on new { A = vestingSchedule.RSAWARDID, B = vestingSchedule.VestingScheduleId, C = vestingSchedule.VestDate }
                equals
                new { A = vestingScheduleVestList.RSAWARDID, B = vestingScheduleVestList.VestingScheduleId, C = vestingScheduleVestList.MinVestDate }
                join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(a => a.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(b => b.VESTINGSCHEDULEID == a.VESTINGSCHEDULEID).Max(b => b.ASOFDATE)) on award.VESTINGSCHEDULEID equals
                segment.VESTINGSCHEDULEID
                join ed in equityhoderData on award.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                join ta in context.EMS_RS_AWARD_TERM_ACTIONS on new { A = award.RSAWARDID, B = ed.TERMINATIONTYPELOOKUPID } equals new { A = ta.RSAWARDID, B = (decimal?)ta.TERMINATIONTYPELOOKUPID } into actions
                from action in actions.DefaultIfEmpty()
                where award.PERFAWARDTYPEID == 2
                      && !schedule.AUTOGENERATED.Equals("Y")
                      && schedule.HYBRIDMODEL.Equals(hybridModel)
                      && banking.DATEPROCESSED == null
                       && segment.VESTDATE == vestingSchedule.VestDate
                      && (!beginDate.HasValue || !endDate.HasValue || DbFunctions.TruncateTime(banking.CYCLEBEGINDATE) >= DbFunctions.TruncateTime(beginDate) && DbFunctions.TruncateTime(banking.CYCLEENDDATE) <= DbFunctions.TruncateTime(endDate))
                      && (action == null || action != null && (ed.STATUSCODE != "T" || ed.STATUSCODE == "T" && action.TERMINATIONACTION != "F") ||
                      award.EMS_RS_TERM_RVS.Any(rstr => rstr.TERMINATIONACTION == prorationTermAction))
                select new
                {
                    Id = award.RSAWARDID,
                    StockOptionPlanId = plan.STOCKOPTIONPLANID,
                    Name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", companyId, null),
                    EquityholderId = award.EQUITYHOLDERID,
                    EquityholderCode = equityholder.EQUITYHOLDERCODE,
                    AwardNumber = OracleFunctions.F_BS__EMS_FMT_AWARD_NUMBER(award.RSAWARDID),
                    AwardType = award.RESTRICTEDSTOCKTYPECODE,
                    RestrictedStockTypeCode = award.RESTRICTEDSTOCKTYPECODE,
                    AwardDate = award.AWARDDATE,
                    BeginDate = banking.CYCLEBEGINDATE,
                    EndDate = banking.CYCLEENDDATE,
                    SegmentMetricId = segmentMetric.SEGMENTMETRICID,
                    MetricName = segmentMetric.METRICNAME,
                    EventTargetShares =
                    OracleFunctions.F_EMS_ROUND_VALUE(plan.STOCKOPTIONPLANID, 15,
                        banking.TARGETSHARESFORMETRIC *
                        OracleFunctions.F_EMS_GET_SPLIT_FACTOR(plan.SECURITYID, award.AWARDDATE, banking.CYCLEENDDATE)
                        , 0, 1),
                    SharesGranted = award.SHARESORUNITSISSUED,
                    EventDate = vestingSchedule.VestDate,
                    StockOptionPlanName = plan.STOCKOPTIONPLANNAME,
                    Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                    EquityholderStatus = ed.STATUSCODE,
                    DeuEventShares = isPerformanceHybridEnabled && award.RESTRICTEDSTOCKTYPECODE == PSUAward ?
                        OracleFunctions.F_EMS_ROUND_VALUE(plan.STOCKOPTIONPLANID, 15,
                            banking.TARGETDEUSFORMETRIC
                            , 0, 1) : (decimal?)null,
                    MinPerformanceFactor = banking.MINPERFFACTOR,
                    MaxPerformanceFactor = banking.MAXPERFFACTOR,
                    ManualCancels = vestingSchedule.ManualCancels == null ? 0 : vestingSchedule.ManualCancels,
                    TargetSharesRemaining = banking.TargetSharesRemaining == null ? 0 : banking.TargetSharesRemaining,
                    DeuSharesManualCancels = isPerformanceHybridEnabled && award.RESTRICTEDSTOCKTYPECODE == PSUAward && vestingSchedule.DeuSharesManualCancels != null ? vestingSchedule.DeuSharesManualCancels : 0,
                    TargetDEUSharesRemaining = isPerformanceHybridEnabled && award.RESTRICTEDSTOCKTYPECODE == PSUAward && banking.TargetDEUSharesRemaining != null ? banking.TargetDEUSharesRemaining : 0,
                    VestDate = isPerformanceHybridEnabled && award.RESTRICTEDSTOCKTYPECODE == PSUAward ? vestingSchedule.VestDate : null
                };

            var performanceAwards1 = (from award in performanceAwards
                                      select new
                                      {
                                          award.Id,
                                          award.Name,
                                          award.EquityholderId,
                                          award.EquityholderCode,
                                          award.AwardNumber,
                                          award.AwardType,
                                          award.RestrictedStockTypeCode,
                                          award.AwardDate,
                                          award.BeginDate,
                                          award.EndDate,
                                          award.SegmentMetricId,
                                          award.MetricName,
                                          EventTargetShares = award.EventTargetShares - (award.ManualCancels > award.TargetSharesRemaining ?
                                              ((award.EventTargetShares <= (award.ManualCancels - award.TargetSharesRemaining)) ? award.EventTargetShares : award.ManualCancels - award.TargetSharesRemaining)
                                              //((award.EventTargetShares < award.ManualCancels && award.TargetSharesRemaining <= 0) ? award.EventTargetShares : award.ManualCancels - award.TargetSharesRemaining)
                                              : 0),
                                          award.SharesGranted,
                                          award.EventDate,
                                          CancelledShares =
                                          performanceFactor < 100
                                              ? OracleFunctions.F_EMS_ROUND_VALUE(award.StockOptionPlanId, 5,
                                                 (award.EventTargetShares
                                                  - (award.ManualCancels > award.TargetSharesRemaining ?
                                                      ((award.EventTargetShares <= (award.ManualCancels - award.TargetSharesRemaining)) ? award.EventTargetShares : award.ManualCancels - award.TargetSharesRemaining)
                                                      : 0)
                                                  )
                                                  * (1 - performanceFactor / 100)
                                                  , 0, 1)
                                              : 0,
                                          IncrementalShares =
                                          performanceFactor > 100
                                              ? OracleFunctions.F_EMS_ROUND_VALUE(award.StockOptionPlanId, 6,
                                                  (award.EventTargetShares
                                                   - (award.ManualCancels > award.TargetSharesRemaining ?
                                                       ((award.EventTargetShares <= (award.ManualCancels - award.TargetSharesRemaining)) ? award.EventTargetShares : award.ManualCancels - award.TargetSharesRemaining)
                                                       //  ((award.EventTargetShares < award.ManualCancels && award.TargetSharesRemaining <= 0) ? award.EventTargetShares : award.ManualCancels - award.TargetSharesRemaining)
                                                       : 0)
                                                  ) * (performanceFactor / 100 - 1), 0, 1)
                                              : 0,
                                          award.StockOptionPlanName,
                                          award.Relationship,
                                          award.EquityholderStatus,
                                          DeuEventShares = isPerformanceHybridEnabled && award.RestrictedStockTypeCode == PSUAward ?
                                                              award.DeuEventShares - (award.DeuSharesManualCancels > award.TargetDEUSharesRemaining ?
                                                                  ((award.DeuEventShares <= (award.DeuSharesManualCancels - award.TargetDEUSharesRemaining)) ? award.DeuEventShares : award.DeuSharesManualCancels - award.TargetDEUSharesRemaining)
                                                                  : 0)
                                                           : null,
                                          DeuCancelledShares = isPerformanceHybridEnabled && award.RestrictedStockTypeCode == PSUAward ?
                                                                    performanceFactor < 100
                                                                         ? OracleFunctions.F_EMS_ROUND_VALUE(award.StockOptionPlanId, 5,
                                                                            (award.DeuEventShares - (award.DeuSharesManualCancels > award.TargetDEUSharesRemaining ?
                                                                              ((award.DeuEventShares <= (award.DeuSharesManualCancels - award.TargetDEUSharesRemaining)) ? award.DeuEventShares : award.DeuSharesManualCancels - award.TargetDEUSharesRemaining)
                                                                              : 0))
                                                                             * (1 - performanceFactor / 100), 0, 1)
                                                                         : 0
                                                                 : (decimal?)null,
                                          DeuIncrementalShares = isPerformanceHybridEnabled && award.RestrictedStockTypeCode == PSUAward ?
                                                                    performanceFactor > 100
                                                                         ? OracleFunctions.F_EMS_ROUND_VALUE(award.StockOptionPlanId, 6,
                                                                            (award.DeuEventShares - (award.DeuSharesManualCancels > award.TargetDEUSharesRemaining ?
                                                                              ((award.DeuEventShares <= (award.DeuSharesManualCancels - award.TargetDEUSharesRemaining)) ? award.DeuEventShares : award.DeuSharesManualCancels - award.TargetDEUSharesRemaining)
                                                                              : 0))
                                                                             * (performanceFactor / 100 - 1), 0, 1)
                                                                         : 0
                                                                 : (decimal?)null,
                                          award.VestDate,
                                          award.MinPerformanceFactor,
                                          award.MaxPerformanceFactor
                                      }).ToList();


            performanceAwards1.ForEach(a =>
            {
                var performanceAward = new InterimPerformanceAward
                {
                    Id = (int)a.Id,
                    Name = a.Name,
                    EquityholderId = (int)a.EquityholderId,
                    EquityholderCode = a.EquityholderCode,
                    AwardType = a.AwardType,
                    RestrictedStockTypeCode = a.RestrictedStockTypeCode,
                    AwardDate = a.AwardDate,
                    AwardNumber = a.AwardNumber,
                    BeginDate = a.BeginDate,
                    EndDate = a.EndDate,
                    SegmentMetricId = (int)a.SegmentMetricId,
                    MetricName = a.MetricName,
                    EventTargetShares = a.EventTargetShares,
                    SharesGranted = a.SharesGranted.GetValueOrDefault(),
                    EventDate = a.EventDate,
                    CancelledShares = a.CancelledShares,
                    IncrementalShares = a.IncrementalShares,
                    StockOptionPlanName = a.StockOptionPlanName,
                    Relationship = string.IsNullOrEmpty(a.Relationship) || a.Relationship.ToUpper().Equals("E") ?
                        "Employee" :
                        a.Relationship.ToUpper().Equals("N") ? "Non Employee" : a.Relationship.ToUpper(),
                    EquityholderStatus =
                        string.IsNullOrEmpty(a.EquityholderStatus) || a.EquityholderStatus.ToUpper().Equals("A") ?
                            "Active" :
                            a.EquityholderStatus.ToUpper().Equals("T") ? "Terminated"
                                : a.EquityholderStatus.ToUpper(),
                    DeuEventShares = a.DeuEventShares,
                    EventDeuShares = a.DeuEventShares ?? -1,
                    DeuCancelledShares = a.DeuCancelledShares,
                    DeuIncrementalShares = a.DeuIncrementalShares,
                    DeusToEarn = isPerformanceHybridEnabled && a.AwardType == PSUAward ? a.DeuEventShares - a.DeuCancelledShares + a.DeuIncrementalShares : (decimal?)null,
                    PerformanceFactor = performanceFactor, //required to find awards outside range
                    ActualPerformanceFactor = performanceFactor,
                    FactoredShares = a.EventTargetShares - a.CancelledShares + a.IncrementalShares,
                    MinPerformanceFactor = a.MinPerformanceFactor,
                    MaxPerformanceFactor = a.MaxPerformanceFactor,
                    VestDate = a.VestDate
                };

                awards.Add(performanceAward);

            });


            var bankingGrants = from bank in (from bank in context.EMS_RS_AWARD_BANKING
                                              join grant in context.BS__EMS_OPTION_GRANTS on new { A = (decimal)bank.GRANTID } equals
                                              new { A = grant.GRANTID }
                                              where grant.COMPANYID == companyId && bank.DATEPROCESSED == null
                                              group bank by bank.GRANTID
                    into grp
                                              select new { GRANTID = grp.Key, CycleEndDate = grp.Min(a => a.CYCLEENDDATE) })
                                join bank1 in context.EMS_RS_AWARD_BANKING on new { A = bank.GRANTID, B = bank.CycleEndDate } equals
                                new { A = bank1.GRANTID, B = bank1.CYCLEENDDATE }
                                where bank1.DATEPROCESSED == null
                                select new
                                {
                                    bank1.GRANTID,
                                    bank1.CYCLEENDDATE,
                                    bank1.CYCLEBEGINDATE,
                                    bank1.MINPERFFACTOR,
                                    bank1.MAXPERFFACTOR,
                                    bank1.SEGMENTMETRICID,
                                    bank1.TARGETSHARESFORMETRIC,
                                    TargetSharesRemaining = context.EMS_RS_AWARD_BANKING.Where(a =>
                                            a.GRANTID == bank1.GRANTID
                                            && a.SEGMENTMETRICID > bank1.SEGMENTMETRICID
                                    ).Sum(b => (decimal?)b.TARGETSHARESFORMETRIC)
                                };

            var vestingScheduleGrants = from g in context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(optionPredicate)
                                        join s in context.BS__EMS_VESTING_SCHED_SEGMENTS on g.VESTINGSCHEDULEID equals s.VESTINGSCHEDULEID
                                        join b in bankingGrants on g.GRANTID equals b.GRANTID
                                        where s.VESTDATE >= b.CYCLEENDDATE
                                        group new { g.GRANTID, g.VESTINGSCHEDULEID, b.CYCLEENDDATE, s.VESTDATE } by
                                        new { g.GRANTID, g.VESTINGSCHEDULEID, b.CYCLEENDDATE }
                into grp
                                        select new
                                        {
                                            GrantId = grp.Key.GRANTID,
                                            VestingScheduleId = grp.Key.VESTINGSCHEDULEID,
                                            CycleEndDate = grp.Key.CYCLEENDDATE,
                                            VestDate = grp.Min(a => a.VESTDATE),
                                            ManualCancels = context.EMS_OPTION_CANCELLATIONS.Where(a =>
                                                a.GRANTID == grp.Key.GRANTID
                                                && a.CANCELLATIONCOMMENT == "Manual Cancellation").Sum(a => a.SHARESTRANSACTED)
                                        };


            var performanceOptions =
                from grant in context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(optionPredicate)
                join plan in context.BS__EMS_STOCK_OPTION_PLANS on grant.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                join banking in bankingGrants on grant.GRANTID equals banking.GRANTID
                join segmentMetric in context.EMS_PERF_SEGMENT_METRICS on banking.SEGMENTMETRICID equals
                segmentMetric.SEGMENTMETRICID
                join schedule in context.EMS_PERF_SCHEDULES on new { A = (decimal)grant.PERFSCHEDULEID } equals
                new { A = schedule.PERFSCHEDULEID }
                join vestingSchedule in vestingScheduleGrants on new { A = grant.GRANTID, B = grant.VESTINGSCHEDULEID } equals
                new { A = vestingSchedule.GrantId, B = vestingSchedule.VestingScheduleId }
                join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on grant.VESTINGSCHEDULEID equals
                segment.VESTINGSCHEDULEID
                join ed in equityhoderData on grant.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                join equityholder in context.EMS_EQUITYHOLDERS on grant.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                join ta in context.EMS_OPTION_TERM_ACTIONS on new { A = grant.GRANTID, B = ed.TERMINATIONTYPELOOKUPID } equals new { A = ta.GRANTID, B = (decimal?)ta.TERMINATIONTYPELOOKUPID } into actions
                from action in actions.DefaultIfEmpty()
                where !schedule.AUTOGENERATED.Equals("Y")
                      && schedule.HYBRIDMODEL.Equals(hybridModel)
                      && segment.VESTDATE == vestingSchedule.VestDate
                      && (!beginDate.HasValue || !endDate.HasValue || DbFunctions.TruncateTime(banking.CYCLEBEGINDATE) >= DbFunctions.TruncateTime(beginDate) && DbFunctions.TruncateTime(banking.CYCLEENDDATE) <= DbFunctions.TruncateTime(endDate))
                      && (action == null || action != null && (ed.STATUSCODE != "T" || ed.STATUSCODE == "T" && action.TERMINATIONACTION != "F"))
                select new
                {
                    Id = grant.GRANTID,
                    StockOptionPlanId = plan.STOCKOPTIONPLANID,
                    Name =
                    grant.EQUITYHOLDERID.HasValue
                        ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)grant.EQUITYHOLDERID, "H", companyId, null)
                        : null,
                    EquityholderId = grant.EQUITYHOLDERID,
                    EquityholderCode = equityholder.EQUITYHOLDERCODE,
                    AwardNumber = OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(grant.GRANTID), //grant.GRANTNUMBER,
                    AwardType = grant.OPTIONTYPECODE,
                    RestrictedStockTypeCode = grant.OPTIONTYPECODE,
                    AwardDate = grant.GRANTDATE,
                    BeginDate = banking.CYCLEBEGINDATE,
                    EndDate = banking.CYCLEENDDATE,
                    SegmentMetricId = segmentMetric.SEGMENTMETRICID,
                    MetricName = segmentMetric.METRICNAME,
                    EventTargetShares =
                    OracleFunctions.F_EMS_ROUND_VALUE(plan.STOCKOPTIONPLANID, 15,
                        banking.TARGETSHARESFORMETRIC *
                        OracleFunctions.F_EMS_GET_SPLIT_FACTOR(plan.SECURITYID, grant.GRANTDATE, banking.CYCLEENDDATE), 0, 1),
                    SharesGranted = grant.SHARESGRANTED,
                    EventDate = vestingSchedule.VestDate,
                    VestingScheduleId = segment.VESTINGSCHEDULEID,
                    VestDate = segment.VESTDATE,
                    StockOptionPlanName = plan.STOCKOPTIONPLANNAME,
                    Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                    EquityholderStatus = ed.STATUSCODE,
                    DeuEventShares = (decimal?)null,
                    DeuCancelledShares = (decimal?)null,
                    DeuIncrementalShares = (decimal?)null,
                    MinPerformanceFactor = banking.MINPERFFACTOR,
                    MaxPerformanceFactor = banking.MAXPERFFACTOR,
                    ManualCancels = vestingSchedule.ManualCancels == null ? 0 : vestingSchedule.ManualCancels,
                    TargetSharesRemaining = banking.TargetSharesRemaining == null ? 0 : banking.TargetSharesRemaining
                };

            var performanceOptions1 = (from grant in performanceOptions
                                       select new
                                       {
                                           grant.Id,
                                           grant.Name,
                                           grant.EquityholderId,
                                           grant.EquityholderCode,
                                           grant.AwardNumber,
                                           grant.AwardType,
                                           grant.RestrictedStockTypeCode,
                                           grant.AwardDate,
                                           grant.BeginDate,
                                           grant.EndDate,
                                           grant.SegmentMetricId,
                                           grant.MetricName,
                                           EventTargetShares = grant.EventTargetShares - (grant.ManualCancels > grant.TargetSharesRemaining ?
                                               ((grant.EventTargetShares <= (grant.ManualCancels - grant.TargetSharesRemaining)) ? grant.EventTargetShares : grant.ManualCancels - grant.TargetSharesRemaining)
                                               : 0),
                                           grant.SharesGranted,
                                           grant.EventDate,

                                           CancelledShares =
                                          performanceFactor < 100
                                              ? OracleFunctions.F_EMS_ROUND_VALUE(grant.StockOptionPlanId, 5,
                                                 (grant.EventTargetShares
                                                  - (grant.ManualCancels > grant.TargetSharesRemaining ?
                                                      ((grant.EventTargetShares <= (grant.ManualCancels - grant.TargetSharesRemaining)) ? grant.EventTargetShares : grant.ManualCancels - grant.TargetSharesRemaining)
                                                      : 0)
                                                  )
                                                  * (1 - performanceFactor / 100)
                                                  , 0, 1)
                                              : 0,
                                           IncrementalShares =
                                          performanceFactor > 100
                                              ? OracleFunctions.F_EMS_ROUND_VALUE(grant.StockOptionPlanId, 6,
                                                  (grant.EventTargetShares
                                                   - (grant.ManualCancels > grant.TargetSharesRemaining ?
                                                       ((grant.EventTargetShares <= (grant.ManualCancels - grant.TargetSharesRemaining)) ? grant.EventTargetShares : grant.ManualCancels - grant.TargetSharesRemaining)
                                                       : 0)
                                                  ) * (performanceFactor / 100 - 1), 0, 1)
                                              : 0,
                                           grant.StockOptionPlanName,
                                           grant.Relationship,
                                           grant.EquityholderStatus,
                                           grant.DeuEventShares,
                                           grant.DeuCancelledShares,
                                           grant.DeuIncrementalShares,
                                           grant.MinPerformanceFactor,
                                           grant.MaxPerformanceFactor
                                       }).ToList();

            performanceOptions1.ForEach(a =>
            {
                var performanceAward = new InterimPerformanceAward
                {
                    Id = (int)a.Id,
                    Name = a.Name,
                    EquityholderId = (int)a.EquityholderId,
                    EquityholderCode = a.EquityholderCode,
                    AwardType = a.AwardType,
                    RestrictedStockTypeCode = a.RestrictedStockTypeCode,
                    AwardDate = a.AwardDate,
                    AwardNumber = a.AwardNumber,
                    BeginDate = a.BeginDate,
                    EndDate = a.EndDate,
                    SegmentMetricId = (int)a.SegmentMetricId,
                    MetricName = a.MetricName,
                    EventTargetShares = a.EventTargetShares,
                    SharesGranted = a.SharesGranted.GetValueOrDefault(),
                    EventDate = a.EventDate,
                    CancelledShares = a.CancelledShares,
                    IncrementalShares = a.IncrementalShares,
                    StockOptionPlanName = a.StockOptionPlanName,
                    Relationship = string.IsNullOrEmpty(a.Relationship) || a.Relationship.ToUpper().Equals("E") ?
                                 "Employee" :
                                 a.Relationship.ToUpper().Equals("N") ? "Non Employee" : a.Relationship.ToUpper(),
                    EquityholderStatus =
                                 string.IsNullOrEmpty(a.EquityholderStatus) || a.EquityholderStatus.ToUpper().Equals("A") ?
                                     "Active" :
                                     a.EquityholderStatus.ToUpper().Equals("T") ? "Terminated"
                                         : a.EquityholderStatus.ToUpper(),
                    DeuEventShares = a.DeuEventShares,
                    DeuCancelledShares = a.DeuCancelledShares,
                    DeuIncrementalShares = a.DeuIncrementalShares,
                    PerformanceFactor = performanceFactor, //required to find awards outside range
                    ActualPerformanceFactor = performanceFactor,
                    FactoredShares = a.EventTargetShares - a.CancelledShares + a.IncrementalShares,
                    MinPerformanceFactor = a.MinPerformanceFactor,
                    MaxPerformanceFactor = a.MaxPerformanceFactor
                };

                awards.Add(performanceAward);

            });

            return awards.OrderBy(a => a.AwardDate).ThenBy(a => a.SegmentMetricId).ToList();
        }

        /// <summary>
        /// Get Performance Event Types
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<int, string> GetPerformanceEventTypes()
        {
            var data = Enum.GetValues(typeof(PerformanceEventType))
                .Cast<PerformanceEventType>().Where(a => a != PerformanceEventType.PIUPerfTrueUp)
                .ToDictionary(k => (int)k, v => (v as Enum).GetDescription());

            return data;
        }

        /// <summary>
        /// Get Performance Override Accounting Effective Date Types
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<int, string> GetPerformanceOverrideAcctEffectiveDateTypes()
        {
            var data = Enum.GetValues(typeof(PerformanceOverrideAcctEffectiveDateType))
                .Cast<PerformanceOverrideAcctEffectiveDateType>()
                .ToDictionary(k => (int)k, v => (v as Enum).GetDescription());

            return data;
        }

        /// <summary>
        /// Get PerformanceAwardType enum as Performance Model for Event processing
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<int, string> GetPerformanceModelOptions(bool IsPerformanceHybridEnabled)
        {
            var selectedKeys = new List<PerformanceAwardType> { PerformanceAwardType.Multiplier, PerformanceAwardType.Banking };
            var data = Enum.GetValues(typeof(PerformanceAwardType))
                .Cast<PerformanceAwardType>()
                .Where(a => ((a != PerformanceAwardType.None && IsPerformanceHybridEnabled) || selectedKeys.Contains(a) && !IsPerformanceHybridEnabled)) // Filter to include only selected keys
                .ToDictionary(k => (int)k,v => v.GetDescription()
                );
            return data;
        }



        #endregion Get

        #region Process

        /// <summary>
        /// Process Performance Events
        /// </summary>
        /// <param name="processAward"></param>
        /// <param name="performanceEventType"></param>
        /// <param name="performanceAwardType"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="performanceFactor"></param>
        /// <returns></returns>
        [Trace]
        public ISavePerformanceEventsProcessingResult ProcessPerformanceEvents(ProcessInterimPerformanceAward processAward,
            PerformanceEventType performanceEventType, PerformanceAwardType? performanceAwardType, int companyId,
            int userId, decimal? performanceFactor = 100, DateTime? cancellationDate = null)
        {
            var result = new SavePerformanceEventsProcessingResult();

            using (var ctx = context.Database.Connection)
            {

                ctx.Open();

                //get filter graph for processing the restricted awards
                var filterGraph = GetOverridesForProcessFilterGraph(processAward);

                SaveReportParameters(filterGraph);

                switch (performanceEventType)
                {
                    case PerformanceEventType.PerformanceBanking:
                        result = ProcessPerformanceBankingEventOption(processAward, performanceFactor, companyId, userId, cancellationDate);
                        break;
                    case PerformanceEventType.PIUPerfTrueUp:
                        result = ProcessPIUPerformanceTrueUpBankingEventOption(processAward, companyId, userId);
                        break;
                    case PerformanceEventType.VestWithRelease:
                    case PerformanceEventType.VestWithDeferral:
                    case PerformanceEventType.CpsuPayoutWithRelease:
                        //get the counts for tax events, rsu deferrals, and security issues
                        var taxEventCount = context.EMS_RS_TAXABLE_EVENTS.Count();
                        var rsuDeferralCount = context.EMS_RSU_DEFERRALS.Count();
                        var securityIssueCount = context.BS__EMS_SECURITY_ISSUES.Count();

                        result = ProcessPerformanceEventsOptions(processAward, performanceEventType, performanceAwardType, performanceFactor, companyId, userId);

                        result.TaxEventsProcessed = context.EMS_RS_TAXABLE_EVENTS.Count() - taxEventCount;
                        result.RsuDeferralsProcessed = context.EMS_RSU_DEFERRALS.Count() - rsuDeferralCount;
                        result.SecurityIssuesProcessed = context.BS__EMS_SECURITY_ISSUES.Count() - securityIssueCount;
                        break;
                    case PerformanceEventType.DEUVestedNotReleased:
                        taxEventCount = context.EMS_RS_TAXABLE_EVENTS.Count();
                        rsuDeferralCount = context.EMS_RSU_DEFERRALS.Count();
                        securityIssueCount = context.BS__EMS_SECURITY_ISSUES.Count();

                        result = ProcessPerformanceDeuVestNotReleasedOption(processAward, companyId, userId);

                        result.TaxEventsProcessed = context.EMS_RS_TAXABLE_EVENTS.Count() - taxEventCount;
                        result.RsuDeferralsProcessed = context.EMS_RSU_DEFERRALS.Count() - rsuDeferralCount;
                        result.SecurityIssuesProcessed = context.BS__EMS_SECURITY_ISSUES.Count() - securityIssueCount;
                        break;
                    case PerformanceEventType.DeferredRelease:
                        //get the counts for tax events, rsu deferrals, and security issues
                        taxEventCount = context.EMS_RS_TAXABLE_EVENTS.Count();
                        rsuDeferralCount = context.EMS_RSU_DEFERRALS.Count();
                        securityIssueCount = context.BS__EMS_SECURITY_ISSUES.Count();

                        result = ProcessPerformanceDeferredReleaseOption(processAward, companyId, userId);

                        result.TaxEventsProcessed = context.EMS_RS_TAXABLE_EVENTS.Count() - taxEventCount;
                        result.RsuDeferralsProcessed = context.EMS_RSU_DEFERRALS.Count() - rsuDeferralCount;
                        result.SecurityIssuesProcessed = context.BS__EMS_SECURITY_ISSUES.Count() - securityIssueCount;
                        break;
                    case PerformanceEventType.PerformanceNqVesting:
                        result = ProcessPerformanceNqVestingOption(processAward, userId);
                        break;
                    default:
                        result.RecordsChanged = 0;
                        break;
                }
            }

            return result;
        }

        /// <summary>
        /// Process Performance Award Banking Event
        /// </summary>
        /// <param name="award"></param>
        /// <param name="performanceEventType"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        [Trace]
        private void ProcessPerformanceTrueUpForPIUBankingEvent(InterimPerformanceAward award, int companyId, int userId)
        {
            var p1 = new OracleParameter("in_companyid", companyId);
            var p2 = new OracleParameter("in_awardid", award.Id);
            var p3 = new OracleParameter("in_performance_factor", award.PerformanceFactor);
            var p4 = new OracleParameter("in_incremental_shares", award.IncrementalShares);
            var p5 = new OracleParameter("in_cancelled_shares", award.CancelledShares);
            var p6 = new OracleParameter("in_userid", userId);
            var p7 = new OracleParameter("in_vestdate", award.VestDate);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7 };

            var sql = @"BEGIN 
                            PKG_EMS_RS_TAXABLE_EVENT.SP_EMS_PROCESS_PERFTRUEUP(
                                   in_companyid => :in_companyid,
                                   in_awardid => :in_awardid,
                                   in_performance_factor => :in_performance_factor,
                                   in_incremental_shares => :in_incremental_shares,
                                   in_cancelled_shares => :in_cancelled_shares,
                                   in_userid => :in_userid,
                                   in_vestdate => :in_vestdate);
                        END;";

            context.Database.ExecuteSqlCommand(sql, parameters);
        }

        /// <summary>
        /// Process Performance True up event for PIU Performance Banking Awards
        /// </summary>
        /// <param name="processAward"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private SavePerformanceEventsProcessingResult ProcessPIUPerformanceTrueUpBankingEventOption(ProcessInterimPerformanceAward processAward, int companyId, int userId)
        {
            var result = new SavePerformanceEventsProcessingResult();

            processAward.Awards.ForEach(a =>
            {
                try
                {
                    ProcessPerformanceTrueUpForPIUBankingEvent(a, companyId, userId);

                    result.PiuPerformanceTrueUpEventProcessed++;
                    result.RecordsChanged += 1;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to execute procedure to process performance true up for banking award number - {AwardNumber}", a.AwardNumber);
                    result.Errors.Add($"Unable to process awards for award number - {a.AwardNumber}");
                }
            });
            return result;
        }

        /// <summary>
        /// Process Banking events for Performance Awards and Options
        /// </summary>
        /// <param name="processAward"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private SavePerformanceEventsProcessingResult ProcessPerformanceBankingEventOption(
            ProcessInterimPerformanceAward processAward, decimal? performanceFactor, int companyId, int userId, DateTime? cancellationDate)
        {
            var result = new SavePerformanceEventsProcessingResult();

            processAward.Awards.ForEach(a =>
            {
                try
                {
                    switch (a.AwardType)
                    {
                        case "PSU":
                        case "PSS":
                        case "CPSU":
                        case "PIU":
                            ProcessPerformanceAwardBankingEvent(a, PerformanceEventType.PerformanceBanking, performanceFactor, companyId, userId, cancellationDate);
                            break;
                        case "PNQ":
                            ProcessPerformanceOptionBankingEvent(a, performanceFactor, companyId, userId, cancellationDate);
                            break;
                    }

                    // repurchase cancelled shares at banking event for PSS only, the others don't have certificates issued at award date
                    // this way they get cancelled even if processed at 0%
                    if (a.CancelledShares > 0 && a.AwardType == "PSS")
                    {
                        ProcessPerformanceAndCreateRepurchaseForTaxes(a.Id, a.CancelledShares, a.EndDate, userId, null, null, null);
                    }

                    result.BankingEventsProcessed++;
                    result.RecordsChanged += 1;
                }
                catch (Exception ex)
                {
                    switch (a.AwardType)
                    {
                        case "PSU":
                        case "PSS":
                        case "CPSU":
                        case "PIU":
                            Log.Error(ex, "Unable to execute procedure to process performance award banking event for award number - {AwardNumber}", a.AwardNumber);
                            result.Errors.Add($"Unable to process awards for award number - {a.AwardNumber}");
                            break;
                        case "PNQ":
                            Log.Error(ex, "Unable to execute procedure to process performance option banking event for grant number = {AwardNumber}", a.AwardNumber);
                            result.Errors.Add($"Unable to process awards for grant number - {a.AwardNumber}");
                            break;
                    }
                }
            });

            return result;
        }

        /// <summary>
        /// Process Performance Award Banking Event
        /// </summary>
        /// <param name="award"></param>
        /// <param name="performanceEventType"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        [Trace]
        private void ProcessPerformanceAwardBankingEvent(InterimPerformanceAward award, PerformanceEventType performanceEventType, decimal? performanceFactor, int companyId, int userId, DateTime? cancellationDate=null)
        {
            var isPSUBAward = false;
            var isPSUHAward = false;

            if (award.AwardType == PSUAward)
            {
                bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
                var perfscheduleID = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == award.Id).Select(x => x.PERFSCHEDULEID).FirstOrDefault();
                var isAutoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == perfscheduleID).Max(y => y.AUTOGENERATED);
                var isHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == perfscheduleID).Max(y => y.HYBRIDMODEL);
                isPSUBAward = isPerformanceHybridEnabled && isAutoGenerated == "N";
                if (isPerformanceHybridEnabled && isHybridModel == "Y")
                    isPSUHAward = true;
            }           

            var p1 = new OracleParameter("in_companyid", companyId);
            var p2 = new OracleParameter("in_awardid", award.Id);
            var p3 = new OracleParameter("in_segmentmetricid", award.SegmentMetricId);
            var p4 = new OracleParameter("in_performance_factor", performanceFactor);
            var p5 = new OracleParameter("in_share_adjustment", award.IncrementalShares - award.CancelledShares);
            var p6 = new OracleParameter("in_userid", userId);
            var p7 = new OracleParameter("in_vestdate", performanceEventType == PerformanceEventType.PerformanceBanking && !isPSUBAward ? null : award.VestDate);
            var p8 = new OracleParameter("in_deu_adjustment", performanceEventType == PerformanceEventType.PerformanceBanking && !isPSUBAward ? null : award.DeuIncrementalShares - award.DeuCancelledShares);
            var p9 = new OracleParameter("in_event_shares", performanceEventType == PerformanceEventType.DEUVestedNotReleased ? 0 : award.EventTargetShares);
            var p10 = new OracleParameter("in_event_deus", award.EventDeuShares);
            var p11 = new OracleParameter("in_cancellation_date", cancellationDate);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11 };

            var sql = @"BEGIN 
                    PKG_EMS_RS_TAXABLE_EVENT.PROCESS_PERF_BANKING(
                           in_companyid => :in_companyid,
                           in_awardid => :in_awardid,
                           in_segmentmetricid => :in_segmentmetricid,
                           in_performance_factor => :in_performance_factor,
                           in_share_adjustment => :in_share_adjustment,
                           in_userid => :in_userid,
                           in_vestdate => :in_vestdate,
                           in_deu_adjustment => :in_deu_adjustment,
                           in_event_shares => :in_event_shares,
                           in_event_deus => :in_event_deus,
                           in_cancellation_date => :in_cancellation_date);
                END;";

            context.Database.ExecuteSqlCommand(sql, parameters);          

            if (isPSUHAward && performanceEventType == PerformanceEventType.PerformanceBanking)
            {
                var metric = context.EMS_PERF_SEGMENT_METRICS.Where(x => x.SEGMENTMETRICID == award.SegmentMetricId).FirstOrDefault();

                if (performanceFactor == null)
                    performanceFactor = 100;

                var perfCycleShares = metric?.PERCENTOFCYCLESHARES;
                var totalPerformanceFactor = (decimal)0;

                try
                {
                    if (metric != null)
                    {
                        metric.PERFFACTORCASHACCRUED = (decimal)((perfCycleShares * performanceFactor) / 100);
                        context.SaveChanges();

                        var uniqueCycleId = metric.UNIQUECYCLEID;

                        var metricDetails = (from rs in context.EMS_RS_AWARDS
                                                 join ps in context.EMS_PERF_SEGMENT_METRICS
                                                 on rs.PERFSCHEDULEID equals ps.PERFSCHEDULEID
                                                 where rs.RSAWARDID == award.Id && ps.UNIQUECYCLEID == uniqueCycleId
                                                 select ps).ToList();

                        foreach (var metricData in metricDetails)
                        {
                            if (metricData.PERFFACTORCASHACCRUED == null)
                            {
                                metricData.PERFFACTORCASHACCRUED = (decimal)metricData.PERCENTOFCYCLESHARES;
                            }
                            totalPerformanceFactor += (decimal)(metricData.PERFFACTORCASHACCRUED);
                        }
                        context.SaveChanges();
                    }
                    else                         
                        totalPerformanceFactor = 100;

                    var vestingScheduleIds = (from de in context.EMS_DIV_EQUIVALENTS
                                              join dp in context.EMS_DIV_EQUIV_PAYMENTS
                                              on de.DIVEQUIVPAYMENTID equals dp.DIVEQUIVPAYMENTID
                                              join rs in context.EMS_RS_AWARDS on de.RSAWARDID equals rs.RSAWARDID
                                              join seg in context.BS__EMS_VESTING_SCHED_SEGMENTS on de.VESTINGSCHEDULEID equals seg.VESTINGSCHEDULEID
                                              where de.ISINPREVIEW == "N" && de.RSAWARDID == award.Id && dp.DIVEQUIV == "A"
                                              select seg.VESTINGSCHEDULEID).Distinct();

                    foreach (var id in vestingScheduleIds)
                    {
                        var segment = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(x =>
                           x.BS__EMS_VESTING_SCHEDULE.VESTINGSCHEDULEID == id
                           && x.VESTDATE == award.VestDate).OrderByDescending(x => x.ASOFDATE).FirstOrDefault();
                        if(segment != null)
                        {
                            segment.PERFORMANCEFACTOR = totalPerformanceFactor;
                            segment.LASTMODDATETIME = DateTime.Now;
                            segment.LASTMODUSERID = userId;
                            context.SaveChanges();
                        }                       
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error while saving data to BS__EMS_VESTING_SCHED_SEGMENTS table.");
                }
            }
        }

        /// <summary>
        /// Process Performance options Banking Event
        /// </summary>
        /// <param name="award"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        [Trace]
        private void ProcessPerformanceOptionBankingEvent(InterimPerformanceAward award, decimal? performanceFactor, int companyId,
            int userId, DateTime? cancellationDate)
        {
            var p1 = new OracleParameter("in_companyid", companyId);
            var p2 = new OracleParameter("in_awardid", award.Id);
            var p3 = new OracleParameter("in_segmentmetricid", award.SegmentMetricId);
            var p4 = new OracleParameter("in_performance_factor", performanceFactor);
            var p5 = new OracleParameter("in_share_adjustment", award.IncrementalShares - award.CancelledShares);
            var p6 = new OracleParameter("in_userid", userId);
            var p7 = new OracleParameter("in_vestdate", null);
            var p8 = new OracleParameter("in_event_shares", award.EventTargetShares);
            var p9 = new OracleParameter("in_event_deus", award.DeuEventShares);
            var p10 = new OracleParameter("in_cancellation_date", cancellationDate);


            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10 };

            var sql = @"BEGIN 
                            PKG_EMS_PERF_OPTIONS.process_perf_banking(
                                   in_companyid => :in_companyid,
                                   in_awardid => :in_awardid,
                                   in_segmentmetricid => :in_segmentmetricid,
                                   in_performance_factor => :in_performance_factor,
                                   in_share_adjustment => :in_share_adjustment,
                                   in_userid => :in_userid,
                                   in_vestdate => :in_vestdate,
                                   in_event_shares => :in_event_shares,
                                   in_event_deus => :in_event_deus,
                                   in_cancellation_date => :in_cancellation_date);
                        END;";

            context.Database.ExecuteSqlCommand(sql, parameters);
        }

        /// <summary>
        /// Process Performance NQ Vest Option
        /// </summary>
        /// <param name="processAward"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private SavePerformanceEventsProcessingResult ProcessPerformanceNqVestingOption(
            ProcessInterimPerformanceAward processAward, int userId)
        {
            var result = new SavePerformanceEventsProcessingResult();

            processAward.Awards.ForEach(a =>
            {
                try
                {
                    ProcessPerformanceNqVestingEvent(a, userId);
                    // override if Other or Vesting Date selected
                    if (processAward.OverrideAcctEffectiveDateType != null)
                    {
                        OverrideAccountingEffectiveDate(processAward.OverrideAcctEffectiveDateType.ToInt(), processAward.OverrideAcctEffectiveDate, a, userId, result);
                    }

                    result.PerformanceNqVestingEventProcessed++;
                    result.RecordsChanged++;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to execute procedure to process performance NQ Vesting event for grant number - {AwardNumber}", a.AwardNumber);
                    result.Errors.Add($"Unable to process awards for grant Id - {a.AwardNumber}");
                }
            });
            if (processAward.OverrideAcctEffectiveDateType != null)
            {
                try
                {
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to override Accounting Effective Date for event");
                    result.Errors.Add("Unable to override Accounting Effective Date");
                }

            }
            return result;
        }

        [Trace]
        private void OverrideAccountingEffectiveDate(int overrideAcctEffectiveDateType, DateTime? overrideAccountingEffectiveDate, InterimPerformanceAward award, int userId, SavePerformanceEventsProcessingResult result)
        {
            var awardTrans = new AwardEnumTranslator();
            var overrideType = awardTrans.TranslatePerfOverrideAcctEffectiveDateType(overrideAcctEffectiveDateType);
            var awardType = awardTrans.TranslateAwardType(award.AwardType);

            DateTime? datePerformanceFactorApplied = overrideType == PerformanceOverrideAcctEffectiveDateType.VestingDate
                ? award.VestDate
                : overrideType == PerformanceOverrideAcctEffectiveDateType.Other
                    ? overrideAccountingEffectiveDate
                    : null;
            if (datePerformanceFactorApplied.HasValue)
            {
                if (awardType == AwardType.PNQ)
                {
                    var grantEntity = context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(a => a.GRANTID == award.Id).FirstOrDefault();

                    var segment = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(x =>
                        x.BS__EMS_VESTING_SCHEDULE.VESTINGSCHEDULEID == grantEntity.VESTINGSCHEDULEID
                        && x.VESTDATE == award.VestDate).OrderByDescending(x => x.ASOFDATE).FirstOrDefault();

                    segment.DATEPERFORMANCEFACTORAPPLIED = datePerformanceFactorApplied;
                }
                else
                {
                    var awardEntity = context.EMS_RS_AWARDS.AsExpandable().Where(a => a.RSAWARDID == award.Id).FirstOrDefault();

                    var segment = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(x =>
                        x.BS__EMS_VESTING_SCHEDULE.VESTINGSCHEDULEID == awardEntity.VESTINGSCHEDULEID
                        && x.VESTDATE == award.VestDate).OrderByDescending(x => x.ASOFDATE).FirstOrDefault();

                    segment.DATEPERFORMANCEFACTORAPPLIED = datePerformanceFactorApplied;
                }
            }
        }

        /// <summary>
        /// Process Performance NQ Vesting Event
        /// </summary>
        [Trace]
        private void ProcessPerformanceNqVestingEvent(InterimPerformanceAward award, int userId)
        {
            var p1 = new OracleParameter("ingrantid", award.Id);
            var p2 = new OracleParameter("inuserid", userId);
            var p3 = new OracleParameter("investdate", award.VestDate);
            var p4 = new OracleParameter("inperffactor", null);
            var p5 = new OracleParameter("outsuccesscode", OracleDbType.Decimal, ParameterDirection.Output);

            var parameters = new object[] { p1, p2, p3, p4, p5 };

            var sql = @"BEGIN 
                                pkg_ems_perf_options.process_perf_vesting(
                                        ingrantid => :ingrantid,
                                        inuserid => :inuserid,
                                        investdate => :investdate,
                                        inperffactor => :inperffactor,
                                        outsuccesscode => :outsuccesscode);
                        END;";

            context.Database.ExecuteSqlCommand(sql, parameters);
        }

        /// <summary>
        /// Process Performance Deferred Release Option
        /// </summary>
        /// <param name="processAward"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private SavePerformanceEventsProcessingResult ProcessPerformanceDeferredReleaseOption(
            ProcessInterimPerformanceAward processAward, int companyId, int userId)
        {
            var result = new SavePerformanceEventsProcessingResult();

            processAward.Awards.ForEach(a =>
            {
                try
                {
                    ProcessPerformanceDeferredReleaseEvent(a, companyId, userId);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to execute procedure to process performance Deferred Release event for award number - {AwardNumber}", a.AwardNumber);
                    result.Errors.Add($"Unable to process awards for grant number - {a.AwardNumber}");
                }

            });

            return result;
        }

        /// <summary>
        /// Process Performance Deferred Release Event
        /// </summary>
        /// <param name="award"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        [Trace]
        private void ProcessPerformanceDeferredReleaseEvent(InterimPerformanceAward award, int companyId, int userId)
        {
            var p1 = new OracleParameter("in_companyid", companyId);
            var p2 = new OracleParameter("in_deferralid", award.DeferralId);
            var p3 = new OracleParameter("in_userid", userId);

            var parameters = new object[] { p1, p2, p3 };

            var sql = @"BEGIN 
                                pkg_ems_rs_taxable_event.sp_ems_process_deferral(
                                        in_companyid => :in_companyid,
                                        in_deferralid => :in_deferralid,
                                        in_userid => :in_userid);
                        END;";

            context.Database.ExecuteSqlCommand(sql, parameters);
        }

        /// <summary>
        /// Process Performance DEU Vest Not Released Option
        /// </summary>
        /// <param name="processAward"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private SavePerformanceEventsProcessingResult ProcessPerformanceDeuVestNotReleasedOption(
            ProcessInterimPerformanceAward processAward, int companyId, int userId)
        {
            var result = new SavePerformanceEventsProcessingResult();

            foreach (var award in processAward.Awards)
            {
                try
                {
                    if (award.NumberOfEventShares.HasValue && award.NumberOfEventShares != 0)
                    {
                        ProcessPerformanceEvents(companyId, userId, award.Id, PerformanceEventType.DEUVestedNotReleased, award.VestDate, 0, 100, 0, award.DeuEventShares, 0, award.DivEquivalentsId);

                        result.EventsProcessed++;
                        result.RecordsChanged++;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to execute procedure to process performance DEU Vest Not Released event for award number - {AwardNumber}", award.AwardNumber);
                    result.Errors.Add($"Unable to process awards for grant number - {award.AwardNumber}");
                }
            }

            return result;
        }

        /// <summary>
        /// Process Performance events except Deferred Release and DEU Vest Not Released
        /// </summary>
        /// <param name="processAward"></param>
        /// <param name="performanceEventType"></param>
        /// <param name="performanceAwardType"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        private SavePerformanceEventsProcessingResult ProcessPerformanceEventsOptions(ProcessInterimPerformanceAward processAward, PerformanceEventType performanceEventType, PerformanceAwardType? performanceAwardType, decimal? performanceFactor, int companyId, int userId)
        {
            var result = new SavePerformanceEventsProcessingResult();

            processAward.Awards.ForEach(a =>
            {
                try
                {
                    var adj = a.IncrementalShares - a.CancelledShares;
                    var deuAdj = a.DeuIncrementalShares - a.DeuCancelledShares;

                    if (performanceAwardType == PerformanceAwardType.Multiplier)
                    {
                        ProcessPerformanceAwardBankingEvent(a, performanceEventType, performanceFactor, companyId, userId);
                        // will also repurchase cancelled shares and WHTC shares
                        ProcessPerformanceEvents(companyId, userId, a.Id, performanceEventType, a.VestDate, a.EventTargetShares, performanceFactor, adj, a.DeuScheduledToVested, deuAdj, a.DivEquivalentsId);
                        // override if Other or Vesting Date selected
                        if (processAward.OverrideAcctEffectiveDateType != null)
                        {
                            OverrideAccountingEffectiveDate(processAward.OverrideAcctEffectiveDateType.ToInt(), processAward.OverrideAcctEffectiveDate, a, userId, result);
                        }
                    }
                    else
                    {
                        var sharesVesting = a.EventTargetShares; //eventTargetShares takes into account cancelled shares
                        if (a.EventTargetShares.HasValue && a.EventTargetShares != 0)
                        {
                            var tempVestfactor = (a.EventTargetShares + a.IncrementalShares) / (a.EventTargetShares + a.CancelledShares);
                            if (tempVestfactor != null)
                            {
                                var vestFactor = Math.Round((double)tempVestfactor * 100, 2);
                                // will also repurchase WHTC shares, banking awards process repurchase of cancelled shares at performance banking event
                                ProcessPerformanceEvents(companyId, userId, a.Id, performanceEventType, a.VestDate, sharesVesting, (decimal)vestFactor, a.IncrementalShares, a.DeuScheduledToVested, deuAdj, a.DivEquivalentsId);
                                // override if Other or Vesting Date selected
                                if (processAward.OverrideAcctEffectiveDateType != null)
                                {
                                    OverrideAccountingEffectiveDate(processAward.OverrideAcctEffectiveDateType.ToInt(), processAward.OverrideAcctEffectiveDate, a, userId, result);
                                }

                                if (adj < 0 && a.AwardType != AwardType.PSS.ToString())
                                {
                                    ProcessPerformanceAndCreateRepurchaseForTaxes(a.Id, -1 * adj, a.VestDate, userId, null, null, null);
                                }
                            }
                        }
                    }

                    result.EventsProcessed++;
                    result.RecordsChanged++;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to execute procedure to process performance Deferred Release event for award number - {AwardNumber}", a.AwardNumber);
                    result.Errors.Add($"Unable to process awards for grant number - {a.AwardNumber}");
                }

            });
            if (processAward.OverrideAcctEffectiveDateType != null)
            {
                try
                {
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to override Accounting Effective Date for event.");
                    result.Errors.Add("Unable to override Accounting Effective Date");
                }

            }
            return result;
        }

        /// <summary>
        /// Process Events except for NQ vesting and Deferral Release
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="awardId"></param>
        /// <param name="performanceEventType"></param>
        /// <param name="vestDate"></param>
        /// <param name="sharesVesting"></param>
        /// <param name="performanceFactor"></param>
        /// <param name="sharesAdjustment"></param>
        /// <param name="deusVested"></param>
        /// <param name="deusAdjustment"></param>
        /// <param name="divEquivalentsId"></param>
        [Trace]
        private void ProcessPerformanceEvents(int companyId, int userId, int awardId, PerformanceEventType performanceEventType, DateTime? vestDate, decimal? sharesVesting,
                                              decimal? performanceFactor, decimal? sharesAdjustment, decimal? deusVested, decimal? deusAdjustment, int? divEquivalentsId)
        {
            var p1 = new OracleParameter("in_companyid", companyId);
            var p2 = new OracleParameter("in_awardid", awardId);
            var p3 = new OracleParameter("in_vest_date", vestDate);
            var p4 = new OracleParameter("in_shares_vesting", performanceEventType == PerformanceEventType.DEUVestedNotReleased ? 0 : sharesVesting);
            var p5 = new OracleParameter("in_performance_factor", performanceFactor);
            var p6 = new OracleParameter("in_share_adjustment", performanceEventType == PerformanceEventType.DEUVestedNotReleased ? 0 : sharesAdjustment);
            var p7 = new OracleParameter("in_userid", userId);
            var p8 = new OracleParameter("in_deus_vesting", deusVested);
            var p9 = new OracleParameter("in_deus_adjustment", deusAdjustment);
            var p10 = new OracleParameter("in_is_deu_vest_not_rel", performanceEventType == PerformanceEventType.DEUVestedNotReleased ? "Y" : "N");
            var p11 = new OracleParameter("in_div_equivalents_id", divEquivalentsId > 0 ? divEquivalentsId : null);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11 };

            var sql = @"BEGIN 
                                pkg_ems_rs_taxable_event.sp_ems_process_perf_vesting(
                                        in_companyid => :in_companyid,
                                        in_awardid => :in_awardid,
                                        in_vest_date => :in_vest_date,
                                        in_shares_vesting => :in_shares_vesting,
                                        in_performance_factor => :in_performance_factor,
                                        in_share_adjustment => :in_share_adjustment,
                                        in_userid => :in_userid,
                                        in_deus_vesting => :in_deus_vesting,
                                        in_deus_adjustment => :in_deus_adjustment,
                                        in_is_deu_vest_not_rel => :in_is_deu_vest_not_rel,
                                        in_div_equivalents_id => :in_div_equivalents_id);
                        END;";

            context.Database.ExecuteSqlCommand(sql, parameters);
        }


        /// <summary>
        /// create repurchase for taxes
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="sharesForTaxes"></param>
        /// <param name="transactionDate"></param>
        /// <param name="userId"></param>
        /// <param name="lastModRoleId"></param>
        /// <param name="lastModCompanyFirmId"></param>
        /// <param name="lastModEmpSalesRepId"></param>
        [Trace]
        private void ProcessPerformanceAndCreateRepurchaseForTaxes(int awardId, decimal? sharesForTaxes, DateTime? transactionDate, int userId, int? lastModRoleId, int? lastModCompanyFirmId, int? lastModEmpSalesRepId)
        {
            var p1 = new OracleParameter("inrsawardid", awardId);
            var p2 = new OracleParameter("insharesfortaxes", sharesForTaxes);
            var p3 = new OracleParameter("intransactiondate", transactionDate);
            var p4 = new OracleParameter("inuserid", userId);
            var p5 = new OracleParameter("inlastmodroleid", lastModRoleId);
            var p6 = new OracleParameter("inlastmodcompanyfirmid", lastModCompanyFirmId);
            var p7 = new OracleParameter("inlastmodempsalesrepid", lastModEmpSalesRepId);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7 };

            var sql = @"BEGIN 
                                sp_ems_rs_repurch_for_taxes(
                                          inrsawardid => :inrsawardid,
                                          insharesfortaxes => :insharesfortaxes,
                                          intransactiondate => :intransactiondate,
                                          inuserid => :inuserid,
                                          inlastmodroleid => :inlastmodroleid,
                                          inlastmodcompanyfirmid => :inlastmodcompanyfirmid,
                                          inlastmodempsalesrepid => :inlastmodempsalesrepid);
                        END;";

            context.Database.ExecuteSqlCommand(sql, parameters);
        }


        /// <summary>
        /// get market price for a plan on a asof date
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="grantTypeCode"></param>
        /// <returns></returns>
        [Trace]
        private decimal GetMarketPriceForPerformanceEventPreProcess(DateTime? asOfDate, int planId, string grantTypeCode)
        {
            var p1 = new OracleParameter("grantDate", asOfDate);
            var p2 = new OracleParameter("planId", planId);

            var parameters = new object[] { p1, p2 };
            if (grantTypeCode == "CPSU")
            {
                var marketPrices = context.Database.SqlQuery<decimal>(
                "select pkg_ems_securities.f_get_market_price(:grantDate, :planId, 'CPSUGROSSCASHVALUE') from dual",
                parameters);

                if (!marketPrices.Any()) return -1;
                return marketPrices.FirstOrDefault();
            }
            else
            {
                var marketPrices = context.Database.SqlQuery<decimal>(
                    "select pkg_ems_securities.f_get_market_price(:grantDate, :planId, 'RTAXCOMP') from dual",
                    parameters);
                if (!marketPrices.Any()) return -1;
                return marketPrices.FirstOrDefault();
            }
        }

        /// <summary>
        /// get market price for a plan on a asof date
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="grantTypeCode"></param>
        /// <returns></returns>
        [Trace]
        private DateTime? GetMarketPriceDateForPerfEventPreProcess(DateTime? asOfDate, int planId, string grantTypeCode)
        {
            var p1 = new OracleParameter("grantDate", asOfDate);
            var p2 = new OracleParameter("planId", planId);

            var parameters = new object[] { p1, p2 };
            if (grantTypeCode == "CPSU")
            {
                var marketPriceDate = context.Database.SqlQuery<DateTime?>(
                "select pkg_ems_securities.F_GET_MARKET_PRICE_DATE(:grantDate, :planId, 'CPSUGROSSCASHVALUE') from dual",
                parameters);

                return marketPriceDate.FirstOrDefault();
            }
            else
            {
                var marketPriceDate = context.Database.SqlQuery<DateTime?>(
                    "select pkg_ems_securities.F_GET_MARKET_PRICE_DATE(:grantDate, :planId, 'RTAXCOMP') from dual",
                    parameters);

                return marketPriceDate.FirstOrDefault();
            }
        }


        /// <summary>
        /// verify if all anking are processed
        /// </summary>
        /// <param name="rsAwardId"></param>
        /// <returns></returns>
        [Trace]
        private string VerifyAllBankingProcessed(int rsAwardId, DateTime? vestDate = null)
        {
            var p1 = new OracleParameter("rsAwardId", rsAwardId);
            var p2 = new OracleParameter("vestDate", vestDate);
            var parameters = new object[] { p1, p2 };

            var resultChar = context.Database.SqlQuery<string>(
                "select PKG_EMS_RS_AWARD.VerifyAllBankingProcessed(:rsAwardId, :vestDate) from dual",
                parameters).FirstOrDefault();

            return resultChar;
        }




        #endregion Process

        #endregion Process Performance Awards

        #region PIU Processing

        /// <summary>
        /// Get Piu Event Types
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<int, string> GetPiuEventTypes()
        {
            var data = Enum.GetValues(typeof(PiuEventType))
                .Cast<PiuEventType>()
                .ToDictionary(k => (int)k, v => (v as Enum).GetDescription());

            return data;
        }

        /// <summary>
        /// get piu award options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ProcessPerformanceAwardOptions GetPiuAwardOptions(int companyId)
        {

            bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            //get options for user accounts
            var options = new ProcessPerformanceAwardOptions
            {
                EventTypes = GetPiuEventTypes(),
                OverrideAcctEffectiveDateTypes = GetPerformanceOverrideAcctEffectiveDateTypes(),
                PerformanceModel = GetPerformanceModelOptions(isPerformanceHybridEnabled)
            };

            //return options
            return options;
        }

        /// <summary>
        /// get piu restricted awards
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="processEventsFilters"></param>
        /// <returns></returns>
        [Trace]
        public ProcessInterimAward GetPiuAwards(int userId, int companyId, int pageSize, int page, ProcessEventsFilters processEventsFilters)
        {
            var awards = GetRestrictedAwards(userId, companyId, pageSize, page, processEventsFilters, true);
            return awards;
        }

        /// <summary>
        /// Get awards for PIU Performance distribution
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="perfAwardFilters"></param>
        /// <returns></returns>
        [Trace]
        public ProcessInterimPerformanceAward GetPerformanceBasedPiuAwards(int companyId, int userId, ProcessPiuAwardFilters perfAwardFilters)
        {
            //TODO: Not complete. Just the piu banking will work
            var filters = perfAwardFilters.ToProcessPerfAwardFilters();
            var awards = GetPerformanceAwards(companyId, userId, filters);
            return awards;
        }

        /// <summary>
        /// process piu distribution for selected records
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="processAward"></param>
        /// <returns></returns>
        [Trace]
        public ISaveAwardsProcessingResult ProcessPIUAwards(int companyId, int userId, ProcessInterimSelectedAward processAward)
        {
            processAward.EventsFilters.TaxEventTypeCode = "PIU";
            return ProcessRestrictedAwards(companyId, userId, processAward, true);
        }

        #endregion PIU Processing

        #region piu repurchase

        /// <summary>
        /// get piu repurchase
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="processEventsFilters"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public ProcessInterimAward GetPiuAwardsForRepurchase(int companyId, ProcessEventsFilters processEventsFilters)
        {
            var processAward = new ProcessInterimAward();
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(a => a.COMPANYID == companyId);
            predicate = predicate.And(a => a.RESTRICTEDSTOCKTYPECODE.ToLower().Equals("piu"));
            predicate = predicate.And(a => a.STATUS.Equals("A") || a.STATUS.Equals("C"));
            if (!string.IsNullOrEmpty(processEventsFilters.GrantNumber))
                predicate = predicate.And(a =>
                    a.AWARDNUMBER.ToLower().Contains(processEventsFilters.GrantNumber.ToLower()));

            var awards = QueryPiuAwardsForRepurchase(processEventsFilters, predicate);
            processAward.Awards = awards;
            return processAward;
        }

        /// <summary>
        /// get the count for piu repurchase
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="processEventsFilters"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        [Trace]
        public int CountAllPiuAwardsForRepurchase(int companyId, ProcessEventsFilters processEventsFilters, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(a => a.COMPANYID == companyId);
            predicate = predicate.And(a => a.RESTRICTEDSTOCKTYPECODE.ToLower().Equals("piu"));
            if (!string.IsNullOrEmpty(processEventsFilters.GrantNumber))
                predicate = predicate.And(a =>
                    a.AWARDNUMBER.ToLower().Contains(processEventsFilters.GrantNumber.ToLower()));

            if (filters != null)
            {
                var filterPredicate = BuildPiuRepurchasePredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var awards = context.EMS_RS_AWARDS.AsExpandable().Where(predicate).Select(a => new
            {
                a.RSAWARDID,
                a.VESTINGSCHEDULEID,
                a.STOCKOPTIONPLANID,
                a.COMPANYID,
                a.PIUREQ100PCTVESTING,
                a.RESTRICTEDSTOCKTYPECODE,
                a.AWARDNUMBER,
                a.STATUS,
                a.EQUITYHOLDERID
            });

            var vsSchedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                             group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                into grp
                             select new
                             {
                                 grp.Key.VESTINGSCHEDULEID,
                                 grp.Key.COMPANYID,
                                 ASOFDATE = grp.Max(a => a.ASOFDATE)
                             };

            var vsSegmentPredicate = PredicateBuilder.True<BS__EMS_VESTING_SCHED_SEGMENT>();
            if (processEventsFilters.VestDateStart.HasValue)
                vsSegmentPredicate = vsSegmentPredicate.And(a => a.VESTDATE >= processEventsFilters.VestDateStart);
            if (processEventsFilters.VestDateEnd.HasValue)
                vsSegmentPredicate = vsSegmentPredicate.And(a => a.VESTDATE <= processEventsFilters.VestDateEnd);

            var vsSegments = from schedule in (from schedule in vsSchedule
                                               join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS.AsExpandable().Where(vsSegmentPredicate) on new { A = schedule.VESTINGSCHEDULEID, B = (DateTime?)schedule.ASOFDATE } equals new { A = segment.VESTINGSCHEDULEID, B = segment.ASOFDATE }
                                               join award in awards on segment.VESTINGSCHEDULEID equals award.VESTINGSCHEDULEID
                                               join cancel in context.EMS_RS_AWARD_CANCELLATIONS on new { award.RSAWARDID, segment.VESTDATE } equals new { cancel.RSAWARDID, cancel.VESTDATE } into cancelJoin
                                               from c in cancelJoin.DefaultIfEmpty()
                                               select new
                                               {
                                                   award.RSAWARDID,
                                                   VESTINGSCHEDULEID = (decimal?)schedule.VESTINGSCHEDULEID,
                                                   COMPANYID = (decimal?)schedule.COMPANYID,
                                                   segment.VESTDATE,
                                                   segment.SHARESVESTED,
                                                   schedule.ASOFDATE,
                                                   CancelledShares = c != null ? c.SHARESCANCELLED : 0,
                                               })
                             group schedule by new
                             {
                                 schedule.RSAWARDID,
                                 schedule.VESTINGSCHEDULEID,
                                 schedule.VESTDATE,
                                 schedule.ASOFDATE,
                                 schedule.SHARESVESTED,
                             }
                into grp
                             select new
                             {
                                 grp.Key.RSAWARDID,
                                 grp.Key.VESTINGSCHEDULEID,
                                 grp.Key.VESTDATE,
                                 grp.Key.ASOFDATE,
                                 grp.Key.SHARESVESTED,
                                 ModifiedSharesVested = grp.Key.SHARESVESTED - grp.Sum(a => a.CancelledShares)
                             };


            var segmentForAwardFilters = from segment in (from schedule in vsSchedule
                                                          join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on new
                                                          { A = schedule.VESTINGSCHEDULEID, B = (DateTime?)schedule.ASOFDATE } equals new
                                                          { A = segment.VESTINGSCHEDULEID, B = segment.ASOFDATE }
                                                          select new
                                                          {
                                                              schedule.VESTINGSCHEDULEID,
                                                              schedule.COMPANYID,
                                                              segment.VESTDATE
                                                          })
                                         group segment by new { segment.VESTINGSCHEDULEID, segment.COMPANYID }
                into grp
                                         select new
                                         {
                                             VESTINGSCHEDULEID = (decimal?)grp.Key.VESTINGSCHEDULEID,
                                             COMPANYID = (decimal?)grp.Key.COMPANYID,
                                             MaxVestDate = grp.Max(a => a.VESTDATE)
                                         };


            var count = (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                         join segment in vsSegments on new { A = award.RSAWARDID, B = award.VESTINGSCHEDULEID } equals new { A = segment.RSAWARDID, B = segment.VESTINGSCHEDULEID }
                         join repurchase in context.EMS_STOCK_REPURCHASES on new { A = award.RSAWARDID, B = segment.VESTDATE } equals new { A = repurchase.RSAWARDID, B = repurchase.VESTDATE } into repurchaseJoin
                         from r in repurchaseJoin.DefaultIfEmpty()
                         join taxEvent in context.EMS_RS_TAXABLE_EVENTS on new { A = (decimal?)award.RSAWARDID, B = segment.VESTDATE } equals new { A = taxEvent.RSAWARDID, B = taxEvent.EVENTSCHEDULEDDATE } into taxEventJoin
                         from t in taxEventJoin.DefaultIfEmpty()
                         where r == null && t == null && award.STATUS.Equals("A")
                         select new
                         {
                             Id = (int)award.RSAWARDID,
                             AwardNumber = award.AWARDNUMBER,
                             EventDate = segment.VESTDATE
                         }).Count();

            return count;
        }

        /// <summary>
        /// common query to select piu repurchase
        /// </summary>
        /// <param name="processEventsFilters"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="predicate"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        private List<InterimAward> QueryPiuAwardsForRepurchase(ProcessEventsFilters processEventsFilters, Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            var awards = new List<InterimAward>();

            var awardsEntity = context.EMS_RS_AWARDS.AsExpandable().Where(predicate).Select(a => new
            {
                a.RSAWARDID,
                a.VESTINGSCHEDULEID,
                a.STOCKOPTIONPLANID,
                a.COMPANYID,
                a.PIUREQ100PCTVESTING,
                a.RESTRICTEDSTOCKTYPECODE,
                a.AWARDNUMBER,
                a.STATUS,
                a.EQUITYHOLDERID,
                a.AWARDDATE,
                a.SHARESORUNITSISSUED
            });

            var equityhoderData = from ed in (from ed in context.EMS_EQUITYHOLDER_DATA
                                              group ed by new { ed.EQUITYHOLDERID }
                    into grp
                                              select new
                                              {
                                                  grp.Key.EQUITYHOLDERID,
                                                  AsOfDate = grp.Max(a => a.ASOFDATE)
                                              })
                                  join ed1 in context.EMS_EQUITYHOLDER_DATA on new { A = ed.EQUITYHOLDERID, B = ed.AsOfDate } equals new { A = ed1.EQUITYHOLDERID, B = ed1.ASOFDATE }
                                  select new { ed1.EQUITYHOLDERID, ed1.RELATIONSHIPTOCOMPANYCODE, ed1.STATUSCODE, ed.AsOfDate, ed1.HOMECOUNTRYLOOKUPID };

            var cancellations = from cancel in context.EMS_RS_AWARD_CANCELLATIONS
                                join award in awardsEntity on cancel.RSAWARDID equals award.RSAWARDID
                                group cancel by new { cancel.RSAWARDID, cancel.VESTDATE }
                into grp
                                select new
                                {
                                    grp.Key.RSAWARDID,
                                    grp.Key.VESTDATE,
                                    CancelledShares = grp.Max(a => a.SHARESCANCELLED)
                                };

            var vsSchedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                             group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                into grp
                             select new
                             {
                                 grp.Key.VESTINGSCHEDULEID,
                                 grp.Key.COMPANYID,
                                 ASOFDATE = grp.Max(a => a.ASOFDATE)
                             };

            var vsSegmentPredicate = PredicateBuilder.True<BS__EMS_VESTING_SCHED_SEGMENT>();
            if (processEventsFilters.VestDateStart.HasValue)
                vsSegmentPredicate = vsSegmentPredicate.And(a => a.VESTDATE >= processEventsFilters.VestDateStart);
            if (processEventsFilters.VestDateEnd.HasValue)
                vsSegmentPredicate = vsSegmentPredicate.And(a => a.VESTDATE <= processEventsFilters.VestDateEnd);

            var vsSegments = from schedule in (from schedule in vsSchedule
                                               join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS.AsExpandable().Where(vsSegmentPredicate) on new { A = schedule.VESTINGSCHEDULEID, B = (DateTime?)schedule.ASOFDATE } equals new { A = segment.VESTINGSCHEDULEID, B = segment.ASOFDATE }
                                               join award in awardsEntity on segment.VESTINGSCHEDULEID equals award.VESTINGSCHEDULEID
                                               join cancel in context.EMS_RS_AWARD_CANCELLATIONS on new { award.RSAWARDID, segment.VESTDATE } equals new { cancel.RSAWARDID, cancel.VESTDATE } into cancelJoin
                                               from c in cancelJoin.DefaultIfEmpty()
                                               select new
                                               {
                                                   award.RSAWARDID,
                                                   VESTINGSCHEDULEID = (decimal?)schedule.VESTINGSCHEDULEID,
                                                   COMPANYID = (decimal?)schedule.COMPANYID,
                                                   segment.VESTDATE,
                                                   segment.SHARESVESTED,
                                                   segment.INCREMENTALSHARES,
                                                   schedule.ASOFDATE,
                                                   CancelledShares = c != null ? c.SHARESCANCELLED : 0,
                                               })
                             group schedule by new
                             {
                                 schedule.RSAWARDID,
                                 schedule.VESTINGSCHEDULEID,
                                 schedule.VESTDATE,
                                 schedule.ASOFDATE,
                                 schedule.SHARESVESTED,
                             }
                into grp
                             select new
                             {
                                 grp.Key.RSAWARDID,
                                 grp.Key.VESTINGSCHEDULEID,
                                 grp.Key.VESTDATE,
                                 grp.Key.ASOFDATE,
                                 grp.Key.SHARESVESTED,
                                 ModifiedSharesVested = grp.Key.SHARESVESTED + grp.Sum(a => a.INCREMENTALSHARES) - grp.Sum(a => a.CancelledShares)
                             };

            var segmentForAwardFilters = from segment in (from schedule in vsSchedule
                                                          join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on new
                                                          { A = schedule.VESTINGSCHEDULEID, B = (DateTime?)schedule.ASOFDATE } equals new
                                                          { A = segment.VESTINGSCHEDULEID, B = segment.ASOFDATE }
                                                          select new
                                                          {
                                                              schedule.VESTINGSCHEDULEID,
                                                              schedule.COMPANYID,
                                                              segment.VESTDATE
                                                          })
                                         group segment by new { segment.VESTINGSCHEDULEID, segment.COMPANYID }
                into grp
                                         select new
                                         {
                                             VESTINGSCHEDULEID = (decimal?)grp.Key.VESTINGSCHEDULEID,
                                             COMPANYID = (decimal?)grp.Key.COMPANYID,
                                             MaxVestDate = grp.Max(a => a.VESTDATE)
                                         };

            var entities = (from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                            join plan in context.BS__EMS_STOCK_OPTION_PLANS on award.STOCKOPTIONPLANID equals plan.STOCKOPTIONPLANID
                            join segment in vsSegments on new { A = award.RSAWARDID, B = award.VESTINGSCHEDULEID } equals new
                            { A = segment.RSAWARDID, B = segment.VESTINGSCHEDULEID }
                            join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals equityholder
                                .EQUITYHOLDERID
                            join ed in equityhoderData on equityholder.EQUITYHOLDERID equals ed.EQUITYHOLDERID
                            join repurchase in context.EMS_STOCK_REPURCHASES on new { A = award.RSAWARDID, B = segment.VESTDATE }
                                equals new { A = repurchase.RSAWARDID, B = repurchase.VESTDATE } into repurchaseJoin
                            from r in repurchaseJoin.DefaultIfEmpty()
                            join taxEvent in context.EMS_RS_TAXABLE_EVENTS on new
                            { A = (decimal?)award.RSAWARDID, B = segment.VESTDATE } equals new
                            { A = taxEvent.RSAWARDID, B = taxEvent.EVENTSCHEDULEDDATE } into taxEventJoin
                            from t in taxEventJoin.DefaultIfEmpty()
                            where r == null && t == null && segment.ModifiedSharesVested > 0
                            select new
                            {
                                Id = (int)award.RSAWARDID,
                                AwardNumber = award.AWARDNUMBER,
                                EquityholderId = (int)award.EQUITYHOLDERID,
                                EquityholderCode = equityholder.EQUITYHOLDERCODE,
                                Name = award.EQUITYHOLDERID.HasValue
                                    ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H",
                                        award.COMPANYID,
                                        null)
                                    : null,
                                AwardType = award.RESTRICTEDSTOCKTYPECODE,
                                RestrictedStockTypeCode = award.RESTRICTEDSTOCKTYPECODE,
                                AwardDate = award.AWARDDATE,
                                SharesGranted = award.SHARESORUNITSISSUED *
                                                OracleFunctions.F_EMS_GET_SPLIT_FACTOR(plan.SECURITYID, award.AWARDDATE,
                                                    (DateTime)segment.VESTDATE),
                                EventDate = segment.VESTDATE,
                                NumberOfEventShares = segment.ModifiedSharesVested,
                                Relationship = ed.RELATIONSHIPTOCOMPANYCODE,
                                EquityholderStatus = ed.STATUSCODE,
                                EventType = "Repurchase",
                                StockOptionPlanName = plan.STOCKOPTIONPLANNAME,
                                AsOfDate = segment.ASOFDATE,
                                MarketPrice = award.PIUDISTRIBUTIONMETHOD.Equals("S")
                                    ? OracleFunctions.F_WRAP_GET_MARKET_PRICE((DateTime)processEventsFilters.RepurchaseDate,
                                        award.STOCKOPTIONPLANID, "PTAXCOMP", 0)
                                    : award.PIUDISTRIBUTIONMETHOD.Equals("C") && award.PIUVESTINGTYPE.Equals("T")
                                        ? OracleFunctions.F_WRAP_GET_MARKET_PRICE((DateTime)processEventsFilters.RepurchaseDate,
                                            award.STOCKOPTIONPLANID, "PGROSSCASHVALUE", 0)
                                        : OracleFunctions.F_WRAP_GET_MARKET_PRICE((DateTime)processEventsFilters.RepurchaseDate,
                                            award.STOCKOPTIONPLANID, "PPGROSSCASHVALUE", 0)
                            });


            //var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            var materializedEntities = entities.ToList();

            materializedEntities.ForEach(entity =>
            {
                var interimAward = new InterimAward
                {
                    Id = entity.Id,
                    AwardNumber = entity.AwardNumber,
                    EquityholderId = entity.EquityholderId,
                    EquityholderCode = entity.EquityholderCode,
                    Name = entity.Name,
                    EventType = entity.EventType,
                    EventDate = entity.EventDate,
                    AsOfDate = entity.AsOfDate,
                    AwardType = entity.AwardType,
                    RestrictedStockTypeCode = entity.RestrictedStockTypeCode,
                    AwardDate = entity.AwardDate,
                    SharesGranted = entity.SharesGranted,
                    NumberOfEventShares = entity.NumberOfEventShares,
                    StockOptionPlanName = entity.StockOptionPlanName,
                    Relationship = string.IsNullOrEmpty(entity.Relationship) || entity.Relationship.ToUpper().Equals("E") ? "Employee" : entity.Relationship.ToUpper().Equals("N") ? "Non Employee" : entity.Relationship.ToUpper(),
                    EquityholderStatus = string.IsNullOrEmpty(entity.EquityholderStatus) || entity.EquityholderStatus.ToUpper().Equals("A") ? "Active" : entity.EquityholderStatus.ToUpper().Equals("T") ? "Terminated" : entity.EquityholderStatus.ToUpper(),
                    MarketPrice = entity.MarketPrice
                };
                awards.Add(interimAward);
            });

            return awards;
        }

        [Trace]
        public ISaveResult ProcessPiuRepurchase(int companyId, int userId, ProcessInterimAward processAward)
        {
            var result = new SaveResult();

            processAward.Awards.ForEach(award =>
            {
                var entity = new EMS_STOCK_REPURCHASE();
                var key = context.Database.SqlQuery<int>("select seq_ems_stock_repurchase.nextval from dual").First();
                entity.ID = key;
                entity.ASOFDATE = award.AsOfDate;
                entity.REPURCHASEDATE = processAward.RepurchaseDate;
                entity.RSAWARDID = award.Id;
                entity.SHARESREPURCHASED = award.NumberOfEventShares;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.VESTDATE = award.EventDate;
                entity.REPURCHASEPRICE = processAward.OverrideRepurchasePrice.HasValue
                    ? processAward.OverrideRepurchasePrice
                    : award.MarketPrice;

                context.EMS_STOCK_REPURCHASES.Add(entity);
            });

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while saving data to ems_stock_repurchase table.");
                result.Errors.Add("Error while saving PIU repurchase information.");
            }

            return result;

        }

        /// <summary>
        /// Delete Piu Repurchase Event
        /// </summary>
        /// <param name="repurchaseEventId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeletePiuRepurchaseEvent(int repurchaseEventId)
        {
            var result = new SaveResult();

            var entity = context.EMS_STOCK_REPURCHASES.FirstOrDefault(a => a.ID == repurchaseEventId);
            if (entity == null)
            {
                Log.Error("Cannot Find the record to delete for the PIU Repurchase event for repurchase Id {RepurchaseEventId}", repurchaseEventId);
                result.Errors.Add("Cannot find the selected record to delete the PIU Repurchase event.");
                return result;
            }

            context.EMS_STOCK_REPURCHASES.Remove(entity);

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while deleting the PIU Repurchase event for the repurchase Id {RepurchaseEventId}", repurchaseEventId);
                result.Errors.Add("Error while deleting the PIU Repurchase event.");
            }

            return result;
        }

        [Trace]
        private string ParsePiuRepurchaseSortColumn(string sortCol)
        {
            if (sortCol == "name") return "Name";
            if (sortCol == "equityHolderCode") return "EquityHolderCode";
            if (sortCol == "stockOptionPlanName") return "StockOptionPlanName";
            if (sortCol == "awardNumber") return "AwardNumber";
            if (sortCol == "awardType") return "AwardType";
            if (sortCol == "awardDate") return "AwardDate";
            if (sortCol == "sharesGranted") return "SharesGranted";
            if (sortCol == "eventType") return "EventType";
            if (sortCol == "eventDate") return "EventDate";
            if (sortCol == "relationship") return "Relationship";
            if (sortCol == "equityholderStatus") return "EquityholderStatus";
            return "Id";
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> BuildPiuRepurchasePredicate(Dictionary<string, List<string>> filters,
            int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();

            var awardTrans = new AwardEnumTranslator();
            var planTrans = new PlanEnumTranslator();
            var asOfDate = DateTime.Now.Date;

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.RSAWARDID));
            }

            if (filters.ContainsKey("name") && filters["name"].Count > 0)
            {
                var searchItem = filters["name"].FirstOrDefault()?.ToLower();

                // if there is a comma, we will assume <lastname>, <firstname> pattern for the search, if there is a space we will assume <firstname> <lastname>
                var commaSeparatedSearch = searchItem.Split(',');
                var spaceSeparatedSearch = searchItem.Split(' ');
                if (commaSeparatedSearch.Length == 2)
                {
                    var firstName = commaSeparatedSearch[1].Trim();
                    var lastName = commaSeparatedSearch[0].Trim();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName));
                }
                else if (spaceSeparatedSearch.Length == 2)
                {
                    var firstName = spaceSeparatedSearch[0].Trim();
                    var lastName = spaceSeparatedSearch[1].Trim();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName));
                }
                else
                {
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem));
                }
            }

            if (filters.ContainsKey("equityholderCode") && filters["equityholderCode"].Count > 0)
            {
                var searchItem = filters["equityholderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("stockOptionPlanName") && filters["stockOptionPlanName"].Count > 0)
            {
                var searchItem = filters["stockOptionPlanName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("awardNumber") && filters["awardNumber"].Count > 0)
            {
                var searchItem = filters["awardNumber"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.AWARDNUMBER.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItem = filters["awardType"].FirstOrDefault()?.ToLower();
                if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate = searchItem.Equals("piu")
                        ? predicate.And(x => x.RESTRICTEDSTOCKTYPECODE.ToLower().Contains(searchItem))
                        : predicate.And(x => 1 == 2);
                }
            }

            if (filters.ContainsKey("awardDate") && filters["awardDate"].Count == 2)
            {
                var startDate = filters["awardDate"][0].ToDateTime().Date;
                var endDate = filters["awardDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.AWARDDATE >= startDate && x.AWARDDATE <= endDate);
            }

            if (filters.ContainsKey("sharesGranted") && filters["sharesGranted"].Count > 0)
            {
                var searchItem = filters["sharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESORUNITSISSUED == searchItem);
            }

            if (filters.ContainsKey("eventType") && filters["eventType"].Count > 0)
            {
                var searchItem = filters["eventType"].FirstOrDefault()?.ToLower();
                if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate = searchItem.Equals("repurchase")
                        ? predicate.And(x => x.RESTRICTEDSTOCKTYPECODE.ToLower().Contains(searchItem))
                        : predicate.And(x => 1 == 2);
                }
            }

            if (filters.ContainsKey("eventDate") && filters["eventdate"].Count == 2)
            {
                var startDate = filters["vestDate"][0].ToDateTime().Date;
                var endDate = filters["vestDate"][1].ToDateTime().Date;

                var vsSchedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                                 group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                    into grp
                                 select new
                                 {
                                     grp.Key.VESTINGSCHEDULEID,
                                     grp.Key.COMPANYID,
                                     ASOFDATE = grp.Max(a => a.ASOFDATE)
                                 };

                var vsSegments = from schedule in vsSchedule
                                 join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on new { A = schedule.VESTINGSCHEDULEID, B = (DateTime?)schedule.ASOFDATE } equals new { A = segment.VESTINGSCHEDULEID, B = segment.ASOFDATE }
                                 select new
                                 {
                                     VESTINGSCHEDULEID = (decimal?)schedule.VESTINGSCHEDULEID,
                                     COMPANYID = (decimal?)schedule.COMPANYID,
                                     segment.VESTDATE,
                                     segment.SHARESVESTED
                                 };

                predicate = predicate.And(x => vsSegments.Any(a =>
                    a.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && a.COMPANYID == companyId && a.VESTDATE >= startDate &&
                    a.VESTDATE <= endDate));

            }

            if (filters.ContainsKey("numberOfEventShares") && filters["numberOfEventShares"].Count > 0)
            {
                var searchItem = filters["numberOfEventShares"].FirstOrDefault().ToDecimal();

                var vsSchedule = from vs in context.BS__EMS_VESTING_SCHEDULES
                                 group vs by new { vs.VESTINGSCHEDULEID, vs.COMPANYID }
                    into grp
                                 select new
                                 {
                                     grp.Key.VESTINGSCHEDULEID,
                                     grp.Key.COMPANYID,
                                     ASOFDATE = grp.Max(a => a.ASOFDATE)
                                 };

                var vsSegments = from schedule in vsSchedule
                                 join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on new { A = schedule.VESTINGSCHEDULEID, B = (DateTime?)schedule.ASOFDATE } equals new { A = segment.VESTINGSCHEDULEID, B = segment.ASOFDATE }
                                 select new
                                 {
                                     VESTINGSCHEDULEID = (decimal?)schedule.VESTINGSCHEDULEID,
                                     COMPANYID = (decimal?)schedule.COMPANYID,
                                     segment.VESTDATE,
                                     segment.SHARESVESTED
                                 };

                predicate = predicate.And(x => vsSegments.Any(a =>
                    a.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && a.COMPANYID == companyId &&
                    a.SHARESVESTED == searchItem));
            }


            if (filters.ContainsKey("relationship") && filters["relationship"].Count > 0)
            {
                var searchItem = filters["relationship"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("equityholderStatus") && filters["equityholderStatus"].Count > 0)
            {
                var searchItems = new List<string>();

                var innerPredicate = PredicateBuilder.False<EMS_RS_AWARD>();

                filters["equityholderStatus"].ForEach(item =>
                {
                    switch (item)
                    {
                        case "Terminated":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("T")));
                            break;
                        case "Active":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("A")));
                            break;
                        case "Transferred":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("R")));
                            break;
                        case "LeaveOfAbsence":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("L")));
                            break;
                        default:
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("A")));
                            break;
                    }
                });

                predicate = predicate.And(innerPredicate);
            }

            if (filters.ContainsKey("equityholderStatus") && filters["equityholderStatus"].Count > 0)
            {
                var searchItems = new List<string>();

                var innerPredicate = PredicateBuilder.False<EMS_RS_AWARD>();

                filters["equityholderStatus"].ForEach(item =>
                {
                    switch (item)
                    {
                        case "Terminated":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("T")));
                            break;
                        case "Active":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("A")));
                            break;
                        case "Transferred":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("R")));
                            break;
                        case "LeaveOfAbsence":
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("L")));
                            break;
                        default:
                            innerPredicate = innerPredicate.Or(x => x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Any(a =>
                                a.ASOFDATE == x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Max(b => b.ASOFDATE) &&
                                a.STATUSCODE.Equals("A")));
                            break;
                    }
                });

                predicate = predicate.And(innerPredicate);
            }

            return predicate;
        }

        #endregion piu repurchase

        #endregion Process Transaction Awards
    }
}