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
using EM.BusinessLogic.Transactions.Enums;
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
        private readonly LongSharesEnumTranslator _lsEnumTranslator;

        public LongSharesRepository(IOracleContext databaseContext, 
                                    IBrokerRepository brokerRepository,
                                    IPartnerIntegrationRepository partnerIntegrationRepository,
                                    LongSharesEnumTranslator longSharesEnumTranslator) : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _lsEnumTranslator = longSharesEnumTranslator;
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
                    var newLot = AddLot(new EMS_LONG_SHARES_LOT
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
                    });
                    lotId = newLot.LOTID.ToInt();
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

                            var lotSource = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
                            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
                            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

                            // Process queued requests per partner issuer.
                            foreach (var issuer in issuers)
                            {
                                // Get all Queued Shares Deposit Request Event for Option Exercises
                                var entities = context.EMS_LONG_SHARES_EVENT_LOG
                                    .Where(l => l.EVENTSTATUS == lotEventStatus
                                             && l.EVENTTYPE == lotEventType
                                             && l.EMS_LONG_SHARES_LOT.COMPANYID == issuer.COMPANYID
                                             && l.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE == lotSource)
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

                return this.GetLongSharesRaw(companyId, roleId, equityHolderId).ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long shares list.", ex);
            }
            return new List<LongSharesLot>();
        }
        public LongSharesLotDetail GetLongSharesDetailForEquityHolder(int companyId, int roleId, int equityHolderId, int lotId)
        {
            LongSharesLotDetail longShareDetail = GetLotDetailsRaw(companyId, roleId, equityHolderId, lotId);
            return longShareDetail;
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
                        QueueLongSharesLots(lot, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit));
                        lot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Queued);

                        // If Acquisition source is RSRelease and Tax Payment Method = STC
                        // Queue long shares lot RSSale Transaction 
                        if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease)
                        && lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == "STC")
                        {
                            QueueLongSharesLots(lot, _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale));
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

                    var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
                    var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);

                    // Get all Queued Shares Deposit Request Event found in the list of lotIds
                    var entities = context.EMS_LONG_SHARES_EVENT_LOG
                        .Where(l => l.EVENTSTATUS == lotEventStatus
                                 && l.EVENTTYPE == lotEventType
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
            var soldSaleStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold);
            var filledSaleStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Filled);

            foreach (var lotId in lotIds)
            {
                // Get Lot Sale Information
                var sales = context.EMS_LONG_SHARES_SALE_LOT
                    .Where(s => s.LOTID == lotId
                             && (s.EMS_LONG_SHARES_SALE.STATUS == soldSaleStatus
                             ||  s.EMS_LONG_SHARES_SALE.STATUS == filledSaleStatus))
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
                                EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot),
                                EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested),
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

        public void CheckOrderAndUpdateSaleStatus()
        {
            var pendingSaleStatus = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Pending);

            // Get all pending sale status from ems_long_shares_sale with FixOrderId != null
            var pendingSales = context.EMS_LONG_SHARES_SALE
                .Where(s => s.STATUS == pendingSaleStatus
                         && s.FIXORDERID != null)
                .ToList();

            // Create an instance of Enum Translator
            var transactionTranslator = new TransactionEnumTranslator();
            var exerciseTranslator = new ExerciseEnumTranslator();

            // Loop thru all the pending sale records then check if the FixOrderStatus (BrokerStatus) = 'FILLED'
            foreach (var pendingSale in pendingSales)
            {
                try
                {
                    // Get the FIX record
                    var fixRecord = context.EMS_FIX_ORDERS
                        .Where(f => f.FIXORDERID == pendingSale.FIXORDERID)
                        .FirstOrDefault();
                    if (fixRecord != null)
                    {
                        // Get the ems_order record
                        var order = context.EMS_ORDERS
                            .Where(o => o.ORDERID == fixRecord.ORDERID
                                     && o.EXERCISEID != null)
                            .FirstOrDefault();
                        if (order != null)
                        {
                            // Get the exercise record 
                            var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES
                                .Where(e => e.EXERCISEID == order.EXERCISEID)
                                .FirstOrDefault();
                            if (exercise != null)
                            {
                                // Check if status = 'FILLED', 
                                if (transactionTranslator.TranslateOrderStatus(order.STATUS, true) == OrderStatus.Filled)
                                {
                                    // Update sale status = 'Sold'
                                    pendingSale.STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Sold);

                                    // Create ems_long_shares_lot 
                                    var lot = CreateLotForOptionExercise(exercise.EXERCISEID.ToInt());

                                    // Map created lot to ems_long_shares_sale 
                                    // by creating ems_long_shares_sale_lot record.
                                    CreateSaleLot(pendingSale.SALEID.ToInt(), lot.LOTID.ToInt(), lot.NUMBEROFSHARES.ToInt(), lot.LASTMODUSERID.ToInt());
                                }
                                else if (transactionTranslator.TranslateOrderStatus(order.STATUS, true) == OrderStatus.Cancelled
                                     || transactionTranslator.TranslateOrderStatus(order.STATUS, true) == OrderStatus.ErroredOut
                                     || transactionTranslator.TranslateOrderStatus(order.STATUS, true) == OrderStatus.Busted)
                                {
                                    // Update sale status = 'Cancelled'
                                    pendingSale.STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Cancelled);

                                    // Update exercise status = 'C' for 'Cancelled'
                                    exercise.STATUS = exerciseTranslator.TranslateExerciseStatus(ExerciseStatus.Cancelled);
                                }
                                context.SaveChanges();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Hangfire: Unable to check order and update sale status for saleid {0}", pendingSale.SALEID), ex);
                }
            }
        }

        public int CreateLot(int sourceId, string sourceEvent)
        {
            var enumSourceEvent = _lsEnumTranslator.TranslateLotSource(sourceEvent);

            switch (enumSourceEvent)
            {
                case LotSource.OptionExercise:
                     var lot = CreateLotForOptionExercise(sourceId);
                     return lot.LOTID.ToInt();
                default:
                    throw new ArgumentException("Unsupported value for " + sourceEvent);
            }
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
        #endregion

        #region private methods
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
                    lsEventLog.NUMBEROFSHARES = lot.NUMBEROFSHARES.Value;
                    lsEventLog.COSTBASIS = lot.COSTBASIS.Value;
                    lsEventLog.TAXFUNDAMOUNT = GetTaxFundingAmount(lot);
                    lsEventLog.EXERCISEFUNDAMOUNT = GetExerciseFundingAmount(lot);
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
            if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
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

                taxFundingAmount = (string.IsNullOrEmpty(eventType) ? ((rstaxevent.TaxPaymentMethod == "ACCOUNT") ? rstaxevent.TaxFundingAmount : 0)
                                                                    : ((rstaxevent.TaxPaymentMethod == "STC") ? rstaxevent.TaxFundingAmount : 0));          
            }

            return taxFundingAmount;
        }

        private decimal GetExerciseFundingAmount(EMS_LONG_SHARES_LOT lot)
        {
            decimal exerciseFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise)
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
            bool enabled = context.EMS_COMPANY_EXTENDED.Where(ce => ce.COMPANYID == companyId && ce.PPT_PRT_SHOWLONGSHARES.ToUpper() == "Y")
                .Join(
                    context.EMS_FEATURE_PARTNER_ISSUERS.Where(fpi => fpi.ENABLED.ToUpper() == "Y"),
                    ce => ce.COMPANYID,
                    fpi => fpi.COMPANYID,
                    (ce, fpi) => fpi
                )
                .Join(
                    context.EMS_FEATURE_PARTNERS.Where(fp => fp.ENABLED.ToUpper() == "Y"),
                    fpi => new { fpi.FEATUREID, fpi.PARTNERID },
                    fp => new { fp.FEATUREID, fp.PARTNERID },
                    (fpi, fp) => fp.FEATUREID
                )
                .Join(
                    context.EMS_FEATURES.Where(f => f.FEATURECODE.ToUpper() == "LONGSHARES"),
                    fp => fp,
                    f => f.FEATUREID,
                    (fp, f) => true
                )
                .FirstOrDefault();

            return enabled;
        }

        private IEnumerable<LongSharesLot> GetLongSharesRaw(int companyId, int roleId, int? equityHolderId)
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
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale);

            // Get all Queued Shares Deposit Request Event
            var entities = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(l => l.EVENTSTATUS == lotEventStatus
                         && l.EVENTTYPE == lotEventType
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

                var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot);
                var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed);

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
                    .Where(el => el.eventtype == lotEventType
                              && el.eventtatus == lotEventStatus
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
                            EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot),
                            EVENTSTATUS = (d.Result == (int)ResultCodes.SUCCESSFUL) ? _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed) : _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error),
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
                                sale.STATUS = _lsEnumTranslator.TranslateSaleStatus(SaleStatus.Complete);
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

        private EMS_LONG_SHARES_LOT CreateLotForOptionExercise(int exerciseId)
        {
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
                              lastModUserId = ex.LASTMODUSERID,
                              status = ex.STATUS,
                              sharesSwapTotal = ex.SHARESSWAPTOTAL,
                              sharesWhTotal = ex.SHARESWHTOTAL,
                              companyId = ex.BS__EMS_OPTION_GRANT.COMPANYID,
                              equityHolderId = ex.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                              optionTypeCode = ex.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                              securityId = op.SECURITYID
                          })
                    .Where(ex => ex.exerciseId == exerciseId)
                    .FirstOrDefault();
                if (exerciseData != null)
                {
                    /* Compute for net shares */
                    var netshares = exerciseData.sharesExercised - exerciseData.sharesSwapTotal - exerciseData.sharesWhTotal;

                    // Create a new lot
                    var newLot = new EMS_LONG_SHARES_LOT
                    {
                        LOTDATE = exerciseData.exerciseDate,
                        COMPANYID = exerciseData.companyId,
                        EQUITYHOLDERID = exerciseData.equityHolderId,
                        SECURITYID = exerciseData.securityId,
                        EXERCISEID = exerciseData.exerciseId,
                        NUMBEROFSHARES = netshares,
                        COSTBASIS = exerciseData.marketPrice,
                        ACQUISITIONSOURCE = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise),
                        STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created),
                        LASTMODUSERID = exerciseData.lastModUserId
                    };
                    return (AddLot(newLot));
                }
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("Failed to create lot for option exercise for exerciseId {0}", exerciseId), ex);
            }
            return null;
        }

        private EMS_LONG_SHARES_LOT AddLot(EMS_LONG_SHARES_LOT lot)
        {
            var lotId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_lotid.nextval from dual").FirstOrDefault().ToInt();
            lot.LOTID = lotId;
            lot.LASTMODDATETIME = DateTime.Now;
            context.EMS_LONG_SHARES_LOTS.Add(lot);
            context.SaveChanges();
            return lot;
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
            context.SaveChanges();
        }
        #endregion
    }
}
