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
    public class ESPPPurchaseRepository : SessionInfoRepository, IESPPPurchaseRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPPurchaseRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public List<ESPPPurchaseShallow> GetESPPPurchases(int companyId, int equityHolderId)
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
            var entities = context.Database.SqlQuery<ESPPPurchaseRaw>(
                @"begin pkg_espp_purchase.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var purchases = new List<ESPPPurchaseShallow>();
            ESPPPurchaseShallow purchase;
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                purchase = new ESPPPurchaseShallow();
                purchase.EsppPlanId = entity.ESPPPLANID?.ToInt();
                purchase.FmvOnPurchaseDate = entity.FMVONPURCHDATE;
                purchase.Id = entity.PURCHASEID.ToInt();
                purchase.MasterPurchaseId = entity.MASTERPURCHASEID?.ToInt();
                purchase.PurchaseDate = entity.PURCHASEDATE;
                purchase.PurchasePrice = entity.PURCHASEPRICE;
                purchase.SequenceNumber = entity.SEQUENCENR?.ToInt();
                purchase.TotalCashContribution = entity.TOTALCASHCONTRIBUTION;
                purchases.Add(purchase);
            }
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, purchases.Count);
            return purchases;
        }
    }
}
