using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.BackgroundJobs.Models;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.BackgroundJobs
{
    public class LongSharesBackgroundJobs : ILongSharesBackgroundJobs
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IOracleContext dbContext;
        private readonly ILongSharesRepository longSharesRepository;
        private readonly ILongSharesLotUpdateManagerFactory lsLotUpdateFactory;
        private readonly BlackoutPeriodElectionTranslator blackoutElectionTranslator;
        private readonly LongSharesEnumTranslator longSharesEnumTranslator;

        public LongSharesBackgroundJobs(
            IOracleContext dbContext,
            ILongSharesRepository longSharesRepository,
            ILongSharesLotUpdateManagerFactory lsLotUpdateFactory,
            BlackoutPeriodElectionTranslator blackoutElectionTranslator,
            LongSharesEnumTranslator longSharesEnumTranslator)
        {
            this.dbContext = dbContext;
            this.longSharesRepository = longSharesRepository;
            this.lsLotUpdateFactory = lsLotUpdateFactory;
            this.blackoutElectionTranslator = blackoutElectionTranslator;
            this.longSharesEnumTranslator = longSharesEnumTranslator;
        }

        /// <summary>
        /// Cancel Pending Long Share Sale orders that fall into Long Share blackout period
        /// </summary>
        public void CancelPendingBlackoutOrders()
        {
            Log.Warn($"Triggered {nameof(CancelPendingBlackoutOrders)} background job.");

            // get pending ls sale orders in blackout
            string lsBlackoutElection = this.blackoutElectionTranslator.TranslateTransactionType(BlackoutTransactionType.LongShares).ToUpper();
            var pendingLsOrdersInBlackout = this.dbContext.EMS_BLACKOUT_PERIODS
               .AsNoTracking()
               .Where(bp =>
                   bp.EMS_BLACKOUT_PERIOD_ELECTION.Any(bpe => bpe.ELECTION.ToUpper() == lsBlackoutElection) &&
                   bp.BEGINDATE <= DateTime.Today &&
                   bp.ENDDATE >= DateTime.Today)
               .Select(bp => bp.BS__EMS_SECURITIES.COMPANYID ?? 0)
               .Where(id => id > 0)
               .GroupJoin(
                    this.GetPendingBlackoutLsSaleOrdersQry(),
                    companyId => companyId,
                    lsOrder => lsOrder.CompanyId,
                    (companyId, lsOrders) => lsOrders
                )
               .SelectMany(o => o)
               .ToArray();

            bool success = CancelLotSaleOrders(pendingLsOrdersInBlackout);
            if (!success)
            {
                // This exception will cause job to be requeued (no more than max allowed times)
                // This is done to ensure we handle transient FIX, and ClientAPI errors
                throw new Exception("Failed to cancel all pending blackout orders.");
            }
        }

        /// <summary>
        /// Cancel pending Long Share Sale orders due to the blackout for a specific company
        /// </summary>
        /// <param name="companyId"></param>
        public void CancelPendingBlackoutOrdersForSecurity(int securityId)
        {
            Log.Warn($"Triggered {nameof(CancelPendingBlackoutOrdersForSecurity)} background job.");

            var pendingLsOrdersInBlackout = GetPendingBlackoutLsSaleOrdersQry()
                .Where(o => o.SecurityId == securityId)
                .ToArray();

            bool success = CancelLotSaleOrders(pendingLsOrdersInBlackout);
            if (!success)
            {
                // This exception will cause job to be requeued (no more than max allowed times)
                // This is done to ensure we handle transient FIX, and ClientAPI errors
                throw new Exception("Failed to cancel all pending blackout orders.");
            }
        }

        public virtual bool CancelLotSaleOrders(PendingLongShareSaleOrder[] pendingLsOrdersInBlackout)
        {
            if (pendingLsOrdersInBlackout == null || !pendingLsOrdersInBlackout.Any())
            {
                return false;
            }

            bool hasErrors = false;
            string createdSaleStatus = this.longSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Created).ToUpper();
            // cancel pending orders for each company
            var updMgr = this.lsLotUpdateFactory.CreateLotUpdateManager();
            List<decimal> createdTransactionsToCancel = new List<decimal>();
            foreach (var lsOrder in pendingLsOrdersInBlackout)
            {
                if (lsOrder.OrderId.HasValue)
                {
                    var cancelDto = new CancelLsSaleOrderDto
                    {
                        OrderId = lsOrder.OrderId.Value,
                        CompanyId = lsOrder.CompanyId,
                        EquityHolderId = lsOrder.EquityHolderId,
                        Role = (RoleEnum)(-118),                // magic value from PKG_EMS_FIX_SUPPORT.CanclOrdersForBlackoutsInForce
                        CancelReason = ExerciseCancellationReason.BlackoutPeriod
                    };

                    try
                    {
                        var (cancelResult, lotsToUpdate) = this.longSharesRepository.CancelLongShareSaleOrders(cancelDto);
                        if (!cancelResult.Successful || lotsToUpdate == null)
                        {
                            hasErrors = true;
                            var errors = string.Join(", ", cancelResult.Errors.Any() ? cancelResult.Errors : new[] { "UnknownError" });
                            Log.Warn($"Failed to cancel Lot Sale order {lsOrder.OrderId}: {errors}");
                            continue;
                        }
                        foreach (var lotInfo in lotsToUpdate)
                        {
                            updMgr.Add(lotInfo.CompanyId, lotInfo.LotId);
                        }
                    }
                    catch (Exception ex)
                    {
                        hasErrors = true;
                        Log.Error($"Failed to cancel Lot Sale order {lsOrder.OrderId}. Encountered exception", ex);
                    }
                }
                else if (lsOrder.TransactionStatus == createdSaleStatus)
                {
                    createdTransactionsToCancel.Add(lsOrder.TransactionId);
                }
            }

            // enqueue end of sale cleanup for each company in blackout
            updMgr.EnqueueUpdates();
            // cancel created transactions
            this.CancelCreatedTransactions(createdTransactionsToCancel.ToArray());
            return !hasErrors;
        }

        public virtual void CancelCreatedTransactions(params decimal[] transactionIds)
        {
            if (transactionIds == null || !transactionIds.Any())
            {
                return;
            }

            var transactionStatusCancelled = this.longSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Cancelled);
            var sales = this.dbContext.EMS_LONG_SHARES_TRANSACTIONS
                .Where(t => transactionIds.Contains(t.TRANSACTIONID))
                .ToArray();

            foreach (var sale in sales)
            {
                // set transaction status to canceled
                sale.LASTMODDATETIME = DateTime.Now;
                sale.LASTMODUSERID = null;
                sale.STATUS = transactionStatusCancelled;
            }
            this.dbContext.SaveChanges();
        }

        private IQueryable<PendingLongShareSaleOrder> GetPendingBlackoutLsSaleOrdersQry()
        {
            string lsBlackoutElection = this.blackoutElectionTranslator.TranslateTransactionType(BlackoutTransactionType.LongShares).ToUpper();
            string saleTrxType = this.longSharesEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale).ToUpper();
            string pendingSaleStatus = this.longSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending).ToUpper();
            string createdSaleStatus = this.longSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Created).ToUpper();

            return this.dbContext.EMS_LONG_SHARES_TRANSACTIONS.AsNoTracking()
                .Where(lt => lt.TRANSACTIONTYPE.ToUpper() == saleTrxType &&
                    (lt.STATUS.ToUpper() == pendingSaleStatus || lt.STATUS.ToUpper() == createdSaleStatus) &&
                    OracleFunctions.F_WRAP_EMS_IS_EQH_IN_BLACKOUTPERIOD(
                        lt.EMS_LONG_SHARES_LOT.EQUITYHOLDERID ?? 0,
                        lt.EMS_LONG_SHARES_LOT.SECURITYID ?? 0,
                        "S",
                        DateTime.Today,
                        null,
                        lsBlackoutElection,
                        null,
                        null).ToUpper() == "Y")
                .Select(lt => new PendingLongShareSaleOrder
                {
                    OrderId = lt.ORDERID,
                    TransactionStatus = lt.STATUS.ToUpper(),
                    TransactionId = lt.TRANSACTIONID,
                    SecurityId = lt.EMS_LONG_SHARES_LOT.SECURITYID ?? 0,
                    CompanyId = lt.EMS_LONG_SHARES_LOT.COMPANYID ?? 0,
                    EquityHolderId = lt.EMS_LONG_SHARES_LOT.EQUITYHOLDERID ?? 0,
                });
        }
    }
}
