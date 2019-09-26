using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.ESPP.Enums;
using EM.Entities.ESPP;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using System.Linq.Expressions;
using System.Text;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using EM.Entities.Functions;

namespace EM.Entities.Repositories
{
    public class ESPPTransactionsMoneyAmountRepository : SessionInfoRepository, IESPPTransactionsMoneyAmountRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPTransactionsMoneyAmountRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        public ISaveResult ExportAllPartTransactions(int companyId)
        {
            var result = new ReportResult();
            var sql = GetSelectSql(companyId);
            var conn = new OracleConnection(context.Database.Connection.ConnectionString);
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
            var cmd = new OracleCommand(sql, conn);
            var dataTable = new DataTable();
            cmd.BindByName = true;
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            da.Fill(dataTable);
            StringBuilder sb = new StringBuilder();
            sb.Append("NAME,PARTICIPANT ID,PLAN,OP ID,OP BEGIN DATE,OP END DATE,PP ID,PP BEGIN DATE,PP END DATE,EVENT DATE,EVENT TYPE,AMOUNT,SHARES,BEGIN OP FMV,BEGIN PP FMV,PURCHASE DATE FMV,PURCHASE PRICE,PAYROLLSITEID " + Environment.NewLine);
            foreach (DataRow dr in dataTable.Rows)
            {
                List<string> fields = new List<string>();
                foreach (string field in dr.ItemArray)
                {
                    fields.Add(field);
                }
                sb.Append(String.Join(",", fields) + Environment.NewLine);
            }
            result.StringData = sb.ToString();
            da.Dispose();
            conn.Close();
            return result;
        }

        private string GetSelectSql(int companyId)
        {
            var sql = "select nvl('\"'||displayName||'\"', ' '), nvl(equityholdercode, ' '), nvl(esppplanname, ' '), nvl(offeringperiodnum, ' '), nvl(to_char(offeringbegindate,'MM/DD/YYYY'), ' '), ";
            sql += "nvl(to_char(offeringenddate,'MM/DD/YYYY'), ' '), nvl(cast(purchaseperiodnum as varchar2(100)), ' '), ";
            sql += "nvl(to_char(periodbegindate,'MM/DD/YYYY'), ' '), nvl(to_char(periodenddate,'MM/DD/YYYY'), ' '), nvl(to_char(transactiondate,'MM/DD/YYYY'), ' '), nvl(transactiontype, ' '), ";
            sql += "nvl(cast(transactionamountus as varchar2(100)), ' '), nvl(cast(transactionshares as varchar2(100)), ' '), nvl(cast(opfmv as varchar2(100)), ' '), ";
            sql += "nvl(cast(ppfmv as varchar2(100)), ' '), nvl(cast(PurchDateFMV as varchar2(100)), ' '), nvl(cast(PurchPrice as varchar2(100)), ' ')  ,nvl(PAYROLLSITEID,' ')   from ( ";
            sql += "select f_ems_equityholder_name(h.equityholderid, 'H') displayName, h.equityholdercode, e.esppplanname, o.offeringperiodnum, o.offeringbegindate, o.offeringenddate, ";
            sql += "p.purchaseperiodnum, p.periodbegindate, p.periodenddate, t.transactiondate, ";
            sql += "decode(upper(t.TRANSACTIONTYPECODE), ";
            sql += "             'EECONTRIB',  'Employee Contribution', ";
            sql += "             'ERCONTRIB',  'Employer Contribution', ";
            sql += "             'PURCHASE',   'Purchase', ";
            sql += "             'TOREFUND',   'Refund', ";
            sql += "             'TOREFUNDL',  'Limit Refund', ";
            sql += "             'TOREFUNDF',  'Fractional Refund', ";
            sql += "             'BALDEBIT',   'Balance Debit', ";
            sql += "             'BALCREDIT',  'Carry Forward', ";
            sql += "             'CARDFWD',    'Initial Balance Forward', ";
            sql += "             'FRCTNRESID', 'Share Fraction Residual', ";
            sql += "             'LIMITRESID', 'Share Limit Residual', ";
            sql += "             '-??-(' || upper(t.TRANSACTIONTYPECODE) || ')') TRANSACTIONTYPE, ";
            sql += "t.transactionamountus, t.transactionshares, o.fairmarketvalueatgrantdate opfmv, p.fairmarketvalueatgrantdate ppfmv, ";
            sql += "decode(upper(t.TRANSACTIONTYPECODE), 'PURCHASE', r.fmvonpurchdate, null) PurchDateFMV, decode(upper(t.TRANSACTIONTYPECODE), 'PURCHASE', t.purchaseprice, null) PurchPrice ";
            sql += " , pkg_espp_offeringperiods.get_payrollSiteid(" + companyId.ToString() + " , t.equityholderid) PAYROLLSITEID";
            sql += " from espp_employee_transaction t, espp_offering_period o, espp_purchase_period p, ems_equityholder h, espp_plan e, espp_purchase r ";
            sql += "where t.purchaseperiodid = p.purchaseperiodid and p.offeringperiodid = o.offeringperiodid and o.companyid = " + companyId.ToString();
            sql += " and t.equityholderid = h.equityholderid and o.esppplanid = e.esppplanid and r.purchaseid(+) = t.purchaseid ";
            sql += "and t.transactiontypecode in ('BALCREDIT','EECONTRIB','ERCONTRIB','PURCHASE','TOREFUND','TOREFUNDL','TOREFUNDF','CARDFWD','FRCTNRESID','LIMITRESID')) ";
            return sql;
        }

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

        public List<ESPPTransactionsMoneyAmount> GetTransactionsAmounts(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = null, bool sortDescending = true)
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
                        : null
                ,PayrollSiteId = OracleFunctions.F_WRAP_PAYROLL_SITE_ID(x.EMS_EQUITYHOLDER.BS__EMS_COMPANY.COMPANYID, x.EMS_EQUITYHOLDER.EQUITYHOLDERID)
            }).Sort(GetSortforEvents(sortColumn), sortDescending);

            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            foreach (var entity in materialized)
            {
                var trans = new ESPPTransactionsMoneyAmount();
                trans.EquityHolderId = entity.EquityholderId;
                trans.EquityHolderName = !String.IsNullOrEmpty(entity.OwnerName)? entity.OwnerName : entity.LastName + ", " + entity.FirstName;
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
                events.Add(trans);
            }

            return events;
        }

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
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PAYROLL_SITE_ID(x.EMS_EQUITYHOLDER.BS__EMS_COMPANY.COMPANYID, x.EMS_EQUITYHOLDER.EQUITYHOLDERID).Contains(searchItem));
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
                    if (filters["purchasePeriodEndDate"][0] !=  null && filters["purchasePeriodEndDate"][0] != "")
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
                    var searchItem = filters["amount"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.TRANSACTIONAMOUNTUS == searchItem);
                }

                if (filters.ContainsKey("shares"))
                {
                    var searchItem = filters["shares"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.TRANSACTIONSHARES == searchItem);
                }

                if (filters.ContainsKey("offeringPeriodBeginFmv"))
                {
                    var searchItem = filters["offeringPeriodBeginFmv"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.FAIRMARKETVALUEATGRANTDATE == searchItem);
                }

                if (filters.ContainsKey("purchasePeriodBeginFmv"))
                {
                    var searchItem = filters["purchasePeriodBeginFmv"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.ESPP_PURCHASE_PERIOD.FAIRMARKETVALUEATGRANTDATE == searchItem);
                }

                if (filters.ContainsKey("purchaseDateFmv"))
                {
                    var searchItem = filters["purchaseDateFmv"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.ESPP_PURCHASE.FMVONPURCHDATE == searchItem);
                }

                if (filters.ContainsKey("purchasePrice"))
                {
                    var searchItem = filters["purchasePrice"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.PURCHASEPRICE == searchItem);
                }
            }

            return predicate;
        }
    }
}
