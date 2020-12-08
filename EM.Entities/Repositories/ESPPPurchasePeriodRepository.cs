using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPPurchasePeriodRepository : SessionInfoRepository, IESPPPurchasePeriodRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPPurchasePeriodRepository>();

        public ESPPPurchasePeriodRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public List<ESPPPurchasePeriodShallow> GetESPPPurchasePeriodsByEquityHolderCode(int companyId, string equityHolderCode)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (string.IsNullOrWhiteSpace(equityHolderCode))
            {
                throw new ArgumentException("Argument is null or white space.", nameof(equityHolderCode));
            }
            var purchasePeriodsRaw = context.Database.SqlQuery<ESPPPurchasePeriodRaw>(
                @"begin pkg_espp_purchaseperiod.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholdercode => :EQUITYHOLDERCODE, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERCODE", equityHolderCode),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var purchasePeriods = MapRawToBusinessObject(purchasePeriodsRaw);
            Log.Debug($"Method: {System.Reflection.MethodBase.GetCurrentMethod().Name}, Execution Time: {(DateTime.Now - begin).TotalMilliseconds} Milliseconds, Record Count: {purchasePeriods.Count}");
            return purchasePeriods;
        }

        [Transaction]
        public List<ESPPPurchasePeriodShallow> GetESPPPurchasePeriodsByEquityHolderId(int companyId, int equityHolderId)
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
            var purchasePeriodsRaw = context.Database.SqlQuery<ESPPPurchasePeriodRaw>(
                @"begin pkg_espp_purchaseperiod.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var purchasePeriods = MapRawToBusinessObject(purchasePeriodsRaw);
            Log.Debug($"Method: {System.Reflection.MethodBase.GetCurrentMethod().Name}, Execution Time: {(DateTime.Now - begin).TotalMilliseconds} Milliseconds, Record Count: {purchasePeriods.Count}");
            return purchasePeriods;
        }

        [Trace]
        private List<ESPPPurchasePeriodShallow> MapRawToBusinessObject(List<ESPPPurchasePeriodRaw> raw)
        {
            var purchasePeriods = new List<ESPPPurchasePeriodShallow>();
            ESPPPurchasePeriodShallow purchasePeriod;
            var translator = new ESPPEnumTranslator();
            foreach (var record in raw)
            {
                purchasePeriod = new ESPPPurchasePeriodShallow();
                purchasePeriod.BeginDate = record.PERIODBEGINDATE;
                purchasePeriod.CompanyShareLimit = record.COMPANYSHARELIMIT?.ToInt();
                purchasePeriod.EndDate = record.PERIODENDDATE;
                purchasePeriod.FairMarketValueAtGrant = record.FAIRMARKETVALUEATGRANTDATE;
                purchasePeriod.FmvAtBeginning = record.FMVONBEGINDATE;
                purchasePeriod.Id = record.PURCHASEPERIODID.ToInt();
                purchasePeriod.OfferingPeriodId = record.OFFERINGPERIODID?.ToInt();
                purchasePeriod.PurchaseDate = record.PURCHASEDATE;
                purchasePeriod.PurchasePeriodNumber = record.PURCHASEPERIODNUM?.ToInt();
                purchasePeriod.PurchaseShareLimit = record.PURCHASESHARELIMIT?.ToInt();
                purchasePeriod.ResetDate = record.RESETDATE;
                purchasePeriod.SettlementDate = record.SETTLEMENTDATE;
                purchasePeriods.Add(purchasePeriod);
            }
            return purchasePeriods;
        }
    }
}
