using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.Features;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.PartnerIntegration;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class LongSharesRepository : SessionInfoRepository, ILongSharesRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IBrokerRepository _brokerRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;

        public LongSharesRepository(IOracleContext databaseContext, 
                                    IBrokerRepository brokerRepository,
                                    IPartnerIntegrationRepository partnerIntegrationRepository) : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
        }

        #region public methods
        public SharesDepositConfirmedResponse SharesDepositConfirmed(int userId, SharesDepositConfirmed bo)
        {
            var sharesDepositConfirmedResponse = new SharesDepositConfirmedResponse();
            sharesDepositConfirmedResponse.deposits = new List<DepositConfResult>();

            if (bo != null)
            {
                bo.deposits.ForEach(d =>
                {
                    // Process Deposit Confirmation
                    var depositConfResult = ProcessDepositConfirmation(userId, d);

                    // Add deposit result to shares deposit confirmation response
                    sharesDepositConfirmedResponse.deposits.Add(depositConfResult);
                });
            }

            return sharesDepositConfirmedResponse;
        }

        public int UpdateLots(int companyId, int userId, Lot bo)
        {
            int lotId = 0;

            try
            {
                var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                if (!brokerId.HasValue)
                {
                    throw new ArgumentNullException(nameof(brokerId));
                }

                // Check if lotid exists
                var lsLot = context.EMS_LONG_SHARES_LOTS.FirstOrDefault(a => a.LOTID == bo.LotId);
                if (bo.UpdateType == TransactionType.TransferOutOfPartnerAccount.ToString())
                {
                    if (lsLot == null)
                    {
                        throw new ArgumentNullException(nameof(bo.LotId), "Lot ID not found.");
                    }
                    else
                    {
                        // Get Shares Outstanding
                        decimal sharesOutstanding = GetSharesOutstanding((int)lsLot.LOTID, (decimal)lsLot.NUMBEROFSHARES);

                        // If shares Outstanding is < transfer out shares, throw an error.
                        if (sharesOutstanding < bo.NumberOfShares)
                        {
                            throw new ArgumentException(nameof(bo.NumberOfShares), "TransferOutOfPartnerAccount shares cannot be greater than shares outstanding.");
                        }
                    }
                }

                // Create LOT record for Transfer Into Partner Account
                if (lsLot == null)
                {
                    // Get EquityHolderID from ems_participant_advisor 
                    // using brokerid and accountnumber
                    int equityHolderId = GetEquityHolderId(brokerId, bo.AccountNumber);

                    // Get Security ID
                    var sec = context.BS__EMS_SECURITIES.
                              Where(s => s.TICKERSYMBOL == bo.TickerSymbol).
                              Select(s => new
                              {
                                  s.SECURITYID
                              }).OrderByDescending(s => s.SECURITYID).FirstOrDefault();

                    var securityId = (sec?.SECURITYID == null) ? 0 : (int)sec.SECURITYID;

                    // Create Long Shares Lot 
                    EMS_LONG_SHARES_LOT lot = new EMS_LONG_SHARES_LOT();
                    lotId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_lotid.nextval from dual").FirstOrDefault().ToInt();
                    lot.LOTID = lotId;
                    lot.LOTDATE = bo.TransactionDateTime;
                    lot.SECURITYID = securityId;
                    lot.COMPANYID = companyId;
                    lot.EQUITYHOLDERID = equityHolderId;
                    lot.ACQUISITIONSOURCE = bo.UpdateType;
                    lot.STATUS = LotStatus.Active.ToString();
                    lot.COSTBASIS = bo.CostBasis;
                    lot.NUMBEROFSHARES = bo.NumberOfShares;
                    lot.LASTMODUSERID = userId;
                    lot.LASTMODDATETIME = DateTime.Now;
                    context.EMS_LONG_SHARES_LOTS.Add(lot);
                    context.SaveChanges();
                }

                if (lsLot != null || bo.UpdateType == TransactionType.TransferOutOfPartnerAccount.ToString())
                {
                    // Set lotid
                    lotId = (int)lsLot.LOTID;

                    // Get the next long shares lot transaction id
                    int transId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_transid.nextval from dual").FirstOrDefault().ToInt();

                    // Create an entry in the ems_long_shares_transaction for Transfers only
                    EMS_LONG_SHARES_TRANSACTION lsTransaction = new EMS_LONG_SHARES_TRANSACTION();
                    lsTransaction.TRANSACTIONID = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_transid.nextval from dual").FirstOrDefault().ToInt();
                    lsTransaction.STATUS = TransactionStatus.Completed.ToString();
                    lsTransaction.TRANSACTIONSHARES = bo.NumberOfShares;
                    lsTransaction.TRANSACTIONTYPE = bo.UpdateType;
                    lsTransaction.LOTID = lotId;
                    lsTransaction.MARKETPRICE = bo.CostBasis;
                    lsTransaction.TRANSACTIONDATE = bo.TransactionDateTime;
                    lsTransaction.LASTMODUSERID = userId;
                    lsTransaction.LASTMODDATETIME = DateTime.Now;
                    context.EMS_LONG_SHARES_TRANSACTIONS.Add(lsTransaction);
                    context.SaveChanges();

                    // Update Lot Status by checking the SharesOutstanding
                    // If SharesOutstanding <= 0 then lotStatus = 'InActive', else it will be 'Active'
                    decimal sharesOutstanding = GetSharesOutstanding(lotId, (decimal)lsLot.NUMBEROFSHARES);

                    if (sharesOutstanding > 0)
                    {
                        lsLot.STATUS = LotStatus.Active.ToString();
                    }
                    else
                    {
                        lsLot.STATUS = LotStatus.InActive.ToString();
                    }
                    context.SaveChanges();
                }
                
            }
            catch (Exception ex)
            {
                // Set lotid to -1
                lotId = -1;

                //catch and log exception
                Log.Error("Failed to update lot - ", ex);

            }

            return lotId;
        }

        public LotDetails GetLotDetail(int companyId, string accountNumber)
        {
            var lotsDetail = new LotDetails();

            try
            {
                var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                if (!brokerId.HasValue)
                {
                    throw new ArgumentNullException(nameof(brokerId));
                }

                // Get EquityHolderID from ems_participant_advisor 
                // using brokerid and accountnumber
                int equityHolderId = GetEquityHolderId(brokerId, accountNumber);

                var predicate = PredicateBuilder.True<EMS_LONG_SHARES_LOT>();
                predicate = predicate.And(x => x.COMPANYID == companyId);
                predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);

                var holdingsList = QueryHoldings(predicate);
                lotsDetail = new LotDetails { Holdings = holdingsList };

            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get lot details - ", ex);
            }

            return lotsDetail;
        }

        public RSSalesConfirmationResponse RSSalesConfirmation(int userId, RSSalesConfirmationRequests bo)
        {
            var salesConfirmationResponse = new RSSalesConfirmationResponse();
            salesConfirmationResponse.confirmationResult = new List<RSSalesConfirmationResult>();

            if (bo != null)
            {
                bo.confirmations.ForEach(d =>
                {
                    var resultDetails = new List<int>();

                    try
                    {
                        // Validate SharesSold 
                        if (d.SharesSold <= 0)
                        {
                            // Add error code to resultDetails
                            resultDetails.Add((int)ConfirmationError.SHARES_SOLD_VALUE_ERR_MSG);
                        }

                        // Validate SalePrice
                        if (d.SalePrice <= 0)
                        {
                            // Add error code to resultDetails
                            resultDetails.Add((int)ConfirmationError.SALE_PRICE_VALUE_ERR_MSG);
                        }

                        var lsLot = context.EMS_LONG_SHARES_LOTS.FirstOrDefault(a => a.LOTID == d.LotId);
                        if (lsLot != null)
                        {
                            // Validate if RS Sale Request transaction exists
                            if (!IsLongSharesEventFound(d.LotId, TransactionType.RSSale.ToString(), TransactionStatus.Requested.ToString()))
                            {
                                // Add error code to resultDetails
                                resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_NOT_FOUND);
                            }

                            // Validate if RS Sale Request is already completed.
                            if (IsLongSharesEventFound(d.LotId, TransactionType.RSSale.ToString(), TransactionStatus.Completed.ToString()))
                            {
                                // Add error code to resultDetails
                                resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_COMPLETE);
                            }

                            if (resultDetails.Count <= 0)
                            {
                                // Create an entry in the ems_long_shares_event_log for the RSSalesConfirmation.
                                var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                                {
                                    EVENTTYPE = TransactionType.RSSale.ToString(),
                                    EVENTSTATUS = (d.RemainingSharesToBeSold == 0) ? TransactionStatus.Completed.ToString() : TransactionStatus.Confirmed.ToString(),
                                    SHARESSOLD = d.SharesSold,
                                    SALEPRICE = d.SalePrice,
                                    TRANSFERDATETIME = null,
                                    LASTMODUSERID = userId
                                };
                                int result = CreateLongSharesEventLog(lsLot, lsEventLog);
                                if (result == (int)ResultCodes.INTERNAL_SERVER_ERROR)
                                {
                                    resultDetails.Add((int)ConfirmationError.UNKNOWN);
                                }
                            }
                        }
                        else
                        {
                            // Add error code to resultDetails
                            resultDetails.Add((int)ConfirmationError.LOT_ID_NOT_FOUND);
                        }

                    }
                    catch (Exception ex)
                    {
                        // Add error code to resultDetails
                        resultDetails.Add((int)ConfirmationError.UNKNOWN);

                        //catch and log exception
                        Log.Error("Failed to update Long Shares RS Sale Confirmation - ", ex);
                    }

                    // Add the confirmation result to the RSSaleConfirmationResponse
                    salesConfirmationResponse.confirmationResult.Add(CreateRSSalesConfResultObject(d.LotId, resultDetails));
                });

                //save changes
                context.SaveChanges();
            }
            return salesConfirmationResponse;
        }

        public List<LongShare> GetEquityHolderLongshares(int equityHolderId)
        {
            var entities = context.EMS_LONG_SHARES_LOTS.Where(l => l.EQUITYHOLDERID == equityHolderId).Select(x => new LongShare()
            {
                LotId = (int)x.LOTID,
                AcquireDate = x.LOTDATE.Value,
                OriginalSharesAquired = (int)x.NUMBEROFSHARES,
                PurchasePrice = x.COSTBASIS.Value,
                ShareSource = x.ACQUISITIONSOURCE,
                SharesSold = (OracleFunctions.F_WRAP_GET_TRANSACTION_SHARES(x.LOTID, "LSSale") != null)? OracleFunctions.F_WRAP_GET_TRANSACTION_SHARES(x.LOTID, "LSSale") : 0,
                SharesAvailable = x.NUMBEROFSHARES - (OracleFunctions.F_WRAP_GET_TRANSACTION_SHARES(x.LOTID, "LSSale") != null ? OracleFunctions.F_WRAP_GET_TRANSACTION_SHARES(x.LOTID, "LSSale") : 0),
            });

            return entities.ToList();
        }

        public void QueueLotsForProcessing()
        {
            //Get all long shares lots with status of 'Created' for OptionExercise source only
            IQueryable<EMS_LONG_SHARES_LOT> entities = context.EMS_LONG_SHARES_LOTS
                .Where(n => n.STATUS == LotStatus.Created.ToString()
                         && n.ACQUISITIONSOURCE == LotSource.OptionExercise.ToString()
                         && !context.EMS_LONG_SHARES_EVENT_LOG.Any(l => l.LOTID == n.LOTID
                                                                     && l.EVENTTYPE == TransactionType.Deposit.ToString()
                                                                     && l.EVENTSTATUS == TransactionStatus.Queued.ToString()));

            foreach (EMS_LONG_SHARES_LOT entity in entities)
            {
                try
                {
                    // Queue Long Shares Lot Deposit Transaction
                    QueueLongSharesLots(entity, TransactionType.Deposit.ToString());
                    entity.STATUS = LotStatus.Queued.ToString();
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Hangfire: Unable to queue lot {0} for processing", entity.LOTID), ex);
                }

                context.SaveChanges();
            }
        }

        public void ProcessQueuedLotTransactions()
        {
            var partners = context.EMS_FEATURE_PARTNERS
                .Join(context.PARTINT_PARTNERS,
                    fp => fp.PARTNERID,
                    pp => pp.PARTNERID,
                    (fp, pp) => new {
                        featurecode = fp.EMS_FEATURE.FEATURECODE,
                        enabled = fp.ENABLED,
                        partnerId = pp.PARTNERID,
                        companyId = pp.COMPANYID
                    })
                .Where(fp => fp.featurecode == FeatureCode.LongShares.ToString()
                        && fp.enabled == "Y")
                .ToList();

            if (partners != null)
            {
                partners.ForEach(p =>
                {
                    try
                    {
                        // Get the ParnerDictionary records for Long Shares
                        var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(p.partnerId.ToInt());
                        if (partnerDictionary != null)
                        {
                            // Create an instance of the PatnerAPIClient
                            var partnerApiClient = new PartnerAPIClient(partnerDictionary, p.partnerId.ToInt(), p.companyId.ToInt());

                            // Get all partner issuer
                            var issuers = context.PARTINT_ISSUERS.Where(i => i.PARTNERID == partnerApiClient._partnerId).ToList();

                            // Process queued requests per partner issuer.
                            foreach (var issuer in issuers)
                            {
                                // Get all Queued Shares Deposit Request Event for Option Exercises
                                var entities = context.EMS_LONG_SHARES_EVENT_LOG
                                    .Where(l => l.EVENTSTATUS == TransactionStatus.Queued.ToString()
                                             && l.EVENTTYPE == TransactionType.Deposit.ToString()
                                             && l.EMS_LONG_SHARES_LOT.COMPANYID == issuer.COMPANYID
                                             && l.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE == LotSource.OptionExercise.ToString())
                                    .OrderBy(l => l.EVENTID)
                                    .ToList();

                                // Process all queued shares deposit transactions for Option Exercises 
                                ProcessQueuedSharesDepositItems(partnerApiClient, issuer.COMPANYID.ToInt(), entities);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(string.Format("Hangfire: Unable to Process Queued Lot Transactions for partner {0}", p.partnerId), ex);
                    }
                });
            }
        }

        public List<LongSharesLot> GetLongShares(int companyId, int roleId)
        {
            try
            {
                return this.GetLongSharesRaw(companyId, roleId, null).ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long shares list.", ex);
            }
            return new List<LongSharesLot>();
        }
        public List<LongSharesLot> GetLongSharesForEquityHolder(int companyId, int roleId, int equityHolderId)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    return new List<LongSharesLot>();
                }
                return this.GetLongSharesRaw(companyId, roleId, equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long shares list.", ex);
            }
            return new List<LongSharesLot>();
        }
        public LongSharesLotDetail GetLongSharesDetailForEquityHolder(int companyId, int roleId, int equityHolderId, int lotId)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    return null;
                }

                LongSharesLotDetail longShareDetail = GetLotDetailsRaw(companyId, roleId, equityHolderId, lotId);
                return longShareDetail;
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long share details.", ex);
            }

            return null;
        }
        public LongSharesLotDetail GetLongSharesLotDetail(int companyId, int roleId, int lotId)
        {
            var longSharesLotDetail = new LongSharesLotDetail();

            try
            {
                longSharesLotDetail = this.GetLotDetailsRaw(companyId, roleId, null, lotId);
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long shares transaction detail.", ex);
            }
            return longSharesLotDetail;
        }

        public IEnumerable<LotTransactionDetails> GetLotTransactions(int lotId, int equityHolderId, int companyId)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    return Enumerable.Empty<LotTransactionDetails>();
                }

                return this.GetLotTransactionDetailsRaw(lotId, equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long share transactions", ex);
            }

            return Enumerable.Empty<LotTransactionDetails>();
        }

        public void CreateSharesDepositRequest(int companyId, List<int> lotIds)
        {
            var rsSaleLotIds = new List<int>();

            foreach (int lotId in lotIds)
            {
                try
                {
                    var lot = context.EMS_LONG_SHARES_LOTS.Where(l => l.LOTID == lotId).FirstOrDefault();
                    if (lot != null)
                    {
                        // Queue Long Shares Lot Deposit Transaction
                        QueueLongSharesLots(lot, TransactionType.Deposit.ToString());
                        lot.STATUS = LotStatus.Queued.ToString();

                        // If Acquisition source is RSRelease and Tax Payment Method = STC
                        // Queue long shares lot RSSale Transaction 
                        if (lot.ACQUISITIONSOURCE == "RSRelease"
                        && lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == "STC")
                        {
                            QueueLongSharesLots(lot, TransactionType.RSSale.ToString());
                            rsSaleLotIds.Add(lot.LOTID.ToInt());
                        }
                    }
                    // Save Changes
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Unable to manually queue lot {0} for processing", lotId), ex);
                }
            }

            // Get Partner Info
            var partner = GetPartner(companyId);
            if (partner != null)
            {
                // Get the ParnerDictionary records for Long Shares
                var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partner.PARTNERID.ToInt());
                if (partnerDictionary != null)
                {
                    // Create an instance of the PatnerAPIClient
                    var partnerApiClient = new PartnerAPIClient(partnerDictionary, partner.PARTNERID.ToInt(), partner.COMPANYID.ToInt());

                    // Get all Queued Shares Deposit Request Event found in the list of lotIds
                    var entities = context.EMS_LONG_SHARES_EVENT_LOG
                        .Where(l => l.EVENTSTATUS == TransactionStatus.Queued.ToString()
                                 && l.EVENTTYPE == TransactionType.Deposit.ToString()
                                 && l.EMS_LONG_SHARES_LOT.COMPANYID == companyId
                                 && lotIds.Contains(l.LOTID.ToInt()))
                        .OrderBy(l => l.EVENTID)
                        .ToList();

                    // Process all queued Shares Deposit Requests
                    ProcessQueuedSharesDepositItems(partnerApiClient, companyId, entities);

                    // Process all queued RS Sale Requests
                    ProcessQueuedRSSaleItems(partnerApiClient, companyId, rsSaleLotIds);
                }
            }
        }

        public bool UpdateLots(int companyId, List<int> lotIds)
        {
            var result = true;
            var updateLotRequests = new List<UpdateLot>();

            foreach (var lotId in lotIds)
            {
                // Get Lot Sale Information
                var sales = context.EMS_LONG_SHARES_SALE_LOT
                    .Where(s => s.LOTID == lotId
                             && (s.EMS_LONG_SHARES_SALE.STATUS == SaleStatus.Sold.ToString()
                             ||  s.EMS_LONG_SHARES_SALE.STATUS == SaleStatus.Filled.ToString()))
                    .ToList();
                if (sales != null)
                {
                    foreach (var sale in sales)
                    {
                        try
                        {
                            var updLot = new UpdateLot();
                            updLot.LotId = sale.LOTID.ToInt();
                            updLot.OrderId = sale.EMS_LONG_SHARES_SALE.FIXORDERID.ToInt();
                            updLot.Shares = sale.SHARES.ToInt();
                            updateLotRequests.Add(updLot);

                            // Get the lot information
                            var lot = context.EMS_LONG_SHARES_LOTS.Where(l => l.LOTID == sale.LOTID).FirstOrDefault();

                            // Create an entry in the ems_long_shares_event_log with status 'Requested'
                            var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                            {
                                EVENTTYPE = TransactionType.UpdateLot.ToString(),
                                EVENTSTATUS = TransactionStatus.Requested.ToString(),
                                NUMBEROFSHARES = sale.SHARES.Value,
                                TRANSFERDATETIME = null,
                                LASTMODUSERID = 0
                            };
                            CreateLongSharesEventLog(lot, lsEventLog);
                            context.SaveChanges();

                        }
                        catch (Exception ex)
                        {
                            //catch and log exception
                            Log.Error(string.Format("Failed to create updateLots request for lotid - {0}", sale.LOTID), ex);
                        }
                    }
                }
            }

            // Check if there are updateLotRequests records to be sent 
            if (updateLotRequests.Count > 0)
            {
                try
                {
                    // Get Partner Info
                    var partner = GetPartner(companyId);
                    if (partner != null)
                    {
                        // Get the ParnerDictionary records for Long Shares
                        var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partner.PARTNERID.ToInt());
                        if (partnerDictionary != null)
                        {
                            // Create an instance of the PatnerAPIClient
                            var partnerApiClient = new PartnerAPIClient(partnerDictionary, partner.PARTNERID.ToInt(), partner.COMPANYID.ToInt());
                            SendUpdateLotRequests(partnerApiClient, updateLotRequests);
                        }
                    }
                }
                catch (Exception ex)
                {
                    result = false;

                    //catch and log exception
                    Log.Error("Failed to send updateLots request - ", ex);
                }
            }

            return result;
        }
        #endregion

        #region Public non-interface methods
        public decimal CalculateSharesAvailableForSale(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesTransferedOut)
        {
            return (lotShares + sharesTransferedInto) - (sharesSold + sharesTransferedOut);
        }

        public decimal CalculateSharesSoldOrTransfered(decimal lotShares, decimal sharesTransferedOut)
        {
            return lotShares + sharesTransferedOut;
        }

        public string GetLotSourceId(string source, decimal? pp, string op, string grantNum, string awardNum)
        {
            switch (source)
            {
                case "ESPP":
                    if (string.IsNullOrEmpty(op) || !pp.HasValue) { return null; }
                    return $"OP{op}PP{pp}";

                case "OptionExercise":
                    return grantNum;

                case "RSRelease":
                    return awardNum;

                default:
                    return null;
            }
        }
        #endregion

        #region private methods
        private decimal GetSharesOutstanding(int lotId, decimal lotNumberOfShares)
        {
            decimal sharesOutstanding = lotNumberOfShares;

            decimal totSalePending = GetTotalLSSaleByTransactionStatus(
                                                    lotId,
                                                    TransactionStatus.Requested.ToString());

            decimal totSaleCompleted = GetTotalLSSaleByTransactionStatus(
                                                    lotId,
                                                    TransactionStatus.Completed.ToString());

            decimal totSharesTransferredIn = GetTotalSharesTransferred(lotId, TransactionType.TransferIntoPartnerAccount.ToString());

            decimal totSharesTransferredOut = GetTotalSharesTransferred(lotId, TransactionType.TransferOutOfPartnerAccount.ToString());

            decimal totalTxnShares = totSalePending + totSaleCompleted + totSharesTransferredOut;

            decimal totalLotShares = lotNumberOfShares + totSharesTransferredIn;

            sharesOutstanding = totalLotShares - totalTxnShares;

            return sharesOutstanding;
        }

        private int GetEquityHolderId(int? brokerId, string accountNumber)
        {
            // Get EquityHolderID from ems_participant_advisor 
            // using brokerid and accountnumber
            var pa1 = new OracleParameter("ACCOUNTNUMBER", accountNumber);
            var pa2 = new OracleParameter("BROKERID", brokerId);
            var parameters = new object[] { pa1, pa2 };
            int equityHolderId =
                context.Database.SqlQuery<int>(
                    @"select pa.equityholderid 
                        from ems_participant_advisor pa 
                       where pa.accountnumber = crypt(:ACCOUNTNUMBER) 
                         and pa.brokerid = :BROKERID",
                    parameters).FirstOrDefault();

            return equityHolderId;
        }

        private string GetLSSaleTransactionSharesQuery(string transactionStatus)
        {
            string txnSharesSql = $@"select nvl(sum(lst.transactionshares), 0) 
                                      from ems_long_shares_transaction lst 
                                     where lst.lotid = :PLOTID 
                                       and lst.transactiontype = :PTRANSACTIONTYPE
                                       and lst.status = :PTRANSACTIONSTATUS
                                       and lst.fixorderid";
            txnSharesSql += (transactionStatus == TransactionStatus.Completed.ToString()) ? " in " : " not in ";
            txnSharesSql += @"(select lstc.fixorderid 
                                 from ems_long_shares_transaction lstc 
                                where lstc.lotid = :CLOTID 
                                  and lstc.transactiontype = :CTRANSACTIONTYPE
                                  and lst.status = :CTRANSACTIONSTATUS)";
            return txnSharesSql;
        }

        private decimal GetTotalLSSaleByTransactionStatus(int lotId, string transactionStatus)
        {
            decimal totalShares = 0;

            try
            {
                var p1 = new OracleParameter("PLOTID", lotId);
                var p2 = new OracleParameter("PTRANSACTIONTYPE", TransactionType.LSSale.ToString());
                var p3 = new OracleParameter("PTRANSACTIONSTATUS", TransactionStatus.Requested.ToString());
                var p4 = new OracleParameter("CLOTID", lotId);
                var p5 = new OracleParameter("CTRANSACTIONTYPE", TransactionType.LSSale.ToString());
                var p6 = new OracleParameter("CTRANSACTIONSTATUS", TransactionStatus.Completed.ToString());

                var parameters = new object[] { p1, p2, p3, p4, p5, p6 };
                totalShares =
                    context.Database.SqlQuery<decimal>(GetLSSaleTransactionSharesQuery(transactionStatus), parameters).FirstOrDefault();
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get " + transactionStatus + " total shares - ", ex);
            }

            return totalShares;
        }

        private decimal GetTotalSharesTransferred(int lotId, string transactionType)
        {
            decimal totalSharesWithdrawn = 0;

            try
            {
                totalSharesWithdrawn = context.EMS_LONG_SHARES_TRANSACTIONS
                                              .Where(e => e.LOTID == lotId
                                                       && e.TRANSACTIONTYPE == transactionType)
                                              .Sum(e => e.TRANSACTIONSHARES).Value;
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get total shares withdrawn - ", ex);
            }

            return totalSharesWithdrawn;
        }

        private List<Holding> QueryHoldings(Expression<Func<EMS_LONG_SHARES_LOT, bool>> predicate)
        {
            var entities = context.EMS_LONG_SHARES_LOTS.AsExpandable().Where(predicate).Select(x => new
            {
                x.LOTID,
                x.LOTDATE,
                x.NUMBEROFSHARES,
                x.COSTBASIS,
                x.STATUS
            }).OrderBy(x => x.LOTID);

            var lots = new List<Holding>();
            foreach (var entity in entities.ToList())
            {
                var lotDetail = new Holding();
                lotDetail.LotID = (int)entity.LOTID;
                lotDetail.CreationDate = (DateTime)entity.LOTDATE;
                lotDetail.OriginalShares = (int)entity.NUMBEROFSHARES;
                lotDetail.SharesSold = (int)GetTotalLSSaleByTransactionStatus(lotDetail.LotID,
                                                           TransactionStatus.Completed.ToString());
                lotDetail.SalesPending = (int)GetTotalLSSaleByTransactionStatus(lotDetail.LotID,
                                                           TransactionStatus.Requested.ToString());

                lotDetail.DepositsPending = (("Active, InActive").Contains(entity.STATUS)) ? 0 : (int)entity.NUMBEROFSHARES;
                lotDetail.SharesTransferredOut = (int)GetTotalSharesTransferred(lotDetail.LotID, TransactionType.TransferOutOfPartnerAccount.ToString());
                lotDetail.SharesActive = (entity.STATUS != "Active") ? 0 : (lotDetail.OriginalShares -
                                                                           (lotDetail.SharesSold +
                                                                            lotDetail.SalesPending +
                                                                            lotDetail.SharesTransferredOut));
                lotDetail.CostBasis = (decimal)entity.COSTBASIS;
                lotDetail.Transactions = GetLotTransactions(lotDetail.LotID);
                lots.Add(lotDetail);
            }

            return lots;
        }

        private List<Transaction> GetLotTransactions(int lotId)
        {
            var entities = context.EMS_LONG_SHARES_TRANSACTIONS.Where(a => a.LOTID == lotId)
                                                               .OrderByDescending(a => a.TRANSACTIONID)
                                                               .ToList();

            var transactions = new List<Transaction>();
            foreach (var entity in entities)
            {
                var txn = new Transaction();
                txn.TransactionDate = (DateTime)entity.TRANSACTIONDATE;
                txn.FIXOrderId = (int)(entity.FIXORDERID ?? 0);
                txn.NumberOfShares = (int)entity.TRANSACTIONSHARES;
                txn.TransactionType = entity.TRANSACTIONTYPE;
                transactions.Add(txn);
            }
            return transactions;
        }

        private int CreateLongSharesEventLog(EMS_LONG_SHARES_LOT lot, EMS_LONG_SHARES_EVENT_LOG lsEventLog)
        {
            int result = 0;

            try
            {
                var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_LONG_SHARES_EVENT_LOG.NEXTVAL FROM DUAL");
                lsEventLog.EVENTID = key.FirstOrDefault();
                lsEventLog.EVENTDATE = DateTime.Now;
                lsEventLog.LOTID = lot.LOTID;
                lsEventLog.DATEACQUIRED = lot.LOTDATE.Value;
                lsEventLog.LASTMODDATETIME = DateTime.Now;

                if (lsEventLog.EVENTTYPE == TransactionType.Deposit.ToString())
                {
                    lsEventLog.NUMBEROFSHARES = lot.NUMBEROFSHARES.Value;
                    lsEventLog.COSTBASIS = lot.COSTBASIS.Value;
                    lsEventLog.TAXFUNDAMOUNT = GetTaxFundingAmount(lot);
                    lsEventLog.EXERCISEFUNDAMOUNT = GetExerciseFundingAmount(lot);
                    if (lsEventLog.EVENTSTATUS == TransactionStatus.Queued.ToString())
                    {
                        lsEventLog.DEPOSITID = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_LONG_SHARES_DEPOSIT_ID.NEXTVAL FROM DUAL").FirstOrDefault();
                    }                    
                }
                else if (lsEventLog.EVENTTYPE == TransactionType.RSSale.ToString())
                {
                    lsEventLog.COVERAMOUNT = GetTaxFundingAmount(lot, lsEventLog.EVENTTYPE);
                }

                context.EMS_LONG_SHARES_EVENT_LOG.Add(lsEventLog);

                // Set result to 200 (Successful)
                result = (int)ResultCodes.SUCCESSFUL;
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to create event log for long shares - ", ex);

                // Set result to 500 (Internal Server Error)
                result = (int)ResultCodes.INTERNAL_SERVER_ERROR;
            }

            return result;
        }

        private decimal GetTotalSharesConfirmed(int lotid, string eventType, string eventStatus)
        {
            decimal totalShares = 0;

            try
            {
                totalShares = context.EMS_LONG_SHARES_EVENT_LOG
                                     .Where(e => e.LOTID == lotid
                                              && e.EVENTTYPE == eventType
                                              && e.EVENTSTATUS == eventStatus)
                                     .Sum(e => e.NUMBEROFSHARES);
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get confirmed " + eventType + " total shares - ", ex);
            }

            return totalShares;
        }

        private bool IsLongSharesEventFound(int lotid, string eventType, string eventStatus, int depositId = 0)
        {
            int recordCount = 0;

            try
            {

                recordCount = context.EMS_LONG_SHARES_EVENT_LOG.Count(y => y.LOTID == lotid
                                                                        && y.EVENTTYPE == eventType
                                                                        && y.EVENTSTATUS == eventStatus
                                                                        && (depositId == 0 || y.DEPOSITID == depositId));
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to check if event is found - ", ex);
            }

            return (recordCount > 0) ? true : false;
        }

        private RSSalesConfirmationResult CreateRSSalesConfResultObject(int lotId, List<int> resultDetail)
        {
            var RSSalesConfResult = new RSSalesConfirmationResult();

            RSSalesConfResult.LotId = lotId;
            RSSalesConfResult.Result = (resultDetail.Count == 0) ? (int)ResultCodes.SUCCESSFUL : (resultDetail.Contains((int)ConfirmationError.UNKNOWN) ? (int) ResultCodes.INTERNAL_SERVER_ERROR : (int) ResultCodes.BAD_REQUEST); 
            RSSalesConfResult.ResultDetail = resultDetail;

            return RSSalesConfResult;
        }

        private void QueueLongSharesLots(EMS_LONG_SHARES_LOT lot, string eventType)
        {
            // Create an entry in the ems_long_shares_event_log with status 'Queued'
            var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
            {
                EVENTTYPE = eventType,
                EVENTSTATUS = TransactionStatus.Queued.ToString(),
                TRANSFERDATETIME = null,
                LASTMODUSERID = 0
            };
            CreateLongSharesEventLog(lot, lsEventLog);
        }

        private string GetTickerSymbol(int companyId)
        {
            var company = context.BS__EMS_COMPANIES
                                     .Where(c => c.COMPANYID == companyId)
                                     .Select(c => new { c.TICKERSYMBOL }).FirstOrDefault();
            return company.TICKERSYMBOL;
        }

        private int GetBrokerId(int companyId)
        {
            var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
            var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
            if (!brokerId.HasValue)
            {
                return 0;
            }
            return brokerId.Value;
        }

        private string GetAccountNumber(int brokerId, decimal equityHolderId)
        {
            // Get AccountNumber from ems_participant_advisor 
            // using brokerid and equityholderid
            var pa1 = new OracleParameter("EQUITYHOLDERID", equityHolderId);
            var pa2 = new OracleParameter("BROKERID", brokerId);
            var parameters = new object[] { pa1, pa2 };
            string accountNumber =
                context.Database.SqlQuery<string>(
                    @"select f_decrypt(pa.accountnumber)  
                        from ems_participant_advisor pa  
                       where pa.equityholderid = :EQUITYHOLDERID 
                         and pa.brokerid = :BROKERID",
                    parameters).FirstOrDefault();

            return accountNumber;
        }

        private decimal GetTaxFundingAmount(EMS_LONG_SHARES_LOT lot, string eventType = null)
        {
            decimal taxFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == "OptionExercise")
            {
                var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES
                                      .Where(e => e.EXERCISEID == lot.EXERCISEID)
                                      .Select(e => new
                                      {
                                          TaxPaymentMethod = e.TAXPAYMENTMETHOD,
                                          TaxFundingAmount = OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(e.EXERCISEID, "OptionExercise")
                                      }).FirstOrDefault();

                taxFundingAmount = (exercise.TaxPaymentMethod == "ACCOUNT") ? exercise.TaxFundingAmount : 0;

            }
            else if (lot.ACQUISITIONSOURCE == "RSRelease")
            {
                var rstaxevent = context.EMS_RS_TAXABLE_EVENTS
                                      .Where(e => e.RSTAXABLEEVENTID == lot.RSTAXABLEEVENTID)
                                      .Select(e => new
                                      {
                                          TaxPaymentMethod = e.TAXPAYMENTMETHOD,
                                          TaxFundingAmount = 
                                          OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(e.RSTAXABLEEVENTID,
                                                  e.RSTAXEVENTTYPECODE == "83b" 
                                                                        ? "83bElection"
                                                                        : e.RSTAXEVENTTYPECODE == "NV"
                                                                        ? "FullRSTax"
                                                                        : e.RSTAXEVENTTYPECODE == "DV"
                                                                        ? "RSTaxAtDeferral"
                                                                        : e.RSTAXEVENTTYPECODE == "DR"
                                                                        ? "RSTaxAtRelease"
                                                                        : e.RSTAXEVENTTYPECODE)
                                      }).FirstOrDefault();

                taxFundingAmount = (string.IsNullOrEmpty(eventType) ? ((rstaxevent.TaxPaymentMethod == "ACCOUNT") ? rstaxevent.TaxFundingAmount : 0)
                                                                    : ((rstaxevent.TaxPaymentMethod == "STC") ? rstaxevent.TaxFundingAmount : 0));          
            }

            return taxFundingAmount;
        }

        private decimal GetExerciseFundingAmount(EMS_LONG_SHARES_LOT lot)
        {
            decimal exerciseFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == "OptionExercise"
            &&  lot.BS__EMS_STOCK_OPTION_EXERCISE.TAXPAYMENTMETHOD == "ACCOUNT")
            {
                exerciseFundingAmount = lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESEXERCISED * lot.BS__EMS_STOCK_OPTION_EXERCISE.BS__EMS_OPTION_GRANT.GRANTPRICE.Value;
            }

            return exerciseFundingAmount;
        }

        private void ProcessQueuedSharesDepositItems(PartnerAPIClient partnerApiClient, int companyId, List<EMS_LONG_SHARES_EVENT_LOG> entities)
        {
            var depositRequests = new List<DepositRequest>();

            // Process queued shares deposit items
            foreach (var entity in entities)
            {
                // Process if retry count is less than MAXRETRYCOUNT
                if (entity.RETRYCOUNT < partnerApiClient._apiMaxRetryCount)
                {
                    var depositReq = GetSharesDepositRequest(entity);
                    if (depositReq.DepositID > 0)
                    {
                        depositRequests.Add(depositReq);
                    }
                    entity.RETRYCOUNT += 1;
                }
                else
                {
                    entity.EVENTSTATUS = TransactionStatus.Error.ToString();
                    UpdateLotStatus(entity.LOTID.ToInt(), LotStatus.RequestFailed.ToString());
                }
                context.SaveChanges();
            }
            SendSharesDepositRequests(partnerApiClient, companyId, depositRequests);
        }

        private async Task<List<DepositResponse>> SendSharesDepositRequestAsync(PartnerAPIClient partnerApiClient, SharesDepositRequests sharesDepositRequests)
        {
            var jsonRequest = JsonConvert.SerializeObject(sharesDepositRequests);
            var depositResponse = await partnerApiClient.SendDepositRequestAsync<List<DepositResponse>>(jsonRequest);
            return depositResponse;
        }

        private bool LongSharesFeatureEnabledForParticipant(int companyId)
        {
            bool enabled = context.EMS_COMPANY_EXTENDED
                .AsNoTracking()
                .Where(ce => ce.COMPANYID == companyId && ce.PPT_PRT_SHOWLONGSHARES.ToUpper() == "Y")
                .Join(
                    context.EMS_FEATURE_PARTNER_ISSUERS.AsNoTracking().Where(fpi => fpi.ENABLED.ToUpper() == "Y"),
                    ce => ce.COMPANYID,
                    fpi => fpi.COMPANYID,
                    (ce, fpi) => fpi
                )
                .Join(
                    context.EMS_FEATURE_PARTNERS.AsNoTracking().Where(fp => fp.ENABLED.ToUpper() == "Y"),
                    fpi => new { fpi.FEATUREID, fpi.PARTNERID },
                    fp => new { fp.FEATUREID, fp.PARTNERID },
                    (fpi, fp) => fp.FEATUREID
                )
                .Join(
                    context.EMS_FEATURES.AsNoTracking().Where(f => f.FEATURECODE.ToUpper() == "LONGSHARES"),
                    fp => fp,
                    f => f.FEATUREID,
                    (fp, f) => true
                )
                .FirstOrDefault();

            return enabled;
        }

        private List<LongSharesLot> GetLongSharesRaw(int companyId, int roleId, int? equityHolderId)
        {
            var lotsWithMeta = GetLotDataWithMetaQry()
                .Join(
                    this.context.EMS_EQUITYHOLDERS.AsNoTracking(),
                    qry => qry.Lot.EQUITYHOLDERID,
                    eq => eq.EQUITYHOLDERID,
                    (qry, eq) => new
                    {
                        eq.EQUITYHOLDERCODE,
                        qry
                    }
                )
                .Join(
                    this.context.BS__EMS_SECURITIES.AsNoTracking(),
                    x => x.qry.Lot.SECURITYID,
                    s => s.SECURITYID,
                    (x, s) => new
                    {
                        x.qry,
                        x.EQUITYHOLDERCODE,
                        s.SECURITYNAME,
                        x.qry.Lot
                    }
                )
                .Where(x => x.Lot.COMPANYID == companyId && (equityHolderId == null || x.Lot.EQUITYHOLDERID == equityHolderId))
                .Select(x => new LongSharesLot
                {
                    lotid = (int)x.Lot.LOTID,
                    costbasis = x.Lot.COSTBASIS ?? 0,
                    equityholdercode = x.EQUITYHOLDERCODE,
                    grantpricepaymentmethod = x.qry.GrantPayMethod,
                    granttype = x.qry.GrantType,
                    lotdate = x.Lot.LOTDATE,
                    name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.Lot.EQUITYHOLDERID ?? 0, "H", companyId, roleId),
                    numberofshares = x.Lot.NUMBEROFSHARES ?? 0,
                    securityname = x.SECURITYNAME,
                    sourceevent = x.Lot.ACQUISITIONSOURCE,
                    status = x.Lot.STATUS,
                    taxpaymentmethod = x.qry.TaxPayMethod,
                    purchasePeriodNumber = x.qry.PurchasePeriodNum,
                    offeringPeriodNumber = x.qry.OfferingPeriodNum,
                    grantNumber = x.qry.GrantNumber,
                    awardNumber = x.qry.AwardNumber,

                    // calculated in memory
                    availableshares = 0,
                    sharessold = 0,
                    sharesSoldOrTransfered = 0,
                    transferInPartner = 0,
                    transferOutPartner = 0,
                    sourceid = null
                })
                .OrderByDescending(x => x.lotdate)
                .ToList();

            // in-memory calculations
            var lotIds = lotsWithMeta.Select(l => (decimal)l.lotid).ToArray();
            var lkp = GetLotTransactionSharesLkp(null, lotIds);
            var awardTrans = new AwardEnumTranslator();
            foreach (var dto in lotsWithMeta)
            {
                if (!string.IsNullOrEmpty(dto.granttype))
                {
                    dto.granttype = awardTrans.TranslateAwardType(dto.granttype).ToString();
                }

                dto.sourceid = this.GetLotSourceId(dto.sourceevent, dto.purchasePeriodNumber, dto.offeringPeriodNumber, dto.grantNumber, dto.awardNumber);

                if (lkp.TryGetValue((decimal)dto.lotid, out Dictionary<string, decimal> trx)) {
                    dto.sharessold = trx.TryGetValue("sale", out decimal saleShares) ? saleShares : 0;
                    dto.transferOutPartner = trx.TryGetValue("TransferOutOfPartnerAccount", out decimal outShares) ? outShares : 0;
                    dto.transferInPartner = trx.TryGetValue("TransferIntoPartnerAccount", out decimal inShares) ? inShares : 0;
                }

                dto.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(dto.sharessold, dto.transferOutPartner);
                dto.availableshares = this.CalculateSharesAvailableForSale(dto.numberofshares, dto.transferInPartner, dto.sharessold, dto.transferOutPartner);
            }
            return lotsWithMeta;
        }

        private IQueryable<LotWithMeta> GetLotDataWithMetaQry()
        {
            var exercisesAndGrants = this.context.BS__EMS_STOCK_OPTION_EXERCISES.AsNoTracking()
                .Join(
                    this.context.BS__EMS_OPTION_GRANTS.AsNoTracking(),
                    ex => ex.GRANTID,
                    g => g.GRANTID,
                    (exercise, grant) => new { exercise, grant }
                );
            var rsEventsAndAwards = this.context.EMS_RS_TAXABLE_EVENTS.AsNoTracking()
                .Join(
                    this.context.EMS_RS_AWARDS.AsNoTracking(),
                    rte => rte.RSAWARDID,
                    r => r.RSAWARDID,
                    (rsEvent, rsAward) => new { rsEvent, rsAward }
                );
            var esppAndPeriods = this.context.ESPP_EMPLOYEE_TRANSACTIONS.AsNoTracking()
                .Join(
                    this.context.ESPP_PURCHASE_PERIODS.AsNoTracking(),
                    espp => espp.PURCHASEPERIODID,
                    pp => pp.PURCHASEPERIODID,
                    (espp, pp) => new
                    {
                        espp.EMPLOYEETRANSACTIONID,
                        pp.PURCHASEPERIODNUM,
                        pp.OFFERINGPERIODID
                    }
                ).
                Join(
                    this.context.ESPP_OFFERING_PERIODS.AsNoTracking(),
                    x => x.OFFERINGPERIODID,
                    op => op.OFFERINGPERIODID,
                    (x, op) => new
                    {
                        x.EMPLOYEETRANSACTIONID,
                        x.PURCHASEPERIODNUM,
                        op.OFFERINGPERIODNUM
                    }
                );

            var lotWithMeta = this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .LeftJoin(
                    exercisesAndGrants,
                    l => l.EXERCISEID,
                    eg => eg.exercise.EXERCISEID,
                    (lot, eg) => new
                    {
                        lot,
                        exercise = eg == null ? null : eg.exercise,
                        grant = eg == null ? null : eg.grant
                    }
                )
                .LeftJoin(
                    esppAndPeriods,
                    x => x.lot.EMPLOYEETRANSACTIONID,
                    espp => espp.EMPLOYEETRANSACTIONID,
                    (x, espp) => new
                    {
                        x.lot,
                        x.exercise,
                        x.grant,
                        op = espp == null ? null : espp.OFFERINGPERIODNUM,
                        pp = espp == null ? null : espp.PURCHASEPERIODNUM
                    }
                )
                .LeftJoin(
                    rsEventsAndAwards,
                    x => x.lot.RSTAXABLEEVENTID,
                    r => r.rsEvent.RSTAXABLEEVENTID,
                    (x, r) => new LotWithMeta
                    {
                        Lot = x.lot,
                        GrantType = x.grant != null ? x.grant.OPTIONTYPECODE : r != null && r.rsAward != null ? r.rsAward.RESTRICTEDSTOCKTYPECODE : "",
                        GrantPayMethod = x.exercise != null ? x.exercise.GRANTPRICEPAYMENTMETHOD : "",
                        TaxPayMethod = x.exercise != null ? x.exercise.TAXPAYMENTMETHOD : r != null && r.rsEvent != null ? r.rsEvent.TAXPAYMENTMETHOD : "",
                        OfferingPeriodNum = x.op,
                        PurchasePeriodNum = x.pp,
                        GrantNumber = x.grant != null ? x.grant.GRANTNUMBER : "",
                        AwardNumber = r != null && r.rsAward != null ? r.rsAward.AWARDNUMBER : ""
                    }
                );
            return lotWithMeta;
        }

        private Dictionary<decimal, Dictionary<string, decimal>> GetLotTransactionSharesLkp(string trxType, decimal[] lotIds)
        {
            var trxs = this.context.EMS_LONG_SHARES_TRANSACTIONS.AsNoTracking()
                .Where(t => lotIds.Contains(t.LOTID ?? 0))
                .Select(t => new
                {
                    t.LOTID,
                    t.TRANSACTIONTYPE,
                    t.TRANSACTIONSHARES
                });

            // TODO add sale status filter
            var sales = this.context.EMS_LONG_SHARES_SALE_LOT.AsNoTracking()
                .Where(sl => lotIds.Contains(sl.LOTID ?? 0))
                .Join(
                    this.context.EMS_LONG_SHARES_SALE.AsNoTracking(),
                    sl => sl.SALEID,
                    s => s.SALEID,
                    (sl, s) => sl)
                .Select(sl => new
                {
                    sl.LOTID,
                    TRANSACTIONTYPE = "sale",
                    TRANSACTIONSHARES = sl.SHARES
                });

            var sharesByTrxType = trxs.Concat(sales)
                .Where(u => string.IsNullOrEmpty(trxType) || u.TRANSACTIONTYPE == trxType)
                .ToList();

            var lkp = sharesByTrxType
                .GroupBy(u => u.LOTID ?? 0)
                .Select(grp => new
                {
                    lotId = grp.Key,
                    sharesByTrx = grp
                        .GroupBy(g => g.TRANSACTIONTYPE)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.TRANSACTIONSHARES ?? 0).Sum())
                })
                .ToDictionary(a => a.lotId, a => a.sharesByTrx);

            return lkp;
        }

        [Obsolete]
        private IEnumerable<LongSharesLot> GetLongSharesRaw_plsql(int companyId, int roleId, int? equityHolderId)
        {
            const string sql =
                @"select
                    lsl.lotid,
                    lsl.lotdate,
                    lsl.numberofshares,
                    lsl.costbasis,
                    e.equityholdercode,
                    f_ems_equityholder_name(e.equityholderid, 'H', :companyid, :roleid) name,
                    s.securityname,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'TransferIntoPartnerAccount'), 0) transferInPartner,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'TransferOutOfPartnerAccount'), 0) transferOutPartner,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'sale'),0) as sharessold,
                    lsl.status,
                    lsl.acquisitionsource as sourceevent,
                    case
                        when lsl.acquisitionsource = 'ESPP' then (
                            select 'OP'||op.offeringperiodnum||'PP'||pp.purchaseperiodnum
                            from espp_employee_transaction et
                            inner join espp_purchase_period pp on pp.purchaseperiodid = et.purchaseperiodid
                            inner join espp_offering_period op on op.offeringperiodid = pp.offeringperiodid
                            where et.employeetransactionid = lsl.employeetransactionid )
                        when lsl.acquisitionsource = 'OptionExercise' then (
                            select og.grantnumber
                            from bs__ems_stock_option_exercise soe
                            inner join bs__ems_option_grant og on og.grantid = soe.grantid
                            where soe.exerciseid = lsl.exerciseid )
                        when lsl.acquisitionsource = 'RSRelease' then (
                            select r.awardnumber
                            from ems_rs_taxable_event rte
                            inner join ems_rs_award r on r.rsawardid = rte.rsawardid
                            where rte.rstaxableeventid = lsl.rstaxableeventid )
                        else null
                    end as sourceid,
                    lot.granttype,
                    lot.grantpricepaymentmethod,
                    lot.taxpaymentmethod
                from ems_long_shares_lot lsl
                inner join ems_equityholder e
                    on e.equityholderid = lsl.equityholderid
                inner join bs__ems_securities s
                    on s.securityid = lsl.securityid
                left join (
                    select
                        ls.lotid,
                        ls.acquisitionsource,
                        case when ls.exerciseid is not null then ls.exerciseid
                            when ls.rstaxableeventid is not null then ls.rstaxableeventid
                            else null end as txnid,
                        case when ls.exerciseid is not null then g.optiontypecode
                            when ls.rstaxableeventid is not null then r.restrictedstocktypecode
                            else '' end as granttype,
                        case when ls.exerciseid is not null then ex.grantpricepaymentmethod
                            when ls.rstaxableeventid is not null then ''
                            else '' end as grantpricepaymentmethod,
                        case when ls.exerciseid is not null then ex.taxpaymentmethod
                            when ls.rstaxableeventid is not null then rte.taxpaymentmethod
                            else '' end as taxpaymentmethod
                    from ems_long_shares_lot ls
                    left join bs__ems_stock_option_exercise ex
                        on ex.exerciseid = ls.exerciseid
                    left join bs__ems_option_grant g
                        on g.grantid = ex.grantid
                    left join ems_rs_taxable_event rte
                        on rte.rstaxableeventid = ls.rstaxableeventid
                    left join ems_rs_award r
                        on r.rsawardid = rte.rsawardid
                    where ls.companyid = :companyid 
                ) lot
                    on lot.lotid = lsl.lotid
                where lsl.companyid = :companyid
                    and (:equityholderid is null or lsl.equityholderid = :equityholderid)
                order by lsl.lotdate desc";
            var companyIdParam = new OracleParameter(":companyid", companyId);
            var roleidParam = new OracleParameter(":roleid", roleId);
            var eqHolderIdParam = new OracleParameter(":equityholderid", equityHolderId);
            var qryParams = new object[] { companyIdParam, roleidParam, companyIdParam, companyIdParam, eqHolderIdParam, eqHolderIdParam };

            var entities = context.Database.SqlQuery<LongSharesLot>(sql, qryParams).ToList();

            var awardTrans = new AwardEnumTranslator();
            return entities.Select(e =>
            {
                if (!string.IsNullOrEmpty(e.granttype))
                {
                    e.granttype = awardTrans.TranslateAwardType(e.granttype).ToString();
                }
                e.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(e.sharessold, e.transferOutPartner);
                e.availableshares = this.CalculateSharesAvailableForSale(e.numberofshares, e.transferInPartner, e.sharessold, e.transferOutPartner);
                
                return e;
            })
            .ToList();
        }

        private void ProcessQueuedRSSaleItems(PartnerAPIClient partnerApiClient, int companyId, List<int> rsSaleLotIds)
        {
            var rsReleaseRequests = new List<RSReleaseRequest>();

            // Get all Queued Shares Deposit Request Event
            var entities = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(l => l.EVENTSTATUS == TransactionStatus.Queued.ToString()
                         && l.EVENTTYPE == TransactionType.RSSale.ToString()
                         && l.EMS_LONG_SHARES_LOT.COMPANYID == companyId
                         && rsSaleLotIds.Contains(l.LOTID.ToInt()))
                .ToList();

            foreach (var entity in entities)
            {
                // Process if retry count is less than MAXRETRYCOUNT
                if (entity.RETRYCOUNT < partnerApiClient._apiMaxRetryCount)
                {
                    // Get the Broker Id
                    var brokerId = GetBrokerId(entity.EMS_LONG_SHARES_LOT.COMPANYID.ToInt());
                    if (brokerId > 0)
                    {
                        var rsReleaseReq = new RSReleaseRequest();
                        rsReleaseReq.LotId = entity.LOTID.ToInt();
                        rsReleaseReq.CoverAmount = entity.COVERAMOUNT;
                        rsReleaseRequests.Add(rsReleaseReq);
                    }

                    entity.RETRYCOUNT += 1;
                }
                else
                {
                    entity.EVENTSTATUS = TransactionStatus.Error.ToString();
                }
                context.SaveChanges();
            }

            var rsSaleRequests = new RSSaleRequests();
            rsSaleRequests.releases = rsReleaseRequests;

            if (rsReleaseRequests.Count > 0)
            {
                // Send RS Sale Requests
                var requestAccepted = SendRSSaleRequestAsync(partnerApiClient, rsSaleRequests).Result;

                // Update the Deposit Request event status to 'Requested'
                if (requestAccepted)
                {
                    rsReleaseRequests.ForEach(r =>
                    {
                        var entity = context.EMS_LONG_SHARES_EVENT_LOG
                            .Where(t => t.LOTID == r.LotId
                                     && t.EVENTSTATUS == TransactionStatus.Queued.ToString()
                                     && t.EVENTTYPE == TransactionType.RSSale.ToString())
                            .FirstOrDefault();
                        entity.EVENTSTATUS = TransactionStatus.Requested.ToString();
                        entity.LASTMODDATETIME = DateTime.Now;
                    });
                    context.SaveChanges();
                }
            }
        }

        private async Task<bool> SendRSSaleRequestAsync(PartnerAPIClient partnerApiClient, RSSaleRequests rsSaleRequests)
        {
            var jsonRequest = JsonConvert.SerializeObject(rsSaleRequests);
            var response = await partnerApiClient.SendRSSaleRequestAsync(jsonRequest);
            return response;
        }

        private LongSharesLotDetail GetLotDetailsRaw(int companyId, int roleId, int? equityHolderId, int lotId)
        {
            const string sql =
                @"select lsl.lotid,
                    lsl.lotdate,
                    lsl.costbasis,
                    lsl.numberofshares,
                    e.equityholdercode,
                    f_ems_equityholder_name(e.equityholderid, 'H', :companyid, :roleid) name,
                    s.securityname,
                    (select f_decrypt(pa.accountnumber)
                       from ems_participant_advisor pa
                      inner join bs__ems_company c
                         on c.companydedicatedfixbroker = pa.brokerid
                      where c.companyid = :companyid
                        and pa.equityholderid = e.equityholderid
                        and rownum = 1) as tdaaccount,
                    lsl.numberofshares as originalshares,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'TransferIntoPartnerAccount'), 0) transferInPartner,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'TransferOutOfPartnerAccount'), 0) transferOutPartner,
                    lsl.status,
                    lsl.acquisitionsource as sourceevent,
                    case when lsl.acquisitionsource = 'ESPP'           then (select 'OP'||op.offeringperiodnum||'PP'||pp.purchaseperiodnum
                                                                               from espp_employee_transaction et
                                                                              inner join espp_purchase_period pp on pp.purchaseperiodid = et.purchaseperiodid
                                                                              inner join espp_offering_period op on op.offeringperiodid = pp.offeringperiodid
                                                                              where et.employeetransactionid = lsl.employeetransactionid)
                         when lsl.acquisitionsource = 'OptionExercise' then (select og.grantnumber
                                                                               from bs__ems_stock_option_exercise soe
                                                                              inner join bs__ems_option_grant og on og.grantid = soe.grantid
                                                                              where soe.exerciseid = lsl.exerciseid)
                         when lsl.acquisitionsource = 'RSRelease'      then (select r.awardnumber
                                                                               from ems_rs_taxable_event rte
                                                                              inner join ems_rs_award r on r.rsawardid = rte.rsawardid
                                                                              where rte.rstaxableeventid = lsl.rstaxableeventid)
                         else null
                     end as sourceid,
                    null as lotstatus,
                    null as salerestrictiontype,
                    null as salerestrictiondate
               from ems_long_shares_lot lsl
              inner join ems_equityholder e
                 on e.equityholderid = lsl.equityholderid
              inner join bs__ems_securities s
                 on s.securityid = lsl.securityid
              where lsl.lotid = :lotId
                and (:equityholderid is null or lsl.equityholderid = :equityholderid)";

            var companyIdParam = new OracleParameter(":companyid", companyId);
            var roleidParam = new OracleParameter(":roleid", roleId);
            var eqHolderIdParam = new OracleParameter(":equityholderid", equityHolderId);
            var lotIdParam = new OracleParameter(":lotId", lotId);
            var qryParams = new object[] { companyIdParam, roleidParam, companyIdParam, lotIdParam, eqHolderIdParam, eqHolderIdParam };

            var entities = context.Database.SqlQuery<LongSharesLotDetail>(sql, qryParams).ToList();

            var awardTrans = new AwardEnumTranslator();
            return entities.Select(e =>
            {
                e.sharessold = this.CalculateSharesSoldOrTransfered(e.sharessold, e.transferOutPartner);
                e.availableshares = this.CalculateSharesAvailableForSale(e.numberofshares, e.transferInPartner, e.sharessold, e.transferOutPartner);

                return e;
            })
            .FirstOrDefault();
        }

        private IEnumerable<LotTransactionDetails> GetLotTransactionDetailsRaw(int lotId, int equityHolderId)
        {
            var saleStatusesToShow = new[] { SaleStatus.Sold.ToString().ToLower(), SaleStatus.Complete.ToString().ToLower() };
            return this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .Where(lot => lot.EQUITYHOLDERID == equityHolderId && lot.LOTID == lotId)
                .Join(
                    context.EMS_LONG_SHARES_SALE_LOT.AsNoTracking(),
                    lot => lot.LOTID,
                    sl => sl.LOTID,
                    (lot, sl) => sl)
                .Join(
                    context.EMS_LONG_SHARES_SALE.AsNoTracking().Where(sale => saleStatusesToShow.Contains(sale.STATUS.ToLower())),
                    sl => sl.SALEID,
                    s => s.SALEID,
                    (sl, s) => new LotTransactionDetails
                    {
                        SaleId = (int)s.SALEID,
                        TransactionType = "Sale",
                        SalePrice = s.SALEPRICE,
                        Shares = sl.SHARES,
                        TransactionDate = s.ORDERDATE,
                        DateExecuted = s.FULFILLDATE,
                        SaleStatus = s.STATUS
                    }
                )
                .ToList();
        }

        private DepositConfResult ProcessDepositConfirmation(int userId, Deposit d)
        {
            var depositConfirmedResult = new DepositConfResult
            {
                DepositID = d.DepositID,
                LotId = d.LotId,
                Result = (int)ResultCodes.SUCCESSFUL,
                ResultDetail = new List<int>()
            };

            try
            {
                // Validate if the SharesDepositRequest exists for the given DepositID
                if (!IsLongSharesEventFound(d.LotId, TransactionType.Deposit.ToString(), TransactionStatus.Requested.ToString(), d.DepositID))
                {
                    // Update Result code
                    depositConfirmedResult.Result = (int)ResultCodes.BAD_REQUEST;

                    // Add error code to resultDetails
                    depositConfirmedResult.ResultDetail.Add((int)ConfirmationError.DEPOSIT_ID_NOT_FOUND);
                }

                var lsLot = context.EMS_LONG_SHARES_LOTS.FirstOrDefault(a => a.LOTID == d.LotId);
                if (lsLot != null)
                {
                    // Create an entry in the ems_long_shares_event_log for the SharesDepositConfirmation.
                    var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                    {
                        EVENTTYPE = TransactionType.Deposit.ToString(),
                        EVENTSTATUS = (d.Result != (int)ResultCodes.SUCCESSFUL || depositConfirmedResult.Result != (int)ResultCodes.SUCCESSFUL) ? TransactionStatus.Invalid.ToString() : TransactionStatus.Confirmed.ToString(),
                        DEPOSITID = d.DepositID,
                        TRANSFERDATETIME = null,
                        LASTMODUSERID = userId
                    };
                    CreateLongSharesEventLog(lsLot, lsEventLog);

                    //save changes
                    context.SaveChanges();

                    if (d.Result != (int)ResultCodes.SUCCESSFUL)
                    {
                        if (d.ResultDetail != null && d.ResultDetail.Count > 0)
                        {
                            d.ResultDetail.ForEach(e =>
                            {
                                // Add the resultdetail into the ems_long_shares_event_error
                                CreateLongSharesEventError(d.LotId, d.DepositID, e);
                            });
                        }
                        lsLot.STATUS = LotStatus.DepositFailed.ToString();
                    }
                    else
                    {
                        // Update Lot Status based on the sum of the Shares Deposit Confirmed successfully.
                        decimal totalSharesConfirmed = GetTotalSharesConfirmed(d.LotId, TransactionType.Deposit.ToString(), TransactionStatus.Confirmed.ToString());
                        if (depositConfirmedResult.Result == (int)ResultCodes.SUCCESSFUL
                        &&  totalSharesConfirmed >= lsLot.NUMBEROFSHARES 
                        &&  lsLot.STATUS != "Active")
                        {
                            lsLot.STATUS = LotStatus.Active.ToString();
                        }
                    }
                    context.SaveChanges();
                }
                else
                {
                    // Update Result code
                    depositConfirmedResult.Result = (int)ResultCodes.BAD_REQUEST;

                    // Add error code to resultDetails
                    depositConfirmedResult.ResultDetail.Add((int)ConfirmationError.LOT_ID_NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error(string.Format("Failed to update long shares for {0} - ", d.LotId), ex);

                // Update Result code
                depositConfirmedResult.Result = (int)ResultCodes.BAD_REQUEST;

                // Add error code to resultDetails
                depositConfirmedResult.ResultDetail.Add((int)ConfirmationError.UNKNOWN);
            }

            return depositConfirmedResult;
        }

        private void UpdateLotStatus(int lotId, string lotStatus)
        {
            var lot = context.EMS_LONG_SHARES_LOTS.Where(l => l.LOTID == lotId).FirstOrDefault();
            lot.STATUS = lotStatus;
            lot.LASTMODDATETIME = DateTime.Now;
        }

        private PARTINT_PARTNER GetPartner(int issuerCompanyId)
        {
            var issuer = context.PARTINT_ISSUERS.Where(i => i.COMPANYID == issuerCompanyId).FirstOrDefault();
            if (issuer != null)
            {
                return context.PARTINT_PARTNERS.Where(p => p.PARTNERID == issuer.PARTNERID).FirstOrDefault();                
            }
            return null;
        }

        private async Task<List<UpdateLotResult>> SendUpdateLotsRequestAsync(PartnerAPIClient partnerApiClient, UpdateLotsRequests updLotsRequests)
        {
            var jsonRequest = JsonConvert.SerializeObject(updLotsRequests);
            var updateLotResponse = await partnerApiClient.SendUpdateLotsRequestAsync<List<UpdateLotResult>>(jsonRequest);
            return updateLotResponse;
        }

        private DepositRequest GetSharesDepositRequest(EMS_LONG_SHARES_EVENT_LOG eventLog)
        {
            var depositReq = new DepositRequest();

            // Get the Broker Id
            var brokerId = GetBrokerId(eventLog.EMS_LONG_SHARES_LOT.COMPANYID.ToInt());
            if (brokerId > 0)
            {
                depositReq.DepositID = eventLog.DEPOSITID.ToInt();
                depositReq.AccountNumber = GetAccountNumber(brokerId, eventLog.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.Value);
                depositReq.LotId = eventLog.LOTID.ToInt();
                depositReq.TickerSymbol = GetTickerSymbol((int)eventLog.EMS_LONG_SHARES_LOT.COMPANYID);
                depositReq.NumberOfShares = eventLog.NUMBEROFSHARES;
                depositReq.CostBasis = eventLog.COSTBASIS;
                depositReq.DateAcquired = eventLog.DATEACQUIRED.Value;
                depositReq.ShareSource = eventLog.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE;
                depositReq.TaxFundingAmount = eventLog.TAXFUNDAMOUNT;
                depositReq.ExerciseFundingAmount = eventLog.EXERCISEFUNDAMOUNT;
            }
            return depositReq;
        }

        private void SendSharesDepositRequests(PartnerAPIClient partnerApiClient, int companyId, List<DepositRequest> depositRequests)
        {
            var sharesDepositRequests = new SharesDepositRequests();
            sharesDepositRequests.deposits = depositRequests;

            if (depositRequests.Count > 0)
            {
                // Send Shares Deposit Requests
                var depositResponse = SendSharesDepositRequestAsync(partnerApiClient, sharesDepositRequests).Result;

                // Update the Deposit Request event status to 'Requested'
                if (depositResponse != null)
                {
                    var depositLotIds = new List<int>();
                    depositResponse.ForEach(d =>
                    {
                        var entity = context.EMS_LONG_SHARES_EVENT_LOG
                                            .Where(t => t.LOTID == d.LotId
                                                     && t.EVENTSTATUS == TransactionStatus.Queued.ToString()
                                                     && t.EVENTTYPE == TransactionType.Deposit.ToString())
                                                .FirstOrDefault();
                        var eventId = entity.EVENTID;

                        entity.EVENTSTATUS = (d.Result == (int)ResultCodes.SUCCESSFUL) ? TransactionStatus.Requested.ToString() : TransactionStatus.Queued.ToString();
                        entity.LASTMODDATETIME = DateTime.Now;

                        if (d.Result != (int)ResultCodes.SUCCESSFUL)
                        {
                            if (d.ResultDetails != null && d.ResultDetails.Count > 0)
                            {
                                d.ResultDetails.ForEach(e =>
                                {
                                    // Add the resultdetails into the ems_long_shares_event_error
                                    CreateLongSharesEventError(d.LotId, eventId.ToInt(), e);
                                });
                            }
                        }
                        else
                        {
                            UpdateLotStatus(entity.LOTID.ToInt(), LotStatus.Pending.ToString());

                            // Add the lotid of the successful Deposit Request to depositLotIds 
                            depositLotIds.Add(entity.LOTID.ToInt());
                        }
                        context.SaveChanges();
                    });

                    if (depositLotIds.Count > 0)
                    {
                        //Update TDA Lots
                        UpdateLots(companyId, depositLotIds);
                    }
                }
            }
        }

        private void CreateLongSharesEventError(int lotId, int eventId, int errorCode)
        {
            var lseventerror = new EMS_LONG_SHARES_EVENT_ERROR();
            var lsEventErrorId =
                context.Database.SqlQuery<Int64>(
                    "select seq_ems_longshares_event_error.NextVal from dual").FirstOrDefault();

            lseventerror.LSEVENTERRORID = lsEventErrorId;
            lseventerror.LOTID = lotId;
            lseventerror.TRANSACTIONID = eventId;
            lseventerror.ERRORCODE = errorCode;
            lseventerror.ERRORDESCRIPTION = ((ConfirmationError)errorCode).GetDescription();
            lseventerror.LOGDATE = DateTime.Now;
            context.EMS_LONG_SHARES_EVENT_ERRORS.Add(lseventerror);
        }

        private bool AreAllSaleUpdateLotsComplete(int saleId)
        {
            try
            {
                // Get the count of lots that belong to the saleid
                int saleLotCount = context.EMS_LONG_SHARES_SALE_LOT.Count(y => y.SALEID == saleId);

                // Get the all the completed update lot transaction for that saleid
                var updateLotEvents = context.EMS_LONG_SHARES_EVENT_LOG
                    .Join(context.EMS_LONG_SHARES_SALE_LOT,
                        el => el.LOTID,
                        sl => sl.LOTID,
                        (el, sl) => new {
                            eventtype = el.EVENTTYPE,
                            eventtatus = el.EVENTSTATUS,
                            saleid = sl.SALEID
                        })
                    .Where(el => el.eventtype == TransactionType.UpdateLot.ToString()
                              && el.eventtatus == TransactionStatus.Completed.ToString()
                              && el.saleid == saleId)
                    .ToList();

                if (updateLotEvents != null)
                {
                    return (saleLotCount == updateLotEvents.Count) ? true : false;
                }
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to check if event is found - ", ex);
            }

            return false;
        }

        private void SendUpdateLotRequests(PartnerAPIClient partnerApiClient, List<UpdateLot> updateLots)
        {
            var updateLotRequests = new UpdateLotsRequests();
            updateLotRequests.lots = updateLots;

            // Send Update Lot Requests
            var updateLotResponse = SendUpdateLotsRequestAsync(partnerApiClient, updateLotRequests).Result;

            // Check updateLot Response
            if (updateLotResponse != null)
            {
                updateLotResponse.ForEach(d =>
                {
                    // Get lot info
                    var lot = context.EMS_LONG_SHARES_LOTS.Where(l => l.LOTID == d.LotId).FirstOrDefault();

                    if (lot != null)
                    {
                        // Create an entry in the ems_long_shares_event_log for the updateLot Response.
                        var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                        {
                            EVENTTYPE = TransactionType.UpdateLot.ToString(),
                            EVENTSTATUS = (d.Result == (int)ResultCodes.SUCCESSFUL) ? TransactionStatus.Completed.ToString() : TransactionStatus.Error.ToString(),
                            TRANSFERDATETIME = null,
                            LASTMODUSERID = 0
                        };
                        CreateLongSharesEventLog(lot, lsEventLog);
                    }

                    if (d.Result != (int)ResultCodes.SUCCESSFUL)
                    {
                        if (d.ResultDetail != null && d.ResultDetail.Count > 0)
                        {
                            d.ResultDetail.ForEach(e =>
                            {
                                // Add the resultdetails into the ems_long_shares_event_error
                                CreateLongSharesEventError(d.LotId, 0, e);
                            });
                        }
                    }
                    else
                    {
                        // Update Sale Status
                        UpdateSaleStatus(d.LotId);
                    }
                    context.SaveChanges();
                });
            }
        }

        private void UpdateSaleStatus(int lotId)
        {
            // Get SaleId for the lot
            var saleLots = context.EMS_LONG_SHARES_SALE_LOT.Where(s => s.LOTID == lotId).ToList();
            if (saleLots != null && saleLots.Count > 0)
            {
                int prevSaleId = 0;
                foreach (var saleLot in saleLots)
                {
                    if (prevSaleId != saleLot.SALEID)
                    {
                        // Check if all sale update lot is complete 
                        if (AreAllSaleUpdateLotsComplete(saleLot.SALEID.ToInt()))
                        {
                            // Get the Sale record
                            var sale = context.EMS_LONG_SHARES_SALE.Where(s => s.SALEID == saleLot.SALEID).FirstOrDefault();
                            if (sale != null)
                            {
                                // Update the sale record status to complete
                                sale.STATUS = SaleStatus.Complete.ToString();
                                context.SaveChanges();
                            }
                        }
                        prevSaleId = saleLot.SALEID.ToInt();
                    }
                    else
                    {
                        continue;
                    }
                }
            }
        }
        #endregion

        private class LotWithMeta
        {
            public EMS_LONG_SHARES_LOT Lot { get; set; }
            public string GrantType { get; set; }
            public string GrantPayMethod { get; set; }
            public string TaxPayMethod { get; set; }
            public string GrantNumber { get; set; }
            public string AwardNumber { get; set; }
            public string OfferingPeriodNum { get; set; }
            public decimal? PurchasePeriodNum { get; set; }
        }
    }
}
