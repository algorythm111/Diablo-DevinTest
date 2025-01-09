using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.ESPP;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;
using EM.Entities.Equityholders;
namespace EM.Entities.Repositories
{
    public class ESPPTransactionsMoneyAmountRepository : SessionInfoRepository, IESPPTransactionsMoneyAmountRepository
    {
        private const string PayrollLocationKey = "PAYROLL LOCATION";
        private const string PayrollSiteIdKey = "PAYROLL SITE ID";
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPTransactionsMoneyAmountRepository>();

        private static readonly object equityHolderPropIdsLock = new object();
        private static bool equityHolderPropIdsInit = false;
        private static decimal payrollLocationPropId;
        private static decimal payrollSiteIdPropId;

        private readonly IFeatureRepository _featureRepository;
        private readonly IOracleFunctions _oracleFunctions;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;

        public ESPPTransactionsMoneyAmountRepository(IOracleContext dbContext, IFeatureRepository featureRepository, IOracleFunctions oracleFunctions, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository) : base(dbContext)
        {
            _featureRepository = featureRepository ?? throw new ArgumentException(nameof(featureRepository));
            _oracleFunctions = oracleFunctions ?? throw new ArgumentException(nameof(oracleFunctions));
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository ?? throw new ArgumentException(nameof(fieldLevelRestrictionFilterRepository));
        }

        private (decimal PayrollLocationPropId, decimal PayrollSiteIdPropId) GetEquityHolderPropIds()
        {
            if (!equityHolderPropIdsInit)
            {
                lock (equityHolderPropIdsLock)
                {
                    if (!equityHolderPropIdsInit)
                    {
                        var dict = context.EMS_CONNECTOR_KEYS
                            .Where(x => x.EMS_CONNECTOR_KEYNAME.KEYNAME == PayrollLocationKey
                                     || x.EMS_CONNECTOR_KEYNAME.KEYNAME == PayrollSiteIdKey)
                            .ToDictionary(x => x.EMS_CONNECTOR_KEYNAME.KEYNAME, x => x.CONNECTORKEYID);

                        dict.TryGetValue(PayrollLocationKey, out payrollLocationPropId);
                        dict.TryGetValue(PayrollSiteIdKey, out payrollSiteIdPropId);
                        equityHolderPropIdsInit = true;
                        Log.Debug("EquityHolderPropIds initialized: {@EquityHolderPropIds}", dict);
                    }
                }
            }

            return (payrollLocationPropId, payrollSiteIdPropId);
        }

        [Trace]
        public int CountTransactions(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var translator = new ESPPEnumTranslator();
            var events = new List<ESPPTransactionsMoneyAmount>();

            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            var typeCodes = new List<String>()
            {
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.CarryForward),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployeeContribution),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployerContribution),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.Purchase),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.Refund),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.LimitRefund),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.FractionalRefund),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.InitialBalanceForward),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareFractionResidual),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareLimitResidual)
            };

            predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId
                                           && typeCodes.Contains(x.TRANSACTIONTYPECODE));

            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicateForEvents(filters);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate).Count();
            return count;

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
        public List<ESPPTransactionsMoneyAmount> GetTransactionsAmounts(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = true)
        {
            var translator = new ESPPEnumTranslator();
            var events = new List<ESPPTransactionsMoneyAmount>();
            Expression<Func<decimal, decimal, string>> F_WRAP_PAYROLL_SITE_ID = _oracleFunctions.F_WRAP_PAYROLL_SITE_ID;
            bool isMultiCurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            var (payrollLocationKeyId, payrollSiteIdKeyId) = GetEquityHolderPropIds();

            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var typeCodes = new List<String>()
            {
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.CarryForward),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployeeContribution),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployerContribution),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.Purchase),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.Refund),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.LimitRefund),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.FractionalRefund),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.InitialBalanceForward),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareFractionResidual),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareLimitResidual)
            };

            predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId
                                           && typeCodes.Contains(x.TRANSACTIONTYPECODE));

            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicateForEvents(filters);
                predicate = predicate.And(filterPredicate);
            }

            var entities = context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate).Select(x => new
            {
                EquityholderId = x.EQUITYHOLDERID,
                FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                EqhCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                PlanId = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.ESPPPLANID,
                PlanName = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.ESPPPLANNAME,
                OPId = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID,
                OPNumber = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                OPBeginDate = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE,
                OPEndDate = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGENDDATE,
                OPBeginFmv = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.FAIRMARKETVALUEATGRANTDATE,
                PPId = x.ESPP_PURCHASE_PERIOD.PURCHASEPERIODID,
                PPNum = x.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM,
                PPBeginDate = x.ESPP_PURCHASE_PERIOD.PERIODBEGINDATE,
                PPEndDate = x.ESPP_PURCHASE_PERIOD.PERIODENDDATE,
                PPBeginFMV = x.ESPP_PURCHASE_PERIOD.FAIRMARKETVALUEATGRANTDATE,
                EventDate = x.TRANSACTIONDATE,
                EventTypeCd = x.TRANSACTIONTYPECODE,
                EventAmount = x.TRANSACTIONAMOUNTUS,
                EventShares = x.TRANSACTIONSHARES,
                PurchDtFmv =
                    x.TRANSACTIONTYPECODE == "PURCHASE"
                        ? x.ESPP_PURCHASE.FMVONPURCHDATE
                        : null,
                PurchPrice =
                    x.TRANSACTIONTYPECODE == "PURCHASE"
                        ? x.PURCHASEPRICE
                        : null,
                PayrollSiteId = x.EMS_EQUITYHOLDER.EMS_CONNECTOR_EQHOLDER_PROPS.Where(p => p.CONNECTORKEYID == payrollSiteIdKeyId).Select(p => p.VALUE).FirstOrDefault(),
                PlanSecurityCurrency = isMultiCurrencyEnabled ? x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null

            }).Sort(GetSortforEvents(sortColumn), sortDescending);

            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            foreach (var entity in materialized)
            {
                var trans = new ESPPTransactionsMoneyAmount();
                trans.EquityHolderId = entity.EquityholderId;
                trans.EquityHolderName = !String.IsNullOrEmpty(entity.OwnerName) ? entity.OwnerName : entity.LastName + ", " + entity.FirstName;
                trans.EquityHolderCode = entity.EqhCode;
                trans.PlanId = entity.PlanId;
                trans.PlanName = entity.PlanName;
                trans.OfferingPeriodid = entity.OPId;
                trans.OfferingPeriodBeginDate = entity.OPBeginDate;
                trans.OfferingPeriodEndDate = entity.OPEndDate;
                trans.OfferingPeriodNumber = entity.OPNumber;
                trans.OfferingPeriodBeginFmv = entity.OPBeginFmv;
                trans.PurchasePeriodid = entity.PPId;
                trans.PurchasePeriodBeginDate = entity.PPBeginDate;
                trans.PurchasePeriodEndDate = entity.PPEndDate;
                trans.PurchasePeriodNumber = entity.PPNum;
                trans.PurchasePeriodBeginFmv = entity.PPBeginFMV;
                trans.EventDate = entity.EventDate;
                trans.EventTypeCode = entity.EventTypeCd;
                trans.EventTypeDesc = translator.TranslatESPPEmployeeTransactionType(entity.EventTypeCd);
                trans.Amount = entity.EventAmount;
                trans.Shares = entity.EventShares;
                trans.PurchaseDateFmv = entity.PurchDtFmv;
                trans.PurchasePrice = entity.PurchPrice;

                trans.PayrollSiteId = entity.PayrollSiteId;
                trans.PlanSecurityCurrency = entity.PlanSecurityCurrency;
                events.Add(trans);
            }

            return events;
        }

        [Trace]
        private String GetSortforEvents(String sortCol)
        {
            if (sortCol == "equityHolderName") return "LastName";
            if (sortCol == "equityHolderCode") return "EqhCode";
            if (sortCol == "planName") return "PlanName";
            if (sortCol == "offeringPeriodNumber") return "OPNumber";
            if (sortCol == "offeringPeriodBeginDate") return "OPBeginDate";
            if (sortCol == "offeringPeriodEndDate") return "OPEndDate";
            if (sortCol == "purchasePeriodNumber") return "PPNum";
            if (sortCol == "purchasePeriodBeginDate") return "PPBeginDate";
            if (sortCol == "purchasePeriodEndDate") return "PPEndDate";
            if (sortCol == "eventDate") return "EventDate";
            if (sortCol == "eventTypeDesc") return "EventTypeCd";
            if (sortCol == "amount") return "EventAmount";
            if (sortCol == "shares") return "EventShares";
            if (sortCol == "offeringPeriodBeginFmv") return "OPBeginFmv";
            if (sortCol == "purchasePeriodBeginFmv") return "PPBeginFMV";
            if (sortCol == "purchaseDateFmv") return "PurchDtFmv";
            if (sortCol == "purchasePrice") return "PurchPrice";
            if (sortCol == "payrollSiteId") return "PayrollSiteId";
            return "LastName";
        }

        [Trace]
        private Expression<Func<ESPP_EMPLOYEE_TRANSACTION, bool>> BuildFilterPredicateForEvents(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();

            if (filters != null)
            {
                if (filters.ContainsKey("equityHolderName"))
                {
                    var searchItem = filters["equityHolderName"].FirstOrDefault();
                    if (searchItem.Contains(","))
                    {
                        var lastname = searchItem.Split(',')[0].Trim();
                        var firstname = searchItem.Split(',')[1].Trim();
                        predicate =
                            predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstname.ToLower()) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastname.ToLower()));
                    }
                    else
                    {
                        predicate =
                            predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem.ToLower()) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem.ToLower()));
                    }
                }

                if (filters.ContainsKey("equityHolderCode"))
                {
                    var searchItem = filters["equityHolderCode"].FirstOrDefault();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem.ToLower()));
                }

                if (filters.ContainsKey("payrollSiteId"))
                {
                    var searchItem = filters["payrollSiteId"].FirstOrDefault();
                    var (payrollLocationKeyId, payrollSiteIdKeyId) = GetEquityHolderPropIds();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EMS_CONNECTOR_EQHOLDER_PROPS.Any(p => p.CONNECTORKEYID == payrollSiteIdKeyId && p.VALUE.Contains(searchItem)));
                }
                if (filters.ContainsKey("planName"))
                {
                    var searchItem = filters["planName"].FirstOrDefault();
                    predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.ESPPPLANNAME.ToLower().Contains(searchItem.ToLower()));
                }

                if (filters.ContainsKey("eventTypeDesc") && filters["eventTypeDesc"].Count > 0)
                {
                    var searchItems = filters["eventTypeDesc"].ToList();
                    var translator = new ESPPEnumTranslator();
                    var codes = new List<string>();
                    foreach (var item in searchItems)
                    {
                        var code = translator.TranslatESPPEmployeeTransactionType(item.GetValueFromDescription<ESPPEmployeeTransactionType>());
                        codes.Add(code);
                    }
                    predicate = predicate.And(x => codes.Contains(x.TRANSACTIONTYPECODE));

                }

                if (filters.ContainsKey("offeringPeriodNumber"))
                {
                    var searchItem = filters["offeringPeriodNumber"].FirstOrDefault();
                    predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM.ToLower().Contains(searchItem.ToLower()));
                }

                if (filters.ContainsKey("offeringPeriodBeginDate"))
                {
                    if (filters["offeringPeriodBeginDate"][0] != null && filters["offeringPeriodBeginDate"][0] != "")
                    {
                        var startDate = filters["offeringPeriodBeginDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE >= startDate);
                    }
                    if (filters["offeringPeriodBeginDate"][1] != null && filters["offeringPeriodBeginDate"][1] != "")
                    {
                        var endDate = filters["offeringPeriodBeginDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE <= endDate);
                    }
                }

                if (filters.ContainsKey("offeringPeriodEndDate"))
                {
                    if (filters["offeringPeriodEndDate"][0] != null && filters["offeringPeriodEndDate"][0] != "")
                    {
                        var startDate = filters["offeringPeriodEndDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGENDDATE >= startDate);
                    }
                    if (filters["offeringPeriodEndDate"][1] != null && filters["offeringPeriodEndDate"][1] != "")
                    {
                        var endDate = filters["offeringPeriodEndDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGENDDATE <= endDate);
                    }
                }

                if (filters.ContainsKey("purchasePeriodNumber"))
                {
                    var searchItem = filters["purchasePeriodNumber"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM == searchItem);
                }

                if (filters.ContainsKey("purchasePeriodBeginDate"))
                {
                    if (filters["purchasePeriodBeginDate"][0] != null && filters["purchasePeriodBeginDate"][0] != "")
                    {
                        var startDate = filters["purchasePeriodBeginDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.PERIODBEGINDATE >= startDate);
                    }
                    if (filters["purchasePeriodBeginDate"][1] != null && filters["purchasePeriodBeginDate"][1] != "")
                    {
                        var endDate = filters["purchasePeriodBeginDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.PERIODBEGINDATE <= endDate);
                    }
                }

                if (filters.ContainsKey("purchasePeriodEndDate"))
                {
                    if (filters["purchasePeriodEndDate"][0] != null && filters["purchasePeriodEndDate"][0] != "")
                    {
                        var startDate = filters["purchasePeriodEndDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.PERIODENDDATE >= startDate);
                    }
                    if (filters["purchasePeriodEndDate"][1] != null && filters["purchasePeriodEndDate"][1] != "")
                    {
                        var endDate = filters["purchasePeriodEndDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.PERIODENDDATE <= endDate);
                    }
                }

                if (filters.ContainsKey("eventDate"))
                {
                    if (filters["eventDate"][0] != null && filters["eventDate"][0] != "")
                    {
                        var startDate = filters["eventDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.TRANSACTIONDATE >= startDate);
                    }
                    if (filters["eventDate"][1] != null && filters["eventDate"][1] != "")
                    {
                        var endDate = filters["eventDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.TRANSACTIONDATE <= endDate);
                    }
                }

                if (filters.ContainsKey("amount"))
                {
                    var searchItem = filters["amount"].FirstOrDefault().ToString().Replace(",", "");
                    var numericPart = searchItem.WithoutLetters();
                    var currencyPart = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                    if (!string.IsNullOrEmpty(numericPart))
                    {
                        var searchNumber = numericPart.ToDecimal();
                        predicate = predicate.And(x => x.TRANSACTIONAMOUNTUS == searchNumber || (int)x.TRANSACTIONAMOUNTUS == searchNumber);
                    }
                    if (!string.IsNullOrEmpty(currencyPart))
                    {
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(currencyPart));
                    }
                }

                if (filters.ContainsKey("shares"))
                {
                    var searchItem = filters["shares"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.TRANSACTIONSHARES == searchItem);
                }

                if (filters.ContainsKey("offeringPeriodBeginFmv"))
                {
                    var searchItem = filters["offeringPeriodBeginFmv"].FirstOrDefault().ToString().Replace(",", "");
                    var numericPart = searchItem.WithoutLetters();
                    var currencyPart = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                    if (!string.IsNullOrEmpty(numericPart))
                    {
                        var searchNumber = numericPart.ToDecimal();
                        predicate = predicate.And(x =>
                        x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.FAIRMARKETVALUEATGRANTDATE == searchNumber || (int)x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.FAIRMARKETVALUEATGRANTDATE == searchNumber
                    );
                    }
                    if (!string.IsNullOrEmpty(currencyPart))
                    {
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(currencyPart));
                    }
                }

                if (filters.ContainsKey("purchasePeriodBeginFmv"))
                {
                    var searchItem = filters["purchasePeriodBeginFmv"].FirstOrDefault().ToString().Replace(",", "");
                    var numericPart = searchItem.WithoutLetters();
                    var currencyPart = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                    if (!string.IsNullOrEmpty(numericPart))
                    {
                        var searchNumber = numericPart.ToDecimal();
                        predicate = predicate.And(x =>
                        x.ESPP_PURCHASE_PERIOD.FAIRMARKETVALUEATGRANTDATE == searchNumber || (int)x.ESPP_PURCHASE_PERIOD.FAIRMARKETVALUEATGRANTDATE == searchNumber
                        );
                    }
                    if (!string.IsNullOrEmpty(currencyPart))
                    {
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(currencyPart));
                    }
                }

                if (filters.ContainsKey("purchaseDateFmv"))
                {
                    var searchItem = filters["purchaseDateFmv"].FirstOrDefault().ToString().Replace(",", "");
                    var numericPart = searchItem.WithoutLetters();
                    var currencyPart = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                    if (!string.IsNullOrEmpty(numericPart))
                    {
                        var searchNumber = numericPart.ToDecimal();
                        predicate = predicate.And(x =>
                        x.ESPP_PURCHASE.FMVONPURCHDATE == searchNumber || (int)x.ESPP_PURCHASE.FMVONPURCHDATE == searchNumber
                        );
                    }
                    if (!string.IsNullOrEmpty(currencyPart))
                    {
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(currencyPart));
                    }
                }

                if (filters.ContainsKey("purchasePrice"))
                {
                    var searchItem = filters["purchasePrice"].FirstOrDefault().ToString().Replace(",", "");
                    var numericPart = searchItem.WithoutLetters();
                    var currencyPart = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                    if (!string.IsNullOrEmpty(numericPart))
                    {
                        var searchNumber = numericPart.ToDecimal();
                        predicate = predicate.And(x =>
                        x.PURCHASEPRICE == searchNumber || (int)x.PURCHASEPRICE == searchNumber
                        );
                    }
                    if (!string.IsNullOrEmpty(currencyPart))
                    {
                        predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.ToLower().Contains(currencyPart.ToLower())
                    );
                    }
                }
            }

            return predicate;
        }
    }
}
