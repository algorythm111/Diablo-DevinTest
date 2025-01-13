using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.ESPP;
using EM.Entities.Equityholders;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using System.Linq.Expressions;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using System.Text;
using Datadog.Trace.Annotations;
using EM.Entities.Enums;
using System.Data.Entity;
using EM.BusinessLogic.Enums;
using System.Threading.Tasks;
using EM.Entities.Awards;

namespace EM.Entities.Repositories
{
    public class ESPPEquityholderPayrollDataRepository : SessionInfoRepository, IESPPEquityholderPayrollDataRepository

    {

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPEquityholderPayrollDataRepository>();
        private readonly IFeatureRepository _featureRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;

        public ESPPEquityholderPayrollDataRepository(IOracleContext dbContext, IFeatureRepository featureRepository, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository) : base(dbContext)
        {
            _featureRepository = featureRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        [Trace]
        public ISaveResult DeleteEsppEquityholderPayrollData(int payrollDataId)
        {
            var result = new SaveResult();
            var payrolldata = context.ESPP_EQUITYHOLDER_PAYROLL_DATA.FirstOrDefault(x => x.PAYROLLDATAID == payrollDataId);
            if (payrolldata == null)
            {
                result.Errors.Add("Could not find the Payroll Data to delete.");
                return result;
            }
            try
            {
                context.ESPP_EQUITYHOLDER_PAYROLL_DATA.Remove(payrolldata);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting ESPP Payroll Data for PayrollDataId {PayrollDataId}", payrollDataId);
                result.Errors.Add("There was an error deleting ESPP Payroll Data");
                return result;
            }
            return result;
        }

        [Trace]
        public List<ESPPEquityholderPayrollData> GetEsppEquityholderPayrollDataList(int companyId)
        {
            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            return QueryPayrollData(predicate);
        }

        [Trace]
        public ESPPEquityholderPayrollData GetEsppEquityholderPayrollData(int payrollDataId)
        {
            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            predicate = predicate.And(x => x.PAYROLLDATAID == payrollDataId);
            return QueryPayrollData(predicate).FirstOrDefault();
        }

        [Trace]
        public List<ESPPEquityholderPayrollDataShallow> GetEsppEquityholderPayrollData(int companyId, int equityHolderId)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var entities = context.Database.SqlQuery<ESPPEquityholderPayrollDataRaw>(
                @"begin pkg_espp_equityholderpayrldata.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var equityHolderPayrollData = new List<ESPPEquityholderPayrollDataShallow>();
            ESPPEquityholderPayrollDataShallow equityHolderPayrollDatum;
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                equityHolderPayrollDatum = new ESPPEquityholderPayrollDataShallow();
                equityHolderPayrollDatum.AnnualSalary = entity.ANNUALSALARY;
                equityHolderPayrollDatum.AsOfDate = entity.ASOFDATE;
                equityHolderPayrollDatum.EquityholderId = entity.EQUITYHOLDERID.ToInt();
                equityHolderPayrollDatum.Id = entity.PAYROLLDATAID.ToInt();
                equityHolderPayrollDatum.PayPeriodFrequency = translator.TranslatePayPeriodFrequency(entity.PAYPERIODFREQUENCY);
                equityHolderPayrollData.Add(equityHolderPayrollDatum);
            }
            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {PayrollDataCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, equityHolderPayrollData.Count);
            return equityHolderPayrollData;
        }

        [Trace]
        public ESPPEquityholderPayrollData GetEsppEquityholderPayrollDataByEquityHolderId(int companyId, int equityHolderId)
        {
            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);
            return QueryPayrollData(predicate).OrderByDescending(x => x.AsOfDate).FirstOrDefault();
        }

        [Trace]
        public ISaveResult SaveEsppEquityholderPayrollData(int userId, ESPPEquityholderPayrollData payrollData)
        {
            return PersistPayrollData(userId, payrollData, payrollData.PayrollDataId == 0);
        }

        [Trace]
        private ISaveResult PersistPayrollData(int userId, ESPPEquityholderPayrollData payrolldata, bool createnew)
        {
            var result = new SaveResult();
            var translator = new ESPPEnumTranslator();
            using (var trans = context.Database.BeginTransaction())
            {
                if (!createnew)
                {
                    Entities.ESPP.ESPP_EQUITYHOLDER_PAYROLL_DATA entity1 = context.ESPP_EQUITYHOLDER_PAYROLL_DATA.FirstOrDefault(x => x.PAYROLLDATAID == payrolldata.PayrollDataId);
                    if (entity1 == null)
                    {
                        result.Errors.Add("Unable to find the ESPP Payroll Data to udpate");
                        return result;
                    }
                    else
                    {
                        context.ESPP_EQUITYHOLDER_PAYROLL_DATA.Remove(entity1);
                    }

                }
                Entities.ESPP.ESPP_EQUITYHOLDER_PAYROLL_DATA entity = new ESPP_EQUITYHOLDER_PAYROLL_DATA();
                context.ESPP_EQUITYHOLDER_PAYROLL_DATA.Add(entity);
                if (createnew)
                {
                    var key = context.Database.SqlQuery<int>("select seq_espp_payroll_data.nextval from dual").FirstOrDefault();
                    entity.PAYROLLDATAID = key;
                }
                else
                {
                    entity.PAYROLLDATAID = payrolldata.PayrollDataId;
                }
                entity.PAYPERIODFREQUENCY = translator.TranslatePayPeriodFrequency(payrolldata.PayPeriodFrequency);
                entity.EQUITYHOLDERID = payrolldata.EquityholderId;
                entity.ASOFDATE = payrolldata.AsOfDate;
                entity.ANNUALSALARY = payrolldata.AnnualSalary;
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.ANNUALSALARYCURRENCY = payrolldata.AnnualSalaryCurrency;
                try
                {
                    result.RecordsChanged = context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds = new List<int> { entity.PAYROLLDATAID.ToInt() };
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while saving ESPP Salaries");
                    Log.Error(ex, "There was an  error while saving ESPP Salaries");
                    return result;
                }

                return result;
            }
        }

        [Trace]
        private List<ESPPEquityholderPayrollData> QueryPayrollData(Expression<Func<ESPP_EQUITYHOLDER_PAYROLL_DATA, bool>> predicate)
        {
            var payrollDatas = new List<ESPPEquityholderPayrollData>();
            var translator = new ESPPEnumTranslator();

            var entities = context.ESPP_EQUITYHOLDER_PAYROLL_DATA.AsExpandable().Where(predicate).Select(x => new
            {
                equityholderid = x.EQUITYHOLDERID,
                annualsalary = x.ANNUALSALARY,
                asofdate = x.ASOFDATE,
                payperiodfrequency = x.PAYPERIODFREQUENCY,
                firstname = x.EMS_EQUITYHOLDER.FIRSTNAME,
                lastname = x.EMS_EQUITYHOLDER.LASTNAME,
                ownername = x.EMS_EQUITYHOLDER.OWNERNAME,
                equityholdercode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                department = "",
                payrolldataid = x.PAYROLLDATAID,
                annualsalarycurrency = x.ANNUALSALARYCURRENCY
            });
            foreach (var entity in entities)
            {
                var pd = new ESPPEquityholderPayrollData();
                pd.EquityholderId = entity.equityholderid;
                pd.AsOfDate = entity.asofdate;
                pd.AnnualSalary = entity.annualsalary;
                pd.PayPeriodFrequency = translator.TranslatePayPeriodFrequency(entity.payperiodfrequency);
                pd.EquityHolder = new EquityHolder { FirstName = entity.firstname, LastName = entity.lastname, EquityHolderId = entity.equityholderid.ToInt(), OwnerName = entity.ownername };
                pd.Department = entity.department;
                pd.Name = entity.lastname + ", " + entity.firstname;
                pd.EquityholderCode = entity.equityholdercode;
                pd.PayrollDataId = entity.payrolldataid;
                pd.Id = entity.payrolldataid.ToInt();
                pd.HdnAsOfDate = pd.AsOfDate;
                pd.HdnEquityholderId = pd.EquityholderId;
                pd.AnnualSalaryCurrency = entity.annualsalarycurrency;
                payrollDatas.Add(pd);
            }

            return payrollDatas;
        }

        [Trace]
        private Expression<Func<ESPP_EQUITYHOLDER_PAYROLL_DATA, bool>> BuildFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            if (filters != null)
            {
                if (filters.ContainsKey("name"))
                {
                    var searchItem = filters["name"].FirstOrDefault();
                    predicate =
                        predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem));
                }

                if (filters.ContainsKey("equityholderCode"))
                {
                    var searchItem = filters["equityholderCode"].FirstOrDefault();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem.ToLower()));
                }
                if (filters.ContainsKey("asOfDate") && filters["asOfDate"].Count == 2)
                {
                    if (filters["asOfDate"][0] != "" && filters["asOfDate"][0] != null)
                    {
                        var startDate = filters["asOfDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.ASOFDATE >= startDate);
                    }
                    if (filters["asOfDate"][1] != "" && filters["asOfDate"][1] != null)
                    {
                        var endDate = filters["asOfDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.ASOFDATE <= endDate);
                    }
                }
                if (filters.ContainsKey("annualSalary"))
                {
                    var searchItem = filters["annualSalary"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.ANNUALSALARY == searchItem);

                }
                if (filters.ContainsKey("payPeriodFrequency") && filters["payPeriodFrequency"].Count > 0)
                {
                    var searchItems = filters["payPeriodFrequency"].ToList();
                    var translator = new ESPPEnumTranslator();
                    var codes = new List<string>();
                    foreach (var item in searchItems)
                    {
                        var code = translator.TranslatePayPeriodFrequency(item.GetValueFromDescription<ESPPEquityholderPayPeriod>());
                        codes.Add(code);
                    }
                    predicate = predicate.And(x => codes.Contains(x.PAYPERIODFREQUENCY));

                }

            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, bool>> BuildFilterPredicateForEQH(string searchTerm)
        {

            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();


            predicate =
                predicate.And(
                    x =>
                        x.EQUITYHOLDERCODE.ToLower().Contains(searchTerm.ToLower()) ||
                        x.FIRSTNAME.ToLower().Contains(searchTerm.ToLower()) ||
                        x.MIDDLENAME.ToLower().Contains(searchTerm.ToLower()) ||
                        x.LASTNAME.ToLower().Contains(searchTerm.ToLower()) ||
                        x.OWNERNAME.ToLower().Contains(searchTerm.ToLower()));

            return predicate;
        }

        [Trace]
        public int CountPayrollData(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.ESPP_EQUITYHOLDER_PAYROLL_DATA.AsExpandable().Where(predicate).Count();
            return count;

        }
        /// <summary>
        /// Get Equityholders with procedure
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public List<ESPPEquityholderPayrollData> GetPayrollDataWithPaging(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var payrollDatas = new List<ESPPEquityholderPayrollData>();
            var translator = new ESPPEnumTranslator();

            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }


            var entities = context.ESPP_EQUITYHOLDER_PAYROLL_DATA.AsExpandable().Where(predicate)
                .Select(x => new
                {
                    AnnualSalary = x.ANNUALSALARY,
                    AsOfDate = x.ASOFDATE,
                    PayPeriodFrequency = x.PAYPERIODFREQUENCY,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    EquityholderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    PayrollDataId = x.PAYROLLDATAID

                }).Sort(GetSort(sortColumn), sortDescending);

            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            foreach (var entity in materialized)
            {
                var pd = new ESPPEquityholderPayrollData();
                pd.Name = entity.LastName + ", " + entity.FirstName;
                pd.EquityholderCode = entity.EquityholderCode;
                pd.AsOfDate = entity.AsOfDate;
                pd.AnnualSalary = entity.AnnualSalary;
                pd.PayPeriodFrequency = translator.TranslatePayPeriodFrequency(entity.PayPeriodFrequency);
                pd.PayrollDataId = entity.PayrollDataId;
                pd.Id = entity.PayrollDataId.ToInt();
                payrollDatas.Add(pd);
            }

            return payrollDatas;
        }

        [Trace]
        private string GetSort(string sortCol)
        {
            if (sortCol == "name") return "LastName";
            if (sortCol == "equityholderCode") return "EquityholderCode";
            if (sortCol == "asOfDate") return "AsOfDate";
            if (sortCol == "annualSalary") return "AnnualSalary";
            if (sortCol == "payPeriodFrequency") return "PayPeriodFrequency";
            return "LastName";
        }


        [Trace]
        public List<EquityHolder> GetEquityholderList(int companyId, string searchTerm)
        {
            var eqhlist = new List<EquityHolder>();
            var predicate = PredicateBuilder.True<EM.Entities.Equityholders.EMS_EQUITYHOLDER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x != null && restrictionPredicate.Invoke(x));
            }

            if (searchTerm != "")
            {
                var filterPredicate = BuildFilterPredicateForEQH(searchTerm);
                predicate = predicate.And(filterPredicate);
            }
            var allowMultiCurrency = _featureRepository.IsMulticurrencyEnabled(companyId);
            var entities = context.EMS_EQUITYHOLDERS.AsExpandable().Where(predicate).Select(x => new
            {
                EQUITYHOLDERID = x.EQUITYHOLDERID,
                EQUITYHOLDERCODE = x.EQUITYHOLDERCODE,
                FIRSTNAME = x.FIRSTNAME,
                LASTNAME = x.LASTNAME,
                OWNERNAME = x.OWNERNAME,
                EQUITYHOLDERDATA = x.EMS_EQUITYHOLDER_DATA.OrderByDescending(y => y.EQUITYHOLDERID).FirstOrDefault(),
                ISOCURRENCY = allowMultiCurrency ? context.BS__LOOKUP_VALUES.Where(y => y.COMPANYID == companyId && y.LOOKUPCATEGORYID == (int)LookupCategory.Country && y.LOOKUPID == x.EMS_EQUITYHOLDER_DATA.OrderByDescending(t => t.EQUITYHOLDERID).FirstOrDefault().COMPENSATIONSOURCECOUNTRYCODE)
                                                       .Join(context.BS__LOOKUP_VALUES.Where(curr => curr.COMPANYID == companyId && curr.LOOKUPCATEGORYID == (int)LookupCategory.CountryCurrency),
                                                       y => new { y.COMPANYID, Value = y.VALUE },
                                                       curr => new { curr.COMPANYID, Value = curr.VALUE },
                                                       (y, curr) => curr.DESCRIPTION).FirstOrDefault() : null
            });

            foreach (var entity in entities)
            {
                var eqh = new EquityHolder();
                eqh.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                eqh.Id = eqh.EquityHolderId;
                eqh.EquityHolderCode = entity.EQUITYHOLDERCODE;
                eqh.FirstName = entity.FIRSTNAME.ConvertNullOrEmptyTo("");
                eqh.LastName = entity.LASTNAME.ConvertNullOrEmptyTo("");
                eqh.OwnerName = entity.OWNERNAME.ConvertNullOrEmptyTo("");
                eqh.CompensationSourceCurrency = !string.IsNullOrWhiteSpace(entity.ISOCURRENCY) ? entity.ISOCURRENCY.Split('|')[1] : string.Empty;
                eqhlist.Add(eqh);
            }
            var result = eqhlist.OrderBy(x => x.LastName);
            return result.ToList();
        }

        /// <summary>
        /// build filter predicate for SP
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="asOfDate"></param>
        /// <param name="companyId"></param>
        [Trace]
        private void BuildFilterPredicateForProc(Dictionary<string, List<string>> filters, int companyId, int userId)
        {
            var filterGraph = new ReportFilterGraph
            {
                Filters = new List<ReportFilter>()
            };
            if (filters != null)
            {
                foreach (var i in filters)
                {
                    var searchItem = i.Value.FirstOrDefault();
                    var searchitem1 = searchItem.ToDecimal();
                    switch (i.Key)
                    {
                        case "equityholderCode":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "EQUITYHOLDERCODE",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                            });
                            break;
                        case "name":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "NAME",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "department":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "DEPARTMENT",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "asOfDate":
                            {
                                ReportFilter r = new ReportFilter { FilterName = "ASOFDATE", FilterType = FilterType.DateRange };
                                if (filters["asOfDate"][0] != null && filters["asOfDate"][0] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["asOfDate"][0].ToDateTime().ToString("d") });
                                else
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = null });
                                if (filters["asOfDate"][1] != null && filters["asOfDate"][1] != "")
                                    r.ReportFilterItems.Add(new ReportFilterItem { Id = string.Empty, Value = filters["asOfDate"][1].ToDateTime().ToString("d") });
                                filterGraph.Filters.Add(r);
                            }
                            break;
                        case "annualSalary":
                            filterGraph.Filters.Add(new ReportFilter
                            {
                                FilterName = "ANNUALSALARY",
                                FilterType = FilterType.Text,
                                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }

                            });
                            break;
                        case "payFrequency":
                            if (filters["payFrequency"].Count > 0)
                            {
                                var searchItems = filters["payFrequency"].ToList();
                                List<string> acceptableItems = filters["payFrequency"].ToList();
                                acceptableItems.ForEach(si =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "PAYFREQUENCY",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = si } }
                                    });
                                });
                            }
                            break;
                    }
                }

            }

            filterGraph.Filters.Add(new ReportFilter
            {
                FilterName = "USERID",
                FilterType = FilterType.Text,
                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = userId.ToString() } }
            });

            var restrictionFilter = context.EMS_EQUITYHOLDER_FILTERS
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES)
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES)
               .FirstOrDefault(x =>
                   x.COMPANYID == companyId &&
                   x.ISDELETED.ToUpper().Equals("N") &&
                   x.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS.Any(y => y.USERID == userId)
                   );

            if (restrictionFilter != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Count > 0)
            {
                var staticFields = context.EMS_EQUITYHOLDER_FILTER_FIELDS
                    .Where(x => x.ISDELETED == "N")
                    .Select(x => new { ID = x.ID, FIELDTYPE = x.FIELDTYPE, FIELDSOURCEID = x.FIELDSOURCEID, FIELDNAME = x.FIELDNAME }).ToList();

                var staticFieldValues = restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES
                    .GroupBy(x => x.FIELDID)
                    .Select(g => new
                    {
                        Key = g.Key,
                        Value = g.Select(v => v.FIELDVALUEID).ToList(),
                        Field = staticFields.First(x => x.ID == g.Key)
                    });

                var countries = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId)
                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE, Description = a.DESCRIPTION }).ToList();

                foreach (var fieldValue in staticFieldValues)
                {
                    var field = staticFields.FirstOrDefault(x => x.ID == fieldValue.Key && x.FIELDSOURCEID == 6);
                    if (field is null)
                    {
                        var filterName = fieldValue.Field.FIELDNAME.ToUpper();
                        if (filterName == "BRANCH/LOCATION")
                        {
                            filterName = "BRANCH";
                        }
                        else if (filterName == "EXPERIENCE GROUP")
                        {
                            filterName = "EXPERIENCEGROUP";
                        }
                        else if (filterName == "TAX ENTITY CODE")
                        {
                            filterName = "TAXENTITYID";
                        }

                        switch (fieldValue.Field.FIELDTYPE)
                        {
                            case "LKU":
                                var categories = context.BS__LOOKUP_VALUES.Where(a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == fieldValue.Field.FIELDSOURCEID && fieldValue.Value.Any(z => z == a.LOOKUPID))
                                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE }).ToList();

                                categories.ForEach(category =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = category.Value } }
                                    });
                                });
                                break;
                            case "TCE":
                                var taxEntityCodes = context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(a => fieldValue.Value.Any(z => z == a.TAXENTITYID))
                                    .Select(a => new { Value = a.TAXENTITYID }).ToList();

                                taxEntityCodes.ForEach(taxEntityCode =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = taxEntityCode.Value.ToString() } }
                                    });
                                });
                                break;
                        }
                    }
                    else
                    {
                        var selectCountries = countries.Where(c => fieldValue.Value.Exists(v => v == c.Key)).Select(x => new { x.Description, x.Value }).ToList();
                        var countryCodes = selectCountries.Select(c => c.Value).ToList();

                        switch (field.FIELDNAME)
                        {
                            case "Home Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOMECOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Host Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOSTCOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Work":
                                var locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "W")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "WORK",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Residence":
                                locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "R")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "RESIDENCE",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                        }
                    }
                }
            }
            SaveReportParameters(filterGraph);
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
                    if (trucateTempTables) TruncateTemporaryTables();

                    if (filterGraph.Filters.Any())
                    {
                        // get report Parameters
                        var reportParameters = GetReportParameters(filterGraph);

                        //iterate through repot parameters list and insert int the filter tables (global temporary tables)
                        foreach (var reportParameter in reportParameters)
                        {
                            InsertXmlParams(reportParameter.ParamCode, reportParameter.ParamId,
                                reportParameter.ParamValue, reportParameter.ParamFromDate,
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
        /// <summary>
        /// insert data into the xml parameter table
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        [Trace]
        private void InsertXmlParams(string code, float? id, string value, DateTime? fromDate = null, DateTime? toDate = null)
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
                        reportParameters.AddRange(
                            filter.ReportFilterItems.Select(
                                filterReportFilterItem =>
                                        new ReportParameter(filter.FilterName, filterReportFilterItem.Value)));
                        break;
                    case FilterType.DateRange:

                        var fromDate = filter.ReportFilterItems.Count >= 1
                            ? filter.ReportFilterItems.ElementAt(0).Value.ToDateTime()
                            : new DateTime(1900, 1, 1);
                        var toDate = filter.ReportFilterItems.Count > 1
                            ? (DateTime?)filter.ReportFilterItems.ElementAt(1).Value.ToDateTime()
                            : null;

                        reportParameters.Add(new ReportParameter(filter.FilterName, null, null, fromDate, toDate));

                        break;
                    case FilterType.DropDown:
                    case FilterType.Checkbox:
                    case FilterType.CheckboxDropDown:
                    case FilterType.RadioList:
                    case FilterType.SearchAndAdd:
                        filter.ReportFilterItems.ForEach(
                            x =>
                                reportParameters.Add(x.Id.IsNumeric()
                                    ? new ReportParameter(filter.FilterName, x.Value,
                                        Convert.ToInt32(x.Id))
                                    : new ReportParameter(filter.FilterName, x.Id)));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return reportParameters;
        }

        /// <summary>
        /// truncate temporary tables
        /// </summary>
        [Trace]
        private void TruncateTemporaryTables()
        {
            context.Database.Truncate("EMS_REPORT_XML_Params");
        }

        [Trace]
        private string ParseEqhSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            switch (sortCol)
            {
                case "name": return "NAME";
                case "equityholderCode": return "EQUITYHOLDERCODE";
                case "asOfDate": return "ASOFDATE";
                case "annualSalary": return "ANNUALSALARY";
                case "payPeriodFrequency": return "PAYFREQUENCY";
                default: return "DISPLAYNAME";
            }
        }

        /// <summary>
        /// Get Equityholders with procedure
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="offeringPeriodId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="asOfDate"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public Tuple<int, List<ESPPEquityholderPayrollData>> GetPayrolldataWithSprocNew(int companyId, int userId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var count = 0;
            var payrolldata = new List<ESPPEquityholderPayrollData>();

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                BuildFilterPredicateForProc(filters, companyId, userId);
                count = GetPayrolldataCountUsingProc(companyId);

                var sort = ParseEqhSortColumn(sortColumn);
                payrolldata = GetPayrolldataUsingProc(companyId, page, pageSize, sort, sortDescending);
            }

            var tuple = Tuple.Create(count, payrolldata);
            return tuple;
        }


        [Trace]
        private int GetPayrolldataCountUsingProc(int companyId)
        {

            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("outcount", OracleDbType.Int32, ParameterDirection.Output);
            var parameters = new object[] { p1, p2 };


            var sql = @"BEGIN 
                                pkg_espp_offeringperiods.sp_espp_get_payrolldata_count(incompanyid => :incompanyid,
                                                 outcount => :outcount);
                            END;";

            var result = 0;

            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result = p2.Value.ToInt();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the total number of enrollments");
            }


            return result;

        }

        [Trace]
        private List<ESPPEquityholderPayrollData> GetPayrolldataUsingProc(int companyId, int page, int pageSize, string sort, bool sortDescending, int? equityholderId = null)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p3 = new OracleParameter("insortcol", sort);
            var p4 = new OracleParameter("insortdir", sortDescending ? "desc" : "asc");
            var p5 = new OracleParameter("inpage", page);
            var p6 = new OracleParameter("inpagesize", pageSize);
            var p7 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p3, p4, p5, p6, p7 };

            var sql = @"BEGIN 
                            pkg_espp_offeringperiods.sp_espp_get_payrolldata_list(incompanyid => :incompanyid,
                                             insortcol => :insortcol,
                                             insortdir => :insortdir,
                                             inpage => :inpage,
                                             inpagesize => :inpagesize,
                                             or_cur => :or_cur);
                        END;";

            var result = new List<ESPPEquityholderPayrollData>();

            try
            {
                result = context.Database.SqlQuery<ESPPEquityholderPayrollData>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
            }

            return result;
        }

        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }

        [Trace]
        public async Task<bool> ValidateFilter(Dictionary<string, int> ids, int userId, int companyId, EquityHolderFilterLevel level)
        {
            var id = 0;
            if (ids.ContainsKey("id"))
            {
                id = ids["id"];
            }

            var filterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            
            var predicate = PredicateBuilder.True<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            predicate = predicate.And(x => x.PAYROLLDATAID == id);            
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && filterPredicate.Invoke(x.EMS_EQUITYHOLDER));

            return await context.ESPP_EQUITYHOLDER_PAYROLL_DATA.AsExpandable().AnyAsync(predicate);
        }

    }
}
