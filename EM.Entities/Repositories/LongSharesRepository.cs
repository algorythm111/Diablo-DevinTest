using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Orders;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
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
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class LongSharesRepository : SessionInfoRepository, ILongSharesRepository
    {
        private readonly AwardEnumTranslator _awardEnumTranslator;
        private readonly TaxEnumTranslator _taxEnumTranslator;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly LongSharesEnumTranslator _lsEnumTranslator;
        private readonly PreclearanceEnumTranslator _preclearanceEnumTranslator;
        private readonly ExerciseEnumTranslator _exerciseEnumTranslator;
        private readonly FeatureCodeEnumTranslator _featureCodeEnumTranslator;
        private readonly TransactionEnumTranslator _transactionEnumTranslator;
        private readonly ESPPEnumTranslator _esppEnumTranslator;
        private readonly IOrderRepository _orderRepository;
        private readonly ILongSharesLotUpdateManagerFactory _lsLotUpdateFactory;
        private readonly IESPPDispositionsRepository _esppDDRepo;
        private readonly IAwardRepository _awardRepo;
        private readonly INotificationRepository _notificationRepository;
        private readonly IPartnerAPIClientFactory _partnerApiFactory;
        private readonly BlackoutPeriodElectionTranslator _blackoutElectionTranslator;
        private readonly ILongSharesLotRepository _longSharesLotRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ISecuritiesRepository _securitiesRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        private readonly ILogger<LongSharesRepository> _logger;
        public const string EMS_ORDER_TRX_LONGSHARES = "LongSharesSale";
        public const string LOT_SALE_SERVER_ERR = "LotSaleServerError";
        public const string LOT_SALE_INVALID_DTO_ERR = "LotSaleInvalidDtoError";
        public const string LOT_SALE_SHARES_BALANCE_ERR = "LotSaleSharesBalanceError";
        public const string LOT_SALE_FIX_ERROR = "LotSaleFixError";
        public const string LS_FEATURE_DISABLED = "LSFeatureDisabled";
        public const string LOT_SALE_NOT_FOUND = "LSSaleNotFound";
        public const string LOT_SALE_CANNOT_CANCEL = "LSSaleCannotBeCancelled";
        public const string LOT_SALE_CANNOT_UPDATE = "LSSaleOrderCannotBeUpdated";
        public const string LOT_SALE_ORDER_UPDATE_INVALID_REQUEST = "LSSaleOrderUpdateInvalidRequest";
        public const string LOT_SALE_IN_BLACKOUT = "LotSaleInBlackout";
        public const int QDLotSaleFromPurchaseYears = 1;
        public const int QDLotSaleFromOfferingPeriodYears = 2;

        public LongSharesRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository, IFeatureRepository featureRepository,
            ITransactionRepository transactionRepository, LongSharesEnumTranslator longSharesEnumTranslator,
            PreclearanceEnumTranslator preclearanceEnumTranslator, AwardEnumTranslator awardEnumTranslator,
            ExerciseEnumTranslator exerciseEnumTranslator, FeatureCodeEnumTranslator featureCodeEnumTranslator,
            TaxEnumTranslator taxEnumTranslator, TransactionEnumTranslator transactionEnumTranslator,
            IOrderRepository orderRepository, ILongSharesLotUpdateManagerFactory lsUpdFac,
            IESPPDispositionsRepository esppDDRepo, IAwardRepository awardRepo,
            ESPPEnumTranslator esppTrans,
            INotificationRepository notificationRepository,
            IPartnerAPIClientFactory partnerApiFactory,
            BlackoutPeriodElectionTranslator blackoutElectionTranslator,
            ILongSharesLotRepository longSharesLotRepository,
            ICompanyRepository companyRepository,
            ISecuritiesRepository securitiesRepository,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            ILogger<LongSharesRepository> logger) : base(databaseContext)
        {
            _awardEnumTranslator = awardEnumTranslator;
            _taxEnumTranslator = taxEnumTranslator;
            _brokerRepository = brokerRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _featureRepository = featureRepository;
            _transactionRepository = transactionRepository;
            _lsEnumTranslator = longSharesEnumTranslator;
            _preclearanceEnumTranslator = preclearanceEnumTranslator;
            _exerciseEnumTranslator = exerciseEnumTranslator;
            _featureCodeEnumTranslator = featureCodeEnumTranslator;
            _transactionEnumTranslator = transactionEnumTranslator;
            _orderRepository = orderRepository;
            _lsLotUpdateFactory = lsUpdFac;
            _esppDDRepo = esppDDRepo;
            _awardRepo = awardRepo;
            _esppEnumTranslator = esppTrans;
            _notificationRepository = notificationRepository;
            _partnerApiFactory = partnerApiFactory;
            _blackoutElectionTranslator = blackoutElectionTranslator;
            _longSharesLotRepository = longSharesLotRepository;
            _companyRepository = companyRepository;
            _securitiesRepository = securitiesRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
            _logger = logger;
        }

        /// <summary>
        /// Gets a collection of one or more lot status enumeration values that can be used as a default filter for
        /// displaying lots in the participant portal whose status equals one of the values in the collection.
        /// </summary>
        /// <remarks>Acts and should be used as an "inclusive or" filter i.e. "where Status = 'Active' or Status = 'Pending'"</remarks>
        private static IEnumerable<LotStatus> DefaultParticipantLotStatusFilter { get; } = new[] { LotStatus.Active, LotStatus.Pending };

        #region public methods
        [Transaction]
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

        [Transaction]
        public TransferIntoOrOutOfLotResponse TransactWithLot(int companyId, int userId, Lot bo)
        {
            TransferIntoOrOutOfLotResponse transferIntoOrOutOfLotResponse = new TransferIntoOrOutOfLotResponse();
            List<LotOutstandingShares> lotsOutstandingShares = new List<LotOutstandingShares>();
            var resultDetails = new List<int>();

            try
            {
                var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
                var transactionType = _lsEnumTranslator.TranslateLSTransactionType(bo.UpdateType);
                var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                if (!brokerId.HasValue)
                {
                    throw new ArgumentNullException(nameof(brokerId));
                }

                // Get EquityHolderID from ems_participant_advisor using brokerid and accountnumber
                int equityHolderId = GetEquityHolderId(brokerId, bo.AccountNumber);
                if (equityHolderId <= 0)
                {
                    transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.NOT_FOUND;
                    throw new ArgumentException("Equity holder not found");
                }

                if (bo.NumberOfShares <= 0)
                {
                    transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.BAD_REQUEST;
                    resultDetails.Add((int)ConfirmationError.NUMBER_OF_SHARES_ERROR_MSG);
                    throw new ArgumentException("Request cannot have less than or equal to zero shares");
                }

                EMS_LONG_SHARES_LOT lsLot = context.EMS_LONG_SHARES_LOTS
                    .Include(l => l.EMS_LONG_SHARES_TRANSACTION)
                    .FirstOrDefault(a => a.LOTID == bo.LotId);


                //if lotid given on input but lot doesn't exist
                if (bo.LotId != null && lsLot == null)
                {
                    transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.BAD_REQUEST;
                    resultDetails.Add((int)ConfirmationError.LOT_ID_NOT_FOUND);
                    throw new ArgumentException("lot Id doesn't exist", bo.LotId.ToString());
                }

                // Check if lotid exists and belongs to equityholder and correct company
                var lsLotForUser = context.EMS_LONG_SHARES_LOTS
                    .Include(l => l.EMS_LONG_SHARES_TRANSACTION)
                    .Where(l => l.EQUITYHOLDERID == equityHolderId && l.COMPANYID == companyId)
                    .FirstOrDefault(a => a.LOTID == bo.LotId);

                //if lot exists and doesn't belong to user
                if (lsLot != null && lsLotForUser == null)
                {
                    transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.FORBIDDEN;
                    throw new ArgumentException("lotid doesn't belong to participant", lsLot.LOTID.ToString());
                }

                List<LotTransaction> lotTrx = new List<LotTransaction>();
                var projector = GetTrxProjector();
                if (lsLot != null)
                {
                    lotTrx = lsLot.EMS_LONG_SHARES_TRANSACTION
                        .Select(t => projector.Invoke(t))
                        .ToList();
                }

                #region TransactionType TransferOutOfPartnerAccount
                if (transactionType == LSTransactionType.TransferOutOfPartnerAccount)
                {
                    List<decimal> transactionIdsToProcess = new List<decimal>();

                    decimal currentLotSharesOutstanding = 0;
                    decimal numberOfSharesRemainingToDebit = bo.NumberOfShares;

                    decimal outstandingSharesForParticipant = getOutstandingSharesForParticipant(equityHolderId);

                    //Trying to transfer out of inactive lot
                    if (bo.LotId != null && lsLot != null && lsLot.STATUS != activeLotStatus)
                    {
                        transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.BAD_REQUEST;
                        throw new ArgumentException("Cannot transfer out of invalid lot", lsLot.LOTID.ToString());
                    }

                    //case in which number of shares being asked to debit more than the outstanding shares currently with participant
                    if (outstandingSharesForParticipant < bo.NumberOfShares)
                    {
                        transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.BAD_REQUEST;
                        resultDetails.Add((int)ConfirmationError.INSUFFICIENT_OUTSTANDING_SHARES);
                        throw new ArgumentException("participant has lesser shares than trying to debit");
                    }

                    var esppLotSource = _lsEnumTranslator.TranslateLotSource(LotSource.ESPP);

                    var rsLotSource = _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease);

                    var optionsLotSource = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);

                    var transferIntoPartnerAccountSource = _lsEnumTranslator.TranslateLotSource(LotSource.TransferIntoPartnerAccount);

                    IQueryable<EMS_LONG_SHARES_LOT> activeLotsForParticipant = context.EMS_LONG_SHARES_LOTS
                                                                           .Include(l => l.EMS_LONG_SHARES_TRANSACTION)
                                                                           .Where(l => l.EQUITYHOLDERID == equityHolderId
                                                                           && l.STATUS == activeLotStatus)
                                                                           .OrderBy(l => l.LOTDATE)
                                                                           .ThenByDescending(l => l.ACQUISITIONSOURCE == esppLotSource)
                                                                           .ThenByDescending(l => l.ACQUISITIONSOURCE == rsLotSource)
                                                                           .ThenByDescending(l => l.ACQUISITIONSOURCE == optionsLotSource)
                                                                           .ThenByDescending(l => l.ACQUISITIONSOURCE == transferIntoPartnerAccountSource);


                    List<LotTransaction> activeLotTrx = new List<LotTransaction>();

                    //case where lotid is not given
                    if (lsLot == null)
                    {

                        foreach (var activeLot in activeLotsForParticipant)
                        {
                            activeLotTrx = activeLot.EMS_LONG_SHARES_TRANSACTION
                                .Select(t => projector.Invoke(t))
                                .ToList();

                            currentLotSharesOutstanding = getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.GetValueOrDefault());

                            //if there are enough shares to debit from the current lot, do it and break
                            if (currentLotSharesOutstanding >= numberOfSharesRemainingToDebit)
                            {
                                EMS_LONG_SHARES_TRANSACTION newTrx = CreateTransactionObject(LSTransactionStatus.Completed, numberOfSharesRemainingToDebit, activeLot.LOTID, bo.CostBasis, bo.TransactionDateTime, userId, DateTime.Now);
                                CreateLongShareTransaction(newTrx, transactionType);
                                context.SaveChanges();
                                activeLotTrx.Add(projector.Invoke(newTrx));

                                currentLotSharesOutstanding = getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.GetValueOrDefault());

                                VerifyAndChangeLotStatus(currentLotSharesOutstanding, activeLot);

                                context.SaveChanges();

                                LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)activeLot.LOTID, currentLotSharesOutstanding);
                                lotsOutstandingShares.Add(lotOutstandingShares);
                                transactionIdsToProcess.Add(newTrx.TRANSACTIONID);
                                break;
                            }
                            else
                            //use all the shares from the active lot and move to the next one for the remaining
                            {
                                EMS_LONG_SHARES_TRANSACTION newTrx = CreateTransactionObject(LSTransactionStatus.Completed, currentLotSharesOutstanding, activeLot.LOTID, bo.CostBasis, bo.TransactionDateTime, userId, DateTime.Now);
                                CreateLongShareTransaction(newTrx, transactionType);
                                context.SaveChanges();
                                activeLotTrx.Add(projector.Invoke(newTrx));


                                numberOfSharesRemainingToDebit = numberOfSharesRemainingToDebit - currentLotSharesOutstanding;

                                currentLotSharesOutstanding = getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.GetValueOrDefault());

                                VerifyAndChangeLotStatus(currentLotSharesOutstanding, activeLot);

                                context.SaveChanges();

                                LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)activeLot.LOTID, currentLotSharesOutstanding);
                                lotsOutstandingShares.Add(lotOutstandingShares);
                                transactionIdsToProcess.Add(newTrx.TRANSACTIONID);
                            }
                        }
                    }
                    else
                    //case where lotid is supplied
                    {
                        // Get Shares Outstanding
                        decimal sharesOutstanding = getSharesOutstanding(lotTrx, lsLot.NUMBEROFSHARES.GetValueOrDefault());

                        // If shares Outstanding is < transfer out shares, use FIFO starting with given LotId.
                        if (sharesOutstanding < numberOfSharesRemainingToDebit)
                        {
                            if (sharesOutstanding > 0)
                            {
                                //debit from given lot first, then go into fifo logic
                                EMS_LONG_SHARES_TRANSACTION newTrx = CreateTransactionObject(LSTransactionStatus.Completed, sharesOutstanding, lsLot.LOTID, bo.CostBasis, bo.TransactionDateTime, userId, DateTime.Now);
                                CreateLongShareTransaction(newTrx, transactionType);
                                context.SaveChanges();
                                lotTrx.Add(projector.Invoke(newTrx));

                                numberOfSharesRemainingToDebit = numberOfSharesRemainingToDebit - sharesOutstanding;

                                sharesOutstanding = getSharesOutstanding(lotTrx, lsLot.NUMBEROFSHARES.GetValueOrDefault());

                                VerifyAndChangeLotStatus(sharesOutstanding, lsLot);
                                context.SaveChanges();
                                LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)lsLot.LOTID, sharesOutstanding);
                                lotsOutstandingShares.Add(lotOutstandingShares);
                                transactionIdsToProcess.Add(newTrx.TRANSACTIONID);
                            }

                            //FIFO Here for remaining shares to debit
                            foreach (var activeLot in activeLotsForParticipant)
                            {
                                activeLotTrx = activeLot.EMS_LONG_SHARES_TRANSACTION
                                    .Select(t => projector.Invoke(t))
                                    .ToList();

                                currentLotSharesOutstanding = getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.GetValueOrDefault());

                                if (currentLotSharesOutstanding >= numberOfSharesRemainingToDebit)
                                {
                                    EMS_LONG_SHARES_TRANSACTION newTrx = CreateTransactionObject(LSTransactionStatus.Completed, numberOfSharesRemainingToDebit, activeLot.LOTID, bo.CostBasis, bo.TransactionDateTime, userId, DateTime.Now);
                                    CreateLongShareTransaction(newTrx, transactionType);
                                    context.SaveChanges();
                                    activeLotTrx.Add(projector.Invoke(newTrx));

                                    currentLotSharesOutstanding = getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.GetValueOrDefault());

                                    VerifyAndChangeLotStatus(currentLotSharesOutstanding, activeLot);

                                    context.SaveChanges();

                                    LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)activeLot.LOTID, currentLotSharesOutstanding);
                                    lotsOutstandingShares.Add(lotOutstandingShares);
                                    transactionIdsToProcess.Add(newTrx.TRANSACTIONID);
                                    break;
                                }
                                else
                                {
                                    EMS_LONG_SHARES_TRANSACTION newTrx = CreateTransactionObject(LSTransactionStatus.Completed, currentLotSharesOutstanding, activeLot.LOTID, bo.CostBasis, bo.TransactionDateTime, userId, DateTime.Now);
                                    CreateLongShareTransaction(newTrx, transactionType);
                                    context.SaveChanges();
                                    activeLotTrx.Add(projector.Invoke(newTrx));


                                    numberOfSharesRemainingToDebit = numberOfSharesRemainingToDebit - currentLotSharesOutstanding;

                                    currentLotSharesOutstanding = getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.GetValueOrDefault());

                                    VerifyAndChangeLotStatus(currentLotSharesOutstanding, activeLot);

                                    context.SaveChanges();

                                    LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)activeLot.LOTID, currentLotSharesOutstanding);
                                    lotsOutstandingShares.Add(lotOutstandingShares);
                                    transactionIdsToProcess.Add(newTrx.TRANSACTIONID);
                                }
                            }
                        }
                        else
                        {
                            //case where there are enough outstanding shares in the given lotid to be debited
                            EMS_LONG_SHARES_TRANSACTION newTrx = CreateTransactionObject(LSTransactionStatus.Completed, bo.NumberOfShares, lsLot.LOTID, bo.CostBasis, bo.TransactionDateTime, userId, DateTime.Now);
                            CreateLongShareTransaction(newTrx, transactionType);
                            context.SaveChanges();
                            lotTrx.Add(projector.Invoke(newTrx));

                            sharesOutstanding = getSharesOutstanding(lotTrx, lsLot.NUMBEROFSHARES.GetValueOrDefault());

                            LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)lsLot.LOTID, sharesOutstanding);
                            lotsOutstandingShares.Add(lotOutstandingShares);

                            VerifyAndChangeLotStatus(sharesOutstanding, lsLot);
                            context.SaveChanges();
                            transactionIdsToProcess.Add(newTrx.TRANSACTIONID);
                        }
                    }

                    HandleCompletedAndSoldLsTransactions(transactionIdsToProcess);
                }

                #endregion

                #region TransactionType TransferIntoPartnerAccount

                List<(decimal companyId, decimal equityHolderId)> participantsInfo = new List<(decimal companyId, decimal equityHolderId)>();

                // Create LOT record for Transfer Into Partner Account if lotId not specified
                if (bo.LotId == null && transactionType == LSTransactionType.TransferIntoPartnerAccount)
                {
                    // Get Security ID
                    var sec = context.BS__EMS_SECURITIES.
                              Where(s => s.TICKERSYMBOL == bo.TickerSymbol && s.COMPANYID == companyId).
                              Select(s => new
                              {
                                  s.SECURITYID
                              }).OrderByDescending(s => s.SECURITYID).FirstOrDefault();

                    if (sec == null || sec.SECURITYID == 0)
                    {
                        // invalid ticker-companyid combination
                        transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.NOT_FOUND;
                        throw new ArgumentException("Invalid ticker symbol or security could not be found.", bo.TickerSymbol);
                    }

                    var securityId = (sec?.SECURITYID == null) ? 0 : (int)sec.SECURITYID;

                    // Create Long Shares Lot
                    int lotId = AddLot(new EMS_LONG_SHARES_LOT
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

                    LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject(lotId, bo.NumberOfShares);
                    lotsOutstandingShares.Add(lotOutstandingShares);
                    context.SaveChanges();

                    // Add to participantInfo list for queue notification later
                    participantsInfo.Add((companyId, equityHolderId));

                }
                //if lot already exists, then create transaction
                else if (lsLot != null && transactionType == LSTransactionType.TransferIntoPartnerAccount)
                {
                    //if trying to deposit to inactive lot, then activate it before making deposit
                    if (lsLot.STATUS != _lsEnumTranslator.TranslateLotStatus(LotStatus.Active))
                    {
                        lsLot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
                        context.SaveChanges();

                        // Add to participantInfo list for queue notification later
                        participantsInfo.Add((lsLot.COMPANYID.Value, lsLot.EQUITYHOLDERID.Value));
                    }

                    EMS_LONG_SHARES_TRANSACTION newTrx = CreateTransactionObject(LSTransactionStatus.Completed, bo.NumberOfShares, lsLot.LOTID, bo.CostBasis, bo.TransactionDateTime, userId, DateTime.Now);
                    CreateLongShareTransaction(newTrx, transactionType);
                    context.SaveChanges();
                    lotTrx.Add(projector.Invoke(newTrx));

                    decimal sharesOutstanding = getSharesOutstanding(lotTrx, lsLot.NUMBEROFSHARES.GetValueOrDefault());


                    LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)lsLot.LOTID, sharesOutstanding);
                    lotsOutstandingShares.Add(lotOutstandingShares);
                    context.SaveChanges();
                }

                if (participantsInfo.Any())
                {
                    // Queue the list of lotIds for Shares Deposited Notifications
                    _notificationRepository.QueueNotifications(participantsInfo, _partnerIntegrationRepository.GetPartnerByUserId(userId), NotificationTypeCode.SharesDeposited, false);
                }
                #endregion

                transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.SUCCESSFUL;
                transferIntoOrOutOfLotResponse.LotsOutstandingShares = lotsOutstandingShares;
            }
            catch (Exception ex)
            {
                if (transferIntoOrOutOfLotResponse.Result == 0)
                {
                    transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.INTERNAL_SERVER_ERROR;
                }
                //catch and log exception
                _logger.LogError(ex, "Failed to update lot {LOTID}", bo?.LotId);

            }
            transferIntoOrOutOfLotResponse.ResultDetail = resultDetails;
            return transferIntoOrOutOfLotResponse;
        }

        [Trace]
        private EMS_LONG_SHARES_TRANSACTION CreateTransactionObject(LSTransactionStatus transactionStatus, decimal? sharesFilled, decimal lotId, decimal? salePrice, DateTime dateTimeCreated, decimal? lastModUserId, DateTime? lastModDateTime)
        {
            return new EMS_LONG_SHARES_TRANSACTION
            {
                STATUS = _lsEnumTranslator.TranslateLSTransactionStatus(transactionStatus),
                SHARESFILLED = sharesFilled,
                LOTID = lotId,
                SALEPRICE = salePrice,
                DATETIMECREATED = dateTimeCreated,
                LASTMODUSERID = lastModUserId,
                LASTMODDATETIME = lastModDateTime
            };
        }

        [Trace]
        private LotOutstandingShares CreateLotOutStandingSharesObject(int lotId, decimal sharesOutstanding)
        {
            return new LotOutstandingShares
            {
                LotId = lotId,
                OutstandingShares = sharesOutstanding
            };
        }

        [Trace]
        private decimal getOutstandingSharesForParticipant(int equityHolderId)
        {
            var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);

            IQueryable<EMS_LONG_SHARES_LOT> activeLotsForParticipant = context.EMS_LONG_SHARES_LOTS
                                                                           .Include(l => l.EMS_LONG_SHARES_TRANSACTION)
                                                                           .Where(l => l.EQUITYHOLDERID == equityHolderId
                                                                           && l.STATUS == activeLotStatus);

            decimal outstandingSharesForParticipant = 0;
            List<LotTransaction> activeLotTrx = new List<LotTransaction>();
            var projector = GetTrxProjector();

            foreach (EMS_LONG_SHARES_LOT activeLot in activeLotsForParticipant)
            {

                activeLotTrx = activeLot.EMS_LONG_SHARES_TRANSACTION
                               .Select(t => projector.Invoke(t))
                               .ToList();

                outstandingSharesForParticipant = outstandingSharesForParticipant + getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.Value);

            }

            return outstandingSharesForParticipant;
        }

        [Trace]
        private decimal getSharesOutstanding(List<LotTransaction> lotTransactions, decimal lotShares)
        {
            var sum = CategorizeLSTransactionShares(lotTransactions);
            var availableShares = CalculateSharesAvailableForSale(
                lotShares,
                sum.TransferedIntoPartner,
                sum.Sold,
                sum.PendingSale,
                sum.TransferedOutPartner);
            return availableShares;
        }

        [Trace]
        private void VerifyAndChangeLotStatus(decimal lotSharesOutstanding, EMS_LONG_SHARES_LOT lot)
        {
            if (lotSharesOutstanding > 0)
            {
                lot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            }
            else
            {
                lot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.InActive);
            }
        }


        [Transaction]
        public LotDetails GetLotDetail(int companyId, string accountNumber, int roleId)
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
                var holdingsList = QueryHoldings(companyId, equityHolderId, roleId);
                lotsDetail = new LotDetails { Holdings = holdingsList };
            }
            catch (Exception ex)
            {
                //catch and log exception
                _logger.LogError(ex, "Failed to get lot details");
            }

            return lotsDetail;
        }

        [Transaction]
        public RSSalesConfirmationResponse RSSalesConfirmation(int userId, RSSalesConfirmationRequests bo)
        {
            var salesConfirmationResponse = new RSSalesConfirmationResponse();
            salesConfirmationResponse.confirmationResult = new List<RSSalesConfirmationResult>();
            if (bo == null)
            {
                return salesConfirmationResponse;
            }

            var lots = GetLots(bo.confirmations.Select(c => (decimal)c.LotId).Distinct().ToArray());

            foreach (var d in bo.confirmations)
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

                    if (!lots.TryGetValue(d.LotId, out EMS_LONG_SHARES_LOT lsLot))
                    {
                        // Add error code to resultDetails
                        resultDetails.Add((int)ConfirmationError.LOT_ID_NOT_FOUND);
                    }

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

                    // Check if there are no validation errors in the resultDetails
                    if (!resultDetails.Any())
                    {
                        // Create an entry in the ems_long_shares_event_log for the RSSalesConfirmation.
                        var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                        {
                            EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale),
                            EVENTSTATUS = d.SaleComplete ?
                                _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed) :
                                _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed),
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
                        else
                        {
                            // Save Long Shares Event Log record to be able to get the Total Shares Confirmed later,
                            // (just in case there are 1 or more RS Sale confirmation for the same lot in the same RS Sale confirmation request).
                            context.SaveChanges();

                            if (d.SaleComplete)
                            {
                                (decimal? totalSharesSold, decimal? weightedAverageSalePrice) = GetRSSaleConfirmationInfo(d.LotId);

                                // If the RemainingSharesToBeSold value is zero,
                                // Create a Lot Sale Transaction record for RS Sale
                                var rsSaleTrx = CreateTransactionObject(LSTransactionStatus.Completed, totalSharesSold, lsLot.LOTID, weightedAverageSalePrice, DateTime.Now, userId, DateTime.Now);
                                CreateLongShareTransaction(rsSaleTrx, LSTransactionType.Sale);

                                if (lsLot.EMS_RS_TAXABLE_EVENT != null)
                                {
                                    lsLot.EMS_RS_TAXABLE_EVENT.SHARESSOLD = totalSharesSold;
                                    lsLot.EMS_RS_TAXABLE_EVENT.TRADEPRICE = weightedAverageSalePrice;
                                }
                            }

                            // If RSSale is complete, check if sharesdepositrequest is confirmed
                            // before updating lot status to 'Active'.
                            if (lsEventLog.EVENTSTATUS == _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed)
                            && IsLongSharesEventFound(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed)))
                            {
                                _longSharesLotRepository.UpdateLotStatus(d.LotId, LotStatus.Active);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Add error code to resultDetails
                    resultDetails.Add((int)ConfirmationError.UNKNOWN);

                    //catch and log exception
                    _logger.LogError(ex, "Failed to update Long Shares RS Sale Confirmation");
                }

                // Add the confirmation result to the RSSaleConfirmationResponse
                salesConfirmationResponse.confirmationResult.Add(CreateRSSalesConfResultObject(d.LotId, resultDetails));
            }

            context.SaveChanges();
            return salesConfirmationResponse;
        }

        [Transaction]
        public virtual IReadOnlyDictionary<decimal, EMS_LONG_SHARES_LOT> GetLots(decimal[] lotIds)
        {
            return context.EMS_LONG_SHARES_LOTS
                .Include(l => l.EMS_RS_TAXABLE_EVENT)
                .Where(a => lotIds.Contains(a.LOTID))
                .ToDictionary(l => l.LOTID, l => l);
        }

        [Transaction]
        public List<LongShare> GetEquityHolderLongshares(int equityHolderId)
        {
            // TODO add access validation
            // Check if caller, in this case partner role 564, has access to requested eqHolderId
            // to be handled in the follow up stories
            var activeStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active).Trim().ToUpper();
            var sellAllMethodValue = _awardEnumTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);

            var projector = GetTrxProjector();
            var rsLots = context.EMS_LONG_SHARES_LOTS
                .Include(l => l.EMS_RS_TAXABLE_EVENT)
                .Where(a => (a.EMS_RS_TAXABLE_EVENT.SHAREELECTION == null || !a.EMS_RS_TAXABLE_EVENT.SHAREELECTION.Equals(sellAllMethodValue)) && a.EXERCISEID == null && a.RSTAXABLEEVENTID != null);

            var optionLots = context.EMS_LONG_SHARES_LOTS
                 .Include(l => l.BS__EMS_STOCK_OPTION_EXERCISE)
                 .Where(a => (a.BS__EMS_STOCK_OPTION_EXERCISE.SHAREELECTION == null || !a.BS__EMS_STOCK_OPTION_EXERCISE.SHAREELECTION.Equals(sellAllMethodValue)) && a.RSTAXABLEEVENTID == null && a.EXERCISEID != null);

            var eventLots = context.EMS_LONG_SHARES_LOTS
                 .Where(a => a.RSTAXABLEEVENTID == null && a.EXERCISEID == null);

            var lotData = rsLots.Union(optionLots).Union(eventLots)
            .AsNoTracking()
            .AsExpandable()
            .Where(l => l.EQUITYHOLDERID == equityHolderId && l.STATUS != null && l.STATUS.Trim().ToUpper() == activeStatus)
            .Select(x => new
            {
                lot = new LongShare()
                {
                    LotId = (int)x.LOTID,
                    AcquireDate = x.LOTDATE.Value,
                    OriginalSharesAquired = (int)x.NUMBEROFSHARES,
                    PurchasePrice = x.COSTBASIS.Value,
                    ShareSource = x.ACQUISITIONSOURCE,
                    // calculated in memory
                    SharesSold = 0,
                    SharesAvailable = 0,
                },
                trx = x.EMS_LONG_SHARES_TRANSACTION.Select(t => projector.Invoke(t))
            })
            .ToList();

            foreach (var x in lotData)
            {
                var sum = CategorizeLSTransactionShares(x.trx.ToList());
                var lot = x.lot;
                lot.SharesSold = sum.Sold;
                lot.SharesAvailable = this.CalculateSharesAvailableForSale(
                    lot.OriginalSharesAquired.GetValueOrDefault(),
                    sum.TransferedIntoPartner,
                    lot.SharesSold.GetValueOrDefault(),
                    sum.PendingSale,
                    sum.TransferedOutPartner);
            }

            return lotData.Select(l => l.lot).ToList();
        }

        [Transaction]
        public void QueueLotsForProcessing()
        {
            var lotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created);
            var lotSource = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            var createOnSettleMethods = new HashSet<string>()
            {
                _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.WithholdToCover),
                _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.WithholdToCover)
            };
            var settled = _exerciseEnumTranslator.TranslateExerciseStatus(ExerciseStatus.Settled);

            //Get all long shares lots with status of 'Created' for OptionExercise source only
            IList<EMS_LONG_SHARES_LOT> entities = context.EMS_LONG_SHARES_LOTS
                .Include(l => l.BS__EMS_STOCK_OPTION_EXERCISE.BS__EMS_OPTION_GRANT)
                .Where(n => n.STATUS == lotStatus
                         && n.ACQUISITIONSOURCE == lotSource
                         && !context.EMS_LONG_SHARES_EVENT_LOG
                            .Any(l =>
                                l.LOTID == n.LOTID &&
                                l.EVENTTYPE == lotEventType &&
                                l.EVENTSTATUS == lotEventStatus))
                .ToList();

            foreach (EMS_LONG_SHARES_LOT lot in entities)
            {
                try
                {
                    // Special lot processing for CASH and WHTC exercises
                    if (createOnSettleMethods.Contains(lot.BS__EMS_STOCK_OPTION_EXERCISE.TAXPAYMENTMETHOD) ||
                        createOnSettleMethods.Contains(lot.BS__EMS_STOCK_OPTION_EXERCISE.GRANTPRICEPAYMENTMETHOD))
                    {
                        if (lot.BS__EMS_STOCK_OPTION_EXERCISE.STATUS != settled)
                        {
                            continue;
                        }

                        /* Re-Compute for net shares */
                        var netshares = lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESEXERCISED
                                      - lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESSWAPTOTAL
                                      - lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESWHTOTAL;

                        // Update the lot created from exercise with the latest netshares and marketprice
                        lot.NUMBEROFSHARES = netshares;
                        lot.COSTBASIS = lot.BS__EMS_STOCK_OPTION_EXERCISE.BS__EMS_OPTION_GRANT.GRANTPRICE;
                        lot.LASTMODUSERID = lot.BS__EMS_STOCK_OPTION_EXERCISE.LASTMODUSERID;
                        lot.LASTMODDATETIME = lot.BS__EMS_STOCK_OPTION_EXERCISE.LASTMODDATETIME;
                    }

                    // Queue Long Shares Lot Deposit Transaction
                    QueueLongSharesLots(lot, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit));

                    // Set lot status to 'Queued'
                    lot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Queued);
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hangfire: Unable to queue lot {LOTID} for processing", lot.LOTID);
                }
            }
        }

        public decimal GetOutstandingSharesInLot(decimal lotId)
        {
            var lot = context.EMS_LONG_SHARES_LOTS
                .Include(l => l.EMS_LONG_SHARES_TRANSACTION)
                .Where(l => l.LOTID == lotId).FirstOrDefault();

            var projector = GetTrxProjector();
            List<LotTransaction> activeLotTrx = lot.EMS_LONG_SHARES_TRANSACTION
                               .Select(t => projector.Invoke(t))
                               .ToList();

            var sum = CategorizeLSTransactionShares(activeLotTrx);
            var availableShares = CalculateSharesAvailableForSale(
                lot.NUMBEROFSHARES.GetValueOrDefault(),
                sum.TransferedIntoPartner,
                sum.Sold,
                sum.PendingSale,
                sum.TransferedOutPartner);

            return availableShares;
        }

        public decimal CreateLongShareSaleTransaction(decimal numberOfShares, decimal lotId, decimal salePrice, DateTime? saleDate)
        {
            decimal trxId = 0;
            try
            {
                var rsSaleTrx = CreateTransactionObject(LSTransactionStatus.Completed, numberOfShares, lotId, salePrice, DateTime.Now, 0, DateTime.Now);
                rsSaleTrx.SHARESREQUESTED = numberOfShares;
                rsSaleTrx.FULFILLDATETIME = saleDate;
                trxId = CreateLongShareTransaction(rsSaleTrx, LSTransactionType.Sale);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to create longshare sale transaction for lot {LOTID} ", lotId);
            }
            return trxId;
        }

        [Transaction]
        public virtual IGetLongShareOrderResult GetLongShareOrdersAndBrokerSettings(int companyId, int equityHolderId, RoleEnum role)
        {
            try
            {
                if (!LongSharesFeatureEnabledForParticipant(companyId))
                {
                    _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(GetLongShareOrdersAndBrokerSettings), equityHolderId);
                    return new GetLongShareOrderResult();
                }
                var lsTransactionOrderType = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);

                var query = context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                    .Where(l => l.COMPANYID == companyId && l.EQUITYHOLDERID == equityHolderId)
                    .SelectMany(l => l.EMS_LONG_SHARES_TRANSACTION
                        .Where(t => t.EMS_ORDER != null && t.EMS_ORDER.TRANSACTIONTYPECODE == lsTransactionOrderType))
                    .Include(t => t.EMS_ORDER)
                    .Include(t => t.EMS_ORDER.EMS_FIX_ORDER)
                    .GroupBy(t => t.EMS_ORDER.ORDERID);

                List<LongShareOrder> longShareOrders = query
                    .ToDictionary(g => g.Key, g => g.ToList())
                    .Select(kvp =>
                        new LongShareOrder
                        {
                            OrderId = kvp.Key.ToInt(),
                            LotIds = kvp.Value
                                .Select(t => t.LOTID.ToInt()),
                            OrderDate = kvp.Value
                                .Max(t => t.EMS_ORDER.ORDERSUBMISSIONDATE ?? t.EMS_ORDER.CREATEDATETIME),
                            OrderExpirationDate = kvp.Value
                                .Select(t => t.EMS_ORDER.ORDEREXPIRATIONDATE)
                                .First(),
                            OrderStatus = _transactionEnumTranslator.TranslateOrderStatus(kvp.Value
                                .Select(t => t.EMS_ORDER.STATUS).First(), true),
                            OrderType = _transactionEnumTranslator.TranslateOrderActionType(kvp.Value
                                .Select(t => t.EMS_ORDER.ACTION).First(), true),
                            RequestedShares = kvp.Value
                                .Select(t => t.EMS_ORDER.REQUESTEDSHAREQUANTITY.ToInt())
                                .First(),
                            SaleDate = kvp.Value
                                .Select(t => t.FULFILLDATETIME)
                                .FirstOrDefault(dt => dt.HasValue),
                            SalePrice = kvp.Value
                                .Where(t => t.EMS_ORDER.FILLEDPRICE.HasValue)
                                .Select(t => t.EMS_ORDER.FILLEDPRICE.Value)
                                .FirstOrDefault(),
                            SharesFilled = kvp.Value
                                .Select(t => t.EMS_ORDER.FILLEDQUANTITY.ToInt())
                                .First(),
                            TransactionIds = kvp.Value
                                .Select(t => t.TRANSACTIONID.ToInt()),
                            FixOrderStatus = kvp.Value
                                .Select(t => t.EMS_ORDER?.EMS_FIX_ORDER?.STATUS)
                                .FirstOrDefault(),
                            LimitPrice = kvp.Value.Select(t => t.EMS_ORDER.REQUESTEDLIMITPRICE)
                                .FirstOrDefault(),
                            TickerSymbol = kvp.Value.Select(t => t.EMS_ORDER.EMS_FIX_ORDER?.TICKERSYMBOL)
                                .FirstOrDefault()
                        })
                    .ToList();

                var brokerId = this._brokerRepository.GetBrokerId(companyId);
                CompanyBroker brokerSettings = _orderRepository.GetBrokerSetupForOrders(companyId, brokerId);
                _orderRepository.SetActionsOnLsSaleOrders(longShareOrders, brokerSettings, role, companyId, brokerId);
                return new GetLongShareOrderResult()
                {
                    BrokerOrderSettings = brokerSettings,
                    LongShareOrders = longShareOrders
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unable to get long shares orders list for company ID {companyId} and equity holder ID {equityHolderId}", companyId, equityHolderId);
            }

            return new GetLongShareOrderResult();
        }

        [Transaction]
        public List<LongSharesLot> GetLongShares(int companyId, int roleId)
        {
            try
            {
                return this.GetLongSharesRaw(companyId, roleId, null, null, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to get long shares list for company id {companyId} role {roleId}", companyId, roleId);
            }
            return new List<LongSharesLot>();
        }

        [Transaction]
        public GetLongSharesForEquityHolderResult GetLongSharesForEquityHolder(int companyId, int roleId, int equityHolderId,
            string[] statusFilter = null)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(GetLongSharesForEquityHolder), equityHolderId);
                    return new GetLongSharesForEquityHolderResult();
                }

                IEnumerable<LotStatus> lotStatusFilter = statusFilter == null
                    ? DefaultParticipantLotStatusFilter
                    : statusFilter.Select(s => _lsEnumTranslator.TranslateLotStatus(s));

                List<LongSharesLot> lots = this.GetLongSharesRaw(companyId, roleId, equityHolderId, lotStatusFilter, true);

                RecalculateAvailableShares(lots);

                decimal? closePrice = this._securitiesRepository.GetCommonStockLastClosePrice(companyId);
                string tickerSymbol = this._companyRepository.GetTickerSymbol(companyId);

                return new GetLongSharesForEquityHolderResult()
                {
                    LongShareLots = lots,
                    ClosePrice = closePrice,
                    TickerSymbol = tickerSymbol
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to get long shares list for equity holder id {equityHolderId} role id {roleId}", equityHolderId, roleId);
            }
            return new GetLongSharesForEquityHolderResult();
        }

        [Transaction]
        public virtual UtxLotTransactionRaw[] GetEquityHolderLsTransactions(int companyId, int equityHolderId)
        {
            string lsSaleOrderType = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);
            return this.context.EMS_LONG_SHARES_TRANSACTIONS.AsNoTracking()
                .Where(t =>
                    t.EMS_LONG_SHARES_LOT.EQUITYHOLDERID == equityHolderId &&
                    t.EMS_LONG_SHARES_LOT.COMPANYID == companyId &&
                    (t.EMS_ORDER == null || t.EMS_ORDER.TRANSACTIONTYPECODE == lsSaleOrderType))
                .Select(t => new UtxLotTransactionRaw
                {
                    LOTID = t.LOTID,
                    TRANSACTIONID = t.TRANSACTIONID,
                    TRANSACTIONTYPE = t.TRANSACTIONTYPE,
                    STATUS = t.STATUS,
                    TransactionDate = t.FULFILLDATETIME ?? t.DATETIMECREATED,
                    SHARESREQUESTED = t.SHARESREQUESTED,
                    SHARESFILLED = t.SHARESFILLED,
                    SALEPRICE = t.SALEPRICE,
                    ORDERID = t.ORDERID
                })
                .ToArray();
        }

        [Transaction]
        public IEnumerable<UtxLongSharesTransaction> GetUtxLongShareTransactionsForEquityHolder(int companyId, RoleEnum role, int equityHolderId)
        {
            var transferInSrcEvent = _lsEnumTranslator.TranslateLotSource(LotSource.TransferIntoPartnerAccount);
            var transferInTrxType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferIntoNewLot);
            var completedTrxStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);

            if (!_featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled ||
                !_featureRepository.IsFeatureEnabled(FeatureCode.UniversalTransactionInterface, companyId).Enabled)
            {
                return Enumerable.Empty<UtxLongSharesTransaction>();
            }

            var activeStatusFilter = new[]
            {
                LotStatus.Active,
                LotStatus.InActive,
            };
            var lotLkp = this.GetLongSharesRaw(companyId, (int)role, equityHolderId, activeStatusFilter, false)
                .ToDictionary(l => l.lotid);
            RecalculateAvailableShares(lotLkp.Values);

            var newLotTransfers = lotLkp.Values
                .Where(l => l.sourceevent == transferInSrcEvent)
                .Select(l => new UtxLotTransactionRaw
                {
                    LOTID = l.lotid,
                    TRANSACTIONID = l.lotid,
                    TRANSACTIONTYPE = transferInTrxType,
                    STATUS = completedTrxStatus,
                    TransactionDate = l.lotdate.GetValueOrDefault(),
                    SHARESREQUESTED = l.numberofshares,
                    SHARESFILLED = l.numberofshares,
                    SALEPRICE = null,
                    ORDERID = null
                });

            var orders = this.GetLongShareOrdersAndBrokerSettings(companyId, equityHolderId, role)
                .LongShareOrders
                .ToDictionary(o => o.OrderId);

            var eqHolderLsTransactions = GetEquityHolderLsTransactions(companyId, equityHolderId)
                .Concat(newLotTransfers)
                .ToArray();

            List<UtxLongSharesTransaction> transactions = new List<UtxLongSharesTransaction>(eqHolderLsTransactions.Length);
            foreach (var trx in eqHolderLsTransactions)
            {
                var transaction = new UtxLongSharesTransaction
                {
                    LotId = trx.LOTID,
                    TransactionId = trx.TRANSACTIONID,
                    TransactionDate = trx.TransactionDate,
                    TransactionType = _lsEnumTranslator.TranslateLSTransactionType(trx.TRANSACTIONTYPE),
                    TransactionStatus = _lsEnumTranslator.TranslateLSTransactionStatus(trx.STATUS),
                    SharesRequested = trx.SHARESREQUESTED == 0 ? trx.SHARESFILLED.GetValueOrDefault() : trx.SHARESREQUESTED,
                    SharesFilled = trx.SHARESFILLED,
                    OrderId = trx.ORDERID,
                    SalePrice = trx.SALEPRICE
                };
                transactions.Add(transaction);

                if (lotLkp.TryGetValue(trx.LOTID.ToInt(), out LongSharesLot trxLot))
                {
                    transaction.CostBasis = trxLot.costbasis;
                    transaction.LotDate = trxLot.lotdate;
                    transaction.LotShares = trxLot.numberofshares;
                    transaction.AvailableShares = trxLot.availableshares;
                }

                if (trx.ORDERID.HasValue && orders.TryGetValue(trx.ORDERID.Value.ToInt(), out LongShareOrder lsOrder))
                {
                    transaction.OrderType = lsOrder.OrderType;
                    transaction.OrderStatus = lsOrder.OrderStatus;
                    transaction.FixOrderStatus = lsOrder.FixOrderStatus;
                    transaction.OrderExpirationDate = lsOrder.OrderExpirationDate;
                    transaction.LimitPrice = lsOrder.LimitPrice;
                    transaction.CanCancel = lsOrder.CanCancelOrder;
                    transaction.CanChangeLimitPrice = lsOrder.CanChangeLimitPrice;
                }
            }
            return transactions;
        }

        [Transaction]
        public IGetLongSharesForSaleResult GetLongSharesForSale(int companyId, int roleId, int equityHolderId)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(GetLongSharesForSale), equityHolderId);
                    return new GetLongSharesForSaleResult();
                }

                var activeStatus = LotStatus.Active;
                var pendingStatus = LotStatus.Pending;
                var activeStatusStr = _lsEnumTranslator.TranslateLotStatus(activeStatus);
                var pendingStatusStr = _lsEnumTranslator.TranslateLotStatus(pendingStatus);
                var statusFilter = new[] { activeStatus, pendingStatus };
                List<LongSharesLot> lots = this.GetLongSharesRaw(companyId, roleId, equityHolderId, statusFilter, true);
                RecalculateAvailableShares(lots);

                var lotDDDateLkp = GetLotsDisqualifyingBeforeDatesLookup(lots.Select(l => (decimal)l.lotid).Distinct().ToArray());
                List<LongSharesLot> lotsToDisplay = new List<LongSharesLot>();
                foreach (var lot in lots)
                {
                    bool includeLot = false;
                    if (lot.status == pendingStatusStr)
                    {
                        includeLot = true;
                    }
                    else if (lot.status == activeStatusStr)
                    {
                        includeLot = lot.availableshares > 0 || lot.sharesPending > 0;
                    }
                    if (!includeLot)
                    {
                        continue;
                    }
                    lotsToDisplay.Add(lot);

                    if (lotDDDateLkp.TryGetValue(lot.lotid, out DateTime ddBeforDate))
                    {
                        lot.disqualifyingDispositionBeforeDate = ddBeforDate;
                    }
                }

                var brokerId = this._brokerRepository.GetBrokerId(companyId);
                CompanyBroker orderSettings = _orderRepository.GetBrokerSetupForOrders(companyId, brokerId);
                (double lastPrice, string ticker) = GetCurrentMarketPriceTdaQuote(companyId, equityHolderId, brokerId);

                return new GetLongSharesForSaleResult()
                {
                    CompanyTicker = ticker,
                    CurrentMarketPrice = lastPrice,
                    LongShares = lotsToDisplay,
                    OrderSettings = orderSettings
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to get long shares list for sale for equity holder id {equityHolderId} role id {roleId}", equityHolderId, roleId);
            }
            return new GetLongSharesForSaleResult();
        }

        [Transaction]
        public LongSharesLotDetail GetLongSharesDetailForEquityHolder(int companyId, int roleId, int equityHolderId, int lotId)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(GetLongSharesDetailForEquityHolder), equityHolderId);
                    return null;
                }
                LongSharesLotDetail longShareDetail = GetLotDetailsRaw(companyId, roleId, equityHolderId, lotId,
                    DefaultParticipantLotStatusFilter);

                RecalculateAvailableShares(new[] { longShareDetail });

                return longShareDetail;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to get long share details for equity holder id {equityHolderId} role id {roleId}", equityHolderId, roleId);
            }

            return null;
        }

        [Transaction]
        public LongSharesLotDetail GetLongSharesLotDetail(int companyId, int roleId, int lotId)
        {
            var longSharesLotDetail = new LongSharesLotDetail();

            try
            {
                longSharesLotDetail = this.GetLotDetailsRaw(companyId, roleId, null, lotId, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to get long shares transaction details for lot id {LOTID}", lotId);
            }
            return longSharesLotDetail;
        }

        [Transaction]
        public IEnumerable<LotTransactionDetails> GetLotTransactions(int lotId, int equityHolderId, int companyId)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(GetLotTransactions), equityHolderId);
                    return Enumerable.Empty<LotTransactionDetails>();
                }

                return this.GetLotSalesDetailsRaw(lotId, equityHolderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to get long share transactions for equity holder id {equityHolderId} role id {LOTID}", equityHolderId, lotId);
            }

            return Enumerable.Empty<LotTransactionDetails>();
        }

        [Transaction]
        public UtxLotTransaction[] GetUtxLotSaleTransactions(int equityHolderId, int companyId, int orderOrTransactionId, bool isHistoric)
        {
            if (!this.LongSharesAndUtxEnabledForParticipant(companyId))
            {
                _logger.LogWarning("{MethodName} LS or UTX feature disabled for eqid {EquityHolderId}", nameof(GetUtxLotSaleTransactions), equityHolderId);
                return new UtxLotTransaction[0];
            }
            var saleTransaction = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);

            var baseQry = this.context.EMS_LONG_SHARES_TRANSACTIONS.AsNoTracking()
                .Where(t =>
                    t.EMS_LONG_SHARES_LOT.EQUITYHOLDERID == equityHolderId &&
                    t.EMS_LONG_SHARES_LOT.COMPANYID == companyId &&
                    t.TRANSACTIONTYPE == saleTransaction);

            if (isHistoric)
            {
                baseQry = baseQry.Where(t => t.ORDERID == null && t.TRANSACTIONID == orderOrTransactionId);
            }
            else
            {
                baseQry = baseQry.Where(t => t.ORDERID == orderOrTransactionId);
            }

            // get all transactions
            var sales = baseQry
                .Select(t => new UtxLotTransaction
                {
                    LotId = t.LOTID,
                    TransactionId = t.TRANSACTIONID,
                    Type = t.TRANSACTIONTYPE,
                    Status = t.STATUS,
                    OrderStatus = t.EMS_ORDER != null && t.EMS_ORDER.STATUS != null ?
                        t.EMS_ORDER.STATUS.ToUpper() : null,

                    SharesRequested = t.SHARESREQUESTED,
                    SharesSold = t.SHARESFILLED,
                    SalePrice = t.SALEPRICE,
                    SellDate = t.FULFILLDATETIME,
                    TransactionDate = t.DATETIMECREATED,

                    PurchaseDate = t.EMS_LONG_SHARES_LOT.LOTDATE,
                    CostBasis = t.EMS_LONG_SHARES_LOT.COSTBASIS
                })
                .ToArray();

            SetDDBeforeDate(sales);
            return sales;
        }

        [Transaction]
        public UtxLotTransaction[] GetUtxLotTransferInOutTransactions(int equityHolderId, int companyId, int transactionId)
        {
            if (!this.LongSharesAndUtxEnabledForParticipant(companyId))
            {
                _logger.LogWarning("{MethodName} LS or UTX feature disabled for eqid {EquityHolderId}", nameof(GetUtxLotTransferInOutTransactions), equityHolderId);
                return new UtxLotTransaction[0];
            }

            // get all transactions
            var transfers = this.context.EMS_LONG_SHARES_TRANSACTIONS.AsNoTracking()
                .Where(t =>
                    t.TRANSACTIONID == transactionId &&
                    t.EMS_LONG_SHARES_LOT.EQUITYHOLDERID == equityHolderId &&
                    t.EMS_LONG_SHARES_LOT.COMPANYID == companyId)
                .Select(t => new UtxLotTransaction
                {
                    LotId = t.LOTID,
                    TransactionId = t.TRANSACTIONID,
                    Type = t.TRANSACTIONTYPE,
                    Status = t.STATUS,
                    OrderStatus = null,

                    SharesRequested = t.SHARESREQUESTED > 0 ? t.SHARESREQUESTED : t.SHARESFILLED ?? 0,
                    SharesSold = null,
                    SalePrice = null,
                    SellDate = null,
                    TransactionDate = t.DATETIMECREATED,

                    PurchaseDate = t.EMS_LONG_SHARES_LOT.LOTDATE,
                    CostBasis = t.EMS_LONG_SHARES_LOT.COSTBASIS
                })
                .ToArray();

            return transfers;
        }

        [Transaction]
        public UtxLotTransaction[] GetUtxLotTransferInNewLotTransactions(int equityHolderId, int companyId, int transactionId)
        {
            if (!this.LongSharesAndUtxEnabledForParticipant(companyId))
            {
                _logger.LogWarning("{MethodName} LS or UTX feature disabled for eqid {EquityHolderId}", nameof(GetUtxLotTransferInNewLotTransactions), equityHolderId);
                return new UtxLotTransaction[0];
            }
            var transferNewLotTrxType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferIntoNewLot);
            var transferNewLotComplStat = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);

            // get all transactions
            var transfers = this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .Where(t =>
                    t.LOTID == transactionId &&
                    t.EQUITYHOLDERID == equityHolderId &&
                    t.COMPANYID == companyId)
                .Select(t => new UtxLotTransaction
                {
                    LotId = t.LOTID,
                    TransactionId = t.LOTID,
                    Type = transferNewLotTrxType,
                    Status = transferNewLotComplStat,
                    OrderStatus = null,

                    SharesRequested = t.NUMBEROFSHARES ?? 0,
                    SharesSold = null,
                    SalePrice = null,
                    SellDate = null,
                    TransactionDate = t.LOTDATE ?? new DateTime(),

                    PurchaseDate = t.LOTDATE,
                    CostBasis = t.COSTBASIS
                })
                .ToArray();

            return transfers;
        }

        [Transaction]
        public virtual DateTime GetToday()
        {
            return DateTime.Now.Date;
        }

        [Transaction]
        public void SetDDBeforeDate(UtxLotTransaction[] transactions)
        {
            var lotIds = transactions.Select(s => s.LotId).Distinct().ToArray();
            var ddLkp = this.GetLotsDisqualifyingBeforeDatesLookup(lotIds);
            var today = this.GetToday();
            foreach (var trx in transactions)
            {
                if (!ddLkp.TryGetValue(trx.LotId, out DateTime ddDate))
                {
                    continue;
                }
                trx.DisqualifyingDispositionBeforeDate = ddDate;
                trx.IsDisqualifyingDisposition = today <= ddDate;
            }
        }

        [Transaction]
        public ISaveResult CreateSharesDepositRequest(int companyId, List<decimal> lotIds, bool IsBackgroundJob)
        {
            var result = new SaveResult();
            var sellToCover = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.SellToCover);
            var fromSaleProceeds = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.FromSaleProceeds);
            var sellAll = _awardEnumTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);

            var queuedLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Queued);
            var depositEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
            var rsSaleEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale);
            var rsLotSource = _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease);

            var lots = context.EMS_LONG_SHARES_LOTS
                .Include(l => l.EMS_RS_TAXABLE_EVENT)
                .Include(l => l.BS__EMS_STOCK_OPTION_EXERCISE.BS__EMS_OPTION_GRANT)
                .Where(l => lotIds.Contains(l.LOTID))
                .ToArray();

            bool isMarketClosed = false;

            if (!IsBackgroundJob)
            {
                var marketClose = GetLongSharesMartketCloseTimeWithOffset();
                var today = DateTime.Now;
                var todaysClose = today.ToUniversalTime();

                var isExchangeHoliday = context.EMS_EXCHANGE_HOLIDAYS.Any(h => h.DATETIME == today.Date && h.EXCHANGEID.Equals("NYSE") && h.HOLIDAYTYPE == "Full Holiday");

                isMarketClosed = todaysClose > marketClose
                    || new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }.Contains(today.DayOfWeek)
                    || isExchangeHoliday;
            }

            foreach (var lot in lots)
            {
                try
                {
                    // If Acquisition source is RSRelease and Tax Payment Method = STC or ShareElection = 'SA' (SellAll)
                    bool isRsStcLotSource = lot.ACQUISITIONSOURCE == rsLotSource &&
                        ((lot.EMS_RS_TAXABLE_EVENT.SHAREELECTION != sellAll && lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == sellToCover) ||
                         (lot.EMS_RS_TAXABLE_EVENT.SHAREELECTION == sellAll && lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == fromSaleProceeds));

                    if (isRsStcLotSource)
                    {
                        if (isMarketClosed)
                        {
                            var batch = new EMS_LONG_SHARES_RS_SALE_INT_BATCH
                            {
                                COMPANYID = companyId,
                                LOTID = lot.LOTID,
                                CREATEDATE = DateTime.Now
                            };
                            context.EMS_LONG_SHARES_RS_SALE_INT_BATCHES.Add(batch);
                        }
                        else
                        {
                            QueueLongSharesLots(lot, depositEventType);
                            lot.STATUS = queuedLotStatus;
                            QueueLongSharesLots(lot, rsSaleEventType);
                        }
                    }
                    else
                    {
                        QueueLongSharesLots(lot, depositEventType);
                        lot.STATUS = queuedLotStatus;
                    }

                    result.RecordsChanged++;
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unable to manually queue lot {LOTID} for processing", lot.LOTID);
                    result.AddError($"Unable to manually queue lot {lot.LOTID} for processing"); ;
                };
            }

            return result;
        }

        [Transaction]
        public DateTime GetLongSharesMartketCloseTimeWithOffset()
        {
            var offsetHoursInString = _schemaPropertiesRepository.GetSchemaPropertyValueByName("TDA_DEFAULT_RS_BATCH_CLOSE_TIME_OFFSET", "1");
            int offsetInHours = 1;
            try
            {
                var success = Int32.TryParse(offsetHoursInString, out offsetInHours);
                if (!success) offsetInHours = 1;
            }
            catch (Exception)
            {
                offsetInHours = 1;
            }
            var marketClose = GetMarketCloseInUtc(-1 * offsetInHours);
            return marketClose;
        }

        /// <summary>
        /// Finalizes long share sale transaction that is in "Sold" state by
        /// 1. Notify partner about a completed LS sale. Partner will handle lot depletion.
        /// 2. Complete the sale and create Disqualifying Disposition record where applicable
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="lotIds"></param>
        /// <returns></returns>
        [Transaction]
        public bool CompleteSoldLongShareSales(decimal companyId, List<decimal> lotIds)
        {
            var updateLotRequests = new List<UpdateLotDetails>();

            // Get Partner Info
            IPartnerAPIClient partnerAPIClient = null;
            var partner = GetPartner(companyId);
            if (partner == null)
            {
                return false;
            }

            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partner.PARTNERID.ToInt());
            partnerAPIClient = partnerDictionary != null ?
                _partnerApiFactory.GetPartnerAPIClient(partnerDictionary) :
                null;

            if (partnerAPIClient == null)
            {
                return false;
            }
            int maxRetries = partnerAPIClient.GetMaxApiRetries();

            var saleTrxType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var soldSaleStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold);
            var requestedEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);
            var errorEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);
            var updEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot);
            var eventStatusesToQuery = new[] { errorEventStatus, requestedEventStatus };

            var existingLotEvents = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(el =>
                    el.ORDERID != null &&
                    el.TRANSACTIONID != null &&
                    el.EVENTTYPE == updEventType &&
                    eventStatusesToQuery.Contains(el.EVENTSTATUS));

            var lotSales = context.EMS_LONG_SHARES_TRANSACTIONS
                .Include(t => t.EMS_LONG_SHARES_LOT.EMS_RS_TAXABLE_EVENT)
                .Include(t => t.EMS_LONG_SHARES_LOT.BS__EMS_STOCK_OPTION_EXERCISE)
                .Where(trx => lotIds.Contains(trx.LOTID) &&
                    trx.TRANSACTIONTYPE == saleTrxType &&
                    trx.STATUS == soldSaleStatus)
                .GroupJoin(existingLotEvents,
                    trx => new { trx.LOTID, trx.TRANSACTIONID },
                    lse => new { lse.LOTID, TRANSACTIONID = lse.TRANSACTIONID ?? 0 },
                    (SaleTransaction, lse) => new
                    {
                        SaleTransaction,
                        SaleEvent = lse
                            .OrderByDescending(e => e.EVENTSTATUS == errorEventStatus)  // ensure error events go first
                            .FirstOrDefault(),
                        FixOrderId = SaleTransaction.EMS_ORDER == null ? 0 : SaleTransaction.EMS_ORDER.FIXORDERID ?? 0
                    })
                .ToArray();

            HandleCompletedAndSoldLsTransactions(lotSales.Select(s => s.SaleTransaction.TRANSACTIONID).Distinct().ToArray());

            foreach (var lotSale in lotSales)
            {
                EMS_LONG_SHARES_EVENT_LOG lsEventLog = lotSale.SaleEvent;
                if (lsEventLog != null)
                {
                    // skip processing sale transaction if update event log is in Error state
                    if (lsEventLog.EVENTSTATUS == errorEventStatus)
                    {
                        continue;
                    }
                    lsEventLog.RETRYCOUNT++;
                }
                else
                {
                    // Create an entry in the ems_long_shares_event_log with status 'Requested'
                    lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                    {
                        EVENTTYPE = updEventType,
                        EVENTSTATUS = requestedEventStatus,
                        NUMBEROFSHARES = lotSale.SaleTransaction.SHARESFILLED.GetValueOrDefault(0),
                        ORDERID = lotSale.FixOrderId,
                        TRANSFERDATETIME = null,
                        LASTMODUSERID = 0,
                        RETRYCOUNT = 0,
                        TRANSACTIONID = lotSale.SaleTransaction.TRANSACTIONID
                    };
                    CreateLongSharesEventLog(lotSale.SaleTransaction.EMS_LONG_SHARES_LOT, lsEventLog);
                }

                if (lsEventLog.RETRYCOUNT > maxRetries)
                {
                    _logger.LogWarning("Cannot update Lot {LOTID} trxId {TRANSACTIONID} after {maxRetries} retries",
                        lsEventLog.LOTID, lotSale.SaleTransaction.TRANSACTIONID, maxRetries);
                    lsEventLog.EVENTSTATUS = errorEventStatus;
                    continue;
                }

                var updLot = new UpdateLotDetails
                {
                    LotId = lotSale.SaleTransaction.LOTID.ToInt(),
                    Shares = lsEventLog.NUMBEROFSHARES.ToInt(),
                    OrderId = lotSale.FixOrderId.ToInt(),
                    Transaction = lotSale.SaleTransaction
                };
                updateLotRequests.Add(updLot);
            }

            // not lot sale transactions are eligible for a completion, return
            if (!updateLotRequests.Any())
            {
                _logger.LogWarning("No lot sales are eligible for completion. CompId {companyId}, lotids {lotIds}", companyId, lotIds);
                return true;
            }

            context.SaveChanges();

            try
            {
                bool updateSuccessful = SendUpdateLotRequests(partnerAPIClient, updateLotRequests);
                if (!updateSuccessful)
                {
                    _logger.LogWarning("Failed to send UpdateLot requests. See related PartnerApi errors. CompId {companyId}, lotids {lotIds}", companyId, lotIds);
                    return false;
                }

                // complete lot sale transactions
                var saleStatusComplete = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
                foreach (var updateLot in updateLotRequests)
                {
                    var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                    {
                        ORDERID = updateLot.OrderId,
                        EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot),
                        EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed),
                        NUMBEROFSHARES = updateLot.Shares,
                        TRANSFERDATETIME = null,
                        LASTMODUSERID = 0,
                        TRANSACTIONID = updateLot.Transaction.TRANSACTIONID
                    };
                    CreateLongSharesEventLog(updateLot.Transaction.EMS_LONG_SHARES_LOT, lsEventLog);
                    // Complete sale
                    updateLot.Transaction.STATUS = saleStatusComplete;
                    updateLot.Transaction.LASTMODDATETIME = DateTime.Now;
                    updateLot.Transaction.LASTMODUSERID = null;
                }
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //catch and log exception
                _logger.LogError(ex, "Failed to send updateLots request for {companyId}", companyId);
                return false;
            }

            return true;
        }

        [Transaction]
        public virtual void HandleCompletedAndSoldLsTransactions(IEnumerable<decimal> transactionIds)
        {
            if (transactionIds == null || !transactionIds.Any())
            {
                return;
            }

            HandleDDCalculationsForCompletedLSTransactions(transactionIds);
            HandleLotDeactivation(transactionIds);
        }

        [Transaction]
        public void HandleLotDeactivation(IEnumerable<decimal> transactionIds)
        {
            // De-activate lot if its depleted and is without pendind orders.
            var completedSaleStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
            string activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            string inActiveLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.InActive);
            var projector = GetTrxProjector();
            var lotTrxInfos = context.EMS_LONG_SHARES_TRANSACTIONS
                .AsExpandable()
                .Where(t => t.EMS_LONG_SHARES_LOT.STATUS == activeLotStatus && transactionIds.Contains(t.TRANSACTIONID))
                .Select(t => t.EMS_LONG_SHARES_LOT)
                .Distinct()
                .Select(t => new
                {
                    Lot = t,
                    Transactions = t.EMS_LONG_SHARES_TRANSACTION.Select(tt => projector.Invoke(tt))
                })
                .ToArray();

            bool shouldSave = false;
            foreach (var lotTrxInfo in lotTrxInfos)
            {
                var sum = CategorizeLSTransactionShares(lotTrxInfo.Transactions);
                var availableShares = CalculateSharesAvailableForSale(
                    lotTrxInfo.Lot.NUMBEROFSHARES.GetValueOrDefault(),
                    sum.TransferedIntoPartner,
                    sum.Sold,
                    sum.PendingSale,
                    sum.TransferedOutPartner);

                if (availableShares > 0 || sum.PendingSale > 0)
                {
                    continue;
                }

                // no available shares and no pending transactions
                lotTrxInfo.Lot.STATUS = inActiveLotStatus;
                shouldSave = true;
            }
            if (shouldSave)
            {
                context.SaveChanges();
            }
        }

        [Trace]
        private void HandleDDCalculationsForCompletedLSTransactions(IEnumerable<decimal> lotTransactionIds)
        {
            var completedOrSoldStatuses = new[]
            {
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed)
            };
            decimal opDateDef = Convert.ToDecimal(_esppEnumTranslator.TranslatePlanGrantDateDefinition(ESPPPlanGrantDateDefinition.BeginningofOfferingPeriod));
            decimal ppDateDef = Convert.ToDecimal(_esppEnumTranslator.TranslatePlanGrantDateDefinition(ESPPPlanGrantDateDefinition.BeginningofPurchasePeriod));
            decimal enDateDef = Convert.ToDecimal(_esppEnumTranslator.TranslatePlanGrantDateDefinition(ESPPPlanGrantDateDefinition.EnrollmentDate));

            var esppQry = context.ESPP_EMPLOYEE_TRANSACTIONS
                .Select(trx => new
                {
                    trx.EMPLOYEETRANSACTIONID,
                    trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPPPLANID,
                    trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.QUALIFIED423PLAN,

                    trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.GRANTDATEDEF,
                    trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE,
                    trx.ESPP_PURCHASE_PERIOD.PERIODBEGINDATE,
                    EnrollmentDate = trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_EMPLOYEE_ENROLLMENT
                        .Where(ee => ee.ENROLLMENTSTATUS == "Y" && ee.EQUITYHOLDERID == trx.EQUITYHOLDERID)
                        .Select(ee => ee.GRANTDATE)
                        .FirstOrDefault(),

                    trx.PURCHASEPRICE,
                    trx.ESPP_PURCHASE_PERIOD.PURCHASEDATE,
                    trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.PRICEBASISCODE,
                    PurchaseDateFmv = trx.ESPP_PURCHASE_PERIOD.PURCHASEDATE.HasValue &&
                        trx.ESPP_PURCHASE_PERIOD.PURCHASEDATE.Value <= DateTime.Now ?
                            OracleFunctions.F_WRAP_GET_MARKET_PRICE(
                            trx.ESPP_PURCHASE_PERIOD.PURCHASEDATE.Value,
                            trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPPPLANID.Value,
                            "PURCHASEDATE", 1) : 0,
                    trx.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.DISCOUNTRATE,
                })
                .Select(trx => new
                {
                    EsppData = trx,
                    EsppEffectiveGrantDate = trx.GRANTDATEDEF == opDateDef ?
                            trx.OFFERINGBEGINDATE :
                            trx.GRANTDATEDEF == ppDateDef ?
                                trx.PERIODBEGINDATE :
                                trx.GRANTDATEDEF == enDateDef ?
                                    trx.EnrollmentDate : null,
                })
                .Select(trx => new
                {
                    trx.EsppData,
                    trx.EsppEffectiveGrantDate,
                    EsppGrantDateFmv = trx.EsppEffectiveGrantDate.HasValue ?
                            OracleFunctions.F_WRAP_GET_MARKET_PRICE(
                                trx.EsppEffectiveGrantDate.Value,
                                trx.EsppData.ESPPPLANID.Value,
                                "LASTKNOWNGOOD", 1) : 0
                });

            var grantQry = context.BS__EMS_STOCK_OPTION_EXERCISES
                .Select(e => new
                {
                    e.EXERCISEID,
                    e.GRANTID,
                    e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                    e.BS__EMS_OPTION_GRANT.GRANTDATE,
                    // Ordinary Income data
                    e.BS__EMS_OPTION_GRANT.GRANTPRICE,
                    e.MARKETPRICE,
                    e.BS__EMS_OPTION_GRANT.MARKETPRICEATAWARD
                });

            var transactions = context.EMS_LONG_SHARES_TRANSACTIONS
                .Include(t => t.EMS_ORDER)
                .Where(t =>
                    t.DDCHECKED != "Y" &&
                    lotTransactionIds.Contains(t.TRANSACTIONID) &&
                    completedOrSoldStatuses.Contains(t.STATUS))
                .LeftJoin(
                    esppQry,
                    et => et.EMS_LONG_SHARES_LOT.EMPLOYEETRANSACTIONID,
                    espp => espp.EsppData.EMPLOYEETRANSACTIONID,
                    (lsTrx, espp) => new
                    {
                        lsTrx,
                        espp
                    }
                )
                .LeftJoin(
                    grantQry,
                    e => e.lsTrx.EMS_LONG_SHARES_LOT.EXERCISEID,
                    grant => grant.EXERCISEID,
                    (x, GrantData) => new
                    {
                        x.lsTrx,
                        // weird oracle issue. needed so lot nav property works of lsTrx
                        Lot = x.lsTrx.EMS_LONG_SHARES_LOT,
                        GrantData,
                        x.espp
                    }
                )
                .ToList();

            foreach (var t in transactions)
            {
                var grantType = !string.IsNullOrEmpty(t.GrantData?.OPTIONTYPECODE) ?
                    _awardEnumTranslator.TranslateAwardType(t.GrantData?.OPTIONTYPECODE) :
                    (AwardType?)null;

                var priceBasis = !string.IsNullOrEmpty(t.espp?.EsppData?.PRICEBASISCODE) ?
                    _esppEnumTranslator.TranslatePlanPurchasePriceBasis(t.espp.EsppData.PRICEBASISCODE) :
                    (ESPPPurchasePriceBasis?)null;
                var lsTrxDDInfo = new LSTransactionDDInfo
                {
                    Transaction = t.lsTrx,

                    GrantId = t.GrantData?.GRANTID,
                    ExerciseId = t.GrantData?.EXERCISEID,
                    GrantDate = t.GrantData?.GRANTDATE,
                    FmvExercise = t.GrantData?.MARKETPRICE,
                    GrantPrice = t.GrantData?.GRANTPRICE,
                    GrantType = grantType,

                    // ESPP data
                    EnrollmentDate = t.espp?.EsppData?.EnrollmentDate,
                    Qualified423Plan = t.espp?.EsppData?.QUALIFIED423PLAN,
                    PurchaseDate = t.espp?.EsppData?.PURCHASEDATE,
                    PurchasePrice = t.espp?.EsppData?.PURCHASEPRICE,
                    EsppGrantDateFmv = t.espp?.EsppGrantDateFmv,
                    EsppEffectiveGrantDate = t.espp?.EsppEffectiveGrantDate,
                    PurchaseDateFmv = t.espp?.EsppData?.PurchaseDateFmv,
                    DiscountRate = t.espp?.EsppData?.DISCOUNTRATE,
                    PriceBasis = priceBasis
                };
                ProcessLongShareSaleDispositions(lsTrxDDInfo);
                t.lsTrx.DDCHECKED = "Y";
            }
            context.SaveChanges();
        }

        // TODO migrate to LongSharesBackgroundJobs
        [Transaction]
        public void CheckOrderAndUpdateSaleStatus()
        {
            try
            {
                var lotUpdateManager = _lsLotUpdateFactory.CreateLotUpdateManager();

                GenerateLotsFromFilledOptionExerciseOrders();
                ProcessFinishedLotSaleOrders(lotUpdateManager);

                // enqueue batch UpdateLots job for each company
                lotUpdateManager.EnqueueUpdates();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hangfire: Unexpected exception in {job}", nameof(CheckOrderAndUpdateSaleStatus));
            }
        }

        // TODO migrate to LongSharesBackgroundJobs
        [Transaction]
        public void LotSaleOrdersSplitDayAndCancelExpired()
        {
            try
            {
                var lotUpdateManager = _lsLotUpdateFactory.CreateLotUpdateManager();

                SplitPartiallyFilledLotSaleOrders(lotUpdateManager);
                CancelExpiredLotSaleOrders(lotUpdateManager);

                // enqueue batch UpdateLots job for each company
                lotUpdateManager.EnqueueUpdates();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hangfire: Unexpected exception in {job}", nameof(LotSaleOrdersSplitDayAndCancelExpired));
            }
        }

        [Transaction]
        public ISaveResult CreateLotFromPptExercise(CreateLongShareLotDto dto, int companyId, int equityHolderId)
        {
            if (dto?.exerciseIds == null)
            {
                return GetErrorResult("Invalid Dto");
            }

            bool isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled;
            // Check if Long shares feature is enabled.
            if (!isFeatureEnabledResult)
            {
                return GetErrorResult("LS Feature disabled");
            }

            if (dto.exerciseIds.Count() > 1 &&
                !_featureRepository.IsFeatureEnabled(FeatureCode.UniversalTransactionInterface, companyId).Enabled)
            {
                return GetErrorResult("UTX Feature disabled");
            }

            // Check if participant has account number
            var brokerId = this._brokerRepository.GetBrokerId(companyId);
            var accountNumber = this._brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
            if (string.IsNullOrEmpty(accountNumber))
            {
                return GetErrorResult("No account number of file was found for the equity holder");
            }

            // validate exercise lot eligibility
            var exercises = this.GetExerciseDataForLotCreation(companyId, equityHolderId, dto.exerciseIds);
            if (exercises == null || !exercises.Any())
            {
                return GetErrorResult("Exercises not found");
            }

            List<ExerciseDataForLotCreation> toCreate = new List<ExerciseDataForLotCreation>();
            var validationErrors = new List<string>();
            foreach (var exerciseData in exercises)
            {
                if (exerciseData.Lot != null)
                {
                    validationErrors.Add($"Lot already exists for {exerciseData.ExerciseId}");
                    continue;
                }

                ExerciseStatus exerciseStatus = _exerciseEnumTranslator.TranslateExerciseStatus(exerciseData.Status);
                if (exerciseStatus != ExerciseStatus.Transacted)
                {
                    validationErrors.Add($"Exercise {exerciseData.ExerciseId} is not in transacted status");
                    continue;
                }

                if (!HasMatchingPaymentMethodForLotCreation(exerciseData))
                {
                    validationErrors.Add($"Exercise {exerciseData.ExerciseId} payment type is not eligible for lot creation");
                    continue;
                }

                toCreate.Add(exerciseData);
            }

            var saveResults = CreateLotForOptionExercise(toCreate.ToArray());
            saveResults.Warnings.AddRange(validationErrors);
            return saveResults;

            bool HasMatchingPaymentMethodForLotCreation(ExerciseDataForLotCreation exerciseData)
            {
                if (!IsMatchingPaymentMethod(exerciseData.GrantPaymentMethod))
                {
                    return false;
                }
                bool isIsoWithoutTaxPm = exerciseData.OptionTypeCode == _awardEnumTranslator.TranslateAwardType(AwardType.ISO) &&
                    string.IsNullOrEmpty(exerciseData.TaxPaymentMethod);
                return isIsoWithoutTaxPm || IsMatchingPaymentMethod(exerciseData.TaxPaymentMethod);
            }

            bool IsMatchingPaymentMethod(string methodStr)
            {
                if (string.IsNullOrEmpty(methodStr))
                {
                    return false;
                }
                AwardPaymentMethod method = _awardEnumTranslator.TranslateAwardPaymentMethod(methodStr);
                return method == AwardPaymentMethod.FromAccount ||
                    method == AwardPaymentMethod.Loan ||
                    method == AwardPaymentMethod.PayrollWithholding ||
                    method == AwardPaymentMethod.SellToCover ||
                    method == AwardPaymentMethod.StockSwap;
            }

            SaveResult GetErrorResult(string errorMsg)
            {
                return new SaveResult()
                {
                    Errors = new List<string> { errorMsg },
                    RecordsChanged = 0
                };
            }
        }

        public ISaveResult CreateLot(int companyId, int equityHolderId, int sourceId, string sourceEvent)
        {
            bool isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled;

            // Check if Long shares feature is enabled.
            if (!isFeatureEnabledResult)
            {
                return new SaveResult()
                {
                    RecordsChanged = 0
                };
            }

            // Check if participant has account number
            var brokerId = this._brokerRepository.GetBrokerId(companyId);
            var accountNumber = this._brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
            if (string.IsNullOrEmpty(accountNumber))
            {
                return new SaveResult()
                {
                    Errors = new List<string> { "Failed to create lot.  Participant has no account number." },
                    RecordsChanged = 0
                };
            }

            var result = new SaveResult();
            var lotSource = _lsEnumTranslator.TranslateLotSource(sourceEvent);
            switch (lotSource)
            {
                case LotSource.OptionExercise:
                    // Validate exercise before creating any lots
                    decimal? exerciseCreatedByRole = this.context.BS__EMS_STOCK_OPTION_EXERCISES
                        .Where(e => e.EXERCISEID == sourceId && e.BS__EMS_OPTION_GRANT.COMPANYID == companyId)
                        .SelectMany(e => e.EMS_EXERCISE_ACTION)
                        .Where(a => a.EMS_EXERCISE_ACTION_TYPE.ACTIONCODE.ToUpper() == "CREATED")
                        .Select(a => a.ROLEID)
                        .FirstOrDefault();

                    if (!exerciseCreatedByRole.HasValue)
                    {
                        result.Errors.Add($"Exercise {sourceId} not found for {companyId}");
                        return result;
                    }

                    // don't create lot if exercise was not created by employee, broker csr, or advisors
                    if (!TransactionRepository.RolesAllowedForLotCreation.Contains((RoleEnum)exerciseCreatedByRole.GetValueOrDefault()))
                    {
                        return result;
                    }

                    return (CreateLotForOptionExercise(companyId, equityHolderId, sourceId));
                default:
                    result.Errors.Add($"Unsupported value for sourceEvent - {sourceEvent}");
                    return result;
            }
        }

        [Transaction]
        public ILotSaleReviewResult GetLotSaleReviewData(LotSaleRequestDto dto, int companyId, int equityHolderId)
        {
            int brokerId = this._brokerRepository.GetBrokerId(companyId);
            string accountNumber = this._brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
            return GetLotSaleReviewData(dto, companyId, equityHolderId, accountNumber, brokerId, false);
        }

        /// <inheritdoc cref="ILongSharesRepository.SubmitLotSale">
        [Transaction]
        public ILotSaleSubmittedResult SubmitLotSale(LotSaleRequestDto dto, string suid, int companyId, int equityHolderId,
            int userId, string webserviceHost, bool isHistoricalRecord)
        {
            if (isHistoricalRecord)
            {
                var historicDtoValidations = ValidateHistoricalLongShareSaleRequest(dto);
                if (historicDtoValidations.Any())
                {
                    var errResult = new LotSaleSubmittedResult();
                    errResult.Errors.AddRange(historicDtoValidations);
                    return errResult;
                }
            }

            int brokerId = this._brokerRepository.GetBrokerId(companyId);
            var accountAndAdvisor = this._brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId);

            DateTime? saleDateOverride = isHistoricalRecord ? dto.saleDateOverride : null;
            var review = GetLotSaleReviewData(dto, companyId, equityHolderId, accountAndAdvisor.AccountNumber, brokerId, isHistoricalRecord, saleDateOverride);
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

            DateTime saleDate;
            if (isHistoricalRecord && dto.saleDateOverride.HasValue)
            {
                // validate historic sale date
                string saleDateOverrideError = null;
                if (dto.saleDateOverride.Value.Date > DateTime.Today)
                {
                    saleDateOverrideError = "Sale date may not be greater than current date.";
                }
                bool saleOverrideAfterLotDates = review.LotsToReview.All(l => dto.saleDateOverride.Value.Date >= l.lotdate.GetValueOrDefault().Date);
                if (!saleOverrideAfterLotDates)
                {
                    saleDateOverrideError = "Sale date must be equal or greater than Lot Issue Date.";
                }

                if (!string.IsNullOrEmpty(saleDateOverrideError))
                {
                    var errResult = new LotSaleSubmittedResult();
                    errResult.Errors.Add(saleDateOverrideError);
                    return errResult;
                }
                saleDate = dto.saleDateOverride.Value;
            }
            else
            {
                saleDate = DateTime.Now;
            }

            List<EMS_LONG_SHARES_TRANSACTION> sales = new List<EMS_LONG_SHARES_TRANSACTION>();
            foreach (LongSharesSaleLot ls in review.LotsToReview)
            {
                var saleTrx = new EMS_LONG_SHARES_TRANSACTION
                {
                    LOTID = ls.lotid,
                    ORDERID = null,
                    DATETIMECREATED = DateTime.Now,
                    STATUS = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Created),
                    SHARESREQUESTED = ls.sharesToSell,
                    SHARESFILLED = isHistoricalRecord ? ls.sharesToSell : (decimal?)null,
                    SALEPRICE = isHistoricalRecord && dto.salePriceOverride.HasValue
                        ? dto.salePriceOverride.Value
                        : (decimal?)null,
                    FULFILLDATETIME = isHistoricalRecord ? saleDate : (DateTime?)null,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                };
                CreateLongShareTransaction(saleTrx, LSTransactionType.Sale);
                sales.Add(saleTrx);
            }
            context.SaveChanges();

            decimal? orderId = null;
            IEnumerable<string> errors = Enumerable.Empty<string>();

            if (!isHistoricalRecord)
            {
                // create and submit fix order
                decimal securityId = review.LotsToReview.Select(ls => ls.securityid.GetValueOrDefault()).FirstOrDefault();
                int fixBrokerId = GetFixBrokerId(brokerId);
                decimal totalSharesToSell = review.LotsToReview.Sum(ls => ls.sharesToSell);

                OrderActionType orderType = _lsEnumTranslator.TranslateSaleOrderTypeToOrderAction(dto.orderType);

                var exchange = this.GetExchangeOpenCloseRange();
                DateTime mktOrderExpirationDate = exchange == null || exchange.UntilOpenSec < 1 ?
                    saleDate : saleDate.Add(TimeSpan.FromSeconds(exchange.UntilOpenSec));

                (orderId, errors) = _orderRepository.CreateOrder(
                    webserviceHost,
                    securityId,
                    totalSharesToSell,
                    dto.limitPrice,
                    orderType,
                    mktOrderExpirationDate,
                    suid,
                    brokerId,
                    fixBrokerId,
                    accountAndAdvisor.AdvisorId,
                    review.CompanyTicker,
                    accountAndAdvisor.AccountNumber,
                    companyId,
                    equityHolderId,
                    userId,
                    review.CurrentMarketPrice);

                context.SaveChanges();
            }

            string completedSaleStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
            string saleStatus = errors.Any()
                ? _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Cancelled)
                : isHistoricalRecord
                    ? completedSaleStatus
                    : _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);

            foreach (var saleRecord in sales)
            {
                saleRecord.ORDERID = orderId;
                saleRecord.STATUS = saleStatus;
            }

            context.SaveChanges();

            if (errors.Any())
            {
                var errResult = new LotSaleSubmittedResult();
                errResult.Errors.AddRange(errors);
                return errResult;
            }

            // Create DD record and Deactivate lot if applicable for a successful historic sale record
            if (isHistoricalRecord)
            {
                HandleCompletedAndSoldLsTransactions(sales.Select(s => s.TRANSACTIONID));
            }

            var saleResult = new LotSaleSubmittedResult
            {
                SaleSequenceNumber = orderId.ToString(),
                CompanyTicker = review.CompanyTicker,
                CurrentMarketPrice = review.CurrentMarketPrice,
                LotsToReview = review.LotsToReview,
                TotalFeesAndCommissions = review.TotalFeesAndCommissions,
                OrderSubmissionTime = saleDate
            };
            saleResult.CreatedIds.AddRange(sales.Select(sl => sl.TRANSACTIONID.ToInt()));
            return saleResult;
        }

        [Transaction]
        public ISaveResult CancelLongShareSaleOrderByParticipant(
            decimal orderId, decimal equityHolderId, decimal companyId, RoleEnum role)
        {
            // check for feature flag
            if (!this.LongSharesFeatureEnabledForParticipant(companyId))
            {
                _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(CancelLongShareSaleOrderByParticipant), equityHolderId);
                var errorResult = new SaveResult();
                errorResult.AddError(LS_FEATURE_DISABLED);
                return errorResult;
            }

            var cancelDto = new CancelLsSaleOrderDto
            {
                CompanyId = companyId,
                EquityHolderId = equityHolderId,
                OrderId = orderId,
                Role = role,
                CancelReason = ExerciseCancellationReason.UserCancelledOrder
            };
            (ISaveResult cancelResult, List<CompanyLotToUpdate> lotsToUpdate) = CancelLongShareSaleOrders(cancelDto);
            if (!cancelResult.Successful || lotsToUpdate == null)
            {
                return cancelResult;
            }

            var lotUpdateManager = _lsLotUpdateFactory.CreateLotUpdateManager();
            foreach (var lot in lotsToUpdate)
            {
                lotUpdateManager.Add(lot.CompanyId, lot.LotId);
            }
            lotUpdateManager.EnqueueUpdates();

            // return success result
            return cancelResult;
        }

        [Transaction]
        public (ISaveResult cancelResult, List<CompanyLotToUpdate> lotsToUpdate) CancelLongShareSaleOrders(CancelLsSaleOrderDto dto)
        {
            LotSaleInfo lsSaleInfo = GetLotSaleInfo(dto.OrderId);

            // validate lot sale transaction is in the updateable state
            string updateableTrxStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);
            bool isValidLSSaleOrder = lsSaleInfo?.SaleRecords != null &&
                lsSaleInfo.SaleRecords.All(t =>
                    t.EMS_LONG_SHARES_LOT.EQUITYHOLDERID == dto.EquityHolderId &&
                    t.EMS_LONG_SHARES_LOT.COMPANYID == dto.CompanyId);

            if (!isValidLSSaleOrder)
            {
                _logger.LogWarning("LS Sale transaction order {OrderId} not found for {EquityHolderId}", dto.OrderId, dto.EquityHolderId);
                var errorResult = new SaveResult();
                errorResult.AddError(LOT_SALE_NOT_FOUND);
                return (errorResult, null);
            }

            if (lsSaleInfo.SaleRecords.All(t => t.STATUS != updateableTrxStatus))
            {
                _logger.LogWarning("LS Sale transaction order {OrderId} not in a cancellable state", dto.OrderId);
                var errorResult = new SaveResult();
                errorResult.AddError(LOT_SALE_CANNOT_CANCEL);
                return (errorResult, null);
            }

            // cancel the order and handle partials
            List<CompanyLotToUpdate> lotsToUpdate = CancelLotSaleOrder(lsSaleInfo, dto.Role, dto.CancelReason);
            context.SaveChanges();

            return (new SaveResult(), lotsToUpdate);
        }

        [Transaction]
        public ISaveResult UpdateLongSharesOrder(UpdateLongSharesOrderDto dto, decimal equityHolderId, decimal companyId, RoleEnum role, string webserviceHost, string suid)
        {
            if (dto == null)
            {
                _logger.LogWarning("{MethodName} invalid requiest for eqid {EquityHolderId}", nameof(UpdateLongSharesOrder), equityHolderId);
                var errorResult = new SaveResult();
                errorResult.AddError(LOT_SALE_ORDER_UPDATE_INVALID_REQUEST);
                return errorResult;
            }

            // check for feature flag
            if (!this.LongSharesFeatureEnabledForParticipant(companyId))
            {
                _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(UpdateLongSharesOrder), equityHolderId);
                var errorResult = new SaveResult();
                errorResult.AddError(LS_FEATURE_DISABLED);
                return errorResult;
            }

            LotSaleInfo lsSaleInfo = GetLotSaleInfo(dto.OrderId);

            // validate lot sale transaction is in the updateable state
            string updateableTrxStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);
            bool isValidLSSaleOrder = lsSaleInfo?.SaleRecords != null &&
                lsSaleInfo.SaleRecords.All(t =>
                    t.EMS_LONG_SHARES_LOT.EQUITYHOLDERID == equityHolderId &&
                    t.EMS_LONG_SHARES_LOT.COMPANYID == companyId);

            if (!isValidLSSaleOrder)
            {
                _logger.LogWarning("LS Sale transaction order {OrderId} not found for {EquityHolderId}", dto.OrderId, equityHolderId);
                var errorResult = new SaveResult();
                errorResult.AddError(LOT_SALE_NOT_FOUND);
                return errorResult;
            }

            if (lsSaleInfo.SaleRecords.All(t => t.STATUS != updateableTrxStatus))
            {
                _logger.LogWarning("LS Sale transaction order {OrderId} not in a updateable state", dto.OrderId);
                var errorResult = new SaveResult();
                errorResult.AddError(LOT_SALE_CANNOT_UPDATE);
                return errorResult;
            }

            var changeResult = _orderRepository.ChangeLimitOrder(
                webserviceHost, suid, dto.OrderId, companyId, equityHolderId, role, dto.NewLimitPrice);
            if (!changeResult.Success)
            {
                var errMsg = $"Validation: {changeResult.ValidationError}, Fix code: {changeResult.FixErrorCode}, Fix error: {changeResult.FixErrorMessage}";
                _logger.LogWarning("LS Sale transaction order {OrderId} failed to update limit. {ErrMsg}", dto.OrderId, errMsg);
                var errorResult = new SaveResult();
                errorResult.AddError(errMsg);
                return errorResult;
            }
            context.SaveChanges();

            return new SaveResult();
        }

        [Transaction]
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
                _logger.LogError(ex, "Unable to delete lot {LOTID}", lotId);
                result.AddError("Unable to delete lot");
            }
            return result;
        }

        [Transaction]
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

        [Transaction]
        public bool HasCashBalance(int companyId, int equityHolderId, params decimal[] exerciseIds)
        {
            if (exerciseIds == null || !exerciseIds.Any())
            {
                return false;
            }

            var ticker = this._companyRepository.GetTickerSymbol(companyId);
            var brokerId = this._brokerRepository.GetBrokerId(companyId);
            var accountNumber = this._brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
            var partnerId = Convert.ToInt32(GetPartner(companyId).PARTNERID);
            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partnerId);
            var client = _partnerApiFactory.GetPartnerAPIClient(partnerDictionary);
            var unsettledExerciseIds = GetUnsettledExerciseIds(companyId, equityHolderId);
            var exIds = exerciseIds.Concat(unsettledExerciseIds).Distinct().ToArray();
            var totalCost = GetTotalFeesForExercise(companyId, equityHolderId, exIds);

            if (totalCost == null)
            {
                return false;
            }

            var hasCashBalance = false;
            try
            {
                var response = client.GetAccountBalanceAndPositionsAsync(accountNumber, ticker).Result;
                hasCashBalance = response != null && response.CashBalance >= 0 && response.CashBalance >= totalCost.GetValueOrDefault();
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "An error occurred attempting to check account cash balance and positions");
            }

            return hasCashBalance;
        }

        [Transaction]
        public virtual decimal[] GetUnsettledExerciseIds(int companyId, int equityHolderId)
        {
            var settleDaysSchemaPropAsString = _schemaPropertiesRepository
                .GetSchemaPropertyValueByName("STOCK_TRADE_SETTLE_BUSINESS_DAYS", "0");
            int.TryParse(settleDaysSchemaPropAsString, out int settleDaysSchemaProp);

            if (settleDaysSchemaProp <= 0) return new decimal[0];

            // Get non-working days
            var weekends = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };
            var startDate = DateTime.Today.AddMonths(-1); // last month only
            var bankHolidays = context.EMS_BANK_HOLIDAYS
                .Where(x => x.HOLIDAYTYPE.Equals("Full Holiday") && x.DATETIME > startDate)
                .Select(x => x.DATETIME).ToArray();

            // Get the cut off trade date considering the T+2 rule (where T+2 is Trade date + 2 business days)
            var dateTraded = DateTime.Today;
            for (var settleDays = settleDaysSchemaProp; settleDays > 0;)
            {
                dateTraded = dateTraded.AddDays(-1);
                if (!weekends.Contains(dateTraded.DayOfWeek) && !bankHolidays.Contains(dateTraded.Date))
                {
                    settleDays -= 1;
                }
            }

            // Query potentially unsettled exercises
            var tpmFromAccount = _awardEnumTranslator.TranslateAwardPaymentMethod(AwardPaymentMethod.FromAccount);
            var gpmFromAccount = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.FromAccount);
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>()
                .And(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId)
                .And(x => x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID == equityHolderId)
                .And(x => x.GRANTPRICEPAYMENTMETHOD == gpmFromAccount || x.TAXPAYMENTMETHOD == tpmFromAccount)
                .And(x => x.STATUS != "M" && x.STATUS != "C")
                .And(x => x.DATETRADED > dateTraded || (x.DATETRADED == null && x.EXERCISEDATE > dateTraded));

            var query = context.BS__EMS_STOCK_OPTION_EXERCISES.AsExpandable()
                .Where(predicate)
                .Select(x => x.EXERCISEID);

            var result = query.ToArray();
            return result;
        }

        [Transaction]
        public bool HasActiveLots(int companyId, int equityholderId, int sourceId)
        {
            int lotCount = 0;
            try
            {
                IEnumerable<LotStatus> statusFilter = new[] { LotStatus.Queued, LotStatus.Pending, LotStatus.Active, LotStatus.InActive };
                var statusValues = (statusFilter ?? Enumerable.Empty<LotStatus>())
                    .Distinct()
                    .Select(s => _lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                    .ToList();

                lotCount = context.EMS_LONG_SHARES_LOTS
                    .Count(l => l.COMPANYID == companyId
                             && l.EQUITYHOLDERID == equityholderId
                             && (l.EMPLOYEETRANSACTIONID == sourceId || l.EXERCISEID == sourceId || l.RSTAXABLEEVENTID == sourceId)
                             && statusValues.Contains(l.STATUS.ToUpper()));
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "An error occurred attempting to check if there are active lots associated to the sourceId");
            }
            return (lotCount > 0) ? true : false;
        }

        [Transaction]
        public void ProcessImportedLots()
        {
            try
            {
                QueueImportedLots(GetImportedLots());
                ProcessQueuedImportLots();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hangfire: Unable to Process Imported Lots");
            }
        }

        [Transaction]
        public void QueueImportedLots(List<EMS_LONG_SHARES_LOT> importedLots)
        {
            foreach (EMS_LONG_SHARES_LOT lot in importedLots)
            {
                try
                {
                    // Create an entry in the ems_long_shares_event_log with status 'Queued'
                    var lsEventLog = new EMS_LONG_SHARES_EVENT_LOG
                    {
                        EVENTTYPE = _lsEnumTranslator.TranslateLotEventType(LotEventType.AddLot),
                        EVENTSTATUS = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued),
                        NUMBEROFSHARES = lot.NUMBEROFSHARES.Value,
                        COSTBASIS = lot.COSTBASIS.Value,
                        DATEACQUIRED = lot.LOTDATE,
                        TRANSFERDATETIME = null,
                        LASTMODUSERID = 0
                    };
                    CreateLongSharesEventLog(lot, lsEventLog);

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hangfire: Unable to queue imported lot {LOTID} for processing", lot.LOTID);
                }
            }
            context.SaveChanges();
        }

        [Transaction]
        public void ProcessQueuedImportLots()
        {
            var queuedImportLots = GetQueuedImportedLots();
            var partnerIssuers = GetPartnerIssuer(queuedImportLots);

            foreach (var partnerId in partnerIssuers.Select(p => p.Key).ToList())
            {
                var partnerDictionary = GetPartnerDictionary(partnerId.ToInt());
                var partnerAPIClient = partnerDictionary != null ? _partnerApiFactory.GetPartnerAPIClient(partnerDictionary) : null;
                int maxRetries = partnerAPIClient != null ? partnerAPIClient.GetMaxApiRetries() : PartnerAPIClient.DEFAULT_MAX_RETRIES;

                if (partnerIssuers.TryGetValue(partnerId, out List<decimal> partnerCompanyIds))
                {
                    AddLotRequests partnerAddLotRequests = GetPartnerAddLotRequests(partnerCompanyIds, queuedImportLots);
                    bool requestAccepted = SendAddLotRequests(partnerAPIClient, partnerAddLotRequests);
                    UpdateImportLotStatus(requestAccepted, partnerAddLotRequests, maxRetries);
                }
            }
        }

        [Transaction]
        public List<decimal> CreateBeginProcessingEvents(decimal[] lotIds)
        {
            if (lotIds == null || !lotIds.Any())
            {
                return new List<decimal>(0);
            }

            string lotBeginProcEveryType = _lsEnumTranslator.TranslateLotEventType(LotEventType.BeginProcessing);
            string queuedEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

            var lotsPendingProcessingEvent = this.context.EMS_LONG_SHARES_LOTS.AsNoTracking().Where(l => lotIds.Contains(l.LOTID))
                .LeftJoin(
                    this.context.EMS_LONG_SHARES_EVENT_LOG.AsNoTracking().Where(el => el.EVENTTYPE == lotBeginProcEveryType),
                    lot => lot.LOTID,
                    el => el.LOTID,
                    (lot, el) => new
                    {
                        lot,
                        HasProcessingEvent = el != null
                    })
                .Where(x => !x.HasProcessingEvent)
                .Select(x => x.lot)
                .ToArray();

            List<decimal> queuedLotIds = new List<decimal>(lotsPendingProcessingEvent.Length);
            foreach (EMS_LONG_SHARES_LOT lot in lotsPendingProcessingEvent)
            {
                this.CreateLongSharesEventLog(lot, new EMS_LONG_SHARES_EVENT_LOG
                {
                    EVENTTYPE = lotBeginProcEveryType,
                    EVENTSTATUS = queuedEventStatus,
                    RETRYCOUNT = 0
                });
                queuedLotIds.Add(lot.LOTID);
            }

            return queuedLotIds;
        }

        [Transaction]
        public virtual List<EMS_LONG_SHARES_LOT> GetImportedLots()
        {
            var lotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Imported);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.AddLot);
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

            //Get all long shares lots with status of 'Imported' and not yet Queued for TDA AddLot
            var importedLots = context.EMS_LONG_SHARES_LOTS
                .Where(n => n.STATUS == lotStatus
                         && !context.EMS_LONG_SHARES_EVENT_LOG.Any(l => l.LOTID == n.LOTID
                                                                     && l.EVENTTYPE == lotEventType
                                                                     && l.EVENTSTATUS == lotEventStatus))
                .ToList();
            return importedLots;
        }

        [Transaction]
        public virtual List<EMS_LONG_SHARES_EVENT_LOG> GetQueuedImportedLots()
        {
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.AddLot);
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

            var entities = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(log => log.EVENTTYPE == lotEventType && log.EVENTSTATUS == lotEventStatus)
                .OrderBy(log => log.EMS_LONG_SHARES_LOT.COMPANYID)
                .ToList();

            return entities;
        }

        [Transaction]
        public virtual Dictionary<string, string> GetPartnerDictionary(int partnerId)
        {
            return _partnerIntegrationRepository.GetPartnerDictionary(partnerId);
        }

        [Transaction]
        public virtual Dictionary<decimal, List<decimal>> GetPartnerIssuer(List<EMS_LONG_SHARES_EVENT_LOG> queuedImportLots)
        {
            var companyIds = queuedImportLots.Select(l => l.EMS_LONG_SHARES_LOT.COMPANYID.Value).Distinct().ToArray();
            var partnerIssuers = context.PARTINT_ISSUERS
                .Where(p => companyIds.Contains(p.COMPANYID))
                .GroupBy(p => p.PARTNERID)
                .Select(grp => new { grp.Key, grp })
                .ToDictionary(p => p.Key, p => p.grp.OrderBy(i => i.COMPANYID).Select(i => i.COMPANYID).ToList());
            return partnerIssuers;
        }

        [Transaction]
        public virtual AddLotRequests GetPartnerAddLotRequests(List<decimal> partnerCompanyIds, List<EMS_LONG_SHARES_EVENT_LOG> queuedImportLots)
        {
            List<AddLotDto> partnerQueuedItems = queuedImportLots
                .Where(q => partnerCompanyIds.Contains(q.EMS_LONG_SHARES_LOT.COMPANYID.Value))
                .Select(q => new AddLotDto()
                {
                    LotId = (int)q.LOTID,
                    AccountNumber = this._brokerRepository.GetAccountNumberAndAdvisorId(
                        this._brokerRepository.GetBrokerId(
                            q.EMS_LONG_SHARES_LOT.COMPANYID.ToInt()).ToInt(),
                            q.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.Value)
                        .AccountNumber,
                    TickerSymbol = this._companyRepository.GetTickerSymbol(q.EMS_LONG_SHARES_LOT.COMPANYID.ToInt()),
                    NumberOfShares = q.NUMBEROFSHARES.ToInt(),
                    CostBasis = q.COSTBASIS,
                    AcquisitionDate = q.EMS_LONG_SHARES_LOT.LOTDATE.Value,
                    ShareSource = q.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE
                })
                .ToList();

            return new AddLotRequests { lots = partnerQueuedItems };
        }

        [Transaction]
        public bool SendAddLotRequests(IPartnerAPIClient partnerApiClient, AddLotRequests addLotRequests)
        {
            if (!addLotRequests.lots.Any() || partnerApiClient == null)
            {
                return false;
            }

            return SendAddLotRequestAsync(partnerApiClient, addLotRequests).Result;
        }

        [Transaction]
        public virtual void UpdateImportLotStatus(bool requestAccepted, AddLotRequests partnerAddLotRequests, int maxRetries)
        {
            var activeStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            var addLotFailed = _lsEnumTranslator.TranslateLotStatus(LotStatus.AddLotFailed);
            var addLotEventRequestedStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);
            var addLotEventErrorStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);

            List<EMS_LONG_SHARES_EVENT_LOG> eventLogs = GetProcessedEventsByLotIs(partnerAddLotRequests.lots.Select(l => Convert.ToDecimal(l.LotId)).ToArray());

            if (requestAccepted)
            {
                foreach (var eventLog in eventLogs)
                {
                    eventLog.EVENTSTATUS = addLotEventRequestedStatus;
                    eventLog.EMS_LONG_SHARES_LOT.STATUS = activeStatus;
                }
            }
            else
            {
                foreach (var eventLog in eventLogs)
                {
                    eventLog.RETRYCOUNT++;
                    if (eventLog.RETRYCOUNT >= maxRetries)
                    {
                        eventLog.EVENTSTATUS = addLotEventErrorStatus;
                        eventLog.EMS_LONG_SHARES_LOT.STATUS = addLotFailed;
                    }
                }
            }
            context.SaveChanges();
        }

        [Transaction]
        public virtual List<EMS_LONG_SHARES_EVENT_LOG> GetProcessedEventsByLotIs(decimal[] lotIds)
        {
            var importedStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Imported);
            var addLotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.AddLot);
            var addLotEventQueuedStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);

            return context.EMS_LONG_SHARES_EVENT_LOG
                .Include(l => l.EMS_LONG_SHARES_LOT)
                .Where(l => lotIds.Contains(l.LOTID)
                         && l.EVENTTYPE == addLotEventType
                         && l.EVENTSTATUS == addLotEventQueuedStatus
                         && l.EMS_LONG_SHARES_LOT.STATUS == importedStatus)
                .ToList();
        }

        [Transaction]
        public void CreateLongSharesEventError(int lotId, int eventId, int errorCode)
        {
            var lseventerror = new EMS_LONG_SHARES_EVENT_ERROR();
            var lsEventErrorId =
                context.Database.SqlQuery<decimal>(
                    "select seq_ems_longshares_event_error.NextVal from dual").FirstOrDefault();

            lseventerror.LSEVENTERRORID = lsEventErrorId;
            lseventerror.LOTID = lotId;
            lseventerror.TRANSACTIONID = eventId;
            lseventerror.ERRORCODE = errorCode;
            lseventerror.ERRORDESCRIPTION = ((ConfirmationError)errorCode).GetDescription();
            lseventerror.LOGDATE = DateTime.Now;
            context.EMS_LONG_SHARES_EVENT_ERRORS.Add(lseventerror);
        }

        #endregion

        #region Public non-interface methods
        [Transaction]
        public decimal CalculateSharesAvailableForSale(
            decimal lotShares,
            decimal sharesTransferedInto,
            decimal sharesSold,
            decimal sharesPendingSale,
            decimal sharesTransferedOut)
        {
            return (lotShares + sharesTransferedInto) - (sharesSold + sharesPendingSale + sharesTransferedOut);
        }

        [Transaction]
        public decimal CalculateSharesAvailableForSale(
            decimal lotShares,
            decimal sharesTransferedInto,
            decimal sharesSold,
            decimal sharesPendingSale,
            decimal sharesTransferedOut,
            string eventSource,
            bool esppTradeRestrictionAvailable)
        {
            return esppTradeRestrictionAvailable && eventSource == "ESPP"
                ? 0
                : CalculateSharesAvailableForSale(lotShares, sharesTransferedInto, sharesSold, sharesPendingSale, sharesTransferedOut);
        }

        [Transaction]
        public decimal CalculateSharesBlocked(decimal lotShares
            , decimal sharesSold
            , decimal sharesPending
            , bool esppTradeRestrictionAvailable)
        {
            return esppTradeRestrictionAvailable ? lotShares - sharesSold - sharesPending : 0;
        }

        [Trace]
        private bool GetEsppTradeRestrictionAvailable(int companyId, DateTime? availableForSaleDate)
        {
            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableEsppTradeRestrictions, companyId);
            var available = featureEnabled.Enabled && availableForSaleDate.HasValue && availableForSaleDate.Value.Date > DateTime.Now.Date;
            return available;
        }

        [Transaction]
        public decimal CalculateSharesSoldOrTransfered(decimal lotShares, decimal sharesTransferedOut)
        {
            return lotShares + sharesTransferedOut;
        }

        [Transaction]
        public LotTransactionSummary CategorizeLSTransactionShares(IEnumerable<LotTransaction> transactions)
        {
            LotTransactionSummary sum = new LotTransactionSummary();
            if (transactions == null)
            {
                return sum;
            }
            foreach (var trx in transactions)
            {
                var trxType = _lsEnumTranslator.TranslateLSTransactionType(trx.type);
                var trxStatus = _lsEnumTranslator.TranslateLSTransactionStatus(trx.status);

                if (trxStatus == LSTransactionStatus.Cancelled) continue;

                switch (trxType)
                {
                    case LSTransactionType.Sale:
                        if (trxStatus == LSTransactionStatus.Completed || trxStatus == LSTransactionStatus.Sold)
                        {
                            sum.Sold += trx.sharesFilled.GetValueOrDefault();
                        }
                        else if (trxStatus == LSTransactionStatus.Pending || trxStatus == LSTransactionStatus.Created)
                        {
                            sum.PendingSale += trx.sharesRequested;
                        }
                        break;
                    case LSTransactionType.TransferIntoPartnerAccount:
                        sum.TransferedIntoPartner += trx.sharesFilled.GetValueOrDefault();
                        break;
                    case LSTransactionType.TransferOutOfPartnerAccount:
                        sum.TransferedOutPartner += trx.sharesFilled.GetValueOrDefault();
                        break;
                }
            }
            return sum;
        }

        [Transaction]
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

        [Transaction]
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

        [Transaction]
        public virtual ExchangeOpenCloseRange GetExchangeOpenCloseRange(string exchangeId = "NYSE")
        {
            const string exchangeSql = @"
                SELECT
                  pkg_ems_stock_exchange.SECONDS_UNTIL_NEXT_OPEN_DATE(:exchangeId) as UntilOpenSec,
                  pkg_ems_stock_exchange.SECONDS_UNTIL_EXCHANGE_CLOSES(:exchangeId) as UntilCloseSec
                FROM dual ";

            return this.context.Database.SqlQuery<ExchangeOpenCloseRange>(exchangeSql, exchangeId).FirstOrDefault();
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
        /// <param name="stcOrSdsRequestedShares">The effective requested shares quantity for SDS and STC exercises for the current day.</param>
        /// <returns><c>true</c> if the account has enough shares to cover the sale request; otherwise <c>false</c>.</returns>
        [Transaction]
        public virtual bool CheckAccountSharesBalance(int companyId, string accountNumber, string tickerSymbol,
            decimal totalRequestedShares, decimal stcOrSdsRequestedShares)
        {
            var partnerId = Convert.ToInt32(GetPartner(companyId).PARTNERID);
            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partnerId);
            var client = _partnerApiFactory.GetPartnerAPIClient(partnerDictionary);

            BalanceAndPositions response = null;

            try
            {
                response = client.GetAccountBalanceAndPositionsAsync(accountNumber, tickerSymbol).Result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "An error occurred attempting to check account balance and positions {ticker} company id {companyId}", tickerSymbol, companyId);
            }

            return response != null && response.Securities.Any() &&
                   response.Securities.Sum(s => s.Quantity) + stcOrSdsRequestedShares - totalRequestedShares >= 0;
        }

        [Transaction]
        public virtual (double lastPrice, string ticker) GetCurrentMarketPriceTdaQuote(int companyId, int equityHolderId, int? brokerId = null)
        {
            string ticker = this._companyRepository.GetTickerSymbol(companyId);
            if (string.IsNullOrEmpty(ticker))
            {
                _logger.LogWarning("Failed to get TDA quote for companyid {CompanyId}. Ticker is null", companyId);
                return (0, null);
            }

            // Get Partner Info
            IPartnerAPIClient partnerAPIClient = null;
            var partner = GetPartner(companyId);
            if (partner == null)
            {
                _logger.LogWarning("Failed to get TDA quote for companyid {CompanyId}. Not a TDA partner", companyId);
                return (0, ticker);
            }

            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partner.PARTNERID.ToInt());
            if (partnerDictionary == null)
            {
                _logger.LogWarning("Failed to get TDA quote for companyid {CompanyId}. TDA partner misconfiguration", companyId);
                return (0, ticker);
            }
            partnerAPIClient = _partnerApiFactory.GetPartnerAPIClient(partnerDictionary);

            // get user account
            int companyBrokerId = brokerId.GetValueOrDefault(this._brokerRepository.GetBrokerId(companyId));
            string accountNumber = this._brokerRepository.GetAccountNumberAndAdvisorId(companyBrokerId, equityHolderId).AccountNumber;
            try
            {
                var quotesTask = partnerAPIClient.GetTdaRealtimeQuote(accountNumber, ticker);
                quotesTask.ConfigureAwait(false);
                quotesTask.Wait();

                double lastPrice = quotesTask.Result.Select(kvp => kvp.Value?.LastPrice).FirstOrDefault().GetValueOrDefault();
                return (lastPrice, ticker);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get xIgnite price for {ticker}", ticker);
            }
            return (0, ticker);
        }

        /// <summary>
        /// Get EquityHolderID from ems_participant_advisor using brokerid and accountnumber
        /// </summary>
        /// <param name="brokerId"></param>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        [Trace]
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

        [Trace]
        private List<Holding> QueryHoldings(int companyId, int equityHolderId, int roleId)
        {
            var longShares = this.GetLongSharesRaw(companyId, roleId, equityHolderId, null, false);

            var lots = new List<Holding>();
            foreach (var ls in longShares)
            {
                var lotDetail = new Holding
                {
                    LotID = ls.lotid,
                    CreationDate = (DateTime)ls.lotdate,
                    OriginalShares = (int)ls.numberofshares,
                    SharesSold = (int)ls.sharessold,
                    SalesPending = (int)ls.sharesPending,
                    SharesTransferredOut = (int)ls.transferOutPartner,
                    CostBasis = ls.costbasis,
                    DepositsPending = (("Active, InActive").Contains(ls.status)) ? 0 : (int)ls.numberofshares,
                    SharesActive = (ls.status != "Active") ? 0 : (int)ls.availableshares
                };

                lotDetail.Transactions = ls.transactions
                    .Select(t => new Transaction
                    {
                        TransactionDate = t.dateCreated,
                        FIXOrderId = t.fixOrderId.GetValueOrDefault().ToInt(),
                        NumberOfShares = t.sharesFilled.GetValueOrDefault(t.sharesRequested).ToInt(),
                        TransactionType = t.type,
                    })
                .ToList();
                lots.Add(lotDetail);
            }

            return lots;
        }

        [Transaction]
        public virtual int CreateLongSharesEventLog(EMS_LONG_SHARES_LOT lot, EMS_LONG_SHARES_EVENT_LOG lsEventLog)
        {
            int result = 0;

            try
            {
                var key = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_LONG_SHARES_EVENT_LOG.NEXTVAL FROM DUAL");
                lsEventLog.EVENTID = key.FirstOrDefault();
                lsEventLog.EVENTDATE = DateTime.Now;
                lsEventLog.LOTID = lot.LOTID;
                lsEventLog.DATEACQUIRED = lot.LOTDATE.GetValueOrDefault();
                lsEventLog.LASTMODDATETIME = DateTime.Now;

                if (lsEventLog.EVENTTYPE == _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit))
                {
                    if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
                    {
                        var taxpaymentmethod = _taxEnumTranslator.TranslateTaxPaymentMethod(lot.BS__EMS_STOCK_OPTION_EXERCISE.TAXPAYMENTMETHOD ?? "");
                        var grantpaymentmethod = _awardEnumTranslator.TranslateAwardPaymentMethod(lot.BS__EMS_STOCK_OPTION_EXERCISE.GRANTPRICEPAYMENTMETHOD ?? "");
                        var isWTC = (taxpaymentmethod == TaxPaymentMethod.WithholdToCover || grantpaymentmethod == AwardPaymentMethod.WithholdToCover);

                        lsEventLog.NUMBEROFSHARES = (isWTC) ? lot.NUMBEROFSHARES.GetValueOrDefault() : lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESEXERCISED;
                    }
                    else
                    {
                        lsEventLog.NUMBEROFSHARES = lot.NUMBEROFSHARES.GetValueOrDefault();
                    }

                    lsEventLog.COSTBASIS = lot.COSTBASIS.GetValueOrDefault();
                    lsEventLog.TAXFUNDAMOUNT = GetTaxFundingAmount(lot);
                    lsEventLog.EXERCISEFUNDAMOUNT = GetExerciseFundingAmount(lot);
                    (string taxSource, string purchaseSource) = GetTaxAndPurchaseSources(lot);
                    lsEventLog.PURCHASESOURCE = purchaseSource;
                    lsEventLog.TAXSOURCE = taxSource;
                    if (lsEventLog.EVENTSTATUS == _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued))
                    {
                        lsEventLog.DEPOSITID = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_LONG_SHARES_DEPOSIT_ID.NEXTVAL FROM DUAL").FirstOrDefault();
                    }
                }
                else if (lsEventLog.EVENTTYPE == _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale))
                {
                    var shareElection = _awardEnumTranslator.TranslateShareElectionMethod(lot.EMS_RS_TAXABLE_EVENT.SHAREELECTION);
                    var taxPaymentMethod = _taxEnumTranslator.TranslateTaxPaymentMethod(lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD);
                    if (shareElection == ShareElectionMethod.SellAll && taxPaymentMethod == TaxPaymentMethod.FromSaleProceeds)
                    {
                        lsEventLog.SALEAMOUNT = lot.EMS_RS_TAXABLE_EVENT.SHARESTAXED.Value + lot.EMS_RS_TAXABLE_EVENT.DESHARESTAXED.Value;
                        lsEventLog.SALEAMOUNTUNITS = _lsEnumTranslator.TranslateSaleAmountUnits(SaleAmountUnits.Shares);
                    }
                    else if (shareElection != ShareElectionMethod.SellAll && taxPaymentMethod == TaxPaymentMethod.SellToCover)
                    {
                        lsEventLog.SALEAMOUNT = GetTaxFundingAmount(lot, lsEventLog.EVENTTYPE);
                        lsEventLog.SALEAMOUNTUNITS = _lsEnumTranslator.TranslateSaleAmountUnits(SaleAmountUnits.Dollars);
                    }
                }

                context.EMS_LONG_SHARES_EVENT_LOG.Add(lsEventLog);

                // Set result to 200 (Successful)
                result = (int)ResultCodes.SUCCESSFUL;
            }
            catch (Exception ex)
            {
                //catch and log exception
                _logger.LogError(ex, "Failed to create event log for long shares");

                // Set result to 500 (Internal Server Error)
                result = (int)ResultCodes.INTERNAL_SERVER_ERROR;
            }

            return result;
        }

        [Trace]
        private decimal GetTotalSharesDepositConfirmed(int lotid)
        {
            decimal totalShares = 0;
            var eventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
            var eventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed);

            try
            {
                var eventLogs = context.EMS_LONG_SHARES_EVENT_LOG
                    .Where(e => e.LOTID == lotid
                             && e.EVENTTYPE == eventType
                             && e.EVENTSTATUS == eventStatus)
                    .ToList();

                totalShares = eventLogs.Sum(l => l.NUMBEROFSHARES);
            }
            catch (Exception ex)
            {
                //catch and log exception
                _logger.LogError(ex, "Failed to get confirmed {eventType} total shares", eventType);
            }

            return totalShares;
        }

        [Transaction]
        public virtual List<EMS_LONG_SHARES_EVENT_LOG> GetRSSaleConfirmationEventLogs(decimal lotId)
        {
            var eventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale);
            var confirmedStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed);
            var completedStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed);
            var rsSoldEventStatuses = new[] { confirmedStatus, completedStatus };

            return context.EMS_LONG_SHARES_EVENT_LOG
                      .Where(e => e.LOTID == lotId
                               && e.EVENTTYPE == eventType
                               && rsSoldEventStatuses.Contains(e.EVENTSTATUS))
                      .ToList();
        }

        [Transaction]
        public (decimal? totalSharesSold, decimal? weightedAverageSalePrice) GetRSSaleConfirmationInfo(int lotid)
        {
            List<EMS_LONG_SHARES_EVENT_LOG> eventLogs = GetRSSaleConfirmationEventLogs(lotid);
            decimal totalSharesSold = eventLogs.Sum(l => l.SHARESSOLD);
            decimal totalSaleAmount = eventLogs.Sum(l => (l.SHARESSOLD * l.SALEPRICE));
            decimal weightedAverageSalePrice = (totalSharesSold > 0) ? totalSaleAmount / totalSharesSold : 0;
            return (totalSharesSold, Math.Round(weightedAverageSalePrice, 2));
        }

        [Transaction]
        public virtual bool IsLongSharesEventFound(int lotid, string eventType, string eventStatus, int depositId = 0)
        {
            return context.EMS_LONG_SHARES_EVENT_LOG.Any(y => y.LOTID == lotid
                && y.EVENTTYPE == eventType
                && y.EVENTSTATUS == eventStatus
                && (depositId == 0 || y.DEPOSITID == depositId));
        }

        [Trace]
        private RSSalesConfirmationResult CreateRSSalesConfResultObject(int lotId, List<int> resultDetail)
        {
            var RSSalesConfResult = new RSSalesConfirmationResult();

            RSSalesConfResult.LotId = lotId;
            RSSalesConfResult.Result = (resultDetail.Count == 0) ? (int)ResultCodes.SUCCESSFUL : (resultDetail.Contains((int)ConfirmationError.UNKNOWN) ? (int)ResultCodes.INTERNAL_SERVER_ERROR : (int)ResultCodes.BAD_REQUEST);
            RSSalesConfResult.ResultDetail = resultDetail;

            return RSSalesConfResult;
        }

        [Trace]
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

        [Trace]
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
                var sellToCover = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.SellToCover);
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

                taxFundingAmount = (string.IsNullOrEmpty(eventType)
                    ? rstaxevent.TaxFundingAmount
                    : ((rstaxevent.TaxPaymentMethod == sellToCover) ? rstaxevent.TaxFundingAmount : 0));
            }

            return taxFundingAmount;
        }

        [Trace]
        private decimal GetExerciseFundingAmount(EMS_LONG_SHARES_LOT lot)
        {
            decimal exerciseFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
            {
                exerciseFundingAmount = lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESEXERCISED * lot.BS__EMS_STOCK_OPTION_EXERCISE.BS__EMS_OPTION_GRANT.GRANTPRICE.Value;
            }

            return exerciseFundingAmount;
        }

        [Transaction]
        public virtual bool LongSharesFeatureEnabledForParticipant(decimal companyId)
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

        [Transaction]
        public bool EquityHolderCreateLotEligible(decimal companyId, decimal equityHolderId, LotSource lotSource)
        {
            if (!this.LongSharesFeatureEnabledForParticipant(companyId))
            {
                return false;
            }

            var eqHolder = this.context.EMS_EQUITYHOLDERS.Find(equityHolderId);
            if (eqHolder == null)
            {
                return false;
            }

            switch (lotSource)
            {
                case LotSource.OptionExercise:
                    return !string.Equals("y", eqHolder.PROHIBITOPTIONLONGSHARES, StringComparison.OrdinalIgnoreCase);

                case LotSource.RSRelease:
                    return !string.Equals("y", eqHolder.PROHIBITRSLONGSHARES, StringComparison.OrdinalIgnoreCase);

                case LotSource.ESPP:
                    return !string.Equals("y", eqHolder.PROHIBITESPPLONGSHARES, StringComparison.OrdinalIgnoreCase);

                default:
                    return false;
            }
        }

        [Transaction]
        public virtual bool LongSharesAndUtxEnabledForParticipant(int companyId)
        {
            return _featureRepository.IsFeatureEnabled(FeatureCode.UniversalTransactionInterface, companyId).Enabled &&
                LongSharesFeatureEnabledForParticipant(companyId);
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        [Transaction]
        public virtual List<LongSharesLot> GetLongSharesRaw(int companyId, int roleId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter, bool checkForBlackouts, DateTime? saleDateOverride = null)
        {
            string blackoutLsTrxType = _blackoutElectionTranslator.TranslateTransactionType(BlackoutTransactionType.LongShares);
            DateTime saleDate = saleDateOverride.GetValueOrDefault(DateTime.Now);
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
                    transactions = x.Transactions,
                    lotSalesInBlackout = checkForBlackouts ?
                        OracleFunctions.F_WRAP_EMS_IS_EQH_IN_BLACKOUTPERIOD(
                            x.Lot.EQUITYHOLDERID ?? 0, x.Lot.SECURITYID ?? 0, "s", saleDate, null, blackoutLsTrxType, null, null).ToLower() == "y" :
                            (bool?)null,
                    availableSaleDate = x.AvailableSaleDate,
                    sharesApproved = x.SharesApproved,
                    approvedEndDate = x.ApprovedEndDate,

                    // calculated in memory
                    availableshares = 0,
                    sharesPending = 0,
                    sharessold = 0,
                    sharesSoldOrTransfered = 0,
                    transferInPartner = 0,
                    transferOutPartner = 0,
                    sharesBlocked = 0,
                    sourceid = null,
                    disqualifyingDispositionBeforeDate = null,
                    isInBatch = x.IsInBatch
                })
                .OrderByDescending(x => x.lotdate)
                .ToList();

            // in-memory calculations
            foreach (var dto in lotDtos)
            {
                if (!string.IsNullOrEmpty(dto.granttype))
                {
                    dto.granttype = _awardEnumTranslator.TranslateAwardType(dto.granttype).ToString();
                }

                dto.sourceid = this.GetLotSourceId(
                    dto.sourceevent, dto.purchasePeriodNumber, dto.offeringPeriodNumber, dto.grantNumber, dto.awardNumber);

                var sum = CategorizeLSTransactionShares(dto.transactions.ToList());

                dto.transferInPartner = sum.TransferedIntoPartner;
                dto.transferOutPartner = sum.TransferedOutPartner;
                dto.sharessold = sum.Sold;
                dto.sharesPending = sum.PendingSale;

                dto.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(dto.sharessold, dto.transferOutPartner);
                var esppTradeRestrictionAvailable = GetEsppTradeRestrictionAvailable(companyId, dto.availableSaleDate);
                dto.availableshares = this.CalculateSharesAvailableForSale(
                    dto.numberofshares,
                    dto.transferInPartner,
                    dto.sharessold,
                    dto.sharesPending,
                    dto.transferOutPartner,
                    dto.sourceevent,
                    esppTradeRestrictionAvailable);
                dto.sharesBlocked = this.CalculateSharesBlocked(dto.numberofshares, dto.sharessold, dto.sharesPending, esppTradeRestrictionAvailable);
            }
            return lotDtos;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        [Trace]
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
                    offeringPeriodId = (int?)x.qry.OfferingPeriodId,
                    grantNumber = x.qry.GrantNumber,
                    grantId = (int?)x.qry.GrantId,
                    awardNumber = x.qry.AwardNumber,
                    awardId = (int?)x.qry.AwardId,
                    exerciseId = (int?)x.qry.Lot.EXERCISEID,
                    brokerId = x.brokerId,
                    transactions = x.qry.Transactions,

                    lotstatus = null,
                    salerestrictiontype = x.qry.Lot.ACQUISITIONSOURCE == "ESPP" ? "ESPP Sale Restriction" : null,
                    salerestrictiondate = x.qry.AvailableSaleDate,

                    availableSaleDate = x.qry.AvailableSaleDate,

                    // calculated in memory
                    availableshares = 0,
                    sharessold = 0,
                    sharesPending = 0,
                    sharesSoldOrTransfered = 0,
                    transferInPartner = 0,
                    transferOutPartner = 0,
                    sourceid = null
                })
                .FirstOrDefault();

            if (lotDetails == null) { return null; }

            // in-memory calculations
            lotDetails.sourceid = this.GetLotSourceId(lotDetails.sourceevent,
                lotDetails.purchasePeriodNumber,
                lotDetails.offeringPeriodNumber,
                lotDetails.grantNumber,
                lotDetails.awardNumber);

            //if (lotDetails.brokerId.HasValue && lotDetails.equityHolderId.HasValue)
            //{
            //    lotDetails.tdaaccount = Convert.ToBase64String(Encoding.UTF8.GetBytes(this.GetAccountNumberAndAdvisorId(
            //        (int)lotDetails.brokerId.Value, lotDetails.equityHolderId.Value)
            //        .AccountNumber));
            //}

            var sum = CategorizeLSTransactionShares(lotDetails.transactions.ToList());
            lotDetails.sharessold = sum.Sold;
            lotDetails.sharesPending = sum.PendingSale;
            lotDetails.transferOutPartner = sum.TransferedOutPartner;
            lotDetails.transferInPartner = sum.TransferedIntoPartner;

            lotDetails.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(lotDetails.sharessold, lotDetails.transferOutPartner);
            var esppTradeRestrictionAvailable = GetEsppTradeRestrictionAvailable(companyId, lotDetails.availableSaleDate);
            lotDetails.availableshares = this.CalculateSharesAvailableForSale(lotDetails.numberofshares,
                lotDetails.transferInPartner,
                lotDetails.sharessold,
                lotDetails.sharesPending,
                lotDetails.transferOutPartner,
                lotDetails.sourceevent,
                esppTradeRestrictionAvailable);

            var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            if (lotDetails.status != activeLotStatus)
            {
                lotDetails.sharesPending = lotDetails.availableshares;
                lotDetails.availableshares = 0;
            }

            lotDetails.sharesBlocked = this.CalculateSharesBlocked(lotDetails.numberofshares, lotDetails.sharessold, lotDetails.sharesPending, esppTradeRestrictionAvailable);

            return lotDetails;
        }

        /// <summary>
        /// Calculate disqualifying disposition dates for requested lots.
        /// To qualify, lot must be disposed after one year of the purchase date (lot date) and two years after the offering/grant date.
        /// Not all lots will have an offering/grant date. Offering/grant date is applicable for the following lots:
        /// 1. Created from ISO exercise. Use option grant date.
        /// -- or --
        /// 2. Created from ESPP under qualified 423 plan. Offering date is based on plan's grant date definition:
        ///     a. Beginning of Offering Period -> ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE
        ///     b. Beginning of Purchase Period -> ESPP_PURCHASE_PERIOD.PERIODBEGINDATE
        ///     c. Enrollment Date -> ESPP_EMPLOYEE_ENROLLMENT.GRANTDATE
        /// In all other scenarios, Disqualifying Disposition before date will be a year after the lot's purchase date
        /// </summary>
        /// <param name="lotIds"></param>
        /// <returns></returns>
        [Transaction]
        public virtual IDictionary<decimal, DateTime> GetLotsDisqualifyingBeforeDatesLookup(params decimal[] lotIds)
        {
            var esppQry = this.context.ESPP_EMPLOYEE_TRANSACTIONS.AsNoTracking()
                .Select(e => new
                {
                    e.EMPLOYEETRANSACTIONID,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.GRANTDATEDEF,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.QUALIFIED423PLAN,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE,
                    e.ESPP_PURCHASE_PERIOD.PERIODBEGINDATE,
                    EsppEmployeeEnrollmentDate = e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_EMPLOYEE_ENROLLMENT
                            .Where(ee => ee.ENROLLMENTSTATUS == "Y" && ee.EQUITYHOLDERID == e.EQUITYHOLDERID)
                            .Select(ee => ee.GRANTDATE)
                            .FirstOrDefault()
                });

            var grantQry = this.context.BS__EMS_STOCK_OPTION_EXERCISES.AsNoTracking()
                .Select(e => new
                {
                    e.EXERCISEID,
                    e.BS__EMS_OPTION_GRANT.GRANTDATE,
                    e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE
                });


            var rawDDLotData = this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .Where(l => lotIds.Contains(l.LOTID))
                .LeftJoin(
                    esppQry,
                    l => l.EMPLOYEETRANSACTIONID,
                    espp => espp.EMPLOYEETRANSACTIONID,
                    (lot, espp) => new
                    {
                        lot,
                        espp
                    }
                )
                .LeftJoin(
                    grantQry,
                    x => x.lot.EXERCISEID,
                    g => g.EXERCISEID,
                    (x, grant) => new
                    {
                        x.lot.LOTID,
                        x.lot.ACQUISITIONSOURCE,
                        x.lot.LOTDATE,
                        x.espp,
                        grant
                    }
                )
                .ToArray();

            var lkp = new Dictionary<decimal, DateTime>(rawDDLotData.Length);
            foreach (var dd in rawDDLotData)
            {
                if (!dd.LOTDATE.HasValue)
                {
                    continue;
                }

                LotSource lotSource = _lsEnumTranslator.TranslateLotSource(dd.ACQUISITIONSOURCE);
                DateTime? qdFromGrantDate = null;
                if (lotSource == LotSource.OptionExercise && dd.grant != null && dd.grant.GRANTDATE.HasValue)
                {
                    AwardType grantType = AwardType.ALL;
                    try
                    {
                        // invalid value will throw
                        grantType = _awardEnumTranslator.TranslateAwardType(dd.grant.OPTIONTYPECODE);
                    }
                    catch (Exception _)
                    {
                        // noop
                    }
                    if (grantType != AwardType.ISO)
                    {
                        // non-ISOs shouldn't have dd date
                        continue;
                    }

                    qdFromGrantDate = dd.grant.GRANTDATE.Value.AddYears(QDLotSaleFromOfferingPeriodYears).Date;
                }
                else if (lotSource == LotSource.ESPP && dd.espp != null && dd.espp.GRANTDATEDEF.HasValue)
                {
                    bool isQualified423Plan = !string.IsNullOrEmpty(dd.espp.QUALIFIED423PLAN) &&
                        !dd.espp.QUALIFIED423PLAN.StartsWith("n", StringComparison.OrdinalIgnoreCase);
                    if (!isQualified423Plan)
                    {
                        // non-423 espp plans shouldn't have dd date
                        continue;
                    }
                    DateTime? esppGrantDate = null;
                    ESPPPlanGrantDateDefinition grantDef;
                    int grantDefIntVal = dd.espp.GRANTDATEDEF.GetValueOrDefault().ToInt();
                    try
                    {
                        // invalid value will throw
                        grantDef = _esppEnumTranslator.TranslatePlanGrantDateDefinition(grantDefIntVal.ToString());
                    }
                    catch (Exception _)
                    {
                        grantDef = (ESPPPlanGrantDateDefinition)grantDefIntVal;
                    }

                    switch (grantDef)
                    {
                        case ESPPPlanGrantDateDefinition.EnrollmentDate:
                            esppGrantDate = dd.espp.EsppEmployeeEnrollmentDate;
                            break;
                        case ESPPPlanGrantDateDefinition.BeginningofOfferingPeriod:
                            esppGrantDate = dd.espp.OFFERINGBEGINDATE;
                            break;
                        case ESPPPlanGrantDateDefinition.BeginningofPurchasePeriod:
                            esppGrantDate = dd.espp.PERIODBEGINDATE;
                            break;
                    }
                    qdFromGrantDate = esppGrantDate.HasValue ?
                        esppGrantDate.Value.AddYears(QDLotSaleFromOfferingPeriodYears).Date : (DateTime?)null;
                }
                else
                {
                    // DD date should be calculated for ISOs and qualifying ESPPs only
                    continue;
                }

                DateTime qdFromPurchase = dd.LOTDATE.GetValueOrDefault().AddYears(QDLotSaleFromPurchaseYears).Date;
                lkp[dd.LOTID] = new DateTime(Math.Max(qdFromPurchase.Ticks, qdFromGrantDate.GetValueOrDefault().Ticks));
            }
            return lkp;
        }

        /// <param name="statusEqualsFilter">Collection of one or more <see cref="LotStatus"/> values
        /// representing an "if status equals" where clause to apply to the query. Pass <c>null</c> to
        /// disable filtering by lot status.</param>
        [Trace]
        private IQueryable<LotWithMeta> GetLotDataWithMetaQry(int companyId, int? equityHolderId,
            IEnumerable<LotStatus> statusEqualsFilter)
        {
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
                    e.ESPP_PURCHASE_PERIOD.AVAILABLESALEDATE,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                    e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODID,
                    ESPP_SALE_RESTRICTION_TERMINATION_ENABLED = e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_RESTRICTION_TERM_ENABLED
                });

            var preclearanceRequestApprevedStatusStr = _preclearanceEnumTranslator.TranslatePreclearanceRequestStatus(BusinessLogic.Preclearance.Enums.PreclearanceRequestStatus.Approved);
            var preclearanceRequestQry = context.PRECLEARANCE_REQUESTS.AsNoTracking()
                .Where(r => DbFunctions.TruncateTime(r.APPROVEDENDDATE) >= DbFunctions.TruncateTime(DateTime.Now)
                            && r.STATUS == preclearanceRequestApprevedStatusStr
                            && r.EQUITYHOLDERID == equityHolderId)
                .Select(r => new
                {
                    r.LOTID,
                    r.APPROVEDENDDATE,
                    r.SHARESAPPROVED
                });

            var statusValues = (statusEqualsFilter ?? Enumerable.Empty<LotStatus>())
                .Distinct()
                .Select(s => _lsEnumTranslator.TranslateLotStatus(s).ToUpper())
                .ToList();

            var batchLotQry = context.EMS_LONG_SHARES_RS_SALE_INT_BATCHES.AsNoTracking()
                .Where(b => b.COMPANYID == companyId);

            var transactionProjector = GetTrxProjector();
            var lotWithMeta = this.context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .AsExpandable()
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
                        lot.EMS_EQUITYHOLDER.EQUITYHOLDERID,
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
                        availableSaleDate = espp == null ? null : (espp.AVAILABLESALEDATE.HasValue
                            && espp.ESPP_SALE_RESTRICTION_TERMINATION_ENABLED == "Y")
                            ? (OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, DateTime.Now) ?? espp.AVAILABLESALEDATE)
                            : espp.AVAILABLESALEDATE,
                        offeringPeriodId = espp == null ? (decimal?)null : espp.OFFERINGPERIODID
                    }
                )
                .LeftJoin(
                    preclearanceRequestQry,
                    x => x.lot.LOTID,
                    r => r.LOTID,
                    (x, r) => new
                    {
                        x.lot,
                        x.EQUITYHOLDERCODE,
                        x.SECURITYNAME,
                        x.exercise,
                        x.grant,
                        x.op,
                        x.pp,
                        x.availableSaleDate,
                        x.offeringPeriodId,
                        sharesApproved = r.SHARESAPPROVED,
                        approvedEndDate = r.APPROVEDENDDATE
                    }
                )
                .LeftJoin(
                    batchLotQry,
                    x => x.lot.LOTID,
                    b => b.LOTID,
                    (x, b) => new
                    {
                        x.lot,
                        x.EQUITYHOLDERCODE,
                        x.SECURITYNAME,
                        x.exercise,
                        x.grant,
                        x.op,
                        x.pp,
                        x.availableSaleDate,
                        x.offeringPeriodId,
                        x.sharesApproved,
                        x.approvedEndDate,
                        IsInBatch = b == null ? false : true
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
                            : r != null && r.EMS_RS_AWARD != null
                                ? r.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE
                                : "",
                        GrantPayMethod = x.exercise != null ? x.exercise.GRANTPRICEPAYMENTMETHOD : "",
                        TaxPayMethod = x.exercise != null
                            ? x.exercise.TAXPAYMENTMETHOD
                            : r != null
                                ? r.TAXPAYMENTMETHOD
                                : "",
                        OfferingPeriodNum = x.op,
                        PurchasePeriodNum = x.pp,
                        AvailableSaleDate = x.availableSaleDate, // equityholderTerminationDate
                        OfferingPeriodId = x.offeringPeriodId,
                        GrantNumber = x.grant != null ? x.grant.GRANTNUMBER : "",
                        GrantId = x.grant != null ? x.grant.GRANTID : (decimal?)null,
                        AwardNumber = r != null && r.EMS_RS_AWARD != null ? r.EMS_RS_AWARD.AWARDNUMBER : "",
                        AwardId = r != null && r.EMS_RS_AWARD != null ? r.EMS_RS_AWARD.RSAWARDID : (decimal?)null,
                        ShareElectionMethod = x.grant == null ? null : x.exercise.SHAREELECTION ?? null,
                        SharesApproved = x.sharesApproved,
                        ApprovedEndDate = x.approvedEndDate,
                        IsInBatch = x.IsInBatch,
                        Transactions = x.lot.EMS_LONG_SHARES_TRANSACTION
                            .Select(t => transactionProjector.Invoke(t))
                    }
                )
                .Where(GetLotDataWithMetaQueryFilterPredicate(companyId, equityHolderId, statusValues));

            return lotWithMeta;
        }

        /// <summary>
        /// Creates an expression for use in filtering a long shares lots query using the specified company and
        /// equity holder IDs and whose status matches one of the specified collection of lot statuses.
        /// </summary>
        /// <param name="companyId">An <see cref="int"/> value represenging the ID of the company.</param>
        /// <param name="equityHolderId">An <see cref="Nullable{T}"/> value representing the ID of the equity holder.</param>
        /// <param name="includeLotsWithStatus">A list of zero or more <see cref="string"/> values that act as
        /// an "only include lots with these statuses" filter. This can be <c>null</c> or an empty collection
        /// if filtering by lot status is not desired/required.</param>
        /// <returns>An <see cref="Expression{Func}"/> representing a filter that can be applied to a query or
        /// collection where <see cref="LotWithMeta"/> is the source object type.</returns>
        [Transaction]
        public Expression<Func<LotWithMeta, bool>> GetLotDataWithMetaQueryFilterPredicate(int companyId,
            int? equityHolderId, IList<string> includeLotsWithStatus)
        {
            var sellAllMethodValue = _awardEnumTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);
            var proceedsPaymentMethod = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.FromSaleProceeds);

            return PredicateBuilder.True<LotWithMeta>()
                    .And(meta => meta.Lot.COMPANYID == companyId)
                    .And(meta => equityHolderId == null || meta.Lot.EQUITYHOLDERID == equityHolderId)
                    .And(meta => meta.ShareElectionMethod == null || !meta.ShareElectionMethod.Equals(sellAllMethodValue))
                    .And(meta => meta.GrantPayMethod == null || !meta.GrantPayMethod.Equals(proceedsPaymentMethod))
                    .And(meta => meta.GrantId == null || meta.TaxPayMethod == null || !meta.TaxPayMethod.Equals(proceedsPaymentMethod))
                    .And(meta => !includeLotsWithStatus.Any() || includeLotsWithStatus.Contains(meta.Lot.STATUS.ToUpper()));
        }

        [Trace]
        private Expression<Func<EMS_LONG_SHARES_TRANSACTION, LotTransaction>> GetTrxProjector()
        {
            Expression<Func<EMS_LONG_SHARES_TRANSACTION, LotTransaction>> exp = trx => new LotTransaction
            {
                transactionId = trx.TRANSACTIONID,
                orderId = trx.ORDERID,
                fixOrderId = trx.EMS_ORDER != null ? trx.EMS_ORDER.FIXORDERID : null,
                type = trx.TRANSACTIONTYPE,
                status = trx.STATUS,
                dateCreated = trx.DATETIMECREATED,
                sharesRequested = trx.SHARESREQUESTED,
                sharesFilled = trx.SHARESFILLED,
                dateFulfilled = trx.FULFILLDATETIME,
                salePrice = trx.SALEPRICE,
                orderType = trx.EMS_ORDER != null ? trx.EMS_ORDER.TRANSACTIONTYPECODE : null
            };
            return exp;
        }

        [Trace]
        private IEnumerable<LotTransactionDetails> GetLotSalesDetailsRaw(int lotId, int equityHolderId)
        {
            string saleTrx = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            string lsSaleOrderType = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);
            var processedSales = new[]
            {
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold)
            };

            return context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .Where(lot => lot.EQUITYHOLDERID == equityHolderId && lot.LOTID == lotId)
                .SelectMany(lot => lot.EMS_LONG_SHARES_TRANSACTION)
                .Where(trx =>
                    trx.TRANSACTIONTYPE == saleTrx &&
                    trx.STATUS != null &&
                    processedSales.Contains(trx.STATUS) &&
                    trx.SHARESFILLED != null &&
                    trx.SHARESFILLED > 0 &&
                    (trx.EMS_ORDER == null || trx.EMS_ORDER.TRANSACTIONTYPECODE == lsSaleOrderType))
                .Select(trx => new LotTransactionDetails
                {
                    SaleId = (int)trx.TRANSACTIONID,
                    TransactionType = "Sale",
                    SalePrice = trx.SALEPRICE,
                    Shares = trx.SHARESFILLED,
                    DateExecuted = trx.FULFILLDATETIME,
                    SaleStatus = trx.STATUS,
                    TransactionDate = trx.DATETIMECREATED
                })
                .ToList();
        }

        [Trace]
        private DepositConfResult ProcessDepositConfirmation(int userId, Deposit d)
        {
            List<(decimal companyId, decimal equityHolderId)> participantsInfo = new List<(decimal companyId, decimal equityHolderId)>();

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

                // Validate if the SharesDepositRequest is already confirmed.
                if (IsLongSharesEventFound(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed), d.DepositID))
                {
                    // Update Result code
                    depositConfirmedResult.Result = (int)ResultCodes.BAD_REQUEST;

                    // Add error code to resultDetails
                    depositConfirmedResult.ResultDetail.Add((int)ConfirmationError.DEPOSIT_REQUEST_CONFIRMED);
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
                        decimal totalSharesConfirmed = GetTotalSharesDepositConfirmed(d.LotId);
                        var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
                        var lotSource = _lsEnumTranslator.TranslateLotSource(lsLot.ACQUISITIONSOURCE);
                        if (depositConfirmedResult.Result == (int)ResultCodes.SUCCESSFUL
                        && totalSharesConfirmed >= lsLot.NUMBEROFSHARES
                        && lsLot.STATUS != activeLotStatus)
                        {
                            // Check if Acquisition source is RSRelease and Tax Payment Method = STC
                            var sellToCover = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.SellToCover);
                            if (lsLot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease)
                            && lsLot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == sellToCover)
                            {
                                // Make sure RSSaleRequest is complete before setting Lot Status to 'Active'
                                if (IsLongSharesEventFound(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed)))
                                {
                                    lsLot.STATUS = activeLotStatus;
                                }
                            }
                            else
                            {
                                // Update lot status to Active for other acquisition source
                                lsLot.STATUS = activeLotStatus;
                            }


                            if (lsLot.STATUS == activeLotStatus && lotSource == LotSource.OptionExercise)
                            {
                                // Check and update if the exercise status needs to be set to 'Settled'
                                CheckUpdateExerciseStatus(lsLot.COMPANYID.ToInt(), lsLot.EXERCISEID.ToInt(), ExerciseStatus.Settled);
                            }

                            // Add to participantInfo list for queue notification later
                            participantsInfo.Add((lsLot.COMPANYID.Value, lsLot.EQUITYHOLDERID.Value));
                        }
                    }
                    context.SaveChanges();

                    if (participantsInfo.Any())
                    {
                        // Queue the list of lotIds for Shares Deposited Notifications
                        _notificationRepository.QueueNotifications(participantsInfo, _partnerIntegrationRepository.GetPartnerByUserId(userId), NotificationTypeCode.SharesDeposited, false);
                    }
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
                _logger.LogError(ex, "Failed to update long shares for {LOTID}", d.LotId);

                // Update Result code
                depositConfirmedResult.Result = (int)ResultCodes.BAD_REQUEST;

                // Add error code to resultDetails
                depositConfirmedResult.ResultDetail.Add((int)ConfirmationError.UNKNOWN);
            }

            return depositConfirmedResult;
        }

        [Trace]
        private void CheckUpdateExerciseStatus(int companyId, int exerciseId, ExerciseStatus status)
        {
            // Get the OptionExercise record
            var exercise = _transactionRepository.GetExercise(companyId, exerciseId);

            // Set exercise status
            exercise.ExerciseStatus = status;

            // Check payment method
            AwardPaymentMethod[] qualifiedGrantPaymentMethods = new AwardPaymentMethod[]
            {
                AwardPaymentMethod.CashCheck, AwardPaymentMethod.FromAccount, AwardPaymentMethod.WithholdToCover
            };

            TaxPaymentMethod[] qualifiedTaxPaymentMethods = new TaxPaymentMethod[]
            {
                TaxPaymentMethod.CashCheck, TaxPaymentMethod.FromAccount, TaxPaymentMethod.WithholdToCover
            };

            if (qualifiedGrantPaymentMethods.Contains(exercise.PaymentMethod)
            && qualifiedTaxPaymentMethods.Contains(exercise.TaxPayment))
            {
                // Update exercise status to 'Settled'
                _transactionRepository.UpdateExercise(companyId, 0, 0, exercise, false, true);
            }
        }

        [Transaction]
        public virtual PARTINT_PARTNER GetPartner(decimal issuerCompanyId)
        {
            var issuer = context.PARTINT_ISSUERS.Where(i => i.COMPANYID == issuerCompanyId).FirstOrDefault();
            if (issuer != null)
            {
                return context.PARTINT_PARTNERS.Where(p => p.PARTNERID == issuer.PARTNERID).FirstOrDefault();
            }
            return null;
        }

        [Trace]
        private async Task<bool> SendAddLotRequestAsync(IPartnerAPIClient partnerApiClient, AddLotRequests addLotRequests)
        {
            return await partnerApiClient.SendAddLotsRequestAsync(addLotRequests);
        }

        [Trace]
        private bool SendUpdateLotRequests(IPartnerAPIClient partnerApiClient, List<UpdateLotDetails> updateLots)
        {
            var updateLotRequests = new UpdateLotsRequests
            {
                lots = updateLots.Select(ul => ul.GetDto()).ToList()
            };

            try
            {
                // Send Update Lot Requests
                return partnerApiClient.SendUpdateLotsRequestAsync(updateLotRequests).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send upd lots for {ids}", updateLots.Select(l => l.LotId));
            }
            return false;
        }

        [Transaction]
        public virtual ExerciseDataForLotCreation[] GetExerciseDataForLotCreation(int companyId, int equityHolderId, decimal[] exerciseIds)
        {
            var exerciseInfos = context.BS__EMS_STOCK_OPTION_EXERCISES.AsNoTracking()
                .Include(soe => soe.BS__EMS_OPTION_GRANT)
                .Include(soe => soe.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN)
                .Include(soe => soe.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER)
                .LeftJoin(context.EMS_LONG_SHARES_LOTS,
                      ex => ex.EXERCISEID,
                      lot => lot.EXERCISEID,
                      (ex, lot) => new ExerciseDataForLotCreation
                      {
                          Lot = lot,
                          ExerciseId = ex.EXERCISEID,
                          ExerciseDate = ex.EXERCISEDATE,
                          SharesExercised = ex.SHARESEXERCISED,
                          MarketPrice = ex.MARKETPRICE,
                          TradePrice = ex.TRADEPRICE,
                          LastModUserId = ex.LASTMODUSERID,
                          Status = ex.STATUS,
                          SharesSwapTotal = ex.SHARESSWAPTOTAL,
                          SharesWhTotal = ex.SHARESWHTOTAL,
                          ShareElection = ex.SHAREELECTION,
                          CompanyId = ex.BS__EMS_OPTION_GRANT.COMPANYID,
                          EquityHolderId = ex.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                          ProhibitLotCreation = ex.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.PROHIBITOPTIONLONGSHARES,
                          OptionTypeCode = ex.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                          SecurityId = ex.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.SECURITYID,
                          GrantPaymentMethod = ex.GRANTPRICEPAYMENTMETHOD,
                          TaxPaymentMethod = ex.TAXPAYMENTMETHOD,
                          GrantPrice = ex.BS__EMS_OPTION_GRANT.GRANTPRICE
                      })
                .Where(ex => exerciseIds.Contains(ex.ExerciseId))
                .ToArray();

            bool allExercisesBelongToEq = exerciseInfos.
                All(ex =>
                    ex.CompanyId == companyId &&
                    ex.EquityHolderId == equityHolderId);
            if (!allExercisesBelongToEq)
            {
                return new ExerciseDataForLotCreation[0];
            }

            return exerciseInfos;
        }

        [Transaction]
        public virtual SaveResult CreateLotForOptionExercise(ExerciseDataForLotCreation[] exercises)
        {
            var result = new SaveResult();
            bool shouldSave = false;
            foreach (var exerciseData in exercises)
            {
                try
                {
                    if (exerciseData == null)
                    {
                        result.Errors.Add("Failed to create lot.  Requested exercise data not found.");
                        continue;
                    }

                    // Check if lot creation is prohibited for the participant
                    if ("Y".Equals(exerciseData.ProhibitLotCreation, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Errors.Add($"Lot creation is not allowed for the participant. ExerciseId: {exerciseData.ExerciseId}");
                        continue;
                    }

                    if (exerciseData.OptionTypeCode == "CSAR")
                    {
                        continue;
                    }

                    var tpm = _taxEnumTranslator.TranslateTaxPaymentMethod(exerciseData.TaxPaymentMethod);
                    var gpm = _awardEnumTranslator.TranslateAwardPaymentMethod(exerciseData.GrantPaymentMethod);
                    var status = _exerciseEnumTranslator.TranslateExerciseStatus(exerciseData.Status);
                    switch (status)
                    {
                        case ExerciseStatus.Transacted:
                            if (tpm == TaxPaymentMethod.CashCheck || tpm == TaxPaymentMethod.WithholdToCover ||
                                gpm == AwardPaymentMethod.CashCheck || gpm == AwardPaymentMethod.WithholdToCover)
                            {
                                continue;
                            }
                            break;

                        case ExerciseStatus.Settled:
                            break;

                        default:
                            continue;
                    };

                    // Compute for net shares
                    var netshares = exerciseData.SharesExercised - exerciseData.SharesSwapTotal - exerciseData.SharesWhTotal;

                    // Check if lot is already created.
                    int lotId = 0;
                    if (exerciseData.Lot != null && exerciseData.Lot.LOTID > 0)
                    {
                        // Update Existing Lot
                        lotId = exerciseData.Lot.LOTID.ToInt();
                        exerciseData.Lot.NUMBEROFSHARES = netshares;
                        exerciseData.Lot.COSTBASIS = exerciseData.GrantPrice;
                        exerciseData.Lot.LASTMODUSERID = exerciseData.LastModUserId;
                        exerciseData.Lot.LASTMODDATETIME = DateTime.Now;
                    }
                    else
                    {
                        // Create a new lot
                        lotId = AddLot(new EMS_LONG_SHARES_LOT
                        {
                            LOTDATE = exerciseData.ExerciseDate,
                            COMPANYID = exerciseData.CompanyId,
                            EQUITYHOLDERID = exerciseData.EquityHolderId,
                            SECURITYID = exerciseData.SecurityId,
                            EXERCISEID = exerciseData.ExerciseId,
                            NUMBEROFSHARES = netshares,
                            COSTBASIS = exerciseData.GrantPrice,
                            ACQUISITIONSOURCE = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise),
                            STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created),
                            LASTMODUSERID = exerciseData.LastModUserId
                        }).ToInt();
                    }
                    result.CreatedIds.Add(lotId);
                    shouldSave = true;
                }

                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to create lot for option exercise for exerciseId {exerciseId}", exerciseData.ExerciseId);
                    result.Errors.Add($"Failed to create lot for option exercise for exerciseId {exerciseData.ExerciseId}");
                }
            }
            if (shouldSave)
            {
                result.RecordsChanged += context.SaveChanges();
            }
            return result;
        }

        [Transaction]
        public virtual SaveResult CreateLotForOptionExercise(int companyId, int equityHolderId, int sourceId)
        {
            var exerciseData = GetExerciseDataForLotCreation(companyId, equityHolderId, new decimal[1] { sourceId });
            return CreateLotForOptionExercise(exerciseData);
        }

        public virtual decimal CreateLongShareTransaction(EMS_LONG_SHARES_TRANSACTION trx, LSTransactionType trxType)
        {
            if (trx == null) { return 0; }

            decimal trxId = context.Database
                .SqlQuery<decimal>("SELECT SEQ_EMS_LS_TRANSACTION.NEXTVAL FROM DUAL")
                .FirstOrDefault();
            trx.TRANSACTIONID = trxId;
            trx.TRANSACTIONTYPE = _lsEnumTranslator.TranslateLSTransactionType(trxType);

            this.context.EMS_LONG_SHARES_TRANSACTIONS.Add(trx);
            return trxId;
        }

        [Transaction]
        public virtual decimal AddLot(EMS_LONG_SHARES_LOT lot)
        {
            var lotId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_lotid.nextval from dual").FirstOrDefault();
            lot.LOTID = lotId;
            lot.LASTMODDATETIME = DateTime.Now;
            context.EMS_LONG_SHARES_LOTS.Add(lot);
            return lotId;
        }

        [Trace]
        private (string taxSource, string purchaseSource) GetTaxAndPurchaseSources(EMS_LONG_SHARES_LOT lot)
        {
            string taxSource = _lsEnumTranslator.TranslateTaxSource(string.Empty);
            string purchaseSource = _lsEnumTranslator.TranslateTaxSource(string.Empty);
            string grantTypeIso = _awardEnumTranslator.TranslateAwardType(AwardType.ISO, "BS__EMS_OPTION_GRANT");
            string sellAll = _awardEnumTranslator.TranslateElectionMethod(ElectionMethod.SellAll).ToLower();
            if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
            {
                var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES
                    .Where(e => e.EXERCISEID == lot.EXERCISEID)
                    .Select(e => new
                    {
                        e.TAXPAYMENTMETHOD,
                        e.GRANTPRICEPAYMENTMETHOD,
                        IsSdsAndTaxedIso =
                            e.SHAREELECTION.ToLower() == sellAll &&
                            e.BS__EMS_OPTION_GRANT.ISOEXERCISETAXEDASNQSOFLAG.ToLower() == "y" &&
                            e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE == grantTypeIso
                    })
                    .FirstOrDefault();

                if (exercise != null)
                {
                    purchaseSource = _lsEnumTranslator.TranslateTaxSource(exercise.GRANTPRICEPAYMENTMETHOD);
                    taxSource = _lsEnumTranslator.TranslateTaxSource(exercise.TAXPAYMENTMETHOD);
                    if (taxSource == "None" && exercise.IsSdsAndTaxedIso)
                    {
                        taxSource = purchaseSource;
                    }
                }
            }
            else if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease))
            {
                var rstaxeventTaxPaymentMethod = context.EMS_RS_TAXABLE_EVENTS
                    .Where(e => e.RSTAXABLEEVENTID == lot.RSTAXABLEEVENTID)
                    .Select(e => e.TAXPAYMENTMETHOD)
                    .FirstOrDefault();
                taxSource = purchaseSource = _lsEnumTranslator.TranslateTaxSource(rstaxeventTaxPaymentMethod);
            }

            return (taxSource, purchaseSource);
        }

        [Trace]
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
                    coverData.TaxFundingAmount = Math.Round(GetTaxFundingAmount(depositEvent.lot), 2);
                    coverData.ExerciseFundingAmount = Math.Round(GetExerciseFundingAmount(depositEvent.lot), 2);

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
                _logger.LogError(ex, "Failed to get cover data for depositid {depositId}", depositId);

                // Update Result code
                coverData.Result = (int)ResultCodes.BAD_REQUEST;

                // Add error code to resultDetails
                coverData.ResultDetail.Add((int)ConfirmationError.UNKNOWN);
            }
            return coverData;
        }

        [Trace]
        private ILotSaleReviewResult GetLotSaleReviewData(
            LotSaleRequestDto dto,
            int companyId,
            int equityHolderId,
            string accountNumber,
            int brokerId,
            bool isHistoricalRecord,
            DateTime? saleDateOverride = null)
        {
            // validate request dto
            if (dto == null || dto.lotShareSales == null || !dto.lotShareSales.Any())
            {
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }

            if (!this.LongSharesFeatureEnabledForParticipant(companyId))
            {
                _logger.LogWarning("{MethodName} LS feature disabled for eqid {EquityHolderId}", nameof(GetLotSaleReviewData), equityHolderId);
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }
            var eqHolderLots = this.GetLongSharesRaw(companyId, 2, equityHolderId, new[] { LotStatus.Active }, true, saleDateOverride)
                .ToList();
            this.RecalculateAvailableShares(eqHolderLots);
            var lotSales = dto.lotShareSales
                .GroupJoin(
                    eqHolderLots,
                    req => req.lotId,
                    ls => ls.lotid,
                    (req, ls) => new
                    {
                        LotId = req.lotId,
                        SharesToSell = req.numOfShares,
                        // requested lot belongs to equity holder, lot is not in blackout, AND requested shares within available limit
                        IsValidLotRequest = ls != null &&
                            ls.Select(l => !l.lotSalesInBlackout.GetValueOrDefault()).FirstOrDefault() &&
                            ls.Select(l => l.availableshares).FirstOrDefault() >= req.numOfShares,
                        RequestedShares = req.numOfShares,
                        Lot = ls.FirstOrDefault()
                    })
                .ToList();

            if (lotSales.Any(ls => ls.Lot.lotSalesInBlackout.GetValueOrDefault()))
            {
                return new LotSaleReviewResult(LOT_SALE_IN_BLACKOUT);
            }

            if (lotSales.Any(ls => !ls.IsValidLotRequest))
            {
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }

            if (lotSales.GroupBy(l => l.Lot.securityid).Count() > 1)
            {
                return new LotSaleReviewResult(LOT_SALE_INVALID_DTO_ERR);
            }

            OrderActionType orderActionType = _lsEnumTranslator.TranslateSaleOrderTypeToOrderAction(dto.orderType);
            decimal totalSharesToSell = lotSales.Sum(ls => ls.RequestedShares);

            (double lastPrice, string ticker) = GetCurrentMarketPriceTdaQuote(companyId, equityHolderId, brokerId);

            if (!isHistoricalRecord)
            {
                string orderRequestValidation = _orderRepository.ValidateNewOrderRequest(
                    dto.limitPrice, orderActionType, companyId, brokerId, totalSharesToSell, lastPrice);
                if (!string.IsNullOrEmpty(orderRequestValidation))
                {
                    return new LotSaleReviewResult(orderRequestValidation);
                }

                var orders = _transactionRepository.GetOrdersForStcOrSdsByExerciseDate(companyId, equityHolderId, DateTime.Now.Date);
                var stcOrSdsRequestedShares = orders.Sum(o => o.RequestedShares);

                var hasBalance = CheckAccountSharesBalance(
                    companyId,
                    accountNumber,
                    ticker,
                    totalSharesToSell,
                    stcOrSdsRequestedShares);
                if (!hasBalance)
                {
                    return new LotSaleReviewResult(LOT_SALE_SHARES_BALANCE_ERR);
                }
            }

            // get market price for a ticker
            decimal? fees = this.GetLotSaleFees(totalSharesToSell, lastPrice, companyId);
            var lotDDDateLkp = GetLotsDisqualifyingBeforeDatesLookup(lotSales.Select(l => (decimal)l.LotId).Distinct().ToArray());
            return new LotSaleReviewResult
            {
                CompanyTicker = ticker,
                CurrentMarketPrice = lastPrice,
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
                        transferOutPartner = l.Lot.transferOutPartner,
                        sharesPending = l.Lot.sharesPending,
                        disqualifyingDispositionBeforeDate = lotDDDateLkp.TryGetValue(l.LotId, out DateTime ddDate) ?
                            ddDate : (DateTime?)null
                    }).ToList()
            };
        }

        [Transaction]
        public void GenerateLotsFromFilledOptionExerciseOrders(DateTime? starting = null, DateTime? ending = null)
        {
            //Get all partner company IDs
            var CompanyIdToPartnerId = _partnerIntegrationRepository.GetAllPartners().ToDictionary(k => (decimal)k.CompanyId, v => v.Id);
            if (CompanyIdToPartnerId == null || !CompanyIdToPartnerId.Any()) return;

            var start = starting ?? DateTime.Today;
            var end = ending ?? DateTime.Now;
            var settled = _exerciseEnumTranslator.TranslateExerciseStatus(ExerciseStatus.Settled);
            var transacted = _exerciseEnumTranslator.TranslateExerciseStatus(ExerciseStatus.Transacted);

            var orderFilled = _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Filled, useOracleCode: true);

            //TODO: Only include if equity holder has an account number (ems_participant_advisor)
            var exerciseDataWithoutLots = context.BS__EMS_STOCK_OPTION_EXERCISES
                .Include(e => e.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER)
                .Join(context.EMS_ORDERS.Include(f => f.EMS_FIX_ORDER),
                    j => j.EXERCISEID,
                    o => o.EXERCISEID,
                    (j, o) => new { exericise = j, order = o })
                .LeftJoin(context.EMS_LONG_SHARES_LOTS,
                    j => j.exericise.EXERCISEID,
                    l => l.EXERCISEID,
                    (j, l) => new { j.exericise, j.order, lot = l })
                .LeftJoin(context.EMS_ORDERS.Where(x => x.EXERCISEID.HasValue),
                    j => j.exericise.PARTIALFILLFIRSTEXERCISEID,
                    o => o.EXERCISEID,
                    (j, o) => new { j.exericise, j.order, j.lot, parentOrder = o })
                .Where(j => j.order.BROKERID.HasValue
                    && j.lot == null
                    && ((j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.HasValue && (j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.Value >= start))
                        || (j.order.STATUSLASTUPDATED >= start))
                    && ((j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.HasValue && (j.order.EMS_FIX_ORDER.TRANSACTIONDATETIME.Value <= end))
                        || (j.order.STATUSLASTUPDATED <= end))
                    && ((j.exericise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.PROHIBITOPTIONLONGSHARES == null)
                        || (j.exericise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.PROHIBITOPTIONLONGSHARES.ToUpper() != "Y"))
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
                    x.order.EMS_FIX_ORDER.TRANSACTIONDATETIME,
                    ORDERID = x.parentOrder == null ? x.order.ORDERID : x.parentOrder.ORDERID,
                    x.exericise.BS__EMS_OPTION_GRANT.GRANTPRICE,
                    // STC fill
                    x.exericise.GRANTPRICEPAYMENTMETHOD,
                    x.exericise.TAXPAYMENTMETHOD,
                    x.exericise.SHARESEXERCISED
                }).ToList();

            if (!exerciseDataWithoutLots.Any()) return;

            // get all companies' LS feature flags and partnerids lookup
            var companyPartnerLkp = exerciseDataWithoutLots.Select(e => e.COMPANYID.GetValueOrDefault()).Distinct()
                .Select(companyId => new
                {
                    companyId,
                    Feature = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId.ToInt())
                })
                .Where(x => x.Feature.Enabled && x.Feature.PartnerIds != null)
                .ToDictionary(x => x.companyId, x => new HashSet<int>(x.Feature.PartnerIds));

            decimal? lotId = null;
            decimal? transactionId = null;
            string lotSource = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
            string lotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created);
            int? orderId = null;
            string soldStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold);

            foreach (var exercise in exerciseDataWithoutLots)
            {
                lotId = null;
                transactionId = null;
                orderId = null;
                try
                {
                    orderId = exercise.ORDERID.ToInt();
                    decimal exerciseBrokerId = exercise.BROKERID.GetValueOrDefault();

                    //Check if long shares feature is enabled for the company and that the broker matches a partner
                    if (!companyPartnerLkp.TryGetValue(exercise.COMPANYID.ToInt(), out HashSet<int> partnerIds))
                    {
                        continue;
                    }
                    if (!CompanyIdToPartnerId.TryGetValue(exerciseBrokerId, out int exercisePartnerId) ||
                        !partnerIds.Contains(exercisePartnerId))
                    {
                        continue;
                    }

                    // don't create lots for orders without the fill. log error case
                    if (exercise.FILLEDQUANTITY <= 0)
                    {
                        _logger.LogWarning(
                            "Hangfire: Unable to generate long share lot and/or lot sale transaction for order id {orderId}, FilledQuantity is 0", orderId);
                        continue;
                    }

                    bool isStc = _taxEnumTranslator.TranslateTaxPaymentMethod(exercise.TAXPAYMENTMETHOD) == TaxPaymentMethod.SellToCover ||
                        _taxEnumTranslator.TranslateTaxPaymentMethod(exercise.GRANTPRICEPAYMENTMETHOD) == TaxPaymentMethod.SellToCover;
                    decimal lotNumOfShares = isStc ? exercise.SHARESEXERCISED : exercise.FILLEDQUANTITY;

                    lotId = AddLot(new EMS_LONG_SHARES_LOT
                    {
                        ACQUISITIONSOURCE = lotSource,
                        COMPANYID = exercise.COMPANYID,
                        COSTBASIS = exercise.GRANTPRICE,
                        EQUITYHOLDERID = exercise.EQUITYHOLDERID,
                        EXERCISEID = exercise.EXERCISEID,
                        LASTMODUSERID = exercise.LASTMODUSERID,
                        LOTDATE = DateTime.Today,
                        NUMBEROFSHARES = lotNumOfShares,
                        SECURITYID = exercise.SECURITYID,
                        STATUS = lotStatus
                    });

                    transactionId = CreateLongShareTransaction(new EMS_LONG_SHARES_TRANSACTION
                    {
                        DATETIMECREATED = DateTime.Now,
                        FULFILLDATETIME = exercise.TRANSACTIONDATETIME ?? DateTime.Now,
                        LOTID = lotId.GetValueOrDefault(),
                        ORDERID = exercise.ORDERID,
                        SALEPRICE = exercise.FILLEDPRICE,
                        SHARESFILLED = exercise.FILLEDQUANTITY,
                        SHARESREQUESTED = exercise.FILLEDQUANTITY,
                        STATUS = soldStatus
                    }, LSTransactionType.Sale);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, string.Format("Hangfire: Unable to generate long share lot and/or lot sale transaction for order (Order ID: {0}, Lot ID: {1}, Transaction ID {2})",
                        orderId.HasValue ? orderId.Value.ToString() : "null", lotId.HasValue ? lotId.Value.ToString() : "null", transactionId.HasValue ? transactionId.Value.ToString() : "null"));
                }
            }
            context.SaveChanges();
        }

        [Trace]
        private void ProcessFinishedLotSaleOrders(ILongSharesLotUpdateManager lotUpdateManager)
        {
            var cancelledOrderStatuses = new HashSet<OrderStatus>() { OrderStatus.ErroredOut, OrderStatus.Cancelled, OrderStatus.Busted };
            var orderStatus = new[] {
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Busted, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Cancelled, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.ErroredOut, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Filled, useOracleCode: true)};
            var orderTransactionTypeCodeLongShareSale = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);
            var transactionStatusCancelled = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Cancelled);
            var transactionStatusCancelPending = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.CancelPending);
            var transactionStatusPending = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);
            var transactionStatus = new[] {
                transactionStatusCancelPending,
                transactionStatusPending,
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Created)};
            var transactionTypeSale = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);

            var pendingOrderIds = context.EMS_LONG_SHARES_TRANSACTIONS
                .Include(t => t.EMS_ORDER.EMS_FIX_ORDER)
                .Where(t => t.ORDERID.HasValue &&
                    t.TRANSACTIONTYPE == transactionTypeSale &&
                    transactionStatus.Contains(t.STATUS) &&
                    t.EMS_ORDER != null &&
                    t.EMS_ORDER.STATUS != null &&
                    t.EMS_ORDER.EMS_FIX_ORDER != null &&
                    t.EMS_ORDER.TRANSACTIONTYPECODE != null &&
                    t.EMS_ORDER.TRANSACTIONTYPECODE == orderTransactionTypeCodeLongShareSale &&
                    t.EMS_ORDER.ORDEREXPIRATIONDATE >= DateTime.Today &&
                    orderStatus.Contains(t.EMS_ORDER.STATUS))
                .Select(x => x.ORDERID.Value)
                .Distinct()
                .ToList();

            if (!pendingOrderIds.Any()) return;

            OrderStatus currentOrderStatus;
            LotSaleInfo lotSaleInfo;
            foreach (var orderId in pendingOrderIds)
            {
                try
                {
                    lotSaleInfo = GetLotSaleInfo(orderId);
                    currentOrderStatus = _transactionEnumTranslator.TranslateOrderStatus(lotSaleInfo.Order.STATUS, true);
                    if (lotSaleInfo.UnreconciledShares > 0)
                    {
                        //Order has a unreconciled filled quantity
                        var lotsToUpd = DivvyFilledShares(lotSaleInfo, currentOrderStatus == OrderStatus.Cancelled ? CancelCreateContext.Cancel : CancelCreateContext.None);
                        foreach (var lot in lotsToUpd)
                        {
                            lotUpdateManager.Add(lot.CompanyId, lot.LotId);
                        }
                    }
                    if (cancelledOrderStatuses.Contains(currentOrderStatus) && lotSaleInfo.SaleRecords != null)
                    {
                        var pendingSales = lotSaleInfo.SaleRecords
                            .Where(x =>
                                transactionStatusCancelPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase) ||
                                transactionStatusPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase))
                            .ToArray();
                        foreach (var sale in pendingSales)
                        {
                            sale.LASTMODDATETIME = DateTime.Now;
                            sale.LASTMODUSERID = null;
                            sale.STATUS = transactionStatusCancelled;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hangfire: Unable to process lot sales for finished order ID {orderId}", orderId);
                }
            }
            context.SaveChanges();
        }

        [Trace]
        private void SplitPartiallyFilledLotSaleOrders(ILongSharesLotUpdateManager lotUpdateManager)
        {
            var orderStatus = new[] {
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true)};
            var orderTransactionTypeCodeLongShareSale = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);
            var transactionStatus = new[] {
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.CancelPending),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Created),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending)};
            var transactionTypeSale = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);

            var splitOrderIds = context.EMS_LONG_SHARES_TRANSACTIONS
                .Include(f => f.EMS_ORDER.EMS_FIX_ORDER)
                .Where(x => x.EMS_ORDER.TRANSACTIONTYPECODE != null
                    && x.EMS_ORDER.STATUS != null
                    && x.ORDERID.HasValue
                    && x.TRANSACTIONTYPE == transactionTypeSale
                    && x.EMS_ORDER.TRANSACTIONTYPECODE == orderTransactionTypeCodeLongShareSale
                    && transactionStatus.Contains(x.STATUS)
                    && orderStatus.Contains(x.EMS_ORDER.STATUS)
                    && x.EMS_ORDER.EMS_FIX_ORDER.FILLEDQUANTITY > 0)
                .Select(x => x.ORDERID.Value).Distinct()
                .ToList();

            if (!splitOrderIds.Any()) return;

            foreach (var orderId in splitOrderIds)
            {
                try
                {
                    var lotsToUpd = DivvyFilledShares(GetLotSaleInfo(orderId));
                    foreach (var lot in lotsToUpd)
                    {
                        lotUpdateManager.Add(lot.CompanyId, lot.LotId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hangfire: Unable to perform end of day split of long share sales for order id {orderId}", orderId);
                }
            }
            context.SaveChanges();
        }

        [Trace]
        private void CancelExpiredLotSaleOrders(ILongSharesLotUpdateManager lotUpdateManager)
        {
            var midnightTonight = DateTime.Today.AddDays(1);
            var orderActions = new[] {
                _transactionEnumTranslator.TranslateOrderActionType(OrderActionType.DayLimit, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderActionType(OrderActionType.GoodTillCancelled, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderActionType(OrderActionType.Market, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderActionType(OrderActionType.NonMarketSale, useOracleCode: true)};
            var orderStatus = new[] {
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Busted, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.ErroredOut, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true),
                _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.PendingCancellation, useOracleCode: true)};
            var orderTransactionTypeCodeLongShareSale = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);
            var transactionStatus = new[] {
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.CancelPending),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Created),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending)};
            var transactionTypeSale = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);

            var cancelOrderIds = context.EMS_LONG_SHARES_TRANSACTIONS
                .Include(o => o.EMS_ORDER)
                .Where(x => x.ORDERID.HasValue
                    && x.EMS_ORDER.ACTION != null
                    && x.EMS_ORDER.TRANSACTIONTYPECODE != null
                    && x.TRANSACTIONTYPE == transactionTypeSale
                    && x.EMS_ORDER.TRANSACTIONTYPECODE == orderTransactionTypeCodeLongShareSale
                    && x.EMS_ORDER.ORDEREXPIRATIONDATE < midnightTonight
                    && (x.STATUS == null || transactionStatus.Contains(x.STATUS))
                    && (x.EMS_ORDER.STATUS == null || orderStatus.Contains(x.EMS_ORDER.STATUS))
                    && orderActions.Contains(x.EMS_ORDER.ACTION))
                .Select(x => x.ORDERID.Value)
                .Distinct()
                .ToList();

            if (!cancelOrderIds.Any()) return;

            foreach (var orderId in cancelOrderIds)
            {
                try
                {
                    var lotsToUpd = CancelLotSaleOrder(
                        GetLotSaleInfo(orderId), RoleEnum.System_Administrator, ExerciseCancellationReason.OrderExpired);
                    foreach (var lot in lotsToUpd)
                    {
                        lotUpdateManager.Add(lot.CompanyId, lot.LotId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hangfire: Unable to cancel limit and/or expired order and/or long share sales for order id {orderId}", orderId);
                }
            }
            context.SaveChanges();
        }

        [Transaction]
        public virtual List<CompanyLotToUpdate> CancelLotSaleOrder(
            LotSaleInfo lotSaleInfo, RoleEnum role, ExerciseCancellationReason reason)
        {
            if (lotSaleInfo == null)
            {
                throw new ArgumentNullException(nameof(lotSaleInfo));
            }

            var cancelCreateContext = CancelCreateContext.Cancel;
            var transactionStatus = LSTransactionStatus.Cancelled;

            // call order repo
            CancelOrderResult cancelOrderResult = _orderRepository.CancelOrder(
                lotSaleInfo.Order.ORDERID,
                lotSaleInfo.Order.COMPANYID,
                lotSaleInfo.Order.EQUITYHOLDERID,
                role, reason);

            if (!cancelOrderResult.Success)
            {
                return new List<CompanyLotToUpdate>();
            }

            if (cancelOrderResult.FixOrderId.HasValue && reason != ExerciseCancellationReason.OrderExpired)
            {
                transactionStatus = LSTransactionStatus.CancelPending;
                cancelCreateContext = CancelCreateContext.CancelPending;
            }

            List<CompanyLotToUpdate> companyLotsToUpd = new List<CompanyLotToUpdate>();
            if (lotSaleInfo.UnreconciledShares > 0)
            {
                companyLotsToUpd = DivvyFilledShares(lotSaleInfo, cancelCreateContext);
            }

            // cancel long share sale transactions
            if (lotSaleInfo.SaleRecords != null)
            {
                var transactionStatusPending = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);
                var saleStatus = _lsEnumTranslator.TranslateLSTransactionStatus(transactionStatus);
                if (transactionStatus == LSTransactionStatus.Cancelled)
                {
                    var transactionStatusCancelPending = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.CancelPending);
                    foreach (var sale in lotSaleInfo.SaleRecords.Where(x => transactionStatusCancelPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase) ||
                        transactionStatusPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        sale.LASTMODDATETIME = DateTime.Now;
                        sale.LASTMODUSERID = cancelOrderResult.ActingUserId;
                        sale.STATUS = saleStatus;
                    }
                }
                else
                {
                    foreach (var sale in lotSaleInfo.SaleRecords.Where(x => transactionStatusPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        sale.LASTMODDATETIME = DateTime.Now;
                        sale.LASTMODUSERID = cancelOrderResult.ActingUserId;
                        sale.STATUS = saleStatus;
                    }
                }
            }
            return companyLotsToUpd;
        }

        [Trace]
        private List<CompanyLotToUpdate> DivvyFilledShares(LotSaleInfo saleInfo, CancelCreateContext cancelCreateContext = CancelCreateContext.None)
        {
            if (saleInfo == null)
            {
                throw new ArgumentNullException(nameof(saleInfo));
            }
            var companyLotsToUpdate = new List<CompanyLotToUpdate>();
            var cancelPendingStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.CancelPending);
            var pendingStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);
            var soldStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold);
            string createdSaleStatus = pendingStatus;
            if (cancelCreateContext == CancelCreateContext.Cancel)
            {
                createdSaleStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Cancelled);
            }
            else if (cancelCreateContext == CancelCreateContext.CancelPending)
            {
                createdSaleStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.CancelPending);
            }

            if (saleInfo.SaleRecords != null && saleInfo.SaleRecords.Count > 0)
            {
                //Iterate over the sale records that are not finished (ordered by lot ID, FIFO)
                var pendingOrCancelPendingSales = saleInfo.SaleRecords
                    .Where(x =>
                        pendingStatus.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase) ||
                        cancelPendingStatus.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase))
                    .OrderBy(x => x.EMS_LONG_SHARES_LOT.LOTDATE)
                    .ToArray();
                foreach (var sale in pendingOrCancelPendingSales)
                {
                    if (saleInfo.UnreconciledShares <= 0) break; //No shares left to process

                    companyLotsToUpdate.Add(new CompanyLotToUpdate()
                    {
                        CompanyId = saleInfo.Order.COMPANYID,
                        LotId = sale.LOTID
                    });
                    sale.FULFILLDATETIME = saleInfo.Order.EMS_FIX_ORDER.TRANSACTIONDATETIME ?? DateTime.Now;
                    sale.LASTMODDATETIME = DateTime.Now;
                    sale.SALEPRICE = saleInfo.Order.EMS_FIX_ORDER.PRICE;
                    sale.STATUS = soldStatus;
                    if (sale.SHARESREQUESTED <= saleInfo.UnreconciledShares)
                    {
                        //Fill amount completely fills sale record (possibly with left overs)
                        sale.SHARESFILLED = sale.SHARESREQUESTED;
                        saleInfo.UnreconciledShares -= sale.SHARESREQUESTED;
                    }
                    else
                    {
                        //Fill amount only fills part of the sale record resulting in a new sale record (split)
                        sale.SHARESFILLED = saleInfo.UnreconciledShares;
                        CreateLongShareTransaction(new EMS_LONG_SHARES_TRANSACTION
                        {
                            DATETIMECREATED = DateTime.Now,
                            LASTMODDATETIME = DateTime.Now,
                            LOTID = sale.LOTID,
                            ORDERID = sale.ORDERID,
                            SHARESREQUESTED = sale.SHARESREQUESTED - saleInfo.UnreconciledShares,
                            STATUS = createdSaleStatus
                        }, LSTransactionType.Sale);
                        saleInfo.UnreconciledShares = 0;
                    }
                }
            }
            return companyLotsToUpdate;
        }

        [Transaction]
        public virtual LotSaleInfo GetLotSaleInfo(decimal orderId)
        {
            var saleInfo = new LotSaleInfo();
            var saleType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale).ToUpper();

            saleInfo.SaleRecords = context.EMS_LONG_SHARES_TRANSACTIONS
                .Include(o => o.EMS_ORDER.EMS_FIX_ORDER)
                .Include(l => l.EMS_LONG_SHARES_LOT)
                .Where(x => x.ORDERID != null
                    && x.ORDERID == orderId
                    && x.TRANSACTIONTYPE.ToUpper() == saleType)
               .ToList();

            if (saleInfo.SaleRecords.Any())
            {
                //Get the order.  All records have the same order so we only need the first (error if not found).
                saleInfo.Order = saleInfo.SaleRecords.FirstOrDefault(x => x.ORDERID == orderId).EMS_ORDER;

                var projector = GetTrxProjector();
                saleInfo.LotTransactionSummary = CategorizeLSTransactionShares(saleInfo.SaleRecords.Select(x => projector.Invoke(x)).ToList());

                if (saleInfo.Order.EMS_FIX_ORDER != null && saleInfo.Order.EMS_FIX_ORDER.FILLEDQUANTITY > 0)
                {
                    //Unreconciled shares is the filled quantity from the order
                    //minus the sum of the shares filled from the associated sale records that are completed
                    // TODO if cancel, pull latest EMS_FIX_ORDER_LOG with the latest fill quantity (workaround)
                    saleInfo.UnreconciledShares = Math.Max(0, saleInfo.Order.EMS_FIX_ORDER.FILLEDQUANTITY - saleInfo.LotTransactionSummary.Sold);
                }
            }
            else
            {
                saleInfo.Order = context.EMS_ORDERS.Include(f => f.EMS_FIX_ORDER).FirstOrDefault(x => x.ORDERID == orderId);
            }
            if (saleInfo.Order == null)
            {
                throw new KeyNotFoundException($"Unable to get lot sale information for order. Order not found (Order ID: {orderId}).");
            }
            return saleInfo;
        }

        [Transaction]
        public virtual ExerciseCostData[] GetExerciseCostData(int companyId, int equityHolderId, params decimal[] exerciseIds)
        {
            return context.BS__EMS_STOCK_OPTION_EXERCISES
                .Where(ex => exerciseIds.Contains(ex.EXERCISEID)
                    && ex.BS__EMS_OPTION_GRANT.COMPANYID == companyId
                    && ex.BS__EMS_OPTION_GRANT.EQUITYHOLDERID == equityHolderId)
                .Select(ex => new ExerciseCostData
                {
                    TaxPaymentMethod = ex.TAXPAYMENTMETHOD,
                    GrantPaymentMethod = ex.GRANTPRICEPAYMENTMETHOD,
                    TotalGrantPrice = OracleFunctions.F_WRAP_PKG_EXER_EXERCISE_COST(ex.EXERCISEID),
                    TotalTaxesDue = OracleFunctions.F_WRAP_EXER_TAX_AMOUNT(ex.EXERCISEID)
                })
                .ToArray();
        }

        [Transaction]
        public virtual decimal? GetTotalFeesForExercise(int companyId, int equityHolderId, params decimal[] exerciseIds)
        {
            var exercises = GetExerciseCostData(companyId, equityHolderId, exerciseIds);

            // all or nothing
            if (exercises.Length != exerciseIds.Length) { return null; }

            string[] qualifiedGrantPaymentMethods = new string[]
            {
                _awardEnumTranslator.TranslateAwardPaymentMethod(AwardPaymentMethod.FromAccount)
            };

            string[] qualifiedTaxPaymentMethods = new string[]
            {
                _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.FromAccount)
            };

            var exerciseCosts = exercises
                .Select(exercise =>
                {
                    // TotalExerciseCost is computed as TotalGrantPrice + TotalTaxesDue (See EM.BusinessLogic\Transactions\OptionExercise.cs)
                    // TotalGrantPrice is the same as the ExerciseCost
                    // The formula in the User Story 46742 for Total Cost = Exercise Cost + Taxes;
                    // Exercise Cost and Taxes are only applicable if corresponding payment methods are FromAccount
                    decimal? totalCost = null;
                    if (qualifiedGrantPaymentMethods.Contains(exercise.GrantPaymentMethod))
                    {
                        totalCost = totalCost.HasValue ? totalCost + exercise.TotalGrantPrice.GetValueOrDefault() : exercise.TotalGrantPrice;
                    }
                    if (qualifiedTaxPaymentMethods.Contains(exercise.TaxPaymentMethod))
                    {
                        totalCost = totalCost.HasValue ? totalCost + exercise.TotalTaxesDue.GetValueOrDefault() : exercise.TotalTaxesDue;
                    }
                    return totalCost;
                })
                .Where(c => c.HasValue)
                .ToArray();

            return exerciseCosts.Any() ? exerciseCosts.Sum() : null;
        }

        [Transaction]
        public void RecalculateAvailableShares(IEnumerable<ILongSharesLot> lots)
        {
            if (lots == null || !lots.Any())
            {
                return;
            }
            var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            var lsSaleCompleted = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
            var lsSaleSold = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold);
            var lsSaleTrxType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var lsSaleOrderType = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);
            foreach (var lot in lots)
            {
                // exclude system generated lot sale records (Sell-All, STC) from final display numbers
                var sysGeneratedSaleShares = (lot.transactions ?? Enumerable.Empty<LotTransaction>())
                    .Where(t =>
                        (t.status == lsSaleCompleted || t.status == lsSaleSold) &&
                        t.type == lsSaleTrxType &&
                        t.orderId.HasValue &&
                        t.orderType != lsSaleOrderType)
                    .Select(t => t.sharesFilled.GetValueOrDefault())
                    .Sum();

                lot.numberofshares -= sysGeneratedSaleShares;
                lot.sharesSoldOrTransfered -= sysGeneratedSaleShares;
                lot.sharessold -= sysGeneratedSaleShares;

                if (lot.status != activeLotStatus)
                {
                    lot.sharesPending = lot.availableshares;
                    lot.availableshares = 0;
                }
            }
        }

        [Trace]
        private int GetFixBrokerId(int brokerId)
        {
            var broker = _brokerRepository.GetBrokerById(brokerId);
            bool useBranchBrokerId = !string.IsNullOrEmpty(broker?.CorporateOrBranchFlag) &&
                "B".Equals(broker.CorporateOrBranchFlag, StringComparison.InvariantCultureIgnoreCase);
            return useBranchBrokerId ? broker.CorporateBrokerageId : brokerId;
        }

        [Trace]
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

        [Transaction]
        public virtual void ProcessLongShareSaleDispositions(LSTransactionDDInfo trxInfo)
        {
            var completedOrSoldStatuses = new[]
            {
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed)
            };

            if (trxInfo == null ||
                trxInfo.Transaction == null ||
                trxInfo.Transaction.EMS_LONG_SHARES_LOT == null ||
                trxInfo.Transaction.DDCHECKED == "Y" ||
                !completedOrSoldStatuses.Contains(trxInfo.Transaction.STATUS))
            {
                // ls sale has been checked already or is not ready for dd creation
                return;
            }

            bool isSale = _lsEnumTranslator.TranslateLSTransactionType(trxInfo.Transaction.TRANSACTIONTYPE) == LSTransactionType.Sale;
            // transfer outs don't always have fulfill date. use date created
            DateTime? transactionDateTime = !trxInfo.Transaction.FULFILLDATETIME.HasValue && !isSale ?
                trxInfo.Transaction.DATETIMECREATED : trxInfo.Transaction.FULFILLDATETIME;

            if (!trxInfo.Transaction.EMS_LONG_SHARES_LOT.LOTDATE.HasValue ||
                !transactionDateTime.HasValue)
            {
                // we cannot calculate disposition date, do not create Q/DD
                return;
            }

            DateTime? grantDate = null;
            string qualifiedLotSourceType = null;

            // check if disposition record should be created for ESPP
            var esppSrc = _lsEnumTranslator.TranslateLotSource(LotSource.ESPP);
            if (trxInfo.Transaction.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE == esppSrc &&
                trxInfo.IsQualified423Plan() &&
                trxInfo.EsppEffectiveGrantDate.HasValue)
            {
                // calculate offering date for ESPP
                qualifiedLotSourceType = "espp";
                grantDate = trxInfo.EsppEffectiveGrantDate.Value;
            }

            // check if disposition record should be created for ISO
            var exerSrc = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
            if (trxInfo.Transaction.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE == exerSrc &&
                trxInfo.GrantType.GetValueOrDefault(AwardType.ALL) == AwardType.ISO)
            {
                grantDate = trxInfo.GrantDate;
                qualifiedLotSourceType = "iso";
            }

            // non-ISO or non-ESPP lot sale. do not create DD records
            if (string.IsNullOrEmpty(qualifiedLotSourceType))
            {
                return;
            }

            var qdFromOfferingDate = grantDate.GetValueOrDefault().AddYears(QDLotSaleFromOfferingPeriodYears);
            var qdFromPurchaseDate = trxInfo.Transaction.EMS_LONG_SHARES_LOT.LOTDATE.GetValueOrDefault().AddYears(QDLotSaleFromPurchaseYears);
            bool isQualifiedDisposition = transactionDateTime.Value >= qdFromOfferingDate &&
                transactionDateTime.Value >= qdFromPurchaseDate;
            // QD ISO. do not create DD records
            if (isQualifiedDisposition && qualifiedLotSourceType == "iso")
            {
                return;
            }

            ISaveResult ddSaveResult = null;
            decimal totalIncome;
            switch (qualifiedLotSourceType)
            {
                case "espp":
                    decimal discountRate = trxInfo.DiscountRate.GetValueOrDefault() / 100;
                    decimal purchasePrice = trxInfo.PurchasePrice.HasValue ?
                        trxInfo.PurchasePrice.GetValueOrDefault() :
                        GetEsppPurchasePrice(
                        trxInfo.EsppGrantDateFmv.GetValueOrDefault(),
                        trxInfo.PurchaseDateFmv.GetValueOrDefault(),
                        discountRate,
                        trxInfo.PriceBasis.GetValueOrDefault());

                    totalIncome = CalculateEsppDispositionOrdinaryIncome(
                        purchasePrice,
                        trxInfo.Transaction.SHARESFILLED.GetValueOrDefault(),
                        trxInfo.EsppGrantDateFmv.GetValueOrDefault(),
                        trxInfo.PurchaseDateFmv.GetValueOrDefault(),
                        trxInfo.Transaction.SALEPRICE.GetValueOrDefault(),
                        discountRate,
                        isQualifiedDisposition);

                    var newEsppDD = new ESPPDisposition
                    {
                        Id = 0,
                        DispositionNumber = trxInfo.Transaction.TRANSACTIONID.ToString(),
                        DispositionDate = transactionDateTime.GetValueOrDefault().Date,
                        DispositionPrice = trxInfo.Transaction.SALEPRICE,
                        Shares = trxInfo.Transaction.SHARESFILLED.GetValueOrDefault(),
                        DispositionType = isSale ? ESPPDispositionType.Sale : ESPPDispositionType.OtherTransfer,
                        EquityHolder = new BusinessLogic.Equityholders.EquityHolder
                        {
                            EquityHolderId = trxInfo.Transaction.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.GetValueOrDefault().ToInt(),
                            Id = trxInfo.Transaction.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.GetValueOrDefault().ToInt()
                        },
                        DispositionPurchaseLots = new List<ESPPDispositionPurchaseLot>()
                        {
                            new ESPPDispositionPurchaseLot
                            {
                                EmployeeTransactionid = trxInfo.Transaction.EMS_LONG_SHARES_LOT.EMPLOYEETRANSACTIONID,
                                OrdinaryIncome = totalIncome,
                                LotShares = trxInfo.Transaction.SHARESFILLED,
                                Qualified423Plan = trxInfo.Qualified423Plan,
                                PurchasePrice = purchasePrice,
                                PurchaseDateFMV = trxInfo.PurchaseDateFmv,
                                GrantDateFMV = trxInfo.EsppGrantDateFmv,
                                EnrollmentGrantDate = trxInfo.EnrollmentDate,
                                PurchaseDate = trxInfo.PurchaseDate.Value,
                                DiscountRate = trxInfo.DiscountRate
                            }
                        },
                        TotalLotShares = trxInfo.Transaction.SHARESFILLED.GetValueOrDefault(),
                        TotalOrdinaryIncome = totalIncome
                    };

                    ddSaveResult = this._esppDDRepo.SaveEsppDispositionNoTransaction(trxInfo.Transaction.LASTMODUSERID.ToInt(), newEsppDD);
                    break;

                case "iso":
                    totalIncome = CalculateIsoDDOrdinaryIncome(trxInfo.FmvExercise, trxInfo.GrantPrice, trxInfo.Transaction.SHARESFILLED, trxInfo.Transaction.SALEPRICE);
                    var newIsoDD = new ISODisqualifyingDisposition
                    {
                        DispositionNumber = trxInfo.Transaction.TRANSACTIONID.ToInt(),
                        DispositionDate = transactionDateTime.GetValueOrDefault().Date,
                        MarketPriceOnDispositionDate = trxInfo.Transaction.SALEPRICE.GetValueOrDefault(),
                        SharesDisposed = trxInfo.Transaction.SHARESFILLED.GetValueOrDefault(),
                        Source = isSale ? DispositionSource.Sale : DispositionSource.Other,
                        OrdinaryIncome = totalIncome,
                        ExerciseId = trxInfo.ExerciseId.ToInt()
                    };
                    ddSaveResult = this._awardRepo.CreateISODisqualifyingDisposition(
                        trxInfo.Transaction.EMS_LONG_SHARES_LOT.COMPANYID.ToInt(),
                        trxInfo.GrantId.GetValueOrDefault().ToInt(),
                        trxInfo.Transaction.LASTMODUSERID.ToInt(),
                        newIsoDD);
                    break;

                default:
                    // noop
                    break;
            }

            if (ddSaveResult == null || !ddSaveResult.Successful)
            {
                // failed to save DD record,
                // TODO what to do??
                return;
            }
        }

        [Transaction]
        public virtual decimal GetEsppPurchasePrice(decimal fmvAtGrant, decimal purchaseDateFmv, decimal discountRate, ESPPPurchasePriceBasis priceBasis)
        {
            decimal purchasePrice = 0;
            switch (priceBasis)
            {
                case ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV:
                    purchasePrice = Math.Min(fmvAtGrant, purchaseDateFmv) * (1 - discountRate);
                    break;
                case ESPPPurchasePriceBasis.PurchaseDateFMV:
                    purchasePrice = purchaseDateFmv * (1 - discountRate);
                    break;
                case ESPPPurchasePriceBasis.BeginningOfOfferingPeriodFMV:
                    purchasePrice = fmvAtGrant * (1 - discountRate);
                    break;
            }
            return purchasePrice;
        }

        /// <summary>
        /// Calculate ordinary income for ESPP disposition
        /// </summary>
        /// <param name="mktPriceOnPurchaseDate"></param>
        /// <param name="purchasePrice"></param>
        /// <param name="sharesSold"></param>
        /// <returns></returns>
        [Transaction]
        public virtual decimal CalculateEsppDispositionOrdinaryIncome(
            decimal purchasePrice,
            decimal sharesSold,
            decimal grantDateFmv,
            decimal purchaseDateFmv,
            decimal salePrice,
            decimal discountRate,
            bool isQualifiedDisposition)
        {
            decimal income;
            if (isQualifiedDisposition)
            {
                income = Math.Min(
                    grantDateFmv * discountRate * sharesSold,
                    (salePrice - purchasePrice) * sharesSold);
            }
            else
            {
                income = (purchaseDateFmv - purchasePrice) * sharesSold;
            }

            return Math.Max(0, income);
        }

        [Transaction]
        public virtual decimal CalculateIsoDDOrdinaryIncome(decimal? fmvExercise, decimal? grantPrice, decimal? sharesSold, decimal? salePrice)
        {
            decimal income = Math.Min(((fmvExercise.GetValueOrDefault() - grantPrice.GetValueOrDefault()) * sharesSold.GetValueOrDefault()),
                                      ((salePrice.GetValueOrDefault() - grantPrice.GetValueOrDefault()) * sharesSold.GetValueOrDefault()));

            return Math.Max(0, income);
        }

        [Trace]
        private IEnumerable<string> ValidateHistoricalLongShareSaleRequest(LotSaleRequestDto request)
        {
            if (request.equityHolderId.HasValue && request.saleDateOverride.HasValue &&
                request.salePriceOverride.HasValue && request.lotShareSales.Any())
            {
                return Enumerable.Empty<string>();
            }

            var result = new List<string>();

            if (!request.equityHolderId.HasValue)
            {
                result.Add("The ID of the equity holder that owns the lot was missing from the request");
            }

            if (!request.saleDateOverride.HasValue)
            {
                result.Add("The sale date override is required");
            }

            if (!request.salePriceOverride.HasValue)
            {
                result.Add("The sale price override is required");
            }

            if (!request.lotShareSales.Any())
            {
                result.Add("A lot to sell shares from was missing from the request");
            }

            return result;
        }

        [Trace]
        private DateTime GetMarketCloseInUtc(int offsetInHours)
        {
            var today = DateTime.Now.Date;
            if (new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }.Contains(today.DayOfWeek)) return today.ToUniversalTime();

            var isHoliday = context.EMS_EXCHANGE_HOLIDAYS.Any(h => h.HOLIDAYTYPE.Equals("Full Holiday") && h.DATETIME == today);
            if (isHoliday) return today.ToUniversalTime();

            var exchange = context.EMS_STOCK_EXCHANGES
                .Where(e => e.EXCHANGEID.Equals("NYSE"))
                .Select(e => new
                {
                    MarketCloseTimeInEst = e.MARKETCLOSETIME,
                }).First();


            var earlyCloseDates = context.EMS_EXCHANGE_HOLIDAYS
                .Where(h => h.HOLIDAYTYPE == "Early Close" && h.EXCHANGEID.Equals("NYSE") && h.DATETIME >= today)
                .Select(h => new
                {
                    HolidayEarlyClose = h.DATETIME
                }).ToList();

            if (earlyCloseDates.Any(e => e.HolidayEarlyClose.Date == today.Date))
            {
                var earlyCloseInEst = earlyCloseDates.First(e => e.HolidayEarlyClose.Date == today.Date).HolidayEarlyClose;
                var close = earlyCloseInEst.AddHours(offsetInHours);
                var offset = close.IsDaylightSavingTime() ? -4 : -5;
                var closeOffset = new DateTimeOffset(
                    new DateTime(close.Year, close.Month, close.Day, close.Hour, close.Minute, close.Second, close.Millisecond),
                    TimeSpan.FromHours(offset)
                );
                var marketCloseUtc = closeOffset.UtcDateTime;
                return marketCloseUtc;
            }
            else
            {
                var ticks = exchange.MarketCloseTimeInEst.AddHours(offsetInHours).TimeOfDay.Ticks;
                var close = today.AddTicks(ticks);
                var offset = close.IsDaylightSavingTime() ? -4 : -5;
                var closeOffset = new DateTimeOffset(
                        new DateTime(close.Year, close.Month, close.Day, close.Hour, close.Minute, close.Second, close.Millisecond),
                        TimeSpan.FromHours(offset)
                    );
                var marketCloseUtc = closeOffset.UtcDateTime;
                return marketCloseUtc;
            }
        }

        #endregion

        private class UpdateLotDetails : UpdateLotTdaDto
        {
            public EMS_LONG_SHARES_TRANSACTION Transaction { get; set; }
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

        public class LotWithMeta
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
            public DateTime? AvailableSaleDate { get; set; }
            public DateTime? ApprovedEndDate { get; set; }
            public decimal? SharesApproved { get; set; }
            public bool IsInBatch { get; set; }
            public IEnumerable<LotTransaction> Transactions { get; set; }
        }

        public class XIgnieCredentials
        {
            public string USERNAME { get; set; }
            public string PASSWORD { get; set; }
        }

        public class LotSaleInfo
        {
            public EMS_ORDER Order { get; set; }
            public List<EMS_LONG_SHARES_TRANSACTION> SaleRecords { get; set; }
            public LotTransactionSummary LotTransactionSummary { get; set; }
            public decimal UnreconciledShares { get; set; }
        }

        public class LSTransactionDDInfo
        {
            public EMS_LONG_SHARES_TRANSACTION Transaction { get; set; }

            public decimal? GrantId { get; set; }
            public decimal? ExerciseId { get; set; }
            public AwardType? GrantType { get; set; }
            public DateTime? GrantDate { get; set; }
            public decimal? FmvExercise { get; set; }
            public decimal? GrantPrice { get; set; }

            public string Qualified423Plan { get; set; }
            public DateTime? EnrollmentDate { get; set; }
            public DateTime? PurchaseDate { get; set; }
            public decimal? PurchaseDateFmv { get; set; }
            public decimal? PurchasePrice { get; set; }
            public decimal? DiscountRate { get; set; }
            public ESPPPurchasePriceBasis? PriceBasis { get; set; }
            public decimal? EsppGrantDateFmv { get; internal set; }
            public DateTime? EsppEffectiveGrantDate { get; internal set; }
            public bool IsQualified423Plan()
            {
                return !string.IsNullOrEmpty(Qualified423Plan) &&
                    !Qualified423Plan.StartsWith("n", StringComparison.OrdinalIgnoreCase);
            }
        }

        private enum CancelCreateContext
        {
            None,
            Cancel,
            CancelPending
        }
    }

    public class ExerciseCostData
    {
        public string TaxPaymentMethod { get; set; }
        public string GrantPaymentMethod { get; set; }
        public decimal? TotalGrantPrice { get; set; }
        public decimal? TotalTaxesDue { get; set; }
    }

    public class ExerciseDataForLotCreation
    {
        public EMS_LONG_SHARES_LOT Lot { get; set; }
        public decimal ExerciseId { get; set; }
        public DateTime ExerciseDate { get; set; }
        public decimal SharesExercised { get; set; }
        public decimal MarketPrice { get; set; }
        public decimal? TradePrice { get; set; }
        public decimal LastModUserId { get; set; }
        public string Status { get; set; }
        public decimal SharesSwapTotal { get; set; }
        public decimal SharesWhTotal { get; set; }
        public string ShareElection { get; set; }
        public decimal? CompanyId { get; set; }
        public decimal? EquityHolderId { get; set; }
        public string ProhibitLotCreation { get; set; }
        public string OptionTypeCode { get; set; }
        public decimal? SecurityId { get; set; }
        public string GrantPaymentMethod { get; set; }
        public string TaxPaymentMethod { get; set; }
        public decimal? GrantPrice { get; set; }
    }

    public class ExchangeOpenCloseRange
    {
        public int UntilOpenSec { get; set; }
        public int UntilCloseSec { get; set; }
    }
}
