using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.ESPP;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPEmployeeTransactionRepository : SessionInfoRepository, IESPPEmployeeTransactionRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPEmployeeTransactionRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public List<ESPPContribution> GetESPPContributionsByEquityHolderId(int companyId, int equityHolderId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);
            return QueryESPPContributions(predicate);
        }

        [Transaction]
        public List<ESPPEmployeeTransactionShallow> GetESPPEmployeeTransactions(int companyId, int equityHolderId)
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
            var entities = context.Database.SqlQuery<ESPPEmployeeTransactionRaw>(
                @"begin pkg_espp_employeetransaction.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var employeeTransactions = new List<ESPPEmployeeTransactionShallow>();
            ESPPEmployeeTransactionShallow employeeTransaction;
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                employeeTransaction = new ESPPEmployeeTransactionShallow();
                employeeTransaction.ChildPurchaseId = entity.CHILDPURCHASEID?.ToInt();
                employeeTransaction.ClientEmployeeTransactionId = entity.CLIENTEMPLOYEETRANSACTIONID;
                employeeTransaction.Description = entity.DESCRIPTION;
                employeeTransaction.EquityholderId = entity.EQUITYHOLDERID?.ToInt();
                employeeTransaction.ExchangeRate = entity.EXCHANGERATE;
                employeeTransaction.Id = entity.EMPLOYEETRANSACTIONID.ToInt();
                employeeTransaction.PurchaseId = entity.PURCHASEID?.ToInt();
                employeeTransaction.PurchasePeriodId = entity.PURCHASEPERIODID?.ToInt();
                employeeTransaction.PurchasePrice = entity.PURCHASEPRICE;
                employeeTransaction.PurchaseSequenceNumber = entity.PURCHASESEQNR?.ToInt();
                employeeTransaction.TransactionAmountForeign = entity.TRANSACTIONAMOUNTFOREIGN;
                employeeTransaction.TransactionAmountUs = entity.TRANSACTIONAMOUNTUS;
                employeeTransaction.TransactionDate = entity.TRANSACTIONDATE;
                employeeTransaction.TransactionShares = entity.TRANSACTIONSHARES;
                employeeTransaction.TransactionTypeCode = translator.TranslatESPPEmployeeTransactionType(entity.TRANSACTIONTYPECODE);
                if (employeeTransaction.TransactionTypeCode == ESPPEmployeeTransactionType.EmployeeContribution && !string.IsNullOrWhiteSpace(entity.CONTRIBUTIONTYPE))
                {
                    employeeTransaction.ContributionType = translator.TranslateESPPContributionType(entity.CONTRIBUTIONTYPE);
                }
                employeeTransactions.Add(employeeTransaction);
            }
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, employeeTransactions.Count);
            return employeeTransactions;
        }

        [Transaction]
        public List<ESPPPurchase> GetESPPPurchasesByEquityHolderId(int companyId, int equityHolderId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_TRANSACTION>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);
            return QueryESPPPurchases(predicate);
        }

        [Trace]
        private List<ESPPContribution> QueryESPPContributions(Expression<Func<ESPP_EMPLOYEE_TRANSACTION, bool>> predicate)
        {
            var contributions = new List<ESPPContribution>();
            var translator = new ESPPEnumTranslator();
            var typeCodes = new List<string>()
            {
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.CarryForward),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployeeContribution),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployerContribution),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareFractionResidual),
                translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareLimitResidual)
            };
            predicate = predicate.And(x => typeCodes.Contains(x.TRANSACTIONTYPECODE));
            var entities = context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.EMPLOYEETRANSACTIONID,
                TransactionAmount = x.TRANSACTIONAMOUNTUS,
                TransactionDate = x.TRANSACTIONDATE,
                ContributionType = x.CONTRIBUTIONTYPE,
                TransactionTypeCode = x.TRANSACTIONTYPECODE,
                PurchasePeriodId = x.PURCHASEPERIODID,
                EquityHolderId = x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME
            });
            if (entities != null)
            {
                foreach (var entity in entities.ToList())
                {
                    var contribution = new ESPPContribution();
                    contribution.Id = entity.Id.ToInt();
                    contribution.Amount = entity.TransactionAmount;
                    contribution.ContributionDate = entity.TransactionDate;
                    contribution.TransactionType = translator.TranslatESPPEmployeeTransactionType(entity.TransactionTypeCode);
                    if (contribution.TransactionType == ESPPEmployeeTransactionType.EmployeeContribution && !string.IsNullOrWhiteSpace(entity.ContributionType))
                    {
                        contribution.EsppContributionType = translator.TranslateESPPContributionType(entity.ContributionType);
                    }
                    contribution.PurchasePeriodId = entity.PurchasePeriodId.ToInt();
                    contribution.EquityHolder = new EquityHolder()
                    {
                        Id = entity.EquityHolderId.ToInt(),
                        EquityHolderCode = entity.EquityHolderCode,
                        FirstName = entity.FirstName,
                        LastName = entity.LastName,
                        MiddleName = entity.MiddleName,
                        OwnerName = entity.OwnerName
                    };
                    contributions.Add(contribution);
                }
            }
            return contributions;
        }

        [Trace]
        private List<ESPPPurchase> QueryESPPPurchases(Expression<Func<ESPP_EMPLOYEE_TRANSACTION, bool>> predicate)
        {
            var purchases = new List<ESPPPurchase>();
            var translator = new ESPPEnumTranslator();
            string transactionTypeCodeCarryForward = translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.CarryForward);
            string transactionTypeCodeEmployeeContribution = translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.EmployeeContribution);
            string transactionTypeCodePurchase = translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.Purchase);
            string transactionTypeCodeShareLimitResidual = translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareLimitResidual);
            string transactionTypeCodeShareFractionResidual = translator.TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType.ShareFractionResidual);
            predicate = predicate.And(x => x.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodePurchase));
            //var entities = context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate).Select(x => new
            //{
            //    Id = x.EMPLOYEETRANSACTIONID,
            //    EmployeeTransactionId = x.EMPLOYEETRANSACTIONID,
            //    PurchasePeriodId = x.PURCHASEPERIODID,
            //    OfferingPeriodId = x.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID,
            //    PlanId = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPPPLANID,
            //    PurchaseId = x.PURCHASEID,
            //    TransactionShares = x.TRANSACTIONSHARES,
            //    PurchasePrice = x.PURCHASEPRICE,
            //    PurchaseDate = x.TRANSACTIONDATE,
            //    Amount = x.TRANSACTIONAMOUNTUS,
            //    PurchaseDateFmv = x.ESPP_PURCHASE.FMVONPURCHDATE,
            //    EquityHolderId = x.EQUITYHOLDERID,
            //    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
            //    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
            //    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
            //    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
            //    TotalContributions = (decimal?)context.ESPP_EMPLOYEE_TRANSACTIONS.Where(y => y.PURCHASEPERIODID == x.PURCHASEPERIODID
            //        && y.EQUITYHOLDERID == x.EQUITYHOLDERID
            //        && (y.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeEmployeeContribution)
            //            || y.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeCarryForward))).Sum(y => y.TRANSACTIONAMOUNTUS),
            //    Enrollments = context.ESPP_EMPLOYEE_ENROLLMENTS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.PURCHASEPERIODID == x.PURCHASEPERIODID),
            //    LimitResidual = (decimal?)context.ESPP_EMPLOYEE_TRANSACTIONS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID
            //        && y.PURCHASEPERIODID == x.PURCHASEPERIODID && y.PURCHASEID == x.PURCHASEID
            //        && y.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeShareLimitResidual)).Sum(y => y.TRANSACTIONAMOUNTUS),
            //    FractionResidual = (decimal?)context.ESPP_EMPLOYEE_TRANSACTIONS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID
            //        && y.PURCHASEPERIODID == x.PURCHASEPERIODID && y.PURCHASEID == x.PURCHASEID
            //        && y.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeShareFractionResidual)).Sum(y => y.TRANSACTIONAMOUNTUS)
            //}).ToList();

            //foreach (var entity in entities)
            //{
            //    var purchase = new ESPPPurchase();
            //    purchase.Id = entity.Id.ToInt();
            //    purchase.PurchaseId = entity.PurchaseId.ToInt();
            //    purchase.PurchasePeriodId = entity.PurchasePeriodId.ToInt();
            //    purchase.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
            //    purchase.PlanId = entity.PlanId.ToInt();
            //    purchase.EquityHolder = new EquityHolder()
            //    {
            //        Id = entity.EquityHolderId.ToInt(),
            //        FirstName = entity.FirstName,
            //        LastName = entity.LastName,
            //        MiddleName = entity.MiddleName,
            //        OwnerName = entity.OwnerName
            //    };
            //    purchase.PurchaseTotal = entity.Amount;
            //    purchase.PurchaseDate = entity.PurchaseDate;
            //    purchase.TransactionShares = entity.TransactionShares;
            //    purchase.PurchaseDateFmv = entity.PurchaseDateFmv;
            //    purchase.TotalContributionsCollected = entity.TotalContributions;
            //    purchase.PurchasePrice = entity.PurchasePrice;
            //    purchase.LimitResidual = entity.LimitResidual;
            //    purchase.FractionResidual = entity.FractionResidual;

            //    var esppEmployeeEnrollment = entity.Enrollments.ToList().OrderByDescending(y => y.ASOFDATE).FirstOrDefault();
            //    if (esppEmployeeEnrollment != null)
            //    {
            //        purchase.GrantDate = esppEmployeeEnrollment.GRANTDATE;
            //        purchase.GrantDateFairMarketValue = esppEmployeeEnrollment.FMVATGRANT;
            //        purchase.ValueAsOfGrantDate = (decimal?)Math.Round(purchase.TransactionShares.ToDouble() * purchase.GrantDateFairMarketValue.ToDouble(), 2);
            //    }

            //    purchases.Add(purchase);
            //}
            var contribution = from t in context.ESPP_EMPLOYEE_TRANSACTIONS
                               where t.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeCarryForward)
                                    || t.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeEmployeeContribution)
                               group t by new { t.EQUITYHOLDERID, t.PURCHASEPERIODID } into grouped
                               select new
                               {
                                   grouped.Key.EQUITYHOLDERID,
                                   grouped.Key.PURCHASEPERIODID,
                                   TotalTransactionAmountUs = (decimal?)grouped.Sum(s => s.TRANSACTIONAMOUNTUS)
                               };

            var limitResidual = from t in context.ESPP_EMPLOYEE_TRANSACTIONS
                                where t.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeShareLimitResidual)
                                group t by new { t.EQUITYHOLDERID, t.PURCHASEPERIODID, t.PURCHASEID } into grouped
                                select new
                                {
                                    grouped.Key.EQUITYHOLDERID,
                                    grouped.Key.PURCHASEPERIODID,
                                    grouped.Key.PURCHASEID,
                                    TotalTransactionAmountUs = (decimal?)grouped.Sum(s => s.TRANSACTIONAMOUNTUS)
                                };

            var fractionResidual = from t in context.ESPP_EMPLOYEE_TRANSACTIONS
                                   where t.TRANSACTIONTYPECODE == DbFunctions.AsNonUnicode(transactionTypeCodeShareFractionResidual)
                                   group t by new { t.EQUITYHOLDERID, t.PURCHASEPERIODID, t.PURCHASEID } into grouped
                                   select new
                                   {
                                       grouped.Key.EQUITYHOLDERID,
                                       grouped.Key.PURCHASEPERIODID,
                                       grouped.Key.PURCHASEID,
                                       TotalTransactionAmountUs = (decimal?)grouped.Sum(s => s.TRANSACTIONAMOUNTUS)
                                   };

            var enrollment = from tMax in (from e in context.ESPP_EMPLOYEE_ENROLLMENTS
                                           group e by new { e.EQUITYHOLDERID, e.OFFERINGPERIODID } into grouped
                                           select new
                                           {
                                               grouped.Key.EQUITYHOLDERID,
                                               grouped.Key.OFFERINGPERIODID,
                                               AsOfDate = grouped.Max(a => a.ASOFDATE)
                                           })
                             join e in context.ESPP_EMPLOYEE_ENROLLMENTS
                                on new { on1 = tMax.EQUITYHOLDERID, on2 = tMax.OFFERINGPERIODID, on3 = tMax.AsOfDate } equals
                                    new { on1 = e.EQUITYHOLDERID, on2 = e.OFFERINGPERIODID, on3 = e.ASOFDATE }
                             select new
                             {
                                 e.EQUITYHOLDERID,
                                 e.OFFERINGPERIODID,
                                 e.FMVATGRANT,
                                 e.GRANTDATE
                             };

            var entities = (from x in context.ESPP_EMPLOYEE_TRANSACTIONS.AsExpandable().Where(predicate)
                            join c in contribution
                                 on new { on1 = x.EQUITYHOLDERID, on2 = x.PURCHASEPERIODID } equals
                                     new { on1 = c.EQUITYHOLDERID, on2 = c.PURCHASEPERIODID } into leftC
                            from c in leftC.DefaultIfEmpty()
                            join l in limitResidual
                                 on new { on1 = x.EQUITYHOLDERID, on2 = x.PURCHASEPERIODID, on3 = x.PURCHASEID } equals
                                     new { on1 = l.EQUITYHOLDERID, on2 = l.PURCHASEPERIODID, on3 = l.PURCHASEID } into leftL
                            from l in leftL.DefaultIfEmpty()
                            join f in fractionResidual
                                 on new { on1 = x.EQUITYHOLDERID, on2 = x.PURCHASEPERIODID, on3 = x.PURCHASEID } equals
                                     new { on1 = f.EQUITYHOLDERID, on2 = f.PURCHASEPERIODID, on3 = f.PURCHASEID } into leftF
                            from f in leftF.DefaultIfEmpty()
                            join e in enrollment
                                 on new { on1 = (decimal)x.EQUITYHOLDERID, on2 = (decimal)x.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID } equals
                                     new { on1 = e.EQUITYHOLDERID, on2 = e.OFFERINGPERIODID } into leftE
                            from e in leftE.DefaultIfEmpty()
                            select new
                            {
                                Amount = x.TRANSACTIONAMOUNTUS,
                                Contributions = c,
                                EmployeeTransactionId = x.EMPLOYEETRANSACTIONID,
                                Enrollment = e,
                                EquityHolderId = x.EQUITYHOLDERID,
                                FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                                FractionResidual = f,
                                Id = x.EMPLOYEETRANSACTIONID,
                                LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                                LimitResidual = l,
                                MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                                OfferingPeriodId = x.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID,
                                OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                                PlanId = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPPPLANID,
                                PurchaseDate = x.TRANSACTIONDATE,
                                PurchaseDateFmv = x.ESPP_PURCHASE.FMVONPURCHDATE,
                                PurchaseId = x.PURCHASEID,
                                PurchasePeriodId = x.PURCHASEPERIODID,
                                PurchasePrice = x.PURCHASEPRICE,
                                TransactionShares = x.TRANSACTIONSHARES
                            }).ToList();

            foreach (var entity in entities)
            {
                var purchase = new ESPPPurchase();
                purchase.EquityHolder = new EquityHolder()
                {
                    Id = entity.EquityHolderId.ToInt(),
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    MiddleName = entity.MiddleName,
                    OwnerName = entity.OwnerName
                };
                if (entity.FractionResidual != null)
                {
                    purchase.FractionResidual = entity.FractionResidual.TotalTransactionAmountUs;
                }
                if (entity.Enrollment != null)
                {
                    purchase.GrantDate = entity.Enrollment.GRANTDATE;
                    purchase.GrantDateFairMarketValue = entity.Enrollment.FMVATGRANT;
                }
                purchase.Id = entity.Id.ToInt();
                if (entity.LimitResidual != null)
                {
                    purchase.LimitResidual = entity.LimitResidual.TotalTransactionAmountUs;
                }
                purchase.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                purchase.PlanId = entity.PlanId.ToInt();
                purchase.PurchaseDate = entity.PurchaseDate;
                purchase.PurchaseDateFmv = entity.PurchaseDateFmv;
                purchase.PurchaseId = entity.PurchaseId.ToInt();
                purchase.PurchasePeriodId = entity.PurchasePeriodId.ToInt();
                purchase.PurchasePrice = entity.PurchasePrice;
                purchase.PurchaseTotal = entity.Amount;
                if (entity.Contributions != null)
                {
                    purchase.TotalContributionsCollected = entity.Contributions.TotalTransactionAmountUs;
                }
                purchase.TransactionShares = entity.TransactionShares;
                if (purchase.TransactionShares.HasValue && purchase.GrantDateFairMarketValue.HasValue)
                {
                    purchase.ValueAsOfGrantDate = Math.Round(purchase.TransactionShares.Value * purchase.GrantDateFairMarketValue.Value, 2);
                }
                purchases.Add(purchase);
            }
            return purchases;
        }
    }
}
