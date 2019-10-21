using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.FIXServiceReference;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.LongShares;
using EM.Entities.Exercises;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.PartnerIntegration;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Hangfire;
using LinqKit;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    public class LongSharesRepository : SessionInfoRepository, ILongSharesRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly AwardEnumTranslator _awardEnumTranslator;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly LongSharesEnumTranslator _lsEnumTranslator;
        private readonly IXignite _xignite;
        private readonly IFIXService _fixService;
        private readonly ITransactionRepository _transactionRepository;
        public const string EMS_ORDER_TRX_LONGSHARES = "LongSharesSale";
        public const string LOT_SALE_SERVER_ERR = "LotSaleServerError";
        public const string LOT_SALE_INVALID_DTO_ERR = "LotSaleInvalidDtoError";
        public const string LOT_SALE_SHARES_BALANCE_ERR = "LotSaleSharesBalanceError";
        public const string LOT_SALE_INVALID_FIX_REQUEST = "LotSaleInvalidFixRequest";
        public const string LOT_SALE_FIX_ERROR = "LotSaleFixError";


        public LongSharesRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository, IFeatureRepository featureRepository, 
            LongSharesEnumTranslator longSharesEnumTranslator,
            IXignite xignite, IFIXService fixService, ITransactionRepository transactionRepository) : base(databaseContext)
        {
            _awardEnumTranslator = new AwardEnumTranslator();
            _brokerRepository = brokerRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _featureRepository = featureRepository;
            _lsEnumTranslator = longSharesEnumTranslator;
            _xignite = xignite;
            _fixService = fixService;
            _transactionRepository = transactionRepository;
        }

        /// <summary>
        /// Gets a collection of one or more lot status enumeration values that can be used as a default filter for
        /// displaying lots in the participant portal whose status equals one of the values in the collection.
        /// </summary>
        /// <remarks>Acts and should be used as an "inclusive or" filter i.e. "where Status = 'Active' or Status = 'Pending'"</remarks>
        private static IEnumerable<LotStatus> DefaultParticipantLotStatusFilter { get; } = new[] {LotStatus.Active, LotStatus.Pending};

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
                if (bo.UpdateType == _lsEnumTranslator.TranslateLotEventType(LotEventType.TransferOutOfPartnerAccount))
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
                    lotId = AddLot(new EMS_LONG_SHARES_LOT
                    {
                        LOTDATE = bo.TransactionDateTime,
                        SECURITYID = securityId,
                        COMPANYID = companyId,
                        EQUITYHOLDERID = equityHolderId,
                        ACQUISITIONSOURCE = bo.UpdateType,
                        STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active),
                        COSTBASIS = bo.CostBasis,
                        NUMBEROFSHARES = bo.NumberOfShares,
                        LASTMODUSERID = userId
                    }).ToInt();
                    context.SaveChanges();
                }

                if (lsLot != null || bo.UpdateType == _lsEnumTranslator.TranslateLotEventType(LotEventType.TransferOutOfPartnerAccount))
                {
                    // Set lotid
                    lotId = (int)lsLot.LOTID;

                    // Get the next long shares lot transaction id
                    int transId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_transid.nextval from dual").FirstOrDefault().ToInt();

                    // Create an entry in the ems_long_shares_transaction for Transfers only
                    EMS_LONG_SHARES_TRANSACTION lsTransaction = new EMS_LONG_SHARES_TRANSACTION();
                    lsTransaction.TRANSACTIONID = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_transid.nextval from dual").FirstOrDefault().ToInt();
                    lsTransaction.STATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed);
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
                        lsLot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
                    }
                    else
                    {
                        lsLot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.InActive);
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
                            if (!IsLongSharesEventFound(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested)))
                            {
                                // Add error code to resultDetails
                                resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_NOT_FOUND);
                            }

                            // Validate if RS Sale Request is already completed.
                            if (IsLongSharesEventFound(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed)))
                            {
                                // Add error code to resultDetails
                                resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_COMPLETE);
                            }

                            if (resultDetails.Count <= 0)
                            {
                                // Create an entry in the ems_long_shares_event_log for the RSSalesConfirmation.
                                var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                                {
                                    EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale),
                                    EVENTSTATUS = (d.RemainingSharesToBeSold == 0) ? _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed) : _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed),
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
            // TODO add access validation
            // Check if caller, in this case partner role 564, has access to requested eqHolderId
            // to be handled in the follow up stories

            var lots = context.EMS_LONG_SHARES_LOTS
                .Where(l => l.EQUITYHOLDERID == equityHolderId)
                .Select(x => new LongShare()
                {
                    LotId = (int)x.LOTID,
                    AcquireDate = x.LOTDATE.Value,
                    OriginalSharesAquired = (int)x.NUMBEROFSHARES,
                    PurchasePrice = x.COSTBASIS.Value,
                    ShareSource = x.ACQUISITIONSOURCE,
                    // calculated in memory
                    SharesSold = 0,
                    SharesAvailable = 0,
                })
                .ToList();

            var lotIds = lots.Select(l => (decimal)l.LotId).ToArray();
            var lkp = this.GetLotTransactionSharesLkp(lotIds);
            foreach (var lot in lots)
            {
                if (lkp.TryGetValue(lot.LotId, out Dictionary<string, decimal> trx))
                {
                    lot.SharesSold = trx.TryGetValue(LotEventType.LSSale.ToString(), out decimal saleShares) ? saleShares : 0;
                    decimal sharesOut = trx.TryGetValue(LotEventType.TransferOutOfPartnerAccount.ToString(), out decimal outShares) ? outShares : 0;
                    decimal sharesIn = trx.TryGetValue(LotEventType.TransferIntoPartnerAccount.ToString(), out decimal inShares) ? inShares : 0;
                    lot.SharesAvailable = this.CalculateSharesAvailableForSale(
                        lot.SharesAvailable.GetValueOrDefault(), sharesIn, lot.SharesSold.GetValueOrDefault(), sharesOut);
                }
            }

            return lots;
        }

        public void QueueLotsForProcessing()
        {
            var lotStatus      = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created);
            var lotSource      = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
            var lotEventType   = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

            //Get all long shares lots with status of 'Created' for OptionExercise source only
            IQueryable<EMS_LONG_SHARES_LOT> entities = context.EMS_LONG_SHARES_LOTS
                .Where(n => n.STATUS == lotStatus
                         && n.ACQUISITIONSOURCE == lotSource
                         && !context.EMS_LONG_SHARES_EVENT_LOG.Any(l => l.LOTID == n.LOTID
                                                                     && l.EVENTTYPE == lotEventType
                                                                     && l.EVENTSTATUS == lotEventStatus));

            foreach (EMS_LONG_SHARES_LOT entity in entities)
            {
                try
                {
                    // Queue Long Shares Lot Deposit Transaction
                    QueueLongSharesLots(entity, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit));
                    entity.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Queued);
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
            var featureCodeEnumTranslator = new FeatureCodeEnumTranslator();
            var featureCode = featureCodeEnumTranslator.TranslateFeatureCode(FeatureCode.LongShares);
            try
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
                    .Where(fp => fp.featurecode == featureCode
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

                                var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
                                var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

                                // Process queued requests per partner issuer.
                                foreach (var issuer in issuers)
                                {
                                    // Get all Queued Shares Deposit Request Event for Option Exercises
                                    var entities = context.EMS_LONG_SHARES_EVENT_LOG
                                        .Where(l => l.EVENTSTATUS == lotEventStatus
                                                 && l.EVENTTYPE == lotEventType
                                                 && l.EMS_LONG_SHARES_LOT.COMPANYID == issuer.COMPANYID)
                                        .OrderBy(l => l.EVENTID)
                                        .ToList();

                                    // Process all queued shares deposit transactions for Option Exercises 
                                    ProcessQueuedSharesDepositItems(partnerApiClient, issuer.COMPANYID.ToInt(), entities);

                                    // Process all queued RS Sale Requests
                                    ProcessQueuedRSSaleItems(partnerApiClient, issuer.COMPANYID.ToInt());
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
            catch (Exception ex)
            {
                Log.Error("Hangfire: Unable to Process Queued Lot Transactions", ex);
            }
        }

        public List<LongSharesLot> GetLongShares(int companyId, int roleId)
        {
            try
            {
                return this.GetLongSharesRaw(companyId, roleId, null, null).ToList();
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
                return this.GetLongSharesRaw(companyId, roleId, equityHolderId, DefaultParticipantLotStatusFilter);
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

                LongSharesLotDetail longShareDetail = GetLotDetailsRaw(companyId, roleId, equityHolderId, lotId,
                    DefaultParticipantLotStatusFilter);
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
                longSharesLotDetail = this.GetLotDetailsRaw(companyId, roleId, null, lotId, null);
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

        public ISaveResult CreateSharesDepositRequest(int companyId, List<int> lotIds)
        {
            var result = new SaveResult();

            foreach (int lotId in lotIds)
            {
                try
                {
                    var lot = context.EMS_LONG_SHARES_LOTS.Where(l => l.LOTID == lotId).FirstOrDefault();
                    if (lot != null)
                    {
                        // Queue Long Shares Lot Deposit Transaction
                        QueueLongSharesLots(lot, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit));
                        lot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Queued);

                        // If Acquisition source is RSRelease and Tax Payment Method = STC
                        // Queue long shares lot RSSale Transaction 
                        if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease)
                        && lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == "STC")
                        {
                            QueueLongSharesLots(lot, _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale));
                        }
                    }
                    // Save Changes
                    result.RecordsChanged++;
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Unable to manually queue lot {0} for processing", lotId), ex);
                    result.AddError(string.Format("Unable to manually queue lot {0} for processing", lotId));
                };
            }

            return result;
        }

        public bool UpdateLots(decimal companyId, List<decimal> lotIds)
        {
            var result = true;
            var updateLotRequests = new List<UpdateLotDetails>();
            var soldSaleStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold);
            var filledSaleStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Filled);

            var saleLots = context.EMS_LONG_SHARES_SALE_LOT
                .Include(sl => sl.EMS_LONG_SHARES_SALE.EMS_ORDER.EMS_FIX_ORDER)
                .Include(sl => sl.EMS_LONG_SHARES_LOT)
                .Where(s => lotIds.Contains(s.LOTID ?? 0)
                         && (s.EMS_LONG_SHARES_SALE.STATUS == soldSaleStatus
                         || s.EMS_LONG_SHARES_SALE.STATUS == filledSaleStatus))
                .ToList();

            foreach (var saleLot in saleLots)
            {
                try
                {
                    var orderId = saleLot.EMS_LONG_SHARES_SALE.EMS_ORDER?.FIXORDERID ?? 0;
                    var updLot = new UpdateLotDetails
                    {
                        LotId = saleLot.LOTID.ToInt(),
                        OrderId = orderId.ToInt(),
                        Shares = saleLot.SHARES.ToInt(),
                        Lot = saleLot.EMS_LONG_SHARES_LOT,
                        SaleId = saleLot.SALEID.GetValueOrDefault()
                    };
                    updateLotRequests.Add(updLot);

                    // TODO Don't create new EVENT LOG record if it already exists.
                    // Increment retrycount instead.
                    // Create an entry in the ems_long_shares_event_log with status 'Requested'
                    var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                    {
                        EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot),
                        EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested),
                        NUMBEROFSHARES = saleLot.SHARES.Value,
                        ORDERID = saleLot.EMS_LONG_SHARES_SALE.EMS_ORDER.FIXORDERID.ToInt(),
                        TRANSFERDATETIME = null,
                        LASTMODUSERID = 0,
                        RETRYCOUNT = 0,
                    };
                    CreateLongSharesEventLog(saleLot.EMS_LONG_SHARES_LOT, lsEventLog);
                }
                catch (Exception ex)
                {
                    //catch and log exception
                    Log.Error(string.Format("Failed to create updateLots request for lotid - {0}", saleLot.LOTID), ex);
                }
            }
            context.SaveChanges();

            if (!updateLotRequests.Any())
            {
                return result;
            }

            try
            {
                // Get Partner Info
                var partner = GetPartner(companyId);
                if (partner == null)
                {
                    return result;
                }
                var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partner.PARTNERID.ToInt());
                if (partnerDictionary == null)
                {
                    return result;
                }

                // Map order to sold lots on partner side (tda)
                var partnerApiClient = new PartnerAPIClient(partnerDictionary, partner.PARTNERID.ToInt(), partner.COMPANYID.ToInt());
                SendUpdateLotRequestsAndLogResponse(partnerApiClient, updateLotRequests);
                
                // Complete sales
                List<decimal> saleIds = updateLotRequests.Select(ul => ul.SaleId).Distinct().ToList();
                UpdateSaleStatus(saleIds);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                result = false;
                //catch and log exception
                Log.Error("Failed to send updateLots request - ", ex);
            }
            return result;
        }

        public void CheckOrderAndUpdateSaleStatus()
        {
            // Create an instance of Enum Translator
            var awardTranslator = new AwardEnumTranslator();
            var transactionTranslator = new TransactionEnumTranslator();
            var exerciseTranslator = new ExerciseEnumTranslator();
            var pendingSaleStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Pending);

            // Get all pending sale status from ems_long_shares_sale with FixOrderId != null
            var pendingSales = context.EMS_LONG_SHARES_SALE
                .Include(ls => ls.EMS_ORDER.EMS_FIX_ORDER)
                .Include(ls => ls.EMS_LONG_SHARES_SALE_LOT)
                .Where(pendingSale =>
                    pendingSale.STATUS == pendingSaleStatus &&
                    pendingSale.EMS_ORDER != null &&
                    pendingSale.EMS_ORDER.EMS_FIX_ORDER != null)
                .ToList();

            // Loop thru all the pending sale records then check if the FixOrderStatus (BrokerStatus) = 'FILLED'
            foreach (var pendingSale in pendingSales)
            {
                var saleId = pendingSale.SALEID.ToInt();
                try
                {
                    // Get Order Status
                    var orderStatus = pendingSale.EMS_ORDER.STATUS;

                    // Check if status = 'FILLED', 
                    if (transactionTranslator.TranslateOrderStatus(orderStatus, true) == OrderStatus.Filled)
                    {
                        // Update sale status = 'Sold' and FulFillDate = fixOrder TransactionDateTime and the actual TRADEPRICE
                        pendingSale.STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold);
                        pendingSale.FULFILLDATE = pendingSale.EMS_ORDER.EMS_FIX_ORDER.TRANSACTIONDATETIME;
                        pendingSale.SALEPRICE = pendingSale.EMS_ORDER.EMS_FIX_ORDER.PRICE;

                        // Long share sale
                        if (pendingSale.EMS_ORDER.TRANSACTIONTYPECODE == EMS_ORDER_TRX_LONGSHARES)
                        {
                            int companyId = pendingSale.EMS_ORDER.COMPANYID.ToInt();
                            List<decimal> lotIds = pendingSale.EMS_LONG_SHARES_SALE_LOT
                                .Select(sl => sl.LOTID ?? 0)
                                .ToList();
                            BackgroundJob.Enqueue<ILongSharesRepository>(r => r.UpdateLots(companyId, lotIds));
                        }
                        // Same day sale
                        else if (pendingSale.EMS_ORDER.SHAREELECTION == awardTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll))
                        {
                            // Update Sale Lot Status to 'Created'
                            UpdateSaleLotStatus(saleId, _lsEnumTranslator.TranslateLotStatus(LotStatus.Created));
                        }
                    }
                    else if (transactionTranslator.TranslateOrderStatus(orderStatus, true) == OrderStatus.Cancelled
                        || transactionTranslator.TranslateOrderStatus(orderStatus, true) == OrderStatus.ErroredOut
                        || transactionTranslator.TranslateOrderStatus(orderStatus, true) == OrderStatus.Busted)
                    {
                        // Update sale status = 'Cancelled'
                        pendingSale.STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Cancelled);

                        // Check if Same Day Sale
                        if (pendingSale.EMS_ORDER.SHAREELECTION == awardTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll))
                        {
                            // Update Sale Lot Status to 'Cancelled'
                            UpdateSaleLotStatus(saleId, _lsEnumTranslator.TranslateLotStatus(LotStatus.Cancelled));
                        }
                    }
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Hangfire: Unable to check order and update sale status for saleid {0}", saleId), ex);
                }
            }
        }

        public ISaveResult CreateLot(int companyId, int equityHolderId, CreateLotRequest request)
        {
            var featureTranslator = new FeatureCodeEnumTranslator();
            string featureCode = featureTranslator.TranslateFeatureCode(FeatureCode.LongShares);
            bool isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureCode, companyId).Enabled;

            if (!isFeatureEnabledResult)
            {
                return new SaveResult()
                {
                    Errors = new List<string> { "Long Shares Feature Not Available" },
                    RecordsChanged = 0
                };
            }

            var result = new SaveResult();
            var enumSourceEvent = _lsEnumTranslator.TranslateLotSource(request.SourceEvent);

            switch (enumSourceEvent)
            {
                case LotSource.OptionExercise:
                     return(CreateLotForOptionExercise(companyId, equityHolderId, request));
                default:
                    result.Errors.Add($"Unsupported value for sourceEvent - {request.SourceEvent}");
                    return result;
            }
        }

        public ILotSaleReviewResult GetLotSaleReviewData(LotSaleRequestDto dto, int companyId, int equityHolderId)
        {
            string ticker = GetTickerSymbol(companyId);
            int brokerId = GetBrokerId(companyId);
            string accountNumber = GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
            return GetLotSaleReviewData(dto, companyId, equityHolderId, ticker, brokerId, accountNumber);
        }

        public ILotSaleSubmittedResult SubmitLotSale(LotSaleRequestDto dto, string suid, int companyId, int equityHolderId, int userId, string webserviceHost)
        {
            string ticker = GetTickerSymbol(companyId);
            int brokerId = GetBrokerId(companyId);
            EquityHolderAccountAndAdvisorId accountAndAdvisor = GetAccountNumberAndAdvisorId(brokerId, equityHolderId);

            var review = GetLotSaleReviewData(dto, companyId, equityHolderId, ticker, brokerId, accountAndAdvisor.AccountNumber);
            if (review == null)
            {
                return new LotSaleSubmittedResult();
            }
            if (!review.Successful)
            {
                var errResult = new LotSaleSubmittedResult();
                errResult.Errors.AddRange(review.Errors);
                return errResult;
            }

            // create lot sale record and attach ls sale lots
            DateTime saleDate = DateTime.Now;
            var saleRecord = new EMS_LONG_SHARES_SALE
            {
                ORDERDATE = saleDate,
                ORDERID = null,
                FULFILLDATE = null,
                LOTALLOCATION = null,
                SALEPRICE = null,
                STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Created),
                LASTMODUSERID = userId,
                LASTMODDATETIME = saleDate
            };
            var saleId = AddSale(saleRecord);
            foreach (LongSharesSaleLot ls in review.LotsToReview)
            {
                var saleLot = new EMS_LONG_SHARES_SALE_LOT
                {
                    LOTID = ls.lotid,
                    LASTMODDATETIME = saleDate,
                    LASTMODUSERID = userId,
                    SHARES = ls.sharesToSell,
                    SALEID = saleId
                };
                context.EMS_LONG_SHARES_SALE_LOT.Add(saleLot);
            }
            context.SaveChanges();

            // create and submit fix order
            decimal securityId = review.LotsToReview.Select(ls => ls.securityid.GetValueOrDefault()).FirstOrDefault();
            decimal totalSharesToSell = review.LotsToReview.Sum(ls => ls.sharesToSell);
            (decimal? orderId, IEnumerable<string> errors) = CreateFixOrderForLotSale(
                webserviceHost,
                saleRecord.SALEID.ToString(),
                securityId,
                totalSharesToSell,
                dto.limitPrice,
                dto.orderType,
                saleDate,
                suid,
                brokerId,
                accountAndAdvisor.AdvisorId,
                ticker,
                accountAndAdvisor.AccountNumber,
                companyId,
                equityHolderId,
                userId);
            saleRecord.ORDERID = orderId;

            if (errors.Any())
            {
                saleRecord.STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Cancelled);
                context.SaveChanges();
                var errResult = new LotSaleSubmittedResult();
                errResult.Errors.AddRange(errors);
                return errResult;
            }
            saleRecord.STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Pending);
            context.SaveChanges();

            var saleResult = new LotSaleSubmittedResult
            {
                SaleSequenceNumber = saleId.ToString(),
                CompanyTicker = review.CompanyTicker,
                CurrentMarketPrice = review.CurrentMarketPrice,
                LotsToReview = review.LotsToReview,
                TotalFeesAndCommissions = review.TotalFeesAndCommissions,
                OrderSubmissionTime = saleDate
            };
            saleResult.CreatedIds.Add(saleId);
            return saleResult;
        }

        public string ExportAllLongShares(int companyId, int roleId)
        {
            var lotDtos = GetLongShares(companyId, roleId);
            StringBuilder sb = new StringBuilder();
            sb.Append("LSID, PARTICIPANT ID, NAME, SHARES HELD, SHARES SOLD, SHARES OUTSTANDING, COST BASIS, ISSUE DATE, " +
                      "STATUS, SOURCE TYPE, SOURCE ID, GRANT TYPE, TAX PAYMENT METHOD, GRANT PAYMENT METHOD, UNDERLYING SECURITY" + Environment.NewLine);
            foreach (var item in lotDtos)
            {  
                var fullName = "\"" + item.name + "\"";
                sb.Append(item.lotid + "," +
                          item.equityholdercode + "," +
                          fullName + "," + 
                          item.numberofshares + "," +
                          item.sharessold + "," +
                          item.availableshares + "," +
                          item.costbasis + "," +
                          item.lotdate + "," + 
                          item.status + "," +
                          item.sourceevent + "," +
                          item.sourceid + "," + 
                          item.granttype + "," + 
                          item.taxpaymentmethod + "," +
                          item.grantpricepaymentmethod + "," +
                          item.securityname + "," +
                          Environment.NewLine);
            }
            return sb.ToString();
        }

        private decimal? GetLotSaleFees(decimal totalSharesToSell, double marketPrice, int companyId)
        {
            var brokerFees = context.EMS_COMPANY_BROKERS
                .Include(b => b.EMS_COMPANY_BROKER_FEE)
                .AsNoTracking()
                .Where(b => b.COMPANYID == companyId)
                .Select(bc => new
                {
                    companyBrokerId = bc.COMPANYBROKERID,
                    minCommission = bc.MINIMUMCOMMISSIONAMOUNT,
                    maxCommission = bc.MAXIMUMCOMMISSIONAMOUNT,
                    applyCommissionPerShare = bc.COMMISSIONBASIS == "S",
                    bc.EMS_COMPANY_BROKER_FEE,
                    secFeeFlag = bc.SECFEEFLAG == "Y",
                })
                .FirstOrDefault();
            if (brokerFees == null)
            {
                return 0;
            }
            
            // include SEC if required by broker
            decimal secFeeToCharge = 0;
            if (brokerFees.secFeeFlag)
            {
                const string secFeeSql = @"
                    select rateOrAmount
                    from ems_global_fee_rate
                    where gfrType = 'R' and gfrCode = 'SECFEE'";
                secFeeToCharge = this.context.Database.SqlQuery<decimal>(secFeeSql).FirstOrDefault();
            }

            // get commission rate tiers
            const string tierSql = @"
                select ts.tierlbound, ts.cost
                from ems_company_broker_tier cbt
                inner join ems_tier_schedule ts on cbt.tierscheduleid = ts.tierscheduleid
                inner join ems_company_broker cb on cbt.companybrokerid = cb.companybrokerid
                where cb.companyid = :companyId and ts.cost is not null 
                order by ts.tierlbound ";

            var compIdParam = new OracleParameter("companyId", companyId);
            var tiers = context.Database.SqlQuery<BrokerFeeTier>(tierSql, compIdParam).ToList();
            var brokerTrxFeeToCharge = brokerFees?.EMS_COMPANY_BROKER_FEE
                .Where(trx => trx.CHARGEPARTICIPANTFLAG == "Y")
                .Select(trx => trx.FEEAMOUNT)
                .Sum();
            var totalTransactionFee = brokerTrxFeeToCharge.GetValueOrDefault() + secFeeToCharge;
            decimal grossSaleAmount = totalSharesToSell * (decimal)marketPrice;
            decimal totalFees = CalculateFeesAndCommissions(
                brokerFees.minCommission,
                brokerFees.maxCommission,
                tiers,
                brokerFees.applyCommissionPerShare,
                totalSharesToSell,
                grossSaleAmount,
                totalTransactionFee);

            return totalFees;
        }

        public ISaveResult DeleteLot(int companyId, int lotId)
        {
            var result = new SaveResult();
            try
            {
                var lot = context.EMS_LONG_SHARES_LOTS
                    .FirstOrDefault(l => l.LOTID == lotId
                                      && l.COMPANYID == companyId);
                if (lot != null)
                {
                    context.EMS_LONG_SHARES_LOTS.Remove(lot);
                    result.RecordsChanged = context.SaveChanges(); 
                }
                else
                {
                    result.AddError("Could not locate lot to delete");
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("Unable to delete lot {0}", lotId), ex);
                result.AddError("Unable to delete lot");
            }
            return result;
        }

        public CoverResponse GetCoverResponse(int userId, string depositIds)
        {
            var coverResponse = new CoverResponse { deposits = new List<CoverData>() };
            if (!string.IsNullOrEmpty(depositIds))
            {
                foreach (var depositId in depositIds.Split(','))
                {
                    // Get Cover Detail
                    var coverDetail = GetCoverDetail(userId, depositId.ToInt());

                    // Add Cover Detail to CoverResponse
                    coverResponse.deposits.Add(coverDetail);

                }
            }
            return coverResponse;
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

        public decimal CalculateFeesAndCommissions(
            decimal min, decimal? max,
            IEnumerable<BrokerFeeTier> tiers,
            bool commissionsPerNumOfShares,
            decimal totalShares,
            decimal grossSaleAmount,
            decimal totalFeesPerTransaction)
        {
            decimal grossCommissions = commissionsPerNumOfShares ?
                calcGrossCommission(totalShares) :
                calcGrossCommission(grossSaleAmount);

            return Math.Min(max.GetValueOrDefault(decimal.MaxValue), Math.Max(min, grossCommissions)) + totalFeesPerTransaction;

            // local function to calculate commission based on the tier rate
            decimal calcGrossCommission(decimal basisAmount)
            {
                decimal tierRate = 0;
                var rateTiers = tiers ?? Enumerable.Empty<BrokerFeeTier>();
                foreach (var tier in rateTiers)
                {
                    if (basisAmount < tier.tierlbound) break;
                    tierRate = tier.cost;
                }
                return basisAmount * tierRate;
            }
        }
        #endregion

        #region private methods

        /// <summary>
        /// Determines if an equity holder's account has enough shares available to cover a sale request of the
        /// specified amount of requested shares.
        /// </summary>
        /// <param name="companyId">The ID of the company to which the equity holder belongs.</param>
        /// <param name="equityHolderId">The ID of the equity holder/participant.</param>
        /// <param name="tickerSymbol"></param>
        /// <param name="totalRequestedShares">The total number of shares that the participant wants to sell.</param>
        /// <returns><c>true</c> if the account has enough shares to cover the sale request; otherwise <c>false</c>.</returns>
        private bool CheckAccountSharesBalance(int companyId, int brokerId, string accountNumber, int equityHolderId, string tickerSymbol,
            decimal totalRequestedShares)
        {
            var partnerId         = Convert.ToInt32(GetPartner(companyId).PARTNERID);
            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partnerId);
            var client            = new PartnerAPIClient(partnerDictionary, partnerId, companyId);

            BalanceAndPositions response = null;

            try {
                response = client.GetAccountBalanceAndPositionsAsync(accountNumber, tickerSymbol).Result;
            } catch (Exception exception) {
                // TODO retry based on status code?
                Log.Error("An error occurred attempting to check account balance and positions", exception);
            }

            return response != null && response.Securities.Any() &&
                   response.Securities.Sum(s => s.Quantity) >= totalRequestedShares;
        }

        private decimal GetSharesOutstanding(int lotId, decimal lotNumberOfShares)
        {
            decimal sharesOutstanding = lotNumberOfShares;

            decimal totSalePending = GetTotalLSSaleByTransactionStatus(
                                                    lotId,
                                                    _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested));

            decimal totSaleCompleted = GetTotalLSSaleByTransactionStatus(
                                                    lotId,
                                                    _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed));

            decimal totSharesTransferredIn = GetTotalSharesTransferred(lotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.TransferIntoPartnerAccount));

            decimal totSharesTransferredOut = GetTotalSharesTransferred(lotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.TransferOutOfPartnerAccount));

            decimal totalTxnShares = totSalePending + totSaleCompleted + totSharesTransferredOut;

            decimal totalLotShares = lotNumberOfShares + totSharesTransferredIn;

            sharesOutstanding = totalLotShares - totalTxnShares;

            return sharesOutstanding;
        }

        private double GetCurrentMarketPrice(string tickerSymbol)
        {
            var creds = this.context.Database
                .SqlQuery<XIgnieCredentials>("SELECT USERNAME, PASSWORD FROM EMS_PRICE_FEED_CONFIG")
                .FirstOrDefault();
            if (creds == null)
            {
                return 0;
            }
            try
            {
                DateTime date = DateTime.Now.Date;
                var xResp = _xignite.GetPricesForTickerUsingV3(creds.USERNAME, creds.PASSWORD, tickerSymbol, date.AddDays(-1), date);
                return xResp.HistoricalQuotes.Select(q => q.Close).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Log.Error($"Failed to get xIgnite price for ${tickerSymbol}", ex);
            }
            return 0;
        }

        /// <summary>
        /// Get EquityHolderID from ems_participant_advisor using brokerid and accountnumber
        /// </summary>
        /// <param name="brokerId"></param>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        private int GetEquityHolderId(int? brokerId, string accountNumber)
        {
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
            txnSharesSql += (transactionStatus == _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed)) ? " in " : " not in ";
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
                var p2 = new OracleParameter("PTRANSACTIONTYPE", _lsEnumTranslator.TranslateLotEventType(LotEventType.LSSale));
                var p3 = new OracleParameter("PTRANSACTIONSTATUS", _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested));
                var p4 = new OracleParameter("CLOTID", lotId);
                var p5 = new OracleParameter("CTRANSACTIONTYPE", _lsEnumTranslator.TranslateLotEventType(LotEventType.LSSale));
                var p6 = new OracleParameter("CTRANSACTIONSTATUS", _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed));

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
                                                           _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed));
                lotDetail.SalesPending = (int)GetTotalLSSaleByTransactionStatus(lotDetail.LotID,
                                                           _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested));

                lotDetail.DepositsPending = (("Active, InActive").Contains(entity.STATUS)) ? 0 : (int)entity.NUMBEROFSHARES;
                lotDetail.SharesTransferredOut = (int)GetTotalSharesTransferred(lotDetail.LotID, _lsEnumTranslator.TranslateLotEventType(LotEventType.TransferOutOfPartnerAccount));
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

                if (lsEventLog.EVENTTYPE == _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit))
                {
                    lsEventLog.NUMBEROFSHARES = (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise)) ? lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESEXERCISED : lot.NUMBEROFSHARES.Value;
                    lsEventLog.COSTBASIS = lot.COSTBASIS.Value;
                    lsEventLog.TAXFUNDAMOUNT = GetTaxFundingAmount(lot);
                    lsEventLog.EXERCISEFUNDAMOUNT = GetExerciseFundingAmount(lot);
                    lsEventLog.PURCHASESOURCE = lsEventLog.TAXSOURCE = GetTaxSource(lot);
                    if (lsEventLog.EVENTSTATUS == _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued))
                    {
                        lsEventLog.DEPOSITID = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_LONG_SHARES_DEPOSIT_ID.NEXTVAL FROM DUAL").FirstOrDefault();
                    }                    
                }
                else if (lsEventLog.EVENTTYPE == _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale))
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
                EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued),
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

        private EquityHolderAccountAndAdvisorId GetAccountNumberAndAdvisorId(int brokerId, decimal equityHolderId)
        {
            // Get AccountNumber and advisorid from ems_participant_advisor 
            // using brokerid and equityholderid
            var pa1 = new OracleParameter("EQUITYHOLDERID", equityHolderId);
            var pa2 = new OracleParameter("BROKERID", brokerId);
            var parameters = new object[] { pa1, pa2 };
            EquityHolderAccountAndAdvisorId account =
                context.Database.SqlQuery<EquityHolderAccountAndAdvisorId>(
                    @"select f_decrypt(pa.accountnumber) AccountNumber, AdvisorId  
                        from ems_participant_advisor pa  
                       where pa.equityholderid = :EQUITYHOLDERID 
                         and pa.brokerid = :BROKERID",
                    parameters).FirstOrDefault();

            return account ?? new EquityHolderAccountAndAdvisorId();
        }

        private decimal GetTaxFundingAmount(EMS_LONG_SHARES_LOT lot, string eventType = null)
        {
            decimal taxFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
            {
                var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES
                                      .Where(e => e.EXERCISEID == lot.EXERCISEID)
                                      .Select(e => new
                                      {
                                          TaxPaymentMethod = e.TAXPAYMENTMETHOD,
                                          TaxFundingAmount = OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(e.EXERCISEID, "OptionExercise")
                                      }).FirstOrDefault();

                taxFundingAmount = exercise.TaxFundingAmount;

            }
            else if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease))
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

                taxFundingAmount = (string.IsNullOrEmpty(eventType) ? rstaxevent.TaxFundingAmount  
                                                                    : ((rstaxevent.TaxPaymentMethod == "STC") ? rstaxevent.TaxFundingAmount : 0));          
            }

            return taxFundingAmount;
        }

        private decimal GetExerciseFundingAmount(EMS_LONG_SHARES_LOT lot)
        {
            decimal exerciseFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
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
                    entity.EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);
                    UpdateLotStatus(entity.LOTID.ToInt(), _lsEnumTranslator.TranslateLotStatus(LotStatus.RequestFailed));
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

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        private List<LongSharesLot> GetLongSharesRaw(int companyId, int roleId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter)
        {
            var lotDtos = GetLotDataWithMetaQry(companyId, equityHolderId, statusEqualsFilter)
                .Select(x => new LongSharesLot
                {
                    lotid = (int)x.Lot.LOTID,
                    costbasis = x.Lot.COSTBASIS ?? 0,
                    equityholdercode = x.EquityHoldeCode,
                    grantpricepaymentmethod = x.GrantPayMethod,
                    granttype = x.GrantType,
                    lotdate = x.Lot.LOTDATE,
                    name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.Lot.EQUITYHOLDERID ?? 0, "H", companyId, roleId),
                    numberofshares = x.Lot.NUMBEROFSHARES ?? 0,
                    securityname = x.SecurityName,
                    securityid = x.Lot.SECURITYID,
                    sourceevent = x.Lot.ACQUISITIONSOURCE,
                    status = x.Lot.STATUS,
                    taxpaymentmethod = x.TaxPayMethod,
                    purchasePeriodNumber = x.PurchasePeriodNum,
                    offeringPeriodNumber = x.OfferingPeriodNum,
                    grantNumber = x.GrantNumber,
                    awardNumber = x.AwardNumber,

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
            var lotIds = lotDtos.Select(l => (decimal)l.lotid).ToArray();
            var lkp = GetLotTransactionSharesLkp(lotIds);
            var awardTrans = new AwardEnumTranslator();
            foreach (var dto in lotDtos)
            {
                if (!string.IsNullOrEmpty(dto.granttype))
                {
                    dto.granttype = awardTrans.TranslateAwardType(dto.granttype).ToString();
                }

                dto.sourceid = this.GetLotSourceId(dto.sourceevent, dto.purchasePeriodNumber, dto.offeringPeriodNumber, dto.grantNumber, dto.awardNumber);

                if (lkp.TryGetValue((decimal)dto.lotid, out Dictionary<string, decimal> trx)) {
                    dto.sharessold = trx.TryGetValue(LotEventType.LSSale.ToString(), out decimal saleShares) ? saleShares : 0;
                    dto.transferOutPartner = trx.TryGetValue(LotEventType.TransferOutOfPartnerAccount.ToString(), out decimal outShares) ? outShares : 0;
                    dto.transferInPartner = trx.TryGetValue(LotEventType.TransferIntoPartnerAccount.ToString(), out decimal inShares) ? inShares : 0;
                }

                dto.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(dto.sharessold, dto.transferOutPartner);
                dto.availableshares = this.CalculateSharesAvailableForSale(dto.numberofshares, dto.transferInPartner, dto.sharessold, dto.transferOutPartner);
            }
            return lotDtos;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        private LongSharesLotDetail GetLotDetailsRaw(int companyId, int roleId, int? equityHolderId, int lotId,
            IEnumerable<LotStatus> statusEqualsFilter)
        {
            var brokerIdQry = this.context.EMS_PARTICIPANT_ADVISORS.AsNoTracking()
                .Join(
                    this.context.BS__EMS_COMPANIES.AsNoTracking().Where(c => c.COMPANYID == companyId),
                    pa => pa.BROKERID,
                    c => c.COMPANYDEDICATEDFIXBROKER,
                    (pa, c) => new
                    {
                        pa.EQUITYHOLDERID,
                        pa.BROKERID
                    }
                );

            var lotDetails = this.GetLotDataWithMetaQry(companyId, equityHolderId, statusEqualsFilter)
                .Where(qry => qry.Lot.LOTID == lotId)
                .LeftJoin(
                    brokerIdQry,
                    qry => qry.Lot.EQUITYHOLDERID,
                    b => b.EQUITYHOLDERID,
                    (qry, b) => new
                    {
                        brokerId = b != null ? b.BROKERID : (decimal?)null,
                        qry
                    }
                )
                .Select(x => new LongSharesLotDetail
                {
                    lotid = (int)x.qry.Lot.LOTID,
                    costbasis = x.qry.Lot.COSTBASIS ?? 0,
                    equityHolderId = x.qry.Lot.EQUITYHOLDERID,
                    equityholdercode = x.qry.EquityHoldeCode,
                    lotdate = x.qry.Lot.LOTDATE,
                    name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.qry.Lot.EQUITYHOLDERID ?? 0, "H", companyId, roleId),
                    numberofshares = x.qry.Lot.NUMBEROFSHARES ?? 0,
                    originalshares = x.qry.Lot.NUMBEROFSHARES ?? 0,
                    securityname = x.qry.SecurityName,
                    sourceevent = x.qry.Lot.ACQUISITIONSOURCE,
                    status = x.qry.Lot.STATUS,

                    purchasePeriodNumber = x.qry.PurchasePeriodNum,
                    offeringPeriodNumber = x.qry.OfferingPeriodNum,
                    offeringPeriodId =(int?)x.qry.OfferingPeriodId,
                    grantNumber = x.qry.GrantNumber,
                    grantId = (int?)x.qry.GrantId,
                    awardNumber = x.qry.AwardNumber,
                    awardId = (int?)x.qry.AwardId,
                    exerciseId = (int?)x.qry.Lot.EXERCISEID,
                    brokerId = x.brokerId,

                    lotstatus = null,
                    salerestrictiontype = null,
                    salerestrictiondate = null,

                    // calculated in memory
                    availableshares = 0,
                    sharessold = 0,
                    sharesSoldOrTransfered = 0,
                    transferInPartner = 0,
                    transferOutPartner = 0,
                    sourceid = null
                })
                .FirstOrDefault();

            if (lotDetails == null) { return null; }

            // in-memory calculations
            var lkp = GetLotTransactionSharesLkp((decimal)lotDetails.lotid);
            var awardTrans = new AwardEnumTranslator();
            lotDetails.sourceid = this.GetLotSourceId(lotDetails.sourceevent,
                lotDetails.purchasePeriodNumber,
                lotDetails.offeringPeriodNumber,
                lotDetails.grantNumber,
                lotDetails.awardNumber);

            if (lkp.TryGetValue((decimal)lotDetails.lotid, out Dictionary<string, decimal> trx))
            {
                lotDetails.sharessold = trx.TryGetValue(LotEventType.LSSale.ToString(), out decimal saleShares) ? saleShares : 0;
                lotDetails.transferOutPartner = trx.TryGetValue(LotEventType.TransferOutOfPartnerAccount.ToString(), out decimal outShares) ? outShares : 0;
                lotDetails.transferInPartner = trx.TryGetValue(LotEventType.TransferIntoPartnerAccount.ToString(), out decimal inShares) ? inShares : 0;
            }

            lotDetails.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(lotDetails.sharessold, lotDetails.transferOutPartner);
            lotDetails.availableshares = this.CalculateSharesAvailableForSale(lotDetails.numberofshares,
                lotDetails.transferInPartner,
                lotDetails.sharessold,
                lotDetails.transferOutPartner);
            if (lotDetails.brokerId.HasValue && lotDetails.equityHolderId.HasValue)
            {
                lotDetails.tdaaccount = this.GetAccountNumberAndAdvisorId(
                    (int)lotDetails.brokerId.Value, lotDetails.equityHolderId.Value)
                    .AccountNumber;
            }

            return lotDetails;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        private IQueryable<LotWithMeta> GetLotDataWithMetaQry(int companyId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter)
        {
            var sellAllMethodValue = _awardEnumTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);

            var exercisesAndGrants = this.context.BS__EMS_STOCK_OPTION_EXERCISES.AsNoTracking()
                .Include(e => e.BS__EMS_OPTION_GRANT);

            var rsEventsAndAwards = this.context.EMS_RS_TAXABLE_EVENTS.AsNoTracking()
                .Include(rte => rte.EMS_RS_AWARD);

            var esppAndPeriods = this.context.ESPP_EMPLOYEE_TRANSACTIONS.AsNoTracking()
                .Include(e => e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD)
                .Select(e => new
                {
                    e.EMPLOYEETRANSACTIONID,
                    e.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID
                });

            var statusValues = (statusEqualsFilter ?? Enumerable.Empty<LotStatus>())
                .Distinct()
                .Select(s => _lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                .ToList();

            var lotWithMeta = this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .Include(lot => lot.EMS_EQUITYHOLDER)
                .Include(lot => lot.BS__EMS_SECURITIES)
                .LeftJoin(
                    exercisesAndGrants,
                    l => l.EXERCISEID,
                    eg => eg.EXERCISEID,
                    (lot, exer) => new
                                   {
                                       lot,
                                       lot.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                                       lot.BS__EMS_SECURITIES.SECURITYNAME,
                                       exercise = exer,
                                       grant = exer == null ? null : exer.BS__EMS_OPTION_GRANT
                                   }
                )
                .LeftJoin(
                    esppAndPeriods,
                    x => x.lot.EMPLOYEETRANSACTIONID,
                    espp => espp.EMPLOYEETRANSACTIONID,
                    (x, espp) => new
                                 {
                                     x.lot,
                                     x.EQUITYHOLDERCODE,
                                     x.SECURITYNAME,
                                     x.exercise,
                                     x.grant,
                                     op = espp == null ? null : espp.OFFERINGPERIODNUM,
                                     pp = espp == null ? null : espp.PURCHASEPERIODNUM,
                                     offeringPeriodId = espp == null ? (decimal?)null : espp.OFFERINGPERIODID
                                 }
                )
                .LeftJoin(
                    rsEventsAndAwards,
                    x => x.lot.RSTAXABLEEVENTID,
                    r => r.RSTAXABLEEVENTID,
                    (x, r) => new LotWithMeta
                              {
                                  Lot = x.lot,
                                  EquityHoldeCode = x.EQUITYHOLDERCODE,
                                  SecurityName = x.SECURITYNAME,
                                  GrantType = x.grant != null
                                      ? x.grant.OPTIONTYPECODE
                                      : r != null && r.EMS_RS_AWARD != null ? r.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE : "",
                                  GrantPayMethod = x.exercise != null ? x.exercise.GRANTPRICEPAYMENTMETHOD : "",
                                  TaxPayMethod = x.exercise != null
                                      ? x.exercise.TAXPAYMENTMETHOD
                                      : r != null && r != null ? r.TAXPAYMENTMETHOD : "",
                                  OfferingPeriodNum = x.op,
                                  PurchasePeriodNum = x.pp,
                                  OfferingPeriodId = x.offeringPeriodId,
                                  GrantNumber = x.grant != null ? x.grant.GRANTNUMBER : "",
                                  GrantId = x.grant != null ? x.grant.GRANTID : (decimal?)null,
                                  AwardNumber = r != null && r.EMS_RS_AWARD != null ? r.EMS_RS_AWARD.AWARDNUMBER : "",
                                  AwardId = r != null && r.EMS_RS_AWARD != null ? r.EMS_RS_AWARD.RSAWARDID : (decimal?)null,
                                  ShareElectionMethod = x.exercise.SHAREELECTION ?? r.SHAREELECTION ?? null
                    }
                )
                .Where(x => x.Lot.COMPANYID == companyId && (equityHolderId == null || x.Lot.EQUITYHOLDERID == equityHolderId) &&
                            (x.ShareElectionMethod == null || !x.ShareElectionMethod.Equals(sellAllMethodValue)) &&
                            (!statusValues.Any() || statusValues.Contains(x.Lot.STATUS.ToUpper())));
            return lotWithMeta;
        }

        private Dictionary<decimal, Dictionary<string, decimal>> GetLotTransactionSharesLkp(params decimal[] lotIds)
        {
            var trxs = this.context.EMS_LONG_SHARES_TRANSACTIONS.AsNoTracking()
                .Where(t => lotIds.Contains(t.LOTID ?? 0))
                .Select(t => new
                {
                    t.LOTID,
                    t.TRANSACTIONTYPE,
                    t.TRANSACTIONSHARES
                });

            // TODO add sale lot status and status filter !!!!
            var filter = GetLotSaleFilter();
            string saleType = LotEventType.LSSale.ToString();
            var sales = this.context.EMS_LONG_SHARES_SALE_LOT.AsNoTracking()
                //.Include(sl => sl.EMS_LONG_SHARES_SALE)
                .Where(sl => lotIds.Contains(sl.LOTID ?? 0) && filter.Contains(sl.EMS_LONG_SHARES_SALE.STATUS))
                .Select(sl => new
                {
                    sl.LOTID,
                    TRANSACTIONTYPE = "sale_type",
                    TRANSACTIONSHARES = sl.SHARES
                });
            var sharesByTrxType = trxs.Concat(sales).ToList();

            var lkp = sharesByTrxType
                .GroupBy(u => u.LOTID ?? 0)
                .Select(grp => new
                {
                    lotId = grp.Key,
                    sharesByTrx = grp
                        .Select(rpl => new
                        {
                            rpl.LOTID,
                            rpl.TRANSACTIONSHARES,
                            TRANSACTIONTYPE = rpl.TRANSACTIONTYPE == "sale_type" ? saleType : rpl.TRANSACTIONTYPE
                        })
                        .GroupBy(g => g.TRANSACTIONTYPE)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.TRANSACTIONSHARES ?? 0).Sum())
                })
                .ToDictionary(a => a.lotId, a => a.sharesByTrx);

            return lkp;
        }

        private void ProcessQueuedRSSaleItems(PartnerAPIClient partnerApiClient, int companyId)
        {
            var rsReleaseRequests = new List<RSReleaseRequest>();
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale);
            var pendingLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Pending);

            // Get all Queued RS Sale Request Event with 'Pending' lot status 
            // Pending lot status means that the Shares Deposit has been requested.
            var entities = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(l => l.EVENTSTATUS == lotEventStatus
                         && l.EVENTTYPE == lotEventType
                         && l.EMS_LONG_SHARES_LOT.COMPANYID == companyId
                         && l.EMS_LONG_SHARES_LOT.STATUS == pendingLotStatus)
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
                    entity.EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);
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
                                     && t.EVENTSTATUS == lotEventStatus
                                     && t.EVENTTYPE == lotEventType)
                            .FirstOrDefault();
                        entity.EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);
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

        private IEnumerable<string> GetLotSaleFilter()
        {
            return new[]
            {
                _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Complete),
                _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Filled),
                _lsEnumTranslator.TranslateSaleStatus(SaleStatus.PartialFilled),
                _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Pending),
                _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold),
            };
        }

        private IEnumerable<LotTransactionDetails> GetLotTransactionDetailsRaw(int lotId, int equityHolderId)
        {
            var filter = GetLotSaleFilter();
            return this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .Where(lot => lot.EQUITYHOLDERID == equityHolderId && lot.LOTID == lotId)
                .Join(
                    context.EMS_LONG_SHARES_SALE_LOT.AsNoTracking(),
                    lot => lot.LOTID,
                    sl => sl.LOTID,
                    (lot, sl) => sl)
                .Join(
                    context.EMS_LONG_SHARES_SALE.AsNoTracking()
                        .Where(sale => filter.Contains(sale.STATUS)),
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
                if (!IsLongSharesEventFound(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested), d.DepositID))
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
                        EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit),
                        EVENTSTATUS = (d.Result != (int)ResultCodes.SUCCESSFUL || depositConfirmedResult.Result != (int)ResultCodes.SUCCESSFUL) ? _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Invalid) : _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed),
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
                        lsLot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.DepositFailed);
                    }
                    else
                    {
                        // Update Lot Status based on the sum of the Shares Deposit Confirmed successfully.
                        decimal totalSharesConfirmed = GetTotalSharesConfirmed(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed));
                        if (depositConfirmedResult.Result == (int)ResultCodes.SUCCESSFUL
                        &&  totalSharesConfirmed >= lsLot.NUMBEROFSHARES 
                        &&  lsLot.STATUS != _lsEnumTranslator.TranslateLotStatus(LotStatus.Active))
                        {
                            lsLot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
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

        private PARTINT_PARTNER GetPartner(decimal issuerCompanyId)
        {
            var issuer = context.PARTINT_ISSUERS.Where(i => i.COMPANYID == issuerCompanyId).FirstOrDefault();
            if (issuer != null)
            {
                return context.PARTINT_PARTNERS.Where(p => p.PARTNERID == issuer.PARTNERID).FirstOrDefault();                
            }
            return null;
        }

        private async Task<bool> SendUpdateLotsRequestAsync(PartnerAPIClient partnerApiClient, UpdateLotsRequests updLotsRequests)
        {
            var jsonRequest = JsonConvert.SerializeObject(updLotsRequests);
            var updateLotResponse = await partnerApiClient.SendUpdateLotsRequestAsync(jsonRequest);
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
                depositReq.AccountNumber = GetAccountNumberAndAdvisorId(brokerId,
                    eventLog.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.Value)
                    .AccountNumber;
                depositReq.LotId = eventLog.LOTID.ToInt();
                depositReq.TickerSymbol = GetTickerSymbol((int)eventLog.EMS_LONG_SHARES_LOT.COMPANYID);
                depositReq.NumberOfShares = eventLog.NUMBEROFSHARES;
                depositReq.CostBasis = eventLog.COSTBASIS;
                depositReq.DateAcquired = eventLog.DATEACQUIRED.Value;
                depositReq.ShareSource = eventLog.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE;
                depositReq.TaxSource = eventLog.TAXSOURCE;
                depositReq.PurchaseSource = eventLog.PURCHASESOURCE;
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
                    var depositLotIds = new List<decimal>();
                    var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
                    var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);

                    depositResponse.ForEach(d =>
                    {
                        var entity = context.EMS_LONG_SHARES_EVENT_LOG
                                            .Where(t => t.LOTID == d.LotId
                                                     && t.EVENTSTATUS == lotEventStatus
                                                     && t.EVENTTYPE == lotEventType)
                                                .FirstOrDefault();
                        var eventId = entity.EVENTID;

                        entity.EVENTSTATUS = (d.Result == (int)ResultCodes.SUCCESSFUL) ? _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested) : _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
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
                            UpdateLotStatus(entity.LOTID.ToInt(), _lsEnumTranslator.TranslateLotStatus(LotStatus.Pending));

                            // Add the lotid of the successful Deposit Request to depositLotIds 
                            depositLotIds.Add(entity.LOTID);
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

        private void SendUpdateLotRequestsAndLogResponse(PartnerAPIClient partnerApiClient, List<UpdateLotDetails> updateLots)
        {
            var updateLotRequests = new UpdateLotsRequests
            {
                lots = updateLots.Select(ul => ul.GetDto()).ToList()
            };

            // Send Update Lot Requests
            var requestAccepted = SendUpdateLotsRequestAsync(partnerApiClient, updateLotRequests).Result;

            // Check if Request is Accepted
            if (!requestAccepted)
            {
                return;
            }

            // Create an entry in the ems_long_shares_event_log for the updateLot Response batch.
            foreach (var updateLot in updateLots)
            {
                var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                {
                    ORDERID = updateLot.OrderId,
                    EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot),
                    EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed),
                    TRANSFERDATETIME = null,
                    LASTMODUSERID = 0
                };
                CreateLongSharesEventLog(updateLot.Lot, lsEventLog);
            }
            context.SaveChanges();
        }

        private void UpdateSaleStatus(List<decimal> saleIds)
        {
            var saleStatusComplete = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Complete);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot);
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed);
            
            var updateLotEvents = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(el => el.EVENTTYPE == lotEventType
                          && el.EVENTSTATUS == lotEventStatus);

            var salesToUpdate = context.EMS_LONG_SHARES_SALE_LOT
                .Where(sl => saleIds.Contains(sl.SALEID ?? 0))
                .LeftJoin(
                    updateLotEvents,
                    sl => sl.LOTID,
                    el => el.LOTID,
                    (sl, el) => new
                    {
                        sl,
                        hasUpdateRecord = el != null
                    })
                .GroupBy(x => x.sl.SALEID)
                .Where(grp => grp.All(x => x.hasUpdateRecord))
                .SelectMany(grp => grp.Select(x => x.sl.EMS_LONG_SHARES_SALE))
                .Distinct()
                .ToList();

            foreach (EMS_LONG_SHARES_SALE sale in salesToUpdate)
            {
                sale.STATUS = saleStatusComplete;
            }
        }

        private SaveResult CreateLotForOptionExercise(int companyId, int equityHolderId, CreateLotRequest request)
        {
            var result = new SaveResult();
            var awardTranslator = new AwardEnumTranslator();

            try
            {                
                // Retrieve the needed exercise information
                var exerciseData = context.BS__EMS_STOCK_OPTION_EXERCISES
                    .Join(context.BS__EMS_STOCK_OPTION_PLANS,
                          ex => ex.BS__EMS_OPTION_GRANT.STOCKOPTIONPLANID,
                          op => op.STOCKOPTIONPLANID,
                          (ex, op) => new
                          {
                              exerciseId = ex.EXERCISEID,
                              exerciseDate = ex.EXERCISEDATE,
                              sharesExercised = ex.SHARESEXERCISED,
                              marketPrice = ex.MARKETPRICE,
                              tradePrice = ex.TRADEPRICE,
                              lastModUserId = ex.LASTMODUSERID,
                              status = ex.STATUS,
                              sharesSwapTotal = ex.SHARESSWAPTOTAL,
                              sharesWhTotal = ex.SHARESWHTOTAL,
                              shareElection = ex.SHAREELECTION,
                              companyId = ex.BS__EMS_OPTION_GRANT.COMPANYID,
                              equityHolderId = ex.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                              optionTypeCode = ex.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                              securityId = op.SECURITYID
                          })
                    .Join(context.EMS_ORDERS,
                          exop  => exop.exerciseId,
                          order => order.EXERCISEID,
                          (exop, order) => new { exop, orderId = order.ORDERID })
                    .Where(ex => ex.exop.companyId == companyId
                              && ex.exop.equityHolderId == equityHolderId
                              && ex.exop.exerciseId == request.SourceId)
                    .FirstOrDefault();
                if (exerciseData != null)
                {
                    /* Compute for net shares */
                    var netshares = exerciseData.exop.sharesExercised - exerciseData.exop.sharesSwapTotal - exerciseData.exop.sharesWhTotal;

                    // Create a new lot
                    var lotId = AddLot(new EMS_LONG_SHARES_LOT
                    {
                        LOTDATE = exerciseData.exop.exerciseDate,
                        COMPANYID = exerciseData.exop.companyId,
                        EQUITYHOLDERID = exerciseData.exop.equityHolderId,
                        SECURITYID = exerciseData.exop.securityId,
                        EXERCISEID = exerciseData.exop.exerciseId,
                        NUMBEROFSHARES = netshares,
                        COSTBASIS = exerciseData.exop.marketPrice,
                        ACQUISITIONSOURCE = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise),
                        STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.NewSale),
                        LASTMODUSERID = exerciseData.exop.lastModUserId
                    }).ToInt();

                    // Check if Exercise for Same Day Sale or 'SA' (Sell All)
                    var sameDaySale = awardTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);
                    if (lotId > 0 &&  exerciseData.exop.shareElection == sameDaySale)
                    {
                        // Create Sale Record with Pending Status
                        var saleId = AddSale(new EMS_LONG_SHARES_SALE
                        {
                            ORDERDATE = exerciseData.exop.exerciseDate,
                            ORDERID = exerciseData.orderId,
                            FULFILLDATE = null,
                            LOTALLOCATION = null,
                            SALEPRICE = exerciseData.exop.tradePrice,
                            STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Pending),
                            LASTMODUSERID = exerciseData.exop.lastModUserId
                        });

                        // Map created lot to ems_long_shares_sale 
                        // by creating ems_long_shares_sale_lot record.
                        CreateSaleLot(saleId, lotId, netshares.ToInt(), exerciseData.exop.lastModUserId.ToInt());
                    }

                    result.RecordsChanged += context.SaveChanges();
                    result.CreatedIds.Add(lotId);
                }
                else
                {
                    result.Errors.Add("Requested exercise data not found.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("Failed to create lot for option exercise for exerciseId {0}", request.SourceId), ex);
                result.Errors.Add($"Failed to create lot for option exercise for exerciseId - {request.SourceId}");
            }
            return result;
        }

        private decimal AddLot(EMS_LONG_SHARES_LOT lot)
        {
            var lotId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_lotid.nextval from dual").FirstOrDefault();
            lot.LOTID = lotId;
            lot.LASTMODDATETIME = DateTime.Now;
            context.EMS_LONG_SHARES_LOTS.Add(lot);
            return lotId;
        }

        private decimal AddLotSale(EMS_LONG_SHARES_LOT_SALE lotSale)
        {
            var lotSaleId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_lot_sale_id.nextval from dual").FirstOrDefault().ToInt();
            lotSale.LOTSALEID = lotSaleId;
            lotSale.LASTMODDATETIME = DateTime.Now;
            //context.EMS_LONG_SHARES_LOT_SALE.Add(lotSale); //TODO: Uncomment
            return lotSaleId;
        }

        private int AddSale(EMS_LONG_SHARES_SALE sale)
        {
            var saleId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_sale_id.nextval from dual").FirstOrDefault().ToInt();
            sale.SALEID = saleId;
            sale.LASTMODDATETIME = DateTime.Now;
            context.EMS_LONG_SHARES_SALE.Add(sale);
            return saleId;
        }

        private void CreateSaleLot(int saleId, int lotId, int shares, int userId)
        {
            var newSaleLot = new EMS_LONG_SHARES_SALE_LOT
            {
                SALEID = saleId,
                LOTID = lotId,
                SHARES = shares,
                LASTMODUSERID = userId,
                LASTMODDATETIME = DateTime.Now
            };
            context.EMS_LONG_SHARES_SALE_LOT.Add(newSaleLot);
        }

        private void UpdateSaleLotStatus(int saleId, string lotStatus)
        {
            var lotsFromSale = context.EMS_LONG_SHARES_SALE_LOT
                .Where(sl => sl.SALEID == saleId)
                .Select(sl => sl.EMS_LONG_SHARES_LOT)
                .ToList();

            foreach(var lot in lotsFromSale)
            {
                lot.STATUS = lotStatus;
            }
        }

        private string GetTaxSource(EMS_LONG_SHARES_LOT lot)
        {
            string taxSource = string.Empty;
            if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
            {
                var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES
                                      .Where(e => e.EXERCISEID == lot.EXERCISEID)
                                      .Select(e => new
                                      {
                                          TaxPaymentMethod = e.TAXPAYMENTMETHOD
                                      }).FirstOrDefault();

                taxSource = _lsEnumTranslator.TranslateTaxSource(exercise.TaxPaymentMethod);

            }
            else if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease))
            {
                var rstaxevent = context.EMS_RS_TAXABLE_EVENTS
                                      .Where(e => e.RSTAXABLEEVENTID == lot.RSTAXABLEEVENTID)
                                      .Select(e => new
                                      {
                                          TaxPaymentMethod = e.TAXPAYMENTMETHOD
                                      }).FirstOrDefault();

                taxSource = _lsEnumTranslator.TranslateTaxSource(rstaxevent.TaxPaymentMethod);
            }

            return taxSource;
        }

        private CoverData GetCoverDetail(int userId, int depositId)
        {
            var coverData = new CoverData
            {
                DepositId = depositId,
                TaxFundingAmount = 0,
                ExerciseFundingAmount = 0,
                Result = (int)ResultCodes.SUCCESSFUL,
                ResultDetail = new List<int>()
            };

            try
            {
                var eventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
                var eventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);

                // Get Lot Deposit Information
                var depositEvent = context.EMS_LONG_SHARES_EVENT_LOG
                    .Join(context.EMS_LONG_SHARES_LOTS,
                      dep => dep.LOTID,
                      lot => lot.LOTID,
                      (dep, lot) => new { dep, lot })
                    .Where(e => e.dep.DEPOSITID == depositId
                             && e.dep.EVENTTYPE == eventType
                             && e.dep.EVENTSTATUS == eventStatus)
                    .FirstOrDefault();
                if (depositEvent != null)
                {
                    // Get Tax Funding Amount
                    coverData.TaxFundingAmount = GetTaxFundingAmount(depositEvent.lot);

                    // Get Exercise Funding Amount
                    coverData.ExerciseFundingAmount = GetExerciseFundingAmount(depositEvent.lot);

                    // Create an entry in the ems_long_shares_event_log for the Cover Sent.
                    var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                    {
                        EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.CoverSent),
                        EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed),
                        DEPOSITID = depositId,
                        TAXFUNDAMOUNT = coverData.TaxFundingAmount,
                        EXERCISEFUNDAMOUNT = coverData.ExerciseFundingAmount,
                        TRANSFERDATETIME = null,
                        LASTMODUSERID = userId
                    };
                    CreateLongSharesEventLog(depositEvent.lot, lsEventLog);

                    //save changes
                    context.SaveChanges();
                }
                else
                {
                    // Update Result code
                    coverData.Result = (int)ResultCodes.BAD_REQUEST;

                    // Add error code to resultDetails
                    coverData.ResultDetail.Add((int)ConfirmationError.DEPOSIT_ID_NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error(string.Format("Failed to get cover data for depositid {0} - ", depositId), ex);

                // Update Result code
                coverData.Result = (int)ResultCodes.BAD_REQUEST;

                // Add error code to resultDetails
                coverData.ResultDetail.Add((int)ConfirmationError.UNKNOWN);
            }
            return coverData;
        }

        private ILotSaleReviewResult GetLotSaleReviewData(
            LotSaleRequestDto dto,
            int companyId,
            int equityHolderId,
            string ticker,
            int brokerId,
            string accountNumber)
        {
            // validate request dto
            if (dto == null || dto.lotShareSales == null || !dto.lotShareSales.Any())
            {
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }

            if (!this.LongSharesFeatureEnabledForParticipant(companyId))
            {
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }

            var lotSales = dto.lotShareSales
                .GroupJoin(
                    this.GetLongSharesRaw(companyId, 2, equityHolderId, new[] { LotStatus.Active })
                        .ToList(),
                    req => req.lotId,
                    ls => ls.lotid,
                    (req, ls) => new
                    {
                        LotId = req.lotId,
                        SharesToSell = req.numOfShares,
                        // requested lot belongs to equity holder AND requested shares within available limit
                        IsValidLotRequest = ls != null && ls.Select(l => l.availableshares).FirstOrDefault() >= req.numOfShares,
                        RequestedShares = req.numOfShares,
                        Lot = ls.FirstOrDefault()
                    })
                .ToList();

            if (lotSales.Any(ls => !ls.IsValidLotRequest))
            {
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }

            if (lotSales.GroupBy(l => l.Lot.securityid).Count() > 1)
            {
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }

            var hasBalance = CheckAccountSharesBalance(
                companyId,
                brokerId,
                accountNumber,
                equityHolderId,
                ticker,
                lotSales.Sum(ls => ls.RequestedShares));
            if (!hasBalance)
            {
                return new LotSaleReviewResult(LOT_SALE_SHARES_BALANCE_ERR);
            }

            // get market price and ticker
            double marketPrice = GetCurrentMarketPrice(ticker);

            // calculate fees
            decimal totalSharesToSell = lotSales.Select(lot => lot.RequestedShares).Sum();
            decimal? fees = this.GetLotSaleFees(totalSharesToSell, marketPrice, companyId);

            return new LotSaleReviewResult
            {
                CompanyTicker = ticker,
                CurrentMarketPrice = marketPrice,
                TotalFeesAndCommissions = fees,
                LotsToReview = lotSales
                    .Select(l => new LongSharesSaleLot
                    {
                        availableshares = l.Lot.availableshares,
                        awardNumber = l.Lot.awardNumber,
                        costbasis = l.Lot.costbasis,
                        equityholdercode = l.Lot.equityholdercode,
                        grantNumber = l.Lot.grantNumber,
                        grantpricepaymentmethod = l.Lot.grantpricepaymentmethod,
                        granttype = l.Lot.granttype,
                        lotdate = l.Lot.lotdate,
                        lotid = l.Lot.lotid,
                        name = l.Lot.name,
                        numberofshares = l.Lot.numberofshares,
                        offeringPeriodNumber = l.Lot.offeringPeriodNumber,
                        purchasePeriodNumber = l.Lot.purchasePeriodNumber,
                        securityname = l.Lot.securityname,
                        securityid = l.Lot.securityid,
                        sharessold = l.Lot.sharessold,
                        sharesSoldOrTransfered = l.Lot.sharesSoldOrTransfered,
                        sharesToSell = l.SharesToSell,
                        sourceevent = l.Lot.sourceevent,
                        sourceid = l.Lot.sourceid,
                        status = l.Lot.status,
                        taxpaymentmethod = l.Lot.taxpaymentmethod,
                        transferInPartner = l.Lot.transferInPartner,
                        transferOutPartner = l.Lot.transferOutPartner
                    }).ToList()
            };
        }

        private (decimal? orderId, IEnumerable<string> errors) CreateFixOrderForLotSale(
            string webserviceHost,
            string lsSaleId,
            decimal securityId,
            decimal numberOfShares,
            decimal? limitPrice,
            SaleOrderType orderType,
            DateTime orderDate,
            string suid,
            decimal brokerId,
            decimal advisorId,
            string ticker,
            string accountNumber,
            decimal companyId,
            decimal equityHolderId,
            decimal userId)
        {
            // validate order
            bool hasError = false;
            if (string.IsNullOrEmpty(webserviceHost))
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid webserviceHost");
            }
            if (string.IsNullOrEmpty(lsSaleId))
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid SaleId");
            }
            if (string.IsNullOrEmpty(suid))
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid SUID");
            }
            if (string.IsNullOrEmpty(ticker))
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid ticker");
            }
            if (string.IsNullOrEmpty(accountNumber))
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid accountNumber");
            }
            if (numberOfShares < 1)
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid numberOfShares");
            }
            if (brokerId < 1)
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid brokerId");
            }
            if (advisorId < 1)
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid advisorId");
            }
            if (limitPrice.GetValueOrDefault() < 0)
            {
                hasError = true;
                Log.Error("Failed to submit FIX order. Invalid limitPrice");
            }
            if (hasError)
            {
                return (null, new List<string> { LOT_SALE_INVALID_FIX_REQUEST });
            }

            // get order id
            var orderId = context.Database.SqlQuery<decimal>("select seq_ems_order.nextval from dual")
                .FirstOrDefault();

            // get order sequence number
            var companyIdParam = new OracleParameter(
                ":companyId", OracleDbType.Int32, ParameterDirection.Input);
            companyIdParam.Value = companyId;
            var userIdParam = new OracleParameter(
                ":userId", OracleDbType.Int32, ParameterDirection.Input);
            userIdParam.Value = userId;
            var outNextOrderSeqNoParam = new OracleParameter(
                ":outmessage", OracleDbType.Int32, ParameterDirection.Output);
            context.Database.ExecuteSqlCommand(
                @"BEGIN pkg_ems_order.sp_get_next_sequenceno(
                    InCompanyID => :companyId,
                    InUserID => :userId,
                    OutNextOrderSequenceNumber => :outmessage);
                END;",
                companyIdParam, userIdParam, outNextOrderSeqNoParam);
            int orderSeqNo = outNextOrderSeqNoParam.Value.ToInt();

            string orderStatus = orderType == SaleOrderType.NA ? "F" : "P";

            FixOrderType fixOrder = orderType == SaleOrderType.MKT ?
                FixOrderType.Market : FixOrderType.Limit;

            DateTime orderExpirationDate = orderDate;
            FixTimeInForce fixTime = FixTimeInForce.Day;
            if (orderType == SaleOrderType.GTC)
            {
                fixTime = FixTimeInForce.GoodTillCancel;
                var gtcExpSrc = context.EMS_COMPANY_BROKERS.AsNoTracking()
                    .Where(cb => cb.COMPANYID == companyId && cb.BROKERID == brokerId)
                    .Select(cb => new { cb.GTCMONTHSUNTILEXPIRE, cb.GTCDAYSUNTILEXPIRE })
                    .FirstOrDefault();

                if (gtcExpSrc != null)
                {
                    orderExpirationDate = orderExpirationDate
                        .AddMonths((int)gtcExpSrc.GTCMONTHSUNTILEXPIRE)
                        .AddDays((int)gtcExpSrc.GTCDAYSUNTILEXPIRE);
                }
            }

            var newOrder = new EMS_ORDER
            {
                // pre-req
                ORDERID = orderId,
                ORDEREXPIRATIONDATE = orderExpirationDate,
                ORDSEQUENCENO = orderSeqNo,
                // Hardcoded Values
                ORDERTYPEID = 1,        // FIX
                TRANSACTIONTYPECODE = EMS_ORDER_TRX_LONGSHARES,
                CANCELREJECTED = "N",
                // order metadata
                ACCOUNTNUMBER = accountNumber,
                ACTION = orderType.ToString(),
                ADVISORID = advisorId,
                BROKERID = brokerId,
                COMPANYID = companyId,
                CREATEDATETIME = DateTime.Now,
                EQUITYHOLDERID = equityHolderId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                REQUESTEDLIMITPRICE = limitPrice,
                REQUESTEDSHAREQUANTITY = numberOfShares,
                SECURITYID = securityId,
                STATUS = orderStatus,
                TICKERSYMBOL = ticker,
            };
            context.EMS_ORDERS.Add(newOrder);
            context.SaveChanges();

            (int fixOrderId, string errorMessage) = _fixService.CreateFIXOrder(
                webserviceHost,
                suid,
                brokerId,
                accountNumber,
                ticker,
                numberOfShares,
                limitPrice.GetValueOrDefault(),
                orderExpirationDate,
                fixOrder,
                fixTime,
                FixTransactionType.X,       // ONLY E, R and X are allowed in the db!
                lsSaleId);

            if (!string.IsNullOrEmpty(errorMessage) || fixOrderId < 1)
            {
                // cancel the order
                newOrder.STATUS = "X";
                newOrder.CANCELLATIONREASONID = (int)OrderCancelReasonCode.SystemError;
                newOrder.STATUSMESSAGE = "System Error";
                context.SaveChanges();

                return (null, new[] { errorMessage ?? LOT_SALE_SERVER_ERR });
            }
            newOrder.FIXORDERID = fixOrderId;
            context.SaveChanges();
            
            return (newOrder.ORDERID, Enumerable.Empty<string>());
        }

        private void GenerateLotsFromFilledOptionExerciseOrders(DateTime? starting = null, DateTime? ending = null)
        {
            //Get all partner company IDs
            var CompanyIdToPartnerId = _partnerIntegrationRepository.GetAllPartners().ToDictionary(k => (decimal)k.CompanyId, v => v.Id);
            if (CompanyIdToPartnerId != null && CompanyIdToPartnerId.Count > 0)
            {
                var start = starting ?? DateTime.Today;
                var end = ending ?? DateTime.Now;
                var exerciseTranslator = new ExerciseEnumTranslator();
                var settled = exerciseTranslator.TranslateExerciseStatus(ExerciseStatus.Settled);
                var transacted = exerciseTranslator.TranslateExerciseStatus(ExerciseStatus.Transacted);

                var transactionTranslator = new TransactionEnumTranslator();
                var orderFilled = transactionTranslator.TranslateOrderStatus(OrderStatus.Filled, useOracleCode: true);

                var missingLotData = context.BS__EMS_STOCK_OPTION_EXERCISES
                    .Join(context.EMS_ORDERS,
                        j => j.EXERCISEID,
                        o => o.EXERCISEID,
                        (j, o) => new { exericise = j, order = o })
                    .LeftJoin(context.EMS_LONG_SHARES_LOTS,
                        j => j.exericise.EXERCISEID,
                        l => l.EXERCISEID,
                        (j, l) => new { j.exericise, j.order, lot = l })
                    .LeftJoin(context.EMS_ORDERS,
                        j => j.exericise.PARTIALFILLFIRSTEXERCISEID,
                        o => o.EXERCISEID,
                        (j, o) => new { j.exericise, j.order, j.lot, parentOrder = o })
                    .Where(j => j.order.BROKERID.HasValue
                        && j.lot == null
                        && ((j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.HasValue && (j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.Value >= start))
                            || (j.order.STATUSLASTUPDATED >= start))
                        && ((j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.HasValue && (j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.Value <= end))
                            || (j.order.STATUSLASTUPDATED <= end))
                        && ((j.exericise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.PROHIBITESPPLONGSHARES == null)
                            || (j.exericise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.PROHIBITESPPLONGSHARES.ToUpper() != "Y"))
                        && j.exericise.STATUS != null
                        && ((j.exericise.STATUS.ToUpper() == transacted) || (j.exericise.STATUS.ToUpper() == settled))
                        && j.order.STATUS != null
                        && j.order.STATUS.ToUpper() == orderFilled)
                    .Select(x => new
                    {
                        x.exericise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.SECURITYID,
                        x.exericise.BS__EMS_OPTION_GRANT.COMPANYID,
                        x.exericise.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                        x.exericise.EXERCISEID,
                        x.exericise.LASTMODUSERID,
                        x.order.BROKERID,
                        x.order.FILLEDPRICE,
                        x.order.FILLEDQUANTITY,
                        ORDERID = x.parentOrder == null ? x.order.ORDERID : x.parentOrder.ORDERID
                    }).ToList();

                if (missingLotData != null && missingLotData.Count > 0)
                {
                    decimal? lotId = null;
                    decimal? lotSaleId = null;
                    var lotSource = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
                    var lotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created);
                    int? orderId = null;
                    IsFeatureEnabledResult result;
                    var soldStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold);

                    foreach (var datum in missingLotData)
                    {
                        try
                        {
                            orderId = datum.ORDERID.ToInt();
                            //Check if long shares feature is enabled for the company and that the broker matches a partner
                            result = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, datum.COMPANYID.ToInt());
                            if (result.Enabled && (result.PartnerIds != null)
                                && CompanyIdToPartnerId.ContainsKey(datum.BROKERID.Value) && result.PartnerIds.Contains(CompanyIdToPartnerId[datum.BROKERID.Value]))
                            {
                                // Create a new lot
                                lotId = AddLot(new EMS_LONG_SHARES_LOT
                                {
                                    ACQUISITIONSOURCE = lotSource,
                                    COMPANYID = datum.COMPANYID,
                                    COSTBASIS = datum.FILLEDPRICE,
                                    EQUITYHOLDERID = datum.EQUITYHOLDERID,
                                    EXERCISEID = datum.EXERCISEID,
                                    LASTMODUSERID = datum.LASTMODUSERID,
                                    LOTDATE = DateTime.Today,
                                    NUMBEROFSHARES = datum.FILLEDQUANTITY,
                                    SECURITYID = datum.SECURITYID,
                                    STATUS = lotStatus
                                });

                                lotSaleId = AddLotSale(new EMS_LONG_SHARES_LOT_SALE
                                {
                                    DATETIMECREATED = DateTime.Now,
                                    FULFILLDATETIME = DateTime.Now,
                                    LOTID = lotId.Value,
                                    ORDERID = datum.ORDERID,
                                    SALEPRICE = datum.FILLEDPRICE,
                                    SHARESFILLED = datum.FILLEDQUANTITY,
                                    SHARESREQUESTED = datum.FILLEDQUANTITY,
                                    STATUS = soldStatus
                                });
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error(string.Format("Hangfire: Unable to generate long share lot and/or lot sale for order (Order ID: {0}, Lot ID: {1}, Lot Sale ID {2})",
                                orderId.HasValue ? orderId.Value.ToString() : "null", lotId.HasValue ? lotId.Value.ToString() : "null", lotSaleId.HasValue ? lotSaleId.Value.ToString() : "null"), ex);
                        }
                    }
                    context.SaveChanges();
                }
            }
        }
        
        class EMS_LONG_SHARES_LOT_SALE //TODO: Remove
        {
            public DateTime DATETIMECREATED { get; set; }
            public DateTime? FULFILLDATETIME { get; set; }
            public DateTime LASTMODDATETIME { get; set; }
            public decimal? LASTMODUSERID { get; set; }
            public decimal LOTID { get; set; }
            public decimal LOTSALEID { get; set; }
            public decimal? ORDERID { get; set; }
            public decimal? SALEPRICE { get; set; }
            public decimal? SHARESFILLED { get; set; }
            public decimal SHARESREQUESTED { get; set; }
            public string STATUS { get; set; }
            public virtual EMS_LONG_SHARES_LOT EMS_LONG_SHARES_LOT { get; set; }
            public virtual EMS_ORDER EMS_ORDER { get; set; }
        }

        private void SplitPartiallyFilledLotOrders(DateTime? starting = null, DateTime? ending = null)
        {
            var start = starting ?? DateTime.Today;
            var end = ending ?? DateTime.Now;

            var transactionTranslator = new TransactionEnumTranslator();
            var status = new[] {
                transactionTranslator.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true),
                transactionTranslator.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true),
                transactionTranslator.TranslateOrderStatus(OrderStatus.PendingCancellation, useOracleCode: true)};
            var orderPartialFill = transactionTranslator.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true);
            var orderPending = transactionTranslator.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true);
            var orderPendingCancellation = transactionTranslator.TranslateOrderStatus(OrderStatus.PendingCancellation, useOracleCode: true);

            var splitOrderIds = context.EMS_ORDERS
                .Include(f => f.EMS_FIX_ORDER)
                .Where(x => x.TRANSACTIONTYPECODE != null
                    && x.STATUS != null
                    && x.TRANSACTIONTYPECODE == EMS_ORDER_TRX_LONGSHARES
                    && ((x.EMS_FIX_ORDER.TRANSACTIONDATETIME.HasValue && (x.EMS_FIX_ORDER.TRANSACTIONDATETIME.Value >= start))
                        || (x.STATUSLASTUPDATED >= start))
                    && ((x.EMS_FIX_ORDER.TRANSACTIONDATETIME.HasValue && (x.EMS_FIX_ORDER.TRANSACTIONDATETIME.Value <= end))
                        || (x.STATUSLASTUPDATED <= end))
                    && status.Contains(x.STATUS)
                    && x.EMS_FIX_ORDER.FILLEDQUANTITY > 0)
                .Select(x => x.ORDERID)
                .ToList();

            if (splitOrderIds != null && splitOrderIds.Count > 0)
            {
                foreach (var orderId in splitOrderIds)
                {
                    try
                    {
                        SplitLotSales(GetLotSaleInfo(orderId));
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Hangfire: Unable to perform end of day split of long share sales for order (Order ID: {orderId})", ex);
                    }
                }
            }
        }

        private void CancelLimitAndExpiredLotSaleOrders()
        {
            var transactionTranslator = new TransactionEnumTranslator();
            var actions = new[] {
                transactionTranslator.TranslateOrderActionType(OrderActionType.DayLimit, useOracleCode: true),
                transactionTranslator.TranslateOrderActionType(OrderActionType.GoodTillCancelled, useOracleCode: true),
                transactionTranslator.TranslateOrderActionType(OrderActionType.Market, useOracleCode: true),
                transactionTranslator.TranslateOrderActionType(OrderActionType.NonMarketSale, useOracleCode: true)};
            var status = new[] {
                transactionTranslator.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true),
                transactionTranslator.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true),
                transactionTranslator.TranslateOrderStatus(OrderStatus.PendingCancellation, useOracleCode: true)};

            var cancelOrderIds = context.EMS_ORDERS //TODO: Start with lot sales so you can exclude finished records
                .Where(x => x.TRANSACTIONTYPECODE != null
                    && x.STATUS != null
                    && x.ACTION != null
                    && x.TRANSACTIONTYPECODE == EMS_ORDER_TRX_LONGSHARES
                    && x.ORDEREXPIRATIONDATE < DateTime.Today.AddDays(1)
                    && status.Contains(x.STATUS)
                    && actions.Contains(x.ACTION))
                .Select(x => x.ORDERID)
                .Distinct()
                .ToList();

            if (cancelOrderIds != null && cancelOrderIds.Count > 0)
            {
                LotSaleInfo saleInfo;
                foreach (var orderId in cancelOrderIds)
                {
                    try
                    {
                        saleInfo = GetLotSaleInfo(orderId);
                        CancelLotSale(saleInfo);
                        _transactionRepository.CancelOrder(saleInfo.Order.COMPANYID, saleInfo.Order.ORDERID);
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Hangfire: Unable to cancel order and/or long share sales for order (Order ID: {orderId})", ex);
                    }
                }
                context.SaveChanges();
            }
        }

        private void CancelLotSale(LotSaleInfo saleInfo)
        {
            if (saleInfo == null)
            {
                throw new ArgumentNullException(nameof(saleInfo));
            }
            var cancelledStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Cancelled);
            var pendingStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Pending);

            if (saleInfo.SaleRecords != null && saleInfo.SaleRecords.Count > 0)
            {
                if (saleInfo.PartialFillAmount > 0)
                {
                    //Partial fill exists so splitting is necessary
                    SplitLotSales(saleInfo, true);
                }

                //Iterate over the sale records that are not finished
                foreach (var sale in saleInfo.SaleRecords.Where(x => pendingStatus.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)))
                {
                    sale.LASTMODDATETIME = DateTime.Now;
                    sale.STATUS = cancelledStatus;
                }
                context.SaveChanges();
            }
        }

        private void SplitLotSales(LotSaleInfo saleInfo, bool cancelAnySalesCreated = false)
        {
            if (saleInfo == null)
            {
                throw new ArgumentNullException(nameof(saleInfo));
            }
            var pendingStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Pending);
            var soldStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold);
            var createdSaleStatus = cancelAnySalesCreated ? _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Cancelled) : pendingStatus;

            if (saleInfo.SaleRecords != null && saleInfo.SaleRecords.Count > 0)
            {
                //Iterate over the sale records that are not finished (ordered by lot ID, FIFO)
                foreach (var sale in saleInfo.SaleRecords.Where(x => pendingStatus.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase))
                    .OrderBy(x => x.EMS_LONG_SHARES_LOT.LOTID))
                {
                    if (saleInfo.PartialFillAmount <= 0) break; //No shares left to process

                    sale.FULFILLDATETIME = DateTime.Now;
                    sale.LASTMODDATETIME = DateTime.Now;
                    sale.SALEPRICE = saleInfo.Order.EMS_FIX_ORDER.PRICE;
                    sale.STATUS = soldStatus;
                    if (sale.SHARESREQUESTED <= saleInfo.PartialFillAmount)
                    {
                        //Partial amount completely fills sale record (possibly with left overs)
                        sale.SHARESFILLED = sale.SHARESREQUESTED;
                        saleInfo.PartialFillAmount = saleInfo.PartialFillAmount - sale.SHARESREQUESTED;
                    }
                    else
                    {
                        //Partial amount only fills part of the sale record resulting in a new sale record (split)
                        sale.SHARESFILLED = saleInfo.PartialFillAmount;
                        AddLotSale(new EMS_LONG_SHARES_LOT_SALE
                        {
                            DATETIMECREATED = DateTime.Now,
                            LOTID = sale.LOTID,
                            ORDERID = sale.ORDERID,
                            SHARESREQUESTED = sale.SHARESREQUESTED - saleInfo.PartialFillAmount,
                            STATUS = createdSaleStatus
                        });
                        saleInfo.PartialFillAmount = 0;
                    }
                }
                context.SaveChanges();
            }
        }

        private LotSaleInfo GetLotSaleInfo(decimal orderId)
        {
            var saleInfo = new LotSaleInfo();

            saleInfo.SaleRecords = context.EMS_LONG_SHARES_SALE.Where(x => x.ORDERID == orderId)
               .Include(o => o.EMS_ORDER.EMS_FIX_ORDER)
               //.Include(l => l.EMS_LONG_SHARES_LOT) //TODO: Uncomment
               .Select(x => new EMS_LONG_SHARES_LOT_SALE()).ToList(); //TODO: Remove select

            if (saleInfo.SaleRecords != null && saleInfo.SaleRecords.Count > 0)
            {
                //Get the order.  All records have the same order so we only need the first (error if not found).
                saleInfo.Order = saleInfo.SaleRecords.FirstOrDefault(x => x.ORDERID == orderId).EMS_ORDER;

                if (saleInfo.Order.EMS_FIX_ORDER.FILLEDQUANTITY > 0)
                {
                    //Partially filled amount is the filled quantity from the order
                    //minus the sum of the shares filled from the associated sale records that are completed or sold
                    saleInfo.PartialFillAmount = saleInfo.Order.EMS_FIX_ORDER.FILLEDQUANTITY - saleInfo.SaleRecords
                        .Where(x => (_lsEnumTranslator.TranslateSaleStatus(SaleStatus.Complete).Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)
                            || _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold).Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)))
                        .Select(x => x.SHARESFILLED ?? 0).Sum();
                }
            }
            else
            {
                saleInfo.Order = context.EMS_ORDERS.FirstOrDefault(x => x.ORDERID == orderId);
            }
            if (saleInfo.Order == null)
            {
                throw new KeyNotFoundException($"Unable to get lot sale information for order. Order not found (Order ID: {orderId}).");
            }
            return saleInfo;
        }
        #endregion

        private class UpdateLotDetails : UpdateLotTdaDto
        {
            public EMS_LONG_SHARES_LOT Lot { get; set; }
            public decimal SaleId { get; set; }

            public UpdateLotTdaDto GetDto()
            {
                return new UpdateLotTdaDto
                {
                    LotId = this.LotId,
                    OrderId = this.OrderId,
                    Shares = this.Shares
                };
            }
        }

        private class LotWithMeta
        {
            public EMS_LONG_SHARES_LOT Lot { get; set; }
            public string GrantType { get; set; }
            public string GrantPayMethod { get; set; }
            public string TaxPayMethod { get; set; }
            public decimal? GrantId { get; set; }
            public string GrantNumber { get; set; }
            public string AwardNumber { get; set; }
            public decimal? OfferingPeriodId { get; set; }
            public string OfferingPeriodNum { get; set; }
            public decimal? PurchasePeriodNum { get; set; }
            public string EquityHoldeCode { get; set; }
            public string SecurityName { get; set; }
            public decimal? AwardId { get; set; }
            public string ShareElectionMethod { get; set; }
        }

        private class XIgnieCredentials
        {
            public string USERNAME { get; set; }
            public string PASSWORD { get; set; }
        }

        private class EquityHolderAccountAndAdvisorId
        {
            public string AccountNumber { get; set; }
            public decimal AdvisorId { get; set; }
        }

        private class LotSaleInfo
        {
            public EMS_ORDER Order { get; set; }
            public List<EMS_LONG_SHARES_LOT_SALE> SaleRecords { get; set; }

            public decimal PartialFillAmount { get; set; }
        }
    }
}
