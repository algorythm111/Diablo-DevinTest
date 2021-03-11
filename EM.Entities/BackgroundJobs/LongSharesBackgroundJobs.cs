using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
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
using System.Data.Entity;
using System.Threading.Tasks;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Interfaces;
using EM.Entities.LongShares;
using Hangfire;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;

namespace EM.Entities.BackgroundJobs
{
    public class LongSharesBackgroundJobs : ILongSharesBackgroundJobs
    {
        private readonly ILogger<LongSharesBackgroundJobs> logger;
        private readonly IOracleContext dbContext;
        private readonly ILongSharesRepository longSharesRepository;
        private readonly ILongSharesLotUpdateManagerFactory lsLotUpdateFactory;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly IPartnerAPIClientFactory partnerApiFactory;
        private readonly ILongSharesLotRepository longSharesLotRepository;
        private readonly IBrokerRepository brokerRepository;
        private readonly ICompanyRepository companyRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        private readonly BlackoutPeriodElectionTranslator blackoutElectionTranslator;
        private readonly LongSharesEnumTranslator longSharesEnumTranslator;
        private readonly FeatureCodeEnumTranslator featureCodeEnumTranslator;

        public LongSharesBackgroundJobs(
            IOracleContext dbContext,
            ILongSharesRepository longSharesRepository,
            ILongSharesLotUpdateManagerFactory lsLotUpdateFactory,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            IPartnerAPIClientFactory partnerApiFactory,
            ILongSharesLotRepository longSharesLotRepository,
            IBrokerRepository brokerRepository,
            ICompanyRepository companyRepository,
            BlackoutPeriodElectionTranslator blackoutElectionTranslator,
            LongSharesEnumTranslator longSharesEnumTranslator,
            FeatureCodeEnumTranslator featureCodeEnumTranslator,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            ILogger<LongSharesBackgroundJobs> logger)
        {
            this.dbContext = dbContext;
            this.longSharesRepository = longSharesRepository;
            this.lsLotUpdateFactory = lsLotUpdateFactory;
            this.blackoutElectionTranslator = blackoutElectionTranslator;
            this.longSharesEnumTranslator = longSharesEnumTranslator;
            this.featureCodeEnumTranslator = featureCodeEnumTranslator;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.partnerApiFactory = partnerApiFactory;
            this.longSharesLotRepository = longSharesLotRepository;
            this.brokerRepository = brokerRepository;
            this.companyRepository = companyRepository;
            this._schemaPropertiesRepository = schemaPropertiesRepository;
            this.logger = logger;
        }

        /// <summary>
        /// Cancel Pending Long Share Sale orders that fall into Long Share blackout period
        /// </summary>
        [Transaction]
        public void CancelPendingBlackoutOrders()
        {
            this.logger.LogWarning($"Triggered {nameof(CancelPendingBlackoutOrders)} background job.");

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
        [Transaction]
        public void CancelPendingBlackoutOrdersForSecurity(int securityId)
        {
            this.logger.LogWarning($"Triggered {nameof(CancelPendingBlackoutOrdersForSecurity)} background job.");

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

        [Transaction]
        public void ProcessQueuedLotTransactions()
        {
            const string exchangeId = "NYSE";
            var today = DateTime.Now;

            var isExchangeHoliday = dbContext.EMS_EXCHANGE_HOLIDAYS.Any(h => h.DATETIME == today.Date && h.EXCHANGEID.Equals(exchangeId) && h.HOLIDAYTYPE == "Full Holiday");
            var isMarketClosed = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }.Contains(today.DayOfWeek) || isExchangeHoliday;
            bool doesBatchHasRecords = false;
            if (!isMarketClosed) doesBatchHasRecords = dbContext.EMS_LONG_SHARES_RS_SALE_INT_BATCHES.Any();

            if(doesBatchHasRecords)
            {
                var runtimeString = _schemaPropertiesRepository.GetSchemaPropertyValueByName("TDA_DEFAULT_RS_BATCH_RUN_TIME", "6,0,0");
                var runtimeBuffer = runtimeString.Split(new[]{",", " "}, StringSplitOptions.RemoveEmptyEntries);
                int hours = 6;
                int minutes = 0;
                int seconds = 0;

                if (runtimeBuffer.Length > 0)
                {
                    try
                    {
                        var success = Int32.TryParse(runtimeBuffer[0], out hours);
                        if (!success) hours = 6;
                        if (hours < 0 || hours > 23) hours = 6;
                    }
                    catch (Exception)
                    {
                        hours = 6;
                    }

                    if (runtimeBuffer.Length >= 2)
                    {
                        try
                        {
                            var success = Int32.TryParse(runtimeBuffer[1], out minutes);
                            if (!success) minutes = 0;
                            if (minutes < 0 || minutes > 59) minutes = 0;
                        }
                        catch (Exception)
                        {
                            minutes = 0;
                        }
                    }

                    if (runtimeBuffer.Length >= 3)
                    {
                        try
                        {
                            var success = Int32.TryParse(runtimeBuffer[2], out seconds);
                            if (!success) seconds = 0;
                            if (seconds < 0 || seconds > 59) seconds = 0;
                        }
                        catch (Exception)
                        {
                            seconds = 0;
                        }
                    }

                }

                var jobRunTime = today.Date.Add(new TimeSpan(hours, minutes, seconds)).ToUniversalTime();
                var now = today.ToUniversalTime();
                var marketOpenTime = GetMarketOpenInUtc(-5);
                if (jobRunTime <= now && now <= marketOpenTime)
                {
                    var rsSales = dbContext.EMS_LONG_SHARES_RS_SALE_INT_BATCHES.Select(s => new 
                    { 
                        CompanyId = (int)s.COMPANYID, 
                        LotId = s.LOTID
                    }).GroupBy(s => s.CompanyId)
                    .Select(s => new
                    {
                        CompanyId = s.Key,
                        LotIds = s.Select(l => l.LotId).ToList()
                    }).ToList();

                    rsSales.ForEach(s => {
                        var result = longSharesRepository.CreateSharesDepositRequest(s.CompanyId, s.LotIds, true);
                        if (result.Successful)
                        {
                            var batches = dbContext.EMS_LONG_SHARES_RS_SALE_INT_BATCHES.Where(b => s.LotIds.Contains(b.LOTID));
                            dbContext.EMS_LONG_SHARES_RS_SALE_INT_BATCHES.RemoveRange(batches);
                            dbContext.SaveChanges();
                        }
                    });
                }
            }

            string featureCode = featureCodeEnumTranslator.TranslateFeatureCode(FeatureCode.LongShares).ToUpper();
            string lotDepositEventType = longSharesEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
            string lotRsSaleEventType = longSharesEnumTranslator.TranslateLotEventType(LotEventType.RSSale);

            string lotEventQueuedStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            string requestedLotEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);

            string rsLotSource = longSharesEnumTranslator.TranslateLotSource(LotSource.RSRelease);
            string esppLotSource = longSharesEnumTranslator.TranslateLotSource(LotSource.ESPP);

            var partners = dbContext.EMS_FEATURE_PARTNERS
                .Join(dbContext.PARTINT_PARTNERS,
                    fp => fp.PARTNERID,
                    pp => pp.PARTNERID,
                    (fp, pp) => new
                    {
                        featurecode = fp.EMS_FEATURE.FEATURECODE,
                        enabled = fp.ENABLED,
                        partnerId = pp.PARTNERID,
                        companyId = pp.COMPANYID
                    })
                .Where(fp =>
                    fp.featurecode.ToUpper() == featureCode
                    && fp.enabled.ToUpper() == "Y")
                .ToList();

            foreach (var partner in partners)
            {
                try
                {
                    // Get the ParnerDictionary records for Long Shares
                    var partnerDictionary = partnerIntegrationRepository.GetPartnerDictionary(partner.partnerId.ToInt());
                    if (partnerDictionary == null)
                    {
                        continue;
                    }

                    // Create an instance of the PatnerAPIClient
                    var partnerApiClient = partnerApiFactory.GetPartnerAPIClient(partnerDictionary);

                    var lsDepositEventLogQry = dbContext.EMS_LONG_SHARES_EVENT_LOG
                        .Include(l => l.EMS_LONG_SHARES_LOT)
                        .Where(l =>
                            l.EVENTSTATUS == lotEventQueuedStatus &&
                            (l.EVENTTYPE == lotDepositEventType || l.EVENTTYPE == lotRsSaleEventType));

                    var issuersAndEvents = dbContext.PARTINT_ISSUERS
                        .Where(i => i.PARTNERID == partner.partnerId)
                        .GroupJoin(
                            lsDepositEventLogQry,
                            pi => pi.COMPANYID,
                            lse => lse.EMS_LONG_SHARES_LOT.COMPANYID,
                            (pi, lse) => new
                            {
                                issuerCompanyId = pi.COMPANYID,
                                queuedEvents = lse
                            }
                        )
                        .Where(x => x.queuedEvents.Any())
                        .ToList();

                    // Process queued requests per partner issuer.
                    var companyTickerLkp = this.companyRepository.GetTickerSymbols(issuersAndEvents.Select(i => i.issuerCompanyId).ToArray());
                    var completedRsSaleRequestLotIds = new List<decimal>();
                    foreach (var issuerEvents in issuersAndEvents)
                    {
                        int companyId = issuerEvents.issuerCompanyId.ToInt();
                        int brokerId = this.brokerRepository.GetBrokerId(companyId);
                        companyTickerLkp.TryGetValue(companyId, out string tickerSymbol);

                        List<EMS_LONG_SHARES_EVENT_LOG> depositEvents = new List<EMS_LONG_SHARES_EVENT_LOG>();
                        List<EMS_LONG_SHARES_EVENT_LOG> rsSaleEvents = new List<EMS_LONG_SHARES_EVENT_LOG>();
                        foreach (var queuedEvent in issuerEvents.queuedEvents.OrderBy(qe => qe.EVENTID).ToArray())
                        {
                            if (queuedEvent.EVENTTYPE == lotDepositEventType)
                            {
                                depositEvents.Add(queuedEvent);
                            }
                            else if (queuedEvent.EVENTTYPE == lotRsSaleEventType)
                            {
                                rsSaleEvents.Add(queuedEvent);
                            }
                        }

                        // Process all queued shares deposit transactions 
                        List<decimal> successfulDepositLotIds = this.ProcessQueuedSharesDepositItems(partnerApiClient, brokerId, tickerSymbol, depositEvents);
                        //Update TDA Lots
                        if (successfulDepositLotIds.Any())
                        {
                            this.longSharesRepository.CompleteSoldLongShareSales(companyId, successfulDepositLotIds);
                        }
                        // Process all queued RS Sale Requests
                        var completedLotIds = this.ProcessQueuedRSSaleItems(partnerApiClient, companyId, rsSaleEvents);
                        completedRsSaleRequestLotIds.AddRange(completedLotIds);
                    }

                    // rssale and deposit success request status
                    var batchLotIds = issuersAndEvents
                        .SelectMany(i => i.queuedEvents.Select(qe => qe.LOTID))
                        .Distinct()
                        .ToArray();
                    var lotIds = GetLotsPendingProcessingNotification(batchLotIds)
                         .Concat(completedRsSaleRequestLotIds)
                         .Distinct()
                         .ToArray();

                    List<decimal> queuedLotIds = this.longSharesRepository.CreateBeginProcessingEvents(lotIds);
                    if (queuedLotIds.Any())
                    {
                        this.dbContext.SaveChanges();
                    }
                    BackgroundJob.Enqueue<ILongSharesBackgroundJobs>(x => x.SendBeginProcessingNotification());

                }
                catch (Exception ex)
                {
                    this.logger.LogError(ex, $"Hangfire: Unable to Process Queued Lot Transactions for partner {partner.partnerId}");
                }
            }
        }

        [Transaction]
        public virtual IDictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]> GetCompanyPendingProcessingLotsLkp()
        {
            string lotBeginProcEveryType = longSharesEnumTranslator.TranslateLotEventType(LotEventType.BeginProcessing);
            string queuedEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

            return this.dbContext.EMS_LONG_SHARES_EVENT_LOG
                .Where(el => el.EVENTTYPE == lotBeginProcEveryType && el.EVENTSTATUS == queuedEventStatus)
                .GroupBy(el => el.EMS_LONG_SHARES_LOT.COMPANYID ?? 0, el => el)
                .ToDictionary(grp => grp.Key, grp => grp.ToArray());
        }

        [Transaction]
        public virtual IList<PartnerCompanies> GetPartnerCompanies(decimal[] companyIds)
        {
            var partIssuerQry = this.dbContext.PARTINT_ISSUERS
               .AsNoTracking()
               .Where(pi => companyIds.Contains(pi.COMPANYID))
               .Select(pi => new
               {
                   pi.PARTNERID,
                   pi.COMPANYID
               });

            string featureCode = featureCodeEnumTranslator.TranslateFeatureCode(FeatureCode.LongShares).ToUpper();
            return dbContext.EMS_FEATURE_PARTNERS
                .AsNoTracking()
                .Join(
                    dbContext.PARTINT_PARTNERS.AsNoTracking(),
                    fp => fp.PARTNERID,
                    pp => pp.PARTNERID,
                    (fp, pp) => new
                    {
                        fp.EMS_FEATURE.FEATURECODE,
                        fp.ENABLED,
                        pp.PARTNERID,
                    })
                .Where(fp =>
                    fp.FEATURECODE.ToUpper() == featureCode
                    && fp.ENABLED.ToUpper() == "Y")
                .GroupBy(x => x.PARTNERID)
                .GroupJoin(
                    partIssuerQry,
                    grp => grp.Key,
                    pi => pi.PARTNERID,
                    (grp, pi) => new PartnerCompanies
                    {
                        PartnerId = grp.Key,
                        CompanyIds = pi.Select(x => x.COMPANYID)
                    })
                .ToList();
        }

        [Transaction]
        public void CompleteUnprocessedSoldLsTransactions()
        {
            var saleType = longSharesEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var soldStatus = longSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold);
            var unprocessedSoldTrxIds = dbContext.EMS_LONG_SHARES_TRANSACTIONS
                .Where(t => t.TRANSACTIONTYPE == saleType && t.STATUS == soldStatus && t.EMS_LONG_SHARES_LOT.COMPANYID > 0)
                .GroupBy(t => t.EMS_LONG_SHARES_LOT.COMPANYID ?? 0, t => t.LOTID)
                .ToArray();

            foreach (var kvp in unprocessedSoldTrxIds)
            {
                longSharesRepository.CompleteSoldLongShareSales(kvp.Key, kvp.ToList());
            }

            var salesAndTransferOuts = new[]
            {
                saleType,
                longSharesEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferOutOfPartnerAccount)
            };
            var completedStatus = longSharesEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
            var unprocessedHistoricSales = dbContext.EMS_LONG_SHARES_TRANSACTIONS
                .Where(t => salesAndTransferOuts.Contains(t.TRANSACTIONTYPE) && t.STATUS == completedStatus && t.ORDERID == null)
                .Select(t => t.TRANSACTIONID)
                .ToArray();
            longSharesRepository.HandleCompletedAndSoldLsTransactions(unprocessedHistoricSales);
        }

        [Transaction]
        public void SendBeginProcessingNotification()
        {
            string errorEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);
            string requestedEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);

            IDictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]> companyPendingLotsLkp = this.GetCompanyPendingProcessingLotsLkp();
            if (!companyPendingLotsLkp.Any())
            {
                return;
            }

            IList<PartnerCompanies> partners = this.GetPartnerCompanies(companyPendingLotsLkp.Keys.ToArray());
            if (!partners.Any())
            {
                return;
            }

            IDictionary<decimal, string> companyTickerLkp = this.companyRepository.GetTickerSymbols(companyPendingLotsLkp.Keys.ToArray());
            foreach (var partner in partners)
            {
                // Get the ParnerDictionary records for Long Shares
                Dictionary<string, string> partnerDictionary = partnerIntegrationRepository.GetPartnerDictionary(partner.PartnerId.ToInt());
                if (partnerDictionary == null)
                {
                    continue;
                }

                // Create an instance of the PatnerAPIClient
                IPartnerAPIClient partnerApiClient = partnerApiFactory.GetPartnerAPIClient(partnerDictionary);
                int maxRetries = partnerApiClient.GetMaxApiRetries();
                foreach (decimal companyId in partner.CompanyIds)
                {
                    if (!companyPendingLotsLkp.TryGetValue(companyId, out EMS_LONG_SHARES_EVENT_LOG[] events))
                    {
                        continue;
                    }

                    companyTickerLkp.TryGetValue(companyId, out string tickerSymbol);
                    if (string.IsNullOrEmpty(tickerSymbol))
                    {
                        continue;
                    }

                    try
                    {
                        Task<bool> processingTask = partnerApiClient.BeginProcessingNotification(tickerSymbol);
                        processingTask.ConfigureAwait(false);
                        processingTask.Wait();
                        if (processingTask.Result)
                        {
                            foreach(var queuedEvent in events)
                            {
                                queuedEvent.EVENTSTATUS = requestedEventStatus;
                            }
                        }
                        else
                        {
                            HandleErrorResult(events, maxRetries);
                        }
                    }
                    catch (Exception ex)
                    {
                        this.logger.LogError(ex, $"Failed to send BeginProcessingNotification for {tickerSymbol}");
                        HandleErrorResult(events, maxRetries);
                    }
                    this.dbContext.SaveChanges();
                }
            }

            void HandleErrorResult(EMS_LONG_SHARES_EVENT_LOG[] events, int maxRetries)
            {
                foreach (var queuedEvent in events)
                {
                    queuedEvent.RETRYCOUNT++;
                    if (queuedEvent.RETRYCOUNT >= maxRetries)
                    {
                        queuedEvent.EVENTSTATUS = errorEventStatus;
                    }
                }
            }
        }

        /// <summary>
        /// Get Company Ids for requested/completed RS and ESPP share deposit and RS Sale requests.
        /// Company requires deposit notification request to be sent if at least one lot is:
        /// 1. Of type RS or ESPP and either:
        ///     a. Share Deposit event was successfully dispatched for ESPP or non-STC RS lots.
        ///     b. Share Deposit AND RS Sale event was successfully dispatched for RS STC lots.
        /// for RS STC lots
        /// </summary>
        /// <param name="batchLotIds"></param>
        /// <param name="lotDepositEventType"></param>
        /// <param name="lotDepNotiEventType"></param>
        /// <param name="lotRsSaleEventType"></param>
        /// <param name="rsLotSource"></param>
        /// <param name="esppLotSource"></param>
        /// <param name="requestedLotEventStatus"></param>
        /// <returns></returns>
        [Transaction]
        public virtual decimal[] GetLotsPendingProcessingNotification(decimal[] batchLotIds)
        {
            string lotDepositEventType = longSharesEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
            string lotRsSaleEventType = longSharesEnumTranslator.TranslateLotEventType(LotEventType.RSSale);
            string requestedLotEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);
            string rsLotSource = longSharesEnumTranslator.TranslateLotSource(LotSource.RSRelease);
            string esppLotSource = longSharesEnumTranslator.TranslateLotSource(LotSource.ESPP);

            return this.dbContext.EMS_LONG_SHARES_EVENT_LOG
                .AsNoTracking()
                .Where(el =>
                    batchLotIds.Contains(el.LOTID) &&
                    (el.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE == esppLotSource || el.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE == rsLotSource) &&
                    (el.EVENTTYPE == lotDepositEventType || el.EVENTTYPE == lotRsSaleEventType))
                .Select(el => new
                {
                    el.LOTID,
                    HasCompleted = el.EVENTSTATUS == requestedLotEventStatus
                })
                .GroupBy(x => x.LOTID)
                .Where(grp => grp.All(x => x.HasCompleted))
                .Select(grp => grp.Key)
                .ToArray();
        }

        [Transaction]
        public virtual bool CancelLotSaleOrders(PendingLongShareSaleOrder[] pendingLsOrdersInBlackout)
        {
            if (pendingLsOrdersInBlackout == null || !pendingLsOrdersInBlackout.Any())
            {
                return true;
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
                            this.logger.LogWarning("Failed to cancel Lot Sale order {orderId}: {errors}", lsOrder.OrderId, errors);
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
                        this.logger.LogError(ex, "Failed to cancel Lot Sale order {orderId}. Encoutered exception.", lsOrder.OrderId);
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

        [Transaction]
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

        [Trace]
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

        [Trace]
        private List<decimal> ProcessQueuedSharesDepositItems(IPartnerAPIClient partnerApiClient, int brokerId, string tickerSymbol, List<EMS_LONG_SHARES_EVENT_LOG> shareDepLotEvents)
        {
            if (!shareDepLotEvents.Any())
            {
                return new List<decimal>();
            }

            var depositRequests = new List<DepositRequest>();
            var depositEventLogLkp = new Dictionary<decimal, EMS_LONG_SHARES_EVENT_LOG>();
            int maxRetries = partnerApiClient.GetMaxApiRetries();
            // Process queued shares deposit items
            foreach (var lotEvent in shareDepLotEvents)
            {
                // Process if retry count is less than MAXRETRYCOUNT
                if (lotEvent.RETRYCOUNT < maxRetries)
                {
                    var depositReq = GetSharesDepositRequest(lotEvent, brokerId, tickerSymbol);
                    if (depositReq.DepositID > 0)
                    {
                        depositRequests.Add(depositReq);
                        depositEventLogLkp[lotEvent.LOTID] = lotEvent;
                    }
                    lotEvent.RETRYCOUNT += 1;
                }
                else
                {
                    lotEvent.EVENTSTATUS = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);
                    this.longSharesLotRepository.UpdateLotStatus(lotEvent.EMS_LONG_SHARES_LOT.LOTID, LotStatus.RequestFailed);
                }
            }
            dbContext.SaveChanges();
            return SendSharesDepositRequestsAndUpdateStatus(partnerApiClient, depositRequests, depositEventLogLkp);
        }

        [Transaction]
        public IEnumerable<List<T>> SplitRequestsIntoBatches<T>(IEnumerable<T> requests, int? batchSize)
        {
            if (requests == null || !requests.Any())
            {
                yield break;
            }

            int effectiveBatchSize = batchSize.GetValueOrDefault(requests.Count());
            List<T> batch = new List<T>(effectiveBatchSize);
            foreach(T request in requests)
            {
                batch.Add(request);
                if (batch.Count >= batchSize)
                {
                    yield return batch;
                    batch = new List<T>(effectiveBatchSize);
                }
            }
            if (batch.Any())
            {
                yield return batch;
            }
        }

        [Trace]
        private List<decimal> SendSharesDepositRequestsAndUpdateStatus(
            IPartnerAPIClient partnerApiClient, List<DepositRequest> depositRequests, Dictionary<decimal, EMS_LONG_SHARES_EVENT_LOG> eventLogLkp)
        {
            var successfulDepositLotIds = new List<decimal>();
            var lotQueuedEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            var lotRequestedEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);
            var lotDepositEventType = longSharesEnumTranslator.TranslateLotEventType(LotEventType.Deposit);

            if (depositRequests == null || !depositRequests.Any() || eventLogLkp == null || !eventLogLkp.Any())
            {
                this.logger.LogWarning("Unable to send shares deposit request. depositRequests is null or empty");
                return successfulDepositLotIds;
            }

            // Send Shares Deposit Requests in chunks
            List<DepositResponse> depositResponses = null;
            int? batchSize = partnerApiClient.GetMaxRequestBatchSize();
            foreach (List<DepositRequest> batch in this.SplitRequestsIntoBatches(depositRequests, batchSize))
            {
                depositResponses = null;
                var batchRequests = new SharesDepositRequests
                {
                    deposits = batch
                };

                try
                {
                    var depositResponseTask = partnerApiClient.SendDepositRequestAsync(batchRequests);
                    depositResponseTask.Wait();
                    depositResponses = depositResponseTask.Result;
                }
                catch (Exception exception)
                {
                    this.logger.LogError(exception, "An error occurred attempting to send share deposit request");
                    continue;
                }

                if (depositResponses == null)
                {
                    this.logger.LogError("Unable to send shares deposit request. Bad API response");
                    continue;
                }

                foreach (DepositResponse response in depositResponses)
                {
                    if (!eventLogLkp.TryGetValue(response.LotId, out EMS_LONG_SHARES_EVENT_LOG entity))
                    {
                        continue;
                    }

                    var eventId = entity.EVENTID.ToInt();
                    entity.EVENTSTATUS = (response.Result == (int)ResultCodes.SUCCESSFUL) ? lotRequestedEventStatus : lotQueuedEventStatus;
                    entity.LASTMODDATETIME = DateTime.Now;

                    bool hasErrorDetails = response.ResultDetail != null && response.ResultDetail.Any();
                    if (response.Result == (int)ResultCodes.SUCCESSFUL && !hasErrorDetails)
                    {
                        this.longSharesLotRepository.UpdateLotStatus(entity.EMS_LONG_SHARES_LOT.LOTID, LotStatus.Pending);
                        // Add the lotid of the successful Deposit Request to depositLotIds 
                        successfulDepositLotIds.Add(entity.LOTID);
                    }
                    else
                    {
                        if (hasErrorDetails)
                        {
                            response.ResultDetail.ForEach(e =>
                            {
                                // Add the resultdetails into the ems_long_shares_event_error
                                this.longSharesRepository.CreateLongSharesEventError(response.LotId, eventId, e);
                            });
                        }
                        else
                        {
                            this.longSharesRepository.CreateLongSharesEventError(response.LotId, eventId, (int)ConfirmationError.UNKNOWN);
                        }
                    }
                }
                // Save each chunk
                dbContext.SaveChanges();
            }

            return successfulDepositLotIds;
        }

        [Trace]
        private DepositRequest GetSharesDepositRequest(EMS_LONG_SHARES_EVENT_LOG eventLog, int brokerId, string tickerSymbol)
        {
            string eqHolderAccNum = this.brokerRepository.GetAccountNumberAndAdvisorId(brokerId, eventLog.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.Value).AccountNumber;
            var depositReq = new DepositRequest
            {
                DepositID = eventLog.DEPOSITID.ToInt(),
                AccountNumber = eqHolderAccNum,
                LotId = eventLog.LOTID.ToInt(),
                TickerSymbol = tickerSymbol,
                NumberOfShares = eventLog.NUMBEROFSHARES,
                CostBasis = eventLog.COSTBASIS,
                AcquisitionDate = eventLog.DATEACQUIRED.Value,
                ShareSource = eventLog.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE,
                TaxSource = eventLog.TAXSOURCE,
                PurchaseSource = eventLog.PURCHASESOURCE
            };

            return depositReq;
        }

        [Trace]
        private List<decimal> ProcessQueuedRSSaleItems(IPartnerAPIClient partnerApiClient, decimal companyId, List<EMS_LONG_SHARES_EVENT_LOG> queuedEvents)
        {
            if (!queuedEvents.Any())
            {
                return new List<decimal>();
            }
            var errorEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);
            var completedEventStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed);

            var rsReleaseRequests = new List<RSReleaseRequest>();
            var completedRsRequests = new List<decimal>();
            var pendingLotStatus = longSharesEnumTranslator.TranslateLotStatus(LotStatus.Pending);
            int maxRetries = partnerApiClient.GetMaxApiRetries();

            // Get all Queued RS Sale Request Event with 'Pending' lot status 
            // Pending lot status means that the Shares Deposit has been requested.
            var queuedLsSaleEventsLkp = queuedEvents
                .Where(l => l.EMS_LONG_SHARES_LOT.COMPANYID == companyId
                    && l.EMS_LONG_SHARES_LOT.STATUS == pendingLotStatus)
                .ToDictionary(e => e.LOTID, e => e);

            foreach (var queuedEvent in queuedLsSaleEventsLkp.Values)
            {
                // Complete request RSSale request if sale/tax amount is zero,
                // and don't send API request.
                if (queuedEvent.SALEAMOUNT == 0)
                {
                    queuedEvent.EVENTSTATUS = completedEventStatus;
                    queuedEvent.LASTMODDATETIME = DateTime.Now;
                    completedRsRequests.Add(queuedEvent.LOTID);
                    continue;
                }

                // Process if retry count is less than MAXRETRYCOUNT
                if (queuedEvent.RETRYCOUNT < maxRetries)
                {
                    var rsReleaseReq = new RSReleaseRequest
                    {
                        LotId = queuedEvent.LOTID.ToInt(),
                        Amount = queuedEvent.SALEAMOUNT,
                        AmountType = queuedEvent.SALEAMOUNTUNITS
                    };
                    rsReleaseRequests.Add(rsReleaseReq);

                    queuedEvent.RETRYCOUNT += 1;
                }
                else
                {
                    queuedEvent.EVENTSTATUS = errorEventStatus;
                }
            }
            dbContext.SaveChanges();

            var rsSaleRequests = new RSSaleRequests
            {
                releases = rsReleaseRequests
            };

            // Send RS Sale Requests
            SendRSSaleRequestsAndUpdateStatus(partnerApiClient, rsSaleRequests, queuedLsSaleEventsLkp);
            return completedRsRequests;
        }

        [Trace]
        private List<decimal> SendRSSaleRequestsAndUpdateStatus(
            IPartnerAPIClient partnerApiClient,
            RSSaleRequests rsSaleRequests,
            Dictionary<decimal, EMS_LONG_SHARES_EVENT_LOG> queuedEventLotsLkp)
        {
            List<decimal> successfulLotSaleRequests = new List<decimal>();
            string requestedStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);
            string queuedStatus = longSharesEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

            if (rsSaleRequests == null || !rsSaleRequests.releases.Any())
            {
                this.logger.LogWarning("Unable to send RS Sale request. rsSaleRequests is null or empty");
                return successfulLotSaleRequests;
            }

            // Send RS Sale Requests in chunks
            List<RSSaleResponse> rsSaleResponses = null;
            int? maxBatchSize = partnerApiClient.GetMaxRequestBatchSize();
            foreach (var batch in this.SplitRequestsIntoBatches(rsSaleRequests.releases, maxBatchSize))
            {
                rsSaleResponses = null;
                RSSaleRequests batchRequests = new RSSaleRequests
                {
                    releases = batch
                };

                // Send RS Sale Requests
                try
                {
                    var rsSaleResponseTask = partnerApiClient.SendRSSaleRequestAsync(batchRequests);
                    rsSaleResponseTask.Wait();
                    rsSaleResponses = rsSaleResponseTask.Result;
                }
                catch (Exception exception)
                {
                    this.logger.LogError(exception, "An error occurred attempting to send RS Sale request");
                    continue;
                }

                if (rsSaleResponses == null)
                {
                    this.logger.LogError("Unable to send RS Sale request. Bad API response");
                    continue;
                }

                // Update the RS Sale Request event status to 'Requested'
                foreach (RSSaleResponse response in rsSaleResponses)
                {
                    if (!queuedEventLotsLkp.TryGetValue(response.LotId, out EMS_LONG_SHARES_EVENT_LOG lsEventLog))
                    {
                        continue;
                    }

                    var eventId = lsEventLog.EVENTID.ToInt();
                    lsEventLog.EVENTSTATUS = (response.Result == (int)ResultCodes.SUCCESSFUL) ? requestedStatus : queuedStatus;
                    lsEventLog.LASTMODDATETIME = DateTime.Now;

                    bool hasErrorDetails = response.ResultDetail != null && response.ResultDetail.Any();
                    if (response.Result == (int)ResultCodes.SUCCESSFUL)
                    {
                        successfulLotSaleRequests.Add(lsEventLog.LOTID);
                    }
                    else
                    {
                        if (hasErrorDetails)
                        {
                            response.ResultDetail.ForEach(e =>
                            {
                                // Add the resultdetails into the ems_long_shares_event_error
                                this.longSharesRepository.CreateLongSharesEventError(response.LotId, eventId, e);
                            });
                        }
                        else
                        {
                            this.longSharesRepository.CreateLongSharesEventError(response.LotId, eventId, (int)ConfirmationError.UNKNOWN);
                        }
                    }
                }
                // save each chunk
                dbContext.SaveChanges();
            }
            return successfulLotSaleRequests;
        }

        private DateTime GetMarketOpenInUtc(int offsetInMinutes)
        {
            var exchange = dbContext.EMS_STOCK_EXCHANGES
                .Where(e => e.EXCHANGEID.Equals("NYSE"))
                .Select(e => new 
                { 
                    MarketOpenTimeInEst = e.MARKETOPENTIME, 
                }).First();

            var ticks = exchange.MarketOpenTimeInEst.TimeOfDay.Ticks;
            var open = DateTime.Now.Date.AddTicks(ticks);
            var offset = open.IsDaylightSavingTime() ? -4 : -5;
            var openOffset = new DateTimeOffset(
                    new DateTime(open.Year, open.Month, open.Day, open.Hour, open.Minute, open.Second, open.Millisecond),
                    TimeSpan.FromHours(offset)
                );
            var marketOpenUtc = openOffset.UtcDateTime.AddMinutes(offsetInMinutes);
            return marketOpenUtc;
        }
    }
}
