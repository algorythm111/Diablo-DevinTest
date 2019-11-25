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
using EM.BusinessLogic.Taxes.Enums;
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
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class LongSharesRepository : SessionInfoRepository, ILongSharesRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly AwardEnumTranslator _awardEnumTranslator;
        private readonly TaxEnumTranslator _taxEnumTranslator;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly LongSharesEnumTranslator _lsEnumTranslator;
        private readonly IXignite _xignite;
        private readonly IFIXService _fixService;
        private readonly ExerciseEnumTranslator _exerciseEnumTranslator;
        private readonly FeatureCodeEnumTranslator _featureCodeEnumTranslator;
        private readonly TransactionEnumTranslator _transactionEnumTranslator;
        public const string EMS_ORDER_TRX_LONGSHARES = "LongSharesSale";
        public const string LOT_SALE_SERVER_ERR = "LotSaleServerError";
        public const string LOT_SALE_INVALID_DTO_ERR = "LotSaleInvalidDtoError";
        public const string LOT_SALE_SHARES_BALANCE_ERR = "LotSaleSharesBalanceError";
        public const string LOT_SALE_INVALID_FIX_REQUEST = "LotSaleInvalidFixRequest";
        public const string LOT_SALE_FIX_ERROR = "LotSaleFixError";


        public LongSharesRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository, IFeatureRepository featureRepository,
            ITransactionRepository transactionRepository, LongSharesEnumTranslator longSharesEnumTranslator,
            IXignite xignite, IFIXService fixService, AwardEnumTranslator awardEnumTranslator,
            ExerciseEnumTranslator exerciseEnumTranslator, FeatureCodeEnumTranslator featureCodeEnumTranslator,
            TaxEnumTranslator taxEnumTranslator, TransactionEnumTranslator transactionEnumTranslator) : base(databaseContext)
        {
            _awardEnumTranslator = awardEnumTranslator;
            _taxEnumTranslator = taxEnumTranslator;
            _brokerRepository = brokerRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _featureRepository = featureRepository;
            _transactionRepository = transactionRepository;
            _lsEnumTranslator = longSharesEnumTranslator;
            _xignite = xignite;
            _fixService = fixService;
            _exerciseEnumTranslator = exerciseEnumTranslator;
            _featureCodeEnumTranslator = featureCodeEnumTranslator;
            _transactionEnumTranslator = transactionEnumTranslator;
        }

        /// <summary>
        /// Gets a collection of one or more lot status enumeration values that can be used as a default filter for
        /// displaying lots in the participant portal whose status equals one of the values in the collection.
        /// </summary>
        /// <remarks>Acts and should be used as an "inclusive or" filter i.e. "where Status = 'Active' or Status = 'Pending'"</remarks>
        private static IEnumerable<LotStatus> DefaultParticipantLotStatusFilter { get; } = new[] { LotStatus.Active, LotStatus.Pending };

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
                                LotOutstandingShares lotOutstandingShares = CreateLotOutStandingSharesObject((int)lsLot.LOTID, sharesOutstanding);
                                lotsOutstandingShares.Add(lotOutstandingShares);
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
                        }
                    }
                }

                #endregion

                #region TransactionType TransferIntoPartnerAccount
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
                }
                //if lot already exists, then create transaction
                else if (lsLot != null && transactionType == LSTransactionType.TransferIntoPartnerAccount)
                {
                    //if trying to deposit to inactive lot, then activate it before making deposit
                    if(lsLot.STATUS != _lsEnumTranslator.TranslateLotStatus(LotStatus.Active))
                    {
                        lsLot.STATUS = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
                        context.SaveChanges();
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
                #endregion

                transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.SUCCESSFUL;
                transferIntoOrOutOfLotResponse.LotsOutstandingShares = lotsOutstandingShares;
            }
            catch (Exception ex)
            {
                if(transferIntoOrOutOfLotResponse.Result == 0)
                {
                    transferIntoOrOutOfLotResponse.Result = (int)ResultCodes.INTERNAL_SERVER_ERROR;
                }
                //catch and log exception
                Log.Error("Failed to update lot - ", ex);

            }
            transferIntoOrOutOfLotResponse.ResultDetail = resultDetails;
            return transferIntoOrOutOfLotResponse;
        }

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

        private LotOutstandingShares CreateLotOutStandingSharesObject(int lotId, decimal sharesOutstanding)
        {
            return new LotOutstandingShares
            {
                LotId = lotId,
                OutstandingShares = sharesOutstanding
            };
        }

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

            foreach (EMS_LONG_SHARES_LOT activeLot in activeLotsForParticipant) {

                activeLotTrx = activeLot.EMS_LONG_SHARES_TRANSACTION
                               .Select(t => projector.Invoke(t))
                               .ToList();

                outstandingSharesForParticipant = outstandingSharesForParticipant + getSharesOutstanding(activeLotTrx, activeLot.NUMBEROFSHARES.Value);

            }
                                                                       
            return outstandingSharesForParticipant;
        }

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

            context.SaveChanges();
        }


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

                            // Check if there are no validation errors in the resultDetails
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
                                else
                                {
                                    // If RSSale is complete, check if sharesdepositrequest is confirmed
                                    // before updating lot status to 'Active'.
                                    if (lsEventLog.EVENTSTATUS == _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed)
                                    && IsLongSharesEventFound(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed)))
                                    {
                                        UpdateLotStatus(d.LotId, _lsEnumTranslator.TranslateLotStatus(LotStatus.Active));
                                    }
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

            var projector = GetTrxProjector();
            var lotData = context.EMS_LONG_SHARES_LOTS
                .AsNoTracking()
                .AsExpandable()
                .Where(l => l.EQUITYHOLDERID == equityHolderId)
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

        public void QueueLotsForProcessing()
        {
            var lotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created);
            var lotSource = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);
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
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Hangfire: Unable to queue lot {0} for processing", entity.LOTID), ex);
                }
            }
        }

        public void ProcessQueuedLotTransactions()
        {
            var featureCode = _featureCodeEnumTranslator.TranslateFeatureCode(FeatureCode.LongShares);
            try
            {
                var partners = context.EMS_FEATURE_PARTNERS
                    .Join(context.PARTINT_PARTNERS,
                        fp => fp.PARTNERID,
                        pp => pp.PARTNERID,
                        (fp, pp) => new
                        {
                            featurecode = fp.EMS_FEATURE.FEATURECODE,
                            enabled = fp.ENABLED,
                            partnerId = pp.PARTNERID,
                            companyId = pp.COMPANYID
                        })
                    .Where(fp => fp.featurecode == featureCode
                            && fp.enabled == "Y")
                    .ToList();
                partners.ForEach(p =>
                {
                    try
                    {
                        // Get the ParnerDictionary records for Long Shares
                        var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(p.partnerId.ToInt());
                        if (partnerDictionary != null)
                        {
                            // Create an instance of the PatnerAPIClient
                            var partnerApiClient = new PartnerAPIClient(partnerDictionary);

                            // Get all partner issuer
                            var issuers = context.PARTINT_ISSUERS.Where(i => i.PARTNERID == p.partnerId).ToList();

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

                                // Process all queued shares deposit transactions 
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
            catch (Exception ex)
            {
                Log.Error("Hangfire: Unable to Process Queued Lot Transactions", ex);
            }
        }

        public List<LongShareOrder> GetLongShareOrders(int companyId, int equityHolderId)
        {
            try {
                if (!LongSharesFeatureEnabledForParticipant(companyId)) {
                    return Enumerable.Empty<LongShareOrder>().ToList();
                }

                var query = context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                    .Where(l => l.COMPANYID == companyId && l.EQUITYHOLDERID == equityHolderId)
                    .SelectMany(l => l.EMS_LONG_SHARES_TRANSACTION.Where(t => t.ORDERID.HasValue))
                    .Include(t => t.EMS_ORDER);

                var orders = query.ToList()
                    .Select(t => new LongShareOrder
                                 {
                                     LotId = t.LOTID.ToInt(),
                                     OrderDate = t.EMS_ORDER.ORDERSUBMISSIONDATE ?? t.EMS_ORDER.CREATEDATETIME,
                                     OrderId = t.ORDERID.ToInt(),
                                     OrderStatus = _transactionEnumTranslator.TranslateOrderStatus(t.EMS_ORDER.STATUS, true),
                                     OrderType = _transactionEnumTranslator.TranslateOrderActionType(t.EMS_ORDER.ACTION, true),
                                     RequestedShares = t.EMS_ORDER.REQUESTEDSHAREQUANTITY.ToInt(),
                                     SaleDate = t.FULFILLDATETIME,
                                     SalePrice = t.SALEPRICE ?? 0m,
                                     SharesFilled = t.EMS_ORDER.FILLEDQUANTITY.ToInt(),
                                     TransactionId = t.TRANSACTIONID.ToInt(),
                                     TransactionStatus = _lsEnumTranslator.TranslateLSTransactionStatus(t.STATUS)
                                 })
                    .ToList();

                return orders;
            } catch(Exception exception) {
                Log.Error($"Unable to get long shares orders list for company ID '{companyId}' " +
                          $"and equity holder ID '{equityHolderId}'", exception);
            }

            return Enumerable.Empty<LongShareOrder>().ToList();
        }

        public List<LongSharesLot> GetLongShares(int companyId, int roleId)
        {
            try
            {
                return this.GetLongSharesRaw(companyId, roleId, null, null);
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
                List<LongSharesLot> lots = this.GetLongSharesRaw(companyId, roleId, equityHolderId, DefaultParticipantLotStatusFilter);
                RecalculateAvailableShares(lots);
                return lots;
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
                var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
                if (longShareDetail.status != activeLotStatus)
                {
                    longShareDetail.sharesPending = longShareDetail.availableshares;
                    longShareDetail.availableshares = 0;
                }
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
            var sellToCover = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.SellToCover);
            var fromSaleProceeds = _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.FromSaleProceeds);
            var sellAll = _awardEnumTranslator.TranslateShareElectionMethod(ShareElectionMethod.SellAll);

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

                        // If Acquisition source is RSRelease and Tax Payment Method = STC or ShareElection = 'SA' (SellAll)
                        // Queue long shares lot RSSale Transaction 
                        if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease)
                        && ((lot.EMS_RS_TAXABLE_EVENT.SHAREELECTION != sellAll && lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == sellToCover) 
                        ||  (lot.EMS_RS_TAXABLE_EVENT.SHAREELECTION == sellAll && lot.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == fromSaleProceeds)))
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
            var saleTrxType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var soldSaleStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold);
            var requestedEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested);
            var errorEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Error);
            var updEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot);

            // Get Partner Info
            PartnerAPIClient partnerAPIClient = null;
            var partner = GetPartner(companyId);
            if (partner != null)
            {
                var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partner.PARTNERID.ToInt());
                partnerAPIClient = partnerDictionary != null ?
                    new PartnerAPIClient(partnerDictionary) :
                    null;
            }

            var saleLots = context.EMS_LONG_SHARES_TRANSACTIONS
                .Include(t => t.EMS_ORDER)
                .Include(l => l.EMS_LONG_SHARES_LOT)
                .Where(t => lotIds.Contains(t.LOTID) && t.STATUS == soldSaleStatus)
                .ToList();

            // TODO revisit after Oracle 18 upgrade
            // EF will generate unsupported OUTER APPLY in order to get LS Event LOG in a single query
            // To avoid doing that, we'll have to make additional DB call to get lot events and match things in the code
            var soldLotIds = saleLots
                .Where(sl => sl.EMS_ORDER != null)
                .Select(sl => sl.LOTID)
                .ToArray();
            var eventStatusesToQuery = new[] { errorEventStatus, requestedEventStatus };
            var existingLotEvents = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(el =>
                    el.ORDERID != null &&
                    soldLotIds.Contains(el.LOTID) &&
                    el.EVENTTYPE == updEventType &&
                    eventStatusesToQuery.Contains(el.EVENTSTATUS))
                .GroupBy(el => new { el.LOTID, FIXORDERID = el.ORDERID ?? 0 })
                .Select(grp => new { grp.Key, grp })
                .ToDictionary(
                    el => el.Key,
                    el => el.grp
                        .OrderByDescending(e => e.EVENTSTATUS == errorEventStatus)  // ensure error events go first
                        .FirstOrDefault());

            int maxRetries = partnerAPIClient != null ?
                partnerAPIClient.GetMaxApiRetries() :
                PartnerAPIClient.DEFAULT_MAX_RETRIES;

            foreach (var saleLot in saleLots)
            {
                decimal fixOrderId = saleLot.EMS_ORDER?.FIXORDERID ?? 0;
                if (existingLotEvents.TryGetValue(new { saleLot.LOTID, FIXORDERID = fixOrderId }, out EMS_LONG_SHARES_EVENT_LOG lsEventLog))
                {
                    // skip processing sale transaction if update event log is in Error state. See TODO above for ways to simplify this contraption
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
                        NUMBEROFSHARES = saleLot.SHARESFILLED.GetValueOrDefault(0),
                        ORDERID = fixOrderId,
                        TRANSFERDATETIME = null,
                        LASTMODUSERID = 0,
                        RETRYCOUNT = 0,
                    };
                    CreateLongSharesEventLog(saleLot.EMS_LONG_SHARES_LOT, lsEventLog);
                }

                if (lsEventLog.RETRYCOUNT > maxRetries)
                {
                    Log.Warn($"Cannot update Lot {lsEventLog.LOTID} trxId {saleLot.TRANSACTIONID} after {maxRetries} retries.");
                    lsEventLog.EVENTSTATUS = errorEventStatus;
                    continue;
                }

                var updLot = new UpdateLotDetails
                {
                    LotId = saleLot.LOTID.ToInt(),
                    Shares = lsEventLog.NUMBEROFSHARES.ToInt(),
                    Lot = saleLot.EMS_LONG_SHARES_LOT,
                    OrderId = saleLot.ORDERID.GetValueOrDefault().ToInt()
                };
                updateLotRequests.Add(updLot);
            }
            context.SaveChanges();

            if (!updateLotRequests.Any() || partnerAPIClient == null)
            {
                return result;
            }

            // TODO separate concerns!
            try
            {
                // Map order to sold lots on partner side (tda)
                SendUpdateLotRequestsAndLogResponse(partnerAPIClient, updateLotRequests);

                // Complete sales
                List<decimal> saleIds = updateLotRequests.Select(ul => (decimal)ul.OrderId).Distinct().ToList();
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
            try
            {
                var lotUpdateManager = new LotUpdateManager();

                GenerateLotsFromFilledOptionExerciseOrders();
                ProcessFinishedLotSaleOrders(lotUpdateManager);

                // enqueue batch UpdateLots job for each company
                lotUpdateManager.EnqueueUpdates();
            }
            catch (Exception ex)
            {
                Log.Error($"Hangfire: Unexpected exception", ex);
            }
        }

        public void LotSaleOrdersSplitDayAndCancelExpired()
        {
            try
            {
                var lotUpdateManager = new LotUpdateManager();

                SplitPartiallyFilledLotSaleOrders(lotUpdateManager);
                CancelExpiredLotSaleOrders(lotUpdateManager);

                // enqueue batch UpdateLots job for each company
                lotUpdateManager.EnqueueUpdates();
            }
            catch (Exception ex)
            {
                Log.Error($"Hangfire: Unexpected exception", ex);
            }
        }

        public ISaveResult CreateLot(int companyId, int equityHolderId, int sourceId, string sourceEvent)
        {
            string featureCode = _featureCodeEnumTranslator.TranslateFeatureCode(FeatureCode.LongShares);
            bool isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureCode, companyId).Enabled;

            // Check if Long shares feature is enabled.
            if (!isFeatureEnabledResult)
            {
                return new SaveResult()
                {
                    RecordsChanged = 0
                };
            }

            // Check if participant has account number
            var brokerId = GetBrokerId(companyId);
            var accountNumber = GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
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
                    return (CreateLotForOptionExercise(companyId, equityHolderId, sourceId, sourceEvent));
                default:
                    result.Errors.Add($"Unsupported value for sourceEvent - {sourceEvent}");
                    return result;
            }
        }

        public ILotSaleReviewResult GetLotSaleReviewData(LotSaleRequestDto dto, int companyId, int equityHolderId)
        {
            string ticker = GetTickerSymbol(companyId);
            int brokerId = GetBrokerId(companyId);
            string accountNumber = GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
            return GetLotSaleReviewData(dto, companyId, equityHolderId, ticker, accountNumber);
        }

        public ILotSaleSubmittedResult SubmitLotSale(LotSaleRequestDto dto, string suid, int companyId, int equityHolderId, int userId, string webserviceHost)
        {
            string ticker = GetTickerSymbol(companyId);
            int brokerId = GetBrokerId(companyId);
            EquityHolderAccountAndAdvisorId accountAndAdvisor = GetAccountNumberAndAdvisorId(brokerId, equityHolderId);

            var review = GetLotSaleReviewData(dto, companyId, equityHolderId, ticker, accountAndAdvisor.AccountNumber);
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
            List<EMS_LONG_SHARES_TRANSACTION> sales = new List<EMS_LONG_SHARES_TRANSACTION>();
            foreach (LongSharesSaleLot ls in review.LotsToReview)
            {
                var saleTrx = new EMS_LONG_SHARES_TRANSACTION
                {
                    LOTID = ls.lotid,
                    ORDERID = null,
                    DATETIMECREATED = saleDate,
                    STATUS = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Created),
                    SHARESREQUESTED = ls.sharesToSell,
                    SHARESFILLED = null,
                    SALEPRICE = null,
                    FULFILLDATETIME = null,
                    LASTMODDATETIME = saleDate,
                    LASTMODUSERID = userId,
                };
                CreateLongShareTransaction(saleTrx, LSTransactionType.Sale);
                sales.Add(saleTrx);
            }
            context.SaveChanges();

            // create and submit fix order
            decimal securityId = review.LotsToReview.Select(ls => ls.securityid.GetValueOrDefault()).FirstOrDefault();
            int fixBrokerId = GetFixBrokerId(brokerId);
            decimal totalSharesToSell = review.LotsToReview.Sum(ls => ls.sharesToSell);
            (decimal? orderId, IEnumerable<string> errors) = CreateFixOrderForLotSale(
                webserviceHost,
                securityId,
                totalSharesToSell,
                dto.limitPrice,
                dto.orderType,
                saleDate,
                suid,
                brokerId,
                fixBrokerId,
                accountAndAdvisor.AdvisorId,
                ticker,
                accountAndAdvisor.AccountNumber,
                companyId,
                equityHolderId,
                userId);

            string saleStatus = errors.Any() ?
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Cancelled) :
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);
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

        public bool HasCashBalance(int companyId, int equityHolderId, int exerciseId)
        {
            var ticker = GetTickerSymbol(companyId);
            var brokerId = GetBrokerId(companyId);
            var accountNumber = GetAccountNumberAndAdvisorId(brokerId, equityHolderId).AccountNumber;
            var partnerId = Convert.ToInt32(GetPartner(companyId).PARTNERID);
            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partnerId);
            var client = new PartnerAPIClient(partnerDictionary);
            var totalCost = GetTotalFeesForExercise(companyId, exerciseId, equityHolderId);

            if (totalCost == null)
            {
                return false;
            }

            var hasCashBalance = false;
            try
            {
                var response = client.GetAccountBalanceAndPositionsAsync(accountNumber, ticker).Result;
                hasCashBalance = response != null && response.CashBalance > 0 && response.CashBalance >= totalCost;
            }
            catch (Exception exception)
            {
                Log.Error("An error occurred attempting to check account cash balance and positions", exception);
            }

            return hasCashBalance;
        }

        public bool HasActiveLots(int companyId, int equityholderId, int sourceId)
        {
            int lotCount = 0;
            try
            {
                IEnumerable<LotStatus> statusFilter = new[] { LotStatus.Queued, LotStatus.Pending, LotStatus.Active };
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
                Log.Error("An error occurred attempting to check if there are active lots associated to the sourceId", exception);
            }
            return (lotCount > 0) ? true : false;
        }
        #endregion

        #region Public non-interface methods
        public decimal CalculateSharesAvailableForSale(
            decimal lotShares,
            decimal sharesTransferedInto,
            decimal sharesSold,
            decimal sharesPendingSale,
            decimal sharesTransferedOut)
        {
            return (lotShares + sharesTransferedInto) - (sharesSold + sharesPendingSale + sharesTransferedOut);
        }

        public decimal CalculateSharesSoldOrTransfered(decimal lotShares, decimal sharesTransferedOut)
        {
            return lotShares + sharesTransferedOut;
        }

        public LotTransactionSummary CategorizeLSTransactionShares(List<LotTransaction> transactions)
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
        private bool CheckAccountSharesBalance(int companyId, string accountNumber, string tickerSymbol,
            decimal totalRequestedShares)
        {
            var partnerId = Convert.ToInt32(GetPartner(companyId).PARTNERID);
            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partnerId);
            var client = new PartnerAPIClient(partnerDictionary);

            BalanceAndPositions response = null;

            try
            {
                response = client.GetAccountBalanceAndPositionsAsync(accountNumber, tickerSymbol).Result;
            }
            catch (Exception exception)
            {
                Log.Error("An error occurred attempting to check account balance and positions", exception);
            }

            return response != null && response.Securities.Any() &&
                   response.Securities.Sum(s => s.Quantity) >= totalRequestedShares;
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

        private List<Holding> QueryHoldings(int companyId, int equityHolderId, int roleId)
        {
            var longShares = this.GetLongSharesRaw(companyId, roleId, equityHolderId, null);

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

        private int CreateLongSharesEventLog(EMS_LONG_SHARES_LOT lot, EMS_LONG_SHARES_EVENT_LOG lsEventLog)
        {
            int result = 0;

            try
            {
                var key = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_LONG_SHARES_EVENT_LOG.NEXTVAL FROM DUAL");
                lsEventLog.EVENTID = key.FirstOrDefault();
                lsEventLog.EVENTDATE = DateTime.Now;
                lsEventLog.LOTID = lot.LOTID;
                lsEventLog.DATEACQUIRED = lot.LOTDATE.Value;
                lsEventLog.LASTMODDATETIME = DateTime.Now;

                if (lsEventLog.EVENTTYPE == _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit))
                {
                    if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise))
                    {
                        var taxpaymentmethod = _taxEnumTranslator.TranslateTaxPaymentMethod(lot.BS__EMS_STOCK_OPTION_EXERCISE.TAXPAYMENTMETHOD ?? "");
                        var grantpaymentmethod = _awardEnumTranslator.TranslateAwardPaymentMethod(lot.BS__EMS_STOCK_OPTION_EXERCISE.GRANTPRICEPAYMENTMETHOD ?? "");
                        var isWTC = (taxpaymentmethod == TaxPaymentMethod.WithholdToCover || grantpaymentmethod == AwardPaymentMethod.WithholdToCover);

                        lsEventLog.NUMBEROFSHARES = (isWTC) ? lot.NUMBEROFSHARES.Value : lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESEXERCISED;
                    }
                    else if (lot.ACQUISITIONSOURCE == _lsEnumTranslator.TranslateLotSource(LotSource.RSRelease))
                    {
                        lsEventLog.NUMBEROFSHARES = lot.EMS_RS_TAXABLE_EVENT.SHARESTAXED.Value;
                    }
                    else
                    {
                        lsEventLog.NUMBEROFSHARES = lot.NUMBEROFSHARES.Value;
                    }

                    lsEventLog.COSTBASIS = lot.COSTBASIS.Value;
                    lsEventLog.TAXFUNDAMOUNT = GetTaxFundingAmount(lot);
                    lsEventLog.EXERCISEFUNDAMOUNT = GetExerciseFundingAmount(lot);
                    lsEventLog.PURCHASESOURCE = lsEventLog.TAXSOURCE = GetTaxSource(lot);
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
            RSSalesConfResult.Result = (resultDetail.Count == 0) ? (int)ResultCodes.SUCCESSFUL : (resultDetail.Contains((int)ConfirmationError.UNKNOWN) ? (int)ResultCodes.INTERNAL_SERVER_ERROR : (int)ResultCodes.BAD_REQUEST);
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
            var brokerId = brokerRelation.DefaultBrokerId.GetValueOrDefault(brokerRelation.FixBrokerId.GetValueOrDefault());
            return brokerId;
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
            int maxRetries = partnerApiClient.GetMaxApiRetries();
            // Process queued shares deposit items
            foreach (var entity in entities)
            {
                // Process if retry count is less than MAXRETRYCOUNT
                if (entity.RETRYCOUNT < maxRetries)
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
            }
            context.SaveChanges();
            SendSharesDepositRequests(partnerApiClient, companyId, depositRequests);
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
                    transactions = x.Transactions,

                    // calculated in memory
                    availableshares = 0,
                    sharesPending = 0,
                    sharessold = 0,
                    sharesSoldOrTransfered = 0,
                    transferInPartner = 0,
                    transferOutPartner = 0,
                    sourceid = null,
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
                dto.availableshares = this.CalculateSharesAvailableForSale(
                    dto.numberofshares,
                    dto.transferInPartner,
                    dto.sharessold,
                    dto.sharesPending,
                    dto.transferOutPartner);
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
                    offeringPeriodId = (int?)x.qry.OfferingPeriodId,
                    grantNumber = x.qry.GrantNumber,
                    grantId = (int?)x.qry.GrantId,
                    awardNumber = x.qry.AwardNumber,
                    awardId = (int?)x.qry.AwardId,
                    exerciseId = (int?)x.qry.Lot.EXERCISEID,
                    brokerId = x.brokerId,
                    transactions = x.qry.Transactions,

                    lotstatus = null,
                    salerestrictiontype = null,
                    salerestrictiondate = null,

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

            if (lotDetails.brokerId.HasValue && lotDetails.equityHolderId.HasValue)
            {
                lotDetails.tdaaccount = this.GetAccountNumberAndAdvisorId(
                    (int)lotDetails.brokerId.Value, lotDetails.equityHolderId.Value)
                    .AccountNumber;
            }

            var sum = CategorizeLSTransactionShares(lotDetails.transactions.ToList());
            lotDetails.sharessold = sum.Sold;
            lotDetails.sharesPending = sum.PendingSale;
            lotDetails.transferOutPartner = sum.TransferedOutPartner;
            lotDetails.transferInPartner = sum.TransferedIntoPartner;

            lotDetails.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(lotDetails.sharessold, lotDetails.transferOutPartner);
            lotDetails.availableshares = this.CalculateSharesAvailableForSale(lotDetails.numberofshares,
                lotDetails.transferInPartner,
                lotDetails.sharessold,
                lotDetails.sharesPending,
                lotDetails.transferOutPartner);

            var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            if (lotDetails.status != activeLotStatus)
            {
                lotDetails.sharesPending = lotDetails.availableshares;
                lotDetails.availableshares = 0;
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
                        ShareElectionMethod = x.exercise.SHAREELECTION ?? r.SHAREELECTION ?? null,
                        Transactions = x.lot.EMS_LONG_SHARES_TRANSACTION
                            .Select(t => transactionProjector.Invoke(t))
                    }
                )
                .Where(x => x.Lot.COMPANYID == companyId && (equityHolderId == null || x.Lot.EQUITYHOLDERID == equityHolderId) &&
                            (x.ShareElectionMethod == null || !x.ShareElectionMethod.Equals(sellAllMethodValue)) &&
                            (!statusValues.Any() || statusValues.Contains(x.Lot.STATUS.ToUpper())));
            return lotWithMeta;
        }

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
                salePrice = trx.SALEPRICE
            };
            return exp;
        }

        private void ProcessQueuedRSSaleItems(PartnerAPIClient partnerApiClient, int companyId)
        {
            var rsReleaseRequests = new List<RSReleaseRequest>();
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale);
            var pendingLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Pending);
            int maxRetries = partnerApiClient.GetMaxApiRetries();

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
                if (entity.RETRYCOUNT < maxRetries)
                {
                    // Get the Broker Id
                    var brokerId = GetBrokerId(entity.EMS_LONG_SHARES_LOT.COMPANYID.ToInt());
                    if (brokerId > 0)
                    {
                        var rsReleaseReq = new RSReleaseRequest();
                        rsReleaseReq.LotId = entity.LOTID.ToInt();
                        rsReleaseReq.SaleAmount = entity.SALEAMOUNT;
                        rsReleaseReq.SaleAmountUnits = entity.SALEAMOUNTUNITS;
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
            rsSaleRequests.processReleases = true;
            rsSaleRequests.releases = rsReleaseRequests;

            // Send RS Sale Requests
            SendRSSaleRequests(partnerApiClient, rsSaleRequests);
        }

        private void SendRSSaleRequests(PartnerAPIClient partnerApiClient, RSSaleRequests rsSaleRequests)
        {
            if (rsSaleRequests == null || !rsSaleRequests.releases.Any())
            {
                Log.Warn("Unable to send RS Sale request. rsSaleRequests is null or empty");
                return;
            }

            // Send RS Sale Requests
            List<RSSaleResponse> rsSaleResponse = null;
            try
            {
                var rsSaleResponseTask = partnerApiClient.SendRSSaleRequestAsync(rsSaleRequests);
                rsSaleResponseTask.Wait();
                rsSaleResponse = rsSaleResponseTask.Result;
            }
            catch (Exception exception)
            {
                Log.Error("An error occurred attempting to send RS Sale request", exception);
            }

            if (rsSaleResponse == null)
            {
                Log.Warn("Unable to send RS Sale request. Bad API response");
                return;
            }

            // Update the RS Sale Request event status to 'Requested'
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.RSSale);

            foreach (RSSaleResponse r in rsSaleResponse)
            {
                var entity = context.EMS_LONG_SHARES_EVENT_LOG
                    .Where(t =>
                        t.LOTID == r.LotId &&
                        t.EVENTSTATUS == lotEventStatus &&
                        t.EVENTTYPE == lotEventType)
                    .FirstOrDefault();

                if (entity == null)
                {
                    continue;
                }

                var eventId = entity.EVENTID;

                entity.EVENTSTATUS = (r.Result == (int)ResultCodes.SUCCESSFUL) ?
                    _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested) :
                    _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
                entity.LASTMODDATETIME = DateTime.Now;

                bool hasErrorDetails = r.ResultDetail != null && r.ResultDetail.Any();
                if (r.Result != (int)ResultCodes.SUCCESSFUL)
                { 
                    if (hasErrorDetails)
                    {
                        r.ResultDetail.ForEach(e =>
                        {
                            // Add the resultdetails into the ems_long_shares_event_error
                            CreateLongSharesEventError(r.LotId, eventId.ToInt(), e);
                        });
                    }
                    else
                    {
                        CreateLongSharesEventError(r.LotId, eventId.ToInt(), (int)ConfirmationError.UNKNOWN);
                    }
                }
                context.SaveChanges();
            }
        }

        private IEnumerable<LotTransactionDetails> GetLotTransactionDetailsRaw(int lotId, int equityHolderId)
        {
            string saleTrx = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var processedSales = new[]
            {
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed),
                _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold)
            };

            return context.EMS_LONG_SHARES_LOTS.AsNoTracking()
                .Where(lot => lot.EQUITYHOLDERID == equityHolderId && lot.LOTID == lotId)
                .SelectMany(lot => lot.EMS_LONG_SHARES_TRANSACTION)
                .Where(trx => trx.TRANSACTIONTYPE == saleTrx && processedSales.Contains(trx.STATUS))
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
                        decimal totalSharesConfirmed = GetTotalSharesConfirmed(d.LotId, _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit), _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Confirmed));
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

        private void UpdateLotStatus(int lotId, string lotStatus)
        {
            var lot = context.EMS_LONG_SHARES_LOTS.Where(l => l.LOTID == lotId).FirstOrDefault();
            if (lot == null) { return; }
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
            return await partnerApiClient.SendUpdateLotsRequestAsync(updLotsRequests);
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
            if (depositRequests == null || !depositRequests.Any())
            {
                Log.Warn("Unable to send shares deposit request. depositRequests is null or empty");
                return;
            }

            var sharesDepositRequests = new SharesDepositRequests
            {
                deposits = depositRequests
            };

            // Send Shares Deposit Requests
            List<DepositResponse> depositResponse = null;
            try
            {
                var depositResponseTask = partnerApiClient.SendDepositRequestAsync(sharesDepositRequests);
                depositResponseTask.Wait();
                depositResponse = depositResponseTask.Result;
            }
            catch (Exception exception)
            {
                Log.Error("An error occurred attempting to send share deposit request", exception);
            }

            if (depositResponse == null)
            {
                Log.Warn("Unable to send shares deposit request. Bad API response");
                return;
            }

            // Update the Deposit Request event status to 'Requested'
            var depositLotIds = new List<decimal>();
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.Deposit);

            foreach (DepositResponse d in depositResponse)
            {
                var entity = context.EMS_LONG_SHARES_EVENT_LOG
                    .Where(t =>
                        t.LOTID == d.LotId &&
                        t.EVENTSTATUS == lotEventStatus &&
                        t.EVENTTYPE == lotEventType)
                    .FirstOrDefault();

                if (entity == null)
                {
                    continue;
                }

                var eventId = entity.EVENTID;

                entity.EVENTSTATUS = (d.Result == (int)ResultCodes.SUCCESSFUL) ?
                    _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Requested) :
                    _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Queued);
                entity.LASTMODDATETIME = DateTime.Now;

                bool hasErrorDetails = d.ResultDetail != null && d.ResultDetail.Any();
                if (d.Result == (int)ResultCodes.SUCCESSFUL && !hasErrorDetails)
                {
                    UpdateLotStatus(entity.LOTID.ToInt(), _lsEnumTranslator.TranslateLotStatus(LotStatus.Pending));
                    // Add the lotid of the successful Deposit Request to depositLotIds 
                    depositLotIds.Add(entity.LOTID);
                }
                else
                {
                    if (hasErrorDetails)
                    {
                        d.ResultDetail.ForEach(e =>
                        {
                            // Add the resultdetails into the ems_long_shares_event_error
                            CreateLongSharesEventError(d.LotId, eventId.ToInt(), e);
                        });
                    }
                    else
                    {
                        CreateLongSharesEventError(d.LotId, eventId.ToInt(), (int)ConfirmationError.UNKNOWN);
                    }
                }
                context.SaveChanges();
            }

            // TODO Separate concerns
            if (depositLotIds.Count > 0)
            {
                //Update TDA Lots
                UpdateLots(companyId, depositLotIds);
            }
        }

        private void CreateLongSharesEventError(int lotId, int eventId, int errorCode)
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

        private void UpdateSaleStatus(List<decimal> orderIds)
        {
            var lotEventType = _lsEnumTranslator.TranslateLotEventType(LotEventType.UpdateLot);
            var lotEventStatus = _lsEnumTranslator.TranslateLotEventStatus(LotEventStatus.Completed);
            var saleTrxType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var updateLotEvents = context.EMS_LONG_SHARES_EVENT_LOG
                .Where(el => el.EVENTTYPE == lotEventType && el.EVENTSTATUS == lotEventStatus);

            var salesToUpdate = context.EMS_LONG_SHARES_TRANSACTIONS
                .Where(t => t.TRANSACTIONTYPE == saleTrxType && orderIds.Contains(t.ORDERID ?? 0))
                .LeftJoin(
                    updateLotEvents,
                    trx => trx.LOTID,
                    el => el.LOTID,
                    (trx, el) => new
                    {
                        trx,
                        hasUpdateRecord = el != null
                    })
                .GroupBy(x => x.trx.ORDERID)
                .Where(grp => grp.All(x => x.hasUpdateRecord))
                .SelectMany(grp => grp.Select(x => x.trx))
                .Distinct()
                .ToList();

            var saleStatusComplete = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
            foreach (EMS_LONG_SHARES_TRANSACTION sale in salesToUpdate)
            {
                sale.STATUS = saleStatusComplete;
            }
        }

        private SaveResult CreateLotForOptionExercise(int companyId, int equityHolderId, int sourceId, string sourceEvent)
        {
            var result = new SaveResult();

            try
            {
                // Retrieve the needed information
                var exerciseData = context.BS__EMS_STOCK_OPTION_EXERCISES.AsNoTracking()
                    .Include(soe => soe.BS__EMS_OPTION_GRANT)
                    .Include(soe => soe.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN)
                    .Include(soe => soe.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER)
                    .LeftJoin(context.EMS_LONG_SHARES_LOTS,
                          ex => ex.EXERCISEID,
                          lot => lot.EXERCISEID,
                          (ex, lot) => new
                          {
                              lot,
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
                              prohibitLotCreation = ex.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.PROHIBITOPTIONLONGSHARES,
                              optionTypeCode = ex.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                              securityId = ex.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.SECURITYID
                          })
                    .Where(ex => ex.companyId == companyId
                              && ex.equityHolderId == equityHolderId
                              && ex.exerciseId == sourceId)
                    .FirstOrDefault();

                if (exerciseData == null)
                {
                    result.Errors.Add("Failed to create lot.  Requested exercise data not found.");
                    return result;
                }

                // Check if lot creation is prohibited for the participant
                if (exerciseData.prohibitLotCreation.Equals("Y"))
                {
                    result.Errors.Add("Lot creation is not allowed for the participant.");
                    return result;
                }

                // Do not create/update lot for Option Type Code = 'CSAR'
                // or exercise status not in ['T' (Transacted), 'S' (Settled)]
                string[] allowedExerciseStatus = new string[]
                {
                    _exerciseEnumTranslator.TranslateExerciseStatus(ExerciseStatus.Transacted),
                    _exerciseEnumTranslator.TranslateExerciseStatus(ExerciseStatus.Settled)
                };
                if (exerciseData.optionTypeCode == "CSAR"
                || !allowedExerciseStatus.Contains(exerciseData.status))
                {
                    return result;
                }

                /* Compute for net shares */
                var netshares = exerciseData.sharesExercised - exerciseData.sharesSwapTotal - exerciseData.sharesWhTotal;

                // Check if lot is already created.
                int lotId = 0;
                if (exerciseData.lot != null && exerciseData.lot.LOTID > 0)
                {
                    // Update Existing Lot
                    lotId = exerciseData.lot.LOTID.ToInt();
                    exerciseData.lot.NUMBEROFSHARES = netshares;
                    exerciseData.lot.COSTBASIS = exerciseData.marketPrice;
                    exerciseData.lot.LASTMODUSERID = exerciseData.lastModUserId;
                    exerciseData.lot.LASTMODDATETIME = DateTime.Now;
                }
                else
                {
                    // Create a new lot
                    lotId = AddLot(new EMS_LONG_SHARES_LOT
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
                    }).ToInt();
                }
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(lotId);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("Failed to create lot for option exercise for exerciseId {0}", sourceId), ex);
                result.Errors.Add($"Failed to create lot for option exercise for exerciseId - {sourceId}");
            }
            return result;
        }

        private decimal CreateLongShareTransaction(EMS_LONG_SHARES_TRANSACTION trx, LSTransactionType trxType)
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

        private decimal AddLot(EMS_LONG_SHARES_LOT lot)
        {
            var lotId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_lotid.nextval from dual").FirstOrDefault();
            lot.LOTID = lotId;
            lot.LASTMODDATETIME = DateTime.Now;
            context.EMS_LONG_SHARES_LOTS.Add(lot);
            return lotId;
        }

        private string GetTaxSource(EMS_LONG_SHARES_LOT lot)
        {
            string taxSource = _lsEnumTranslator.TranslateTaxSource(string.Empty);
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

            var eqHolderLots = this.GetLongSharesRaw(companyId, 2, equityHolderId, new[] { LotStatus.Active })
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

            decimal totalSharesToSell = lotSales.Sum(ls => ls.RequestedShares);
            var hasBalance = CheckAccountSharesBalance(
                companyId,
                accountNumber,
                ticker,
                totalSharesToSell);
            if (!hasBalance)
            {
                return new LotSaleReviewResult(LOT_SALE_SHARES_BALANCE_ERR);
            }

            // get market price for a ticker
            double marketPrice = GetCurrentMarketPrice(ticker);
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
                        transferOutPartner = l.Lot.transferOutPartner,
                        sharesPending = l.Lot.sharesPending
                    }).ToList()
            };
        }

        private (decimal? orderId, IEnumerable<string> errors) CreateFixOrderForLotSale(
            string webserviceHost,
            decimal securityId,
            decimal numberOfShares,
            decimal? limitPrice,
            SaleOrderType orderType,
            DateTime orderDate,
            string suid,
            decimal brokerId,
            decimal fixBrokerId,
            decimal? advisorId,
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
            if (advisorId.GetValueOrDefault() < 1)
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

            var lsTransactionTypeCode = _transactionEnumTranslator.TranslateOrderTransactionTypeCode(OrderTransactionTypeCode.LongSharesSale);

            var newOrder = new EMS_ORDER
            {
                // pre-req
                ORDERID = orderId,
                ORDEREXPIRATIONDATE = orderExpirationDate,
                ORDSEQUENCENO = orderSeqNo,
                // Hardcoded Values
                ORDERTYPEID = 1,        // FIX
                TRANSACTIONTYPECODE = lsTransactionTypeCode,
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
                fixBrokerId,
                accountNumber,
                ticker,
                numberOfShares,
                limitPrice.GetValueOrDefault(),
                orderExpirationDate,
                fixOrder,
                fixTime,
                FixTransactionType.X,       // ONLY E, R and X are allowed in the db!
                string.Empty);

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
            if (CompanyIdToPartnerId == null || !CompanyIdToPartnerId.Any()) return;

            var start = starting ?? DateTime.Today;
            var end = ending ?? DateTime.Now;
            var settled = _exerciseEnumTranslator.TranslateExerciseStatus(ExerciseStatus.Settled);
            var transacted = _exerciseEnumTranslator.TranslateExerciseStatus(ExerciseStatus.Transacted);

            var orderFilled = _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Filled, useOracleCode: true);

            //TODO: Only include if equity holder has an account number (ems_participant_advisor)
            var missingLotData = context.BS__EMS_STOCK_OPTION_EXERCISES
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
                    ORDERID = x.parentOrder == null ? x.order.ORDERID : x.parentOrder.ORDERID
                }).ToList();

            if (!missingLotData.Any()) return;

            decimal? lotId = null;
            decimal? transactionId = null;
            var lotSource = _lsEnumTranslator.TranslateLotSource(LotSource.OptionExercise);
            var lotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Created);
            int? orderId = null;
            IsFeatureEnabledResult result;
            var soldStatus = _lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Sold);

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

                        transactionId = CreateLongShareTransaction(new EMS_LONG_SHARES_TRANSACTION
                        {
                            DATETIMECREATED = DateTime.Now,
                            FULFILLDATETIME = datum.TRANSACTIONDATETIME ?? DateTime.Now,
                            LOTID = lotId.Value,
                            ORDERID = datum.ORDERID,
                            SALEPRICE = datum.FILLEDPRICE,
                            SHARESFILLED = datum.FILLEDQUANTITY,
                            SHARESREQUESTED = datum.FILLEDQUANTITY,
                            STATUS = soldStatus
                        }, LSTransactionType.Sale);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(string.Format("Hangfire: Unable to generate long share lot and/or lot sale transaction for order (Order ID: {0}, Lot ID: {1}, Transaction ID {2})",
                        orderId.HasValue ? orderId.Value.ToString() : "null", lotId.HasValue ? lotId.Value.ToString() : "null", transactionId.HasValue ? transactionId.Value.ToString() : "null"), ex);
                }
            }
            context.SaveChanges();
        }

        private void ProcessFinishedLotSaleOrders(LotUpdateManager lotUpdateManager)
        {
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
                .Select(x => x.ORDERID.Value).Distinct()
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
                    if (lotSaleInfo.FillAmount > 0)
                    {
                        //Order has a unreconciled filled quantity
                        DivvyFilledShares(lotUpdateManager, lotSaleInfo, currentOrderStatus == OrderStatus.Cancelled ? CancelCreateContext.Cancel : CancelCreateContext.None);
                    }

                    if (currentOrderStatus == OrderStatus.Cancelled && lotSaleInfo.SaleRecords != null)
                    {
                        foreach (var sale in lotSaleInfo.SaleRecords.Where(x => transactionStatusCancelPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase) ||
                            transactionStatusPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            sale.LASTMODDATETIME = DateTime.Now;
                            sale.LASTMODUSERID = null;
                            sale.STATUS = transactionStatusCancelled;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"Hangfire: Unable to process lot sales for finished order ID {orderId}", ex);
                }
            }
            context.SaveChanges();
        }

        private void SplitPartiallyFilledLotSaleOrders(LotUpdateManager lotUpdateManager)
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
                    DivvyFilledShares(lotUpdateManager, GetLotSaleInfo(orderId));
                }
                catch (Exception ex)
                {
                    Log.Error($"Hangfire: Unable to perform end of day split of long share sales for order (Order ID: {orderId})", ex);
                }
            }
            context.SaveChanges();
        }

        private void CancelExpiredLotSaleOrders(LotUpdateManager lotUpdateManager)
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
                    CancelLotSaleOrder(lotUpdateManager, GetLotSaleInfo(orderId), -121, ExerciseCancellationReason.OrderExpired);
                }
                catch (Exception ex)
                {
                    Log.Error($"Hangfire: Unable to cancel limit and/or expired order and/or long share sales for order (Order ID: {orderId})", ex);
                }
            }
            context.SaveChanges();
        }

        private void CancelLotSaleOrder(LotUpdateManager lotUpdateManager, LotSaleInfo lotSaleInfo, decimal userId, ExerciseCancellationReason reason)
        {
            if (lotSaleInfo == null)
            {
                throw new ArgumentNullException(nameof(lotSaleInfo));
            }

            var cancelCreateContext = CancelCreateContext.Cancel;
            var transactionStatus = LSTransactionStatus.Cancelled;

            lotSaleInfo.Order.CANCELLATIONREASONID = _exerciseEnumTranslator.TranslateExerciseCancellationReason(reason);
            lotSaleInfo.Order.LASTMODDATETIME = DateTime.Now;
            lotSaleInfo.Order.LASTMODUSERID = userId;
            lotSaleInfo.Order.STATUS = _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Cancelled, useOracleCode: true);

            if (lotSaleInfo.Order.EMS_FIX_ORDER != null)
            {
                //FIX messages are not sent if...
                //   Canceled reason is the order has expired
                //   AND "STOPFIXEXPIRELIMITCANCELORDMSG" is 'Y' (default in 'N')
                var supressFixMessage = reason == ExerciseCancellationReason.OrderExpired
                        && lotSaleInfo.Order.BROKERID.HasValue
                        && "Y".Equals(
                            context.EMS_COMPANY_BROKERS.Where(x => x.COMPANYID == lotSaleInfo.Order.COMPANYID
                                && x.BROKERID == lotSaleInfo.Order.BROKERID.Value).Select(x => x.STOPFIXEXPIRELIMITCANCELORDMSG).FirstOrDefault()
                            , StringComparison.InvariantCultureIgnoreCase);

                var cancelFixResult = CancelFixOrder(lotSaleInfo.Order.EMS_FIX_ORDER, userId, supressFixMessage);

                if (cancelFixResult.Successful)
                {
                    if (cancelFixResult.FixOrderId.HasValue && reason != ExerciseCancellationReason.OrderExpired)
                    {
                        //Pending cancels only occur if a fix message was sent AND the cancel reason is NOT expired
                        lotSaleInfo.Order.STATUS = _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.PendingCancellation, useOracleCode: true);
                        transactionStatus = LSTransactionStatus.CancelPending;
                        cancelCreateContext = CancelCreateContext.CancelPending;
                    }
                }
                else
                {
                    lotSaleInfo.Order.CANCELLATIONREASONID = _exerciseEnumTranslator.TranslateExerciseCancellationReason(ExerciseCancellationReason.SystemError);
                    lotSaleInfo.Order.STATUS = _transactionEnumTranslator.TranslateOrderStatus(OrderStatus.ErroredOut, useOracleCode: true);
                    lotSaleInfo.Order.STATUSMESSAGE = cancelFixResult.Messages;
                }
            }

            if (lotSaleInfo.FillAmount > 0)
            {
                DivvyFilledShares(lotUpdateManager, lotSaleInfo, cancelCreateContext);
            }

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
                        sale.LASTMODUSERID = userId;
                        sale.STATUS = saleStatus;
                    }

                }
                else
                {
                    foreach (var sale in lotSaleInfo.SaleRecords.Where(x => transactionStatusPending.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        sale.LASTMODDATETIME = DateTime.Now;
                        sale.LASTMODUSERID = userId;
                        sale.STATUS = saleStatus;
                    }
                }
            }
        }

        private CancelFixResult CancelFixOrder(EMS_FIX_ORDER fixOrder, decimal userId, bool supressFixMessage = false)
        {
            var result = new CancelFixResult();
            var messages = new Lazy<List<string>>();
            if (fixOrder == null)
            {
                throw new ArgumentNullException(nameof(fixOrder));
            }
            result.Successful = true;
            if (string.IsNullOrWhiteSpace(fixOrder.FIXMESSAGETYPE))
            {
                result.Successful = false;
                messages.Value.Add($"FIX order message type \"{fixOrder.FIXMESSAGETYPE ?? "null"}\" is invalid. Cancellation prohibited.");
            }
            else if (_transactionEnumTranslator.TranslateFixMessageType(fixOrder.FIXMESSAGETYPE) == FixMessageType.OrderCancel)
            {
                result.Successful = false;
                messages.Value.Add($"Cancellation of FIX order message type {fixOrder.FIXMESSAGETYPE} ({nameof(FixMessageType.OrderCancel)}) prohibited.");
            }
            if (string.IsNullOrWhiteSpace(fixOrder.STATUS))
            {
                result.Successful = false;
                messages.Value.Add($"FIX order status \"{fixOrder.FIXMESSAGETYPE ?? "null"}\" is invalid. Cancellation prohibited.");
            }
            else if (_transactionEnumTranslator.TranslateFixOrderStatus(fixOrder.STATUS) == FixOrderStatus.Complete)
            {
                result.Successful = false;
                messages.Value.Add($"Cancellation of FIX order status {fixOrder.STATUS} ({nameof(FixOrderStatus.Complete)}) prohibited.");
            }
            if (fixOrder.BROKERID.HasValue)
            {
                if (string.IsNullOrWhiteSpace(context.EMS_FIX_BROKER_SESSIONS.Where(x => x.BROKERID == fixOrder.BROKERID.Value).Select(x => x.SESSIONID).FirstOrDefault()))
                {
                    result.Successful = false;
                    messages.Value.Add($"FIX session not found for broker ID {fixOrder.BROKERID.Value}. Cancellation prohibited.");
                }
            }
            else
            {
                result.Successful = false;
                messages.Value.Add($"FIX order broker ID is null. Cancellation prohibited.");
            }

            if (!result.Successful)
            {
                result.Messages = string.Join(", ", messages);
                return result;
            }

            if (_transactionEnumTranslator.TranslateFixOrderStatus(fixOrder.STATUS) != FixOrderStatus.Pending && !supressFixMessage)
            {
                result.FixOrderId = context.Database.SqlQuery<decimal>("select seq_ems_fix_order.nextval from dual").FirstOrDefault();
                var newFixOrder = new EMS_FIX_ORDER()
                {
                    ACCOUNTNUMBER = fixOrder.ACCOUNTNUMBER,
                    BROKERID = fixOrder.BROKERID,
                    BROKERNAME = fixOrder.BROKERNAME,
                    COMPANYID = fixOrder.COMPANYID,
                    FIXMESSAGETYPE = _transactionEnumTranslator.TranslateFixMessageType(FixMessageType.OrderCancel),
                    FIXORDERID = result.FixOrderId.Value,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    ORDERID = fixOrder.ORDERID,
                    ORIGINALFIXORDERID = fixOrder.FIXORDERID,
                    //PARTIALFILLEDQUANTITY = fixOrder.FILLEDQUANTITY,
                    PARTIALFILLEDQUANTITY = 0,
                    PARTIALFILLFIRSTFIXORDERID = fixOrder.FIXORDERID,
                    PRICE = fixOrder.PRICE,
                    SESSIONID = fixOrder.SESSIONID,
                    //SHAREQUANTITY = fixOrder.SHAREQUANTITY - fixOrder.FILLEDQUANTITY,
                    SHAREQUANTITY = fixOrder.SHAREQUANTITY,
                    SIDE = _transactionEnumTranslator.TranslateFixSide(FixSide.Sell),
                    STATUS = _transactionEnumTranslator.TranslateFixOrderStatus(FixOrderStatus.Pending),
                    TICKERSYMBOL = fixOrder.TICKERSYMBOL,
                    TRANSACTIONDATETIME = DateTime.Now,
                    TRANSACTIONID = fixOrder.TRANSACTIONID,
                    TRANSACTIONTYPEID = fixOrder.TRANSACTIONTYPEID
                };
                context.EMS_FIX_ORDERS.Add(newFixOrder);
                context.EMS_FIX_ORDER_LOG.Add(new EMS_FIX_ORDER_LOG()
                {
                    ACCOUNTNUMBER = newFixOrder.ACCOUNTNUMBER,
                    BROKERID = newFixOrder.BROKERID,
                    BROKERNAME = newFixOrder.BROKERNAME,
                    COMPANYID = newFixOrder.COMPANYID,
                    FIXMESSAGETYPE = newFixOrder.FIXMESSAGETYPE,
                    FIXORDERID = newFixOrder.FIXORDERID,
                    LASTMODDATETIME = newFixOrder.LASTMODDATETIME,
                    LASTMODUSERID = newFixOrder.LASTMODUSERID,
                    ORIGINALFIXORDERID = newFixOrder.ORIGINALFIXORDERID,
                    PARTIALFILLEDQUANTITY = newFixOrder.PARTIALFILLEDQUANTITY,
                    PARTIALFILLFIRSTFIXORDERID = newFixOrder.PARTIALFILLFIRSTFIXORDERID,
                    PRICE = newFixOrder.PRICE,
                    SEQUENCENUMBER = 1,
                    SESSIONID = newFixOrder.SESSIONID,
                    SHAREQUANTITY = newFixOrder.SHAREQUANTITY,
                    SIDE = newFixOrder.SIDE,
                    STATUS = newFixOrder.STATUS,
                    TICKERSYMBOL = newFixOrder.TICKERSYMBOL,
                    TIMESTAMP = DateTime.Now,
                    TRANSACTIONDATETIME = newFixOrder.TRANSACTIONDATETIME,
                    TRANSACTIONID = newFixOrder.TRANSACTIONID,
                    TRANSACTIONTYPEID = newFixOrder.TRANSACTIONTYPEID
                });
            }
            else
            {
                fixOrder.STATUS = _transactionEnumTranslator.TranslateFixOrderStatus(FixOrderStatus.Complete);
                fixOrder.BROKERSTATUS = "CANCELLED";
                fixOrder.STATUSMESSAGE = "Cancelled";
            }
            return result;
        }

        private void DivvyFilledShares(LotUpdateManager lotUpdateManager, LotSaleInfo saleInfo, CancelCreateContext cancelCreateContext = CancelCreateContext.None)
        {
            if (lotUpdateManager == null)
            {
                throw new ArgumentNullException(nameof(lotUpdateManager));
            }
            if (saleInfo == null)
            {
                throw new ArgumentNullException(nameof(saleInfo));
            }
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
                foreach (var sale in saleInfo.SaleRecords.Where(x => pendingStatus.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase)
                        || cancelPendingStatus.Equals(x.STATUS, StringComparison.InvariantCultureIgnoreCase))
                    .OrderBy(x => x.EMS_LONG_SHARES_LOT.LOTID))
                {
                    if (saleInfo.FillAmount <= 0) break; //No shares left to process

                    lotUpdateManager.Add(saleInfo.Order.COMPANYID, sale.LOTID);
                    sale.FULFILLDATETIME = saleInfo.Order.EMS_FIX_ORDER.TRANSACTIONDATETIME ?? DateTime.Now;
                    sale.LASTMODDATETIME = DateTime.Now;
                    sale.SALEPRICE = saleInfo.Order.EMS_FIX_ORDER.PRICE;
                    sale.STATUS = soldStatus;
                    if (sale.SHARESREQUESTED <= saleInfo.FillAmount)
                    {
                        //Fill amount completely fills sale record (possibly with left overs)
                        sale.SHARESFILLED = sale.SHARESREQUESTED;
                        saleInfo.FillAmount -= sale.SHARESREQUESTED;
                    }
                    else
                    {
                        //Fill amount only fills part of the sale record resulting in a new sale record (split)
                        sale.SHARESFILLED = saleInfo.FillAmount;
                        CreateLongShareTransaction(new EMS_LONG_SHARES_TRANSACTION
                        {
                            DATETIMECREATED = DateTime.Now,
                            LASTMODDATETIME = DateTime.Now,
                            LOTID = sale.LOTID,
                            ORDERID = sale.ORDERID,
                            SHARESREQUESTED = sale.SHARESREQUESTED - saleInfo.FillAmount,
                            STATUS = createdSaleStatus
                        }, LSTransactionType.Sale);
                        saleInfo.FillAmount = 0;
                    }
                }
            }
        }

        private LotSaleInfo GetLotSaleInfo(decimal orderId)
        {
            var saleInfo = new LotSaleInfo();
            var saleType = _lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale).ToUpper();

            saleInfo.SaleRecords = context.EMS_LONG_SHARES_TRANSACTIONS.Where(x => x.ORDERID != null
                    && x.ORDERID == orderId
                    && x.TRANSACTIONTYPE.ToUpper() == saleType)
               .Include(o => o.EMS_ORDER.EMS_FIX_ORDER)
               .Include(l => l.EMS_LONG_SHARES_LOT).ToList();

            if (saleInfo.SaleRecords.Any())
            {
                //Get the order.  All records have the same order so we only need the first (error if not found).
                saleInfo.Order = saleInfo.SaleRecords.FirstOrDefault(x => x.ORDERID == orderId).EMS_ORDER;

                var projector = GetTrxProjector();
                saleInfo.LotTransactionSummary = CategorizeLSTransactionShares(saleInfo.SaleRecords.Select(x => projector.Invoke(x)).ToList());

                if (saleInfo.Order.EMS_FIX_ORDER != null && saleInfo.Order.EMS_FIX_ORDER.FILLEDQUANTITY > 0)
                {
                    //Fill amount is the filled quantity from the order
                    //minus the sum of the shares filled from the associated sale records that are completed
                    saleInfo.FillAmount = saleInfo.Order.EMS_FIX_ORDER.FILLEDQUANTITY - saleInfo.LotTransactionSummary.Sold;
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

        private decimal? GetTotalFeesForExercise(int companyId, int exerciseId, int equityHolderId)
        {
            try
            {
                var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES
                    .Where(ex => ex.EXERCISEID == exerciseId
                              && ex.BS__EMS_OPTION_GRANT.COMPANYID == companyId
                              && ex.BS__EMS_OPTION_GRANT.EQUITYHOLDERID == equityHolderId)
                    .Select(ex => new
                    {
                        TaxPaymentMethod = ex.TAXPAYMENTMETHOD,
                        GrantPaymentMethod = ex.GRANTPRICEPAYMENTMETHOD,
                        TotalGrantPrice = OracleFunctions.F_WRAP_PKG_EXER_EXERCISE_COST(ex.EXERCISEID),
                        TotalTaxesDue = OracleFunctions.F_WRAP_EXER_TAX_AMOUNT(ex.EXERCISEID)
                    })
                    .FirstOrDefault();
                if (exercise != null)
                {
                    string[] qualifiedGrantPaymentMethods = new string[]
                    {
                        _awardEnumTranslator.TranslateAwardPaymentMethod(AwardPaymentMethod.CashCheck),
                        _awardEnumTranslator.TranslateAwardPaymentMethod(AwardPaymentMethod.FromAccount)
                    };

                    string[] qualifiedTaxPaymentMethods = new string[]
                    {
                        _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.CashCheck),
                        _taxEnumTranslator.TranslateTaxPaymentMethod(TaxPaymentMethod.FromAccount)
                    };

                    // TotalExerciseCost is computed as TotalGrantPrice + TotalTaxesDue (See EM.BusinessLogic\Transactions\OptionExercise.cs)
                    // TotalGrantPrice is the same as the ExerciseCost
                    // The formula in the User Story 46742 for Total Cost = Exercise Cost + Taxes;                    
                    // If both GrantPaymentMethod and TaxPaymentMethod is in ('CASH/CHECK', 'FROMACCOUNT')
                    // then return the TotalCost = exercise.TotalGrantPrice + exercise.TotalTaxesDue
                    if (qualifiedGrantPaymentMethods.Contains(exercise.GrantPaymentMethod)
                    && qualifiedTaxPaymentMethods.Contains(exercise.TaxPaymentMethod))
                    {
                        return (exercise.TotalGrantPrice + exercise.TotalTaxesDue);
                    }
                    // If GrantPaymentMethod is in ('CASH/CHECK', 'FROMACCOUNT'),
                    // but the TaxPaymentMethod is not in ('CASH/CHECK', 'FROMACCOUNT')
                    // Total Cost = exercise.TotalGrantPrice
                    else if (qualifiedGrantPaymentMethods.Contains(exercise.GrantPaymentMethod)
                         && !qualifiedTaxPaymentMethods.Contains(exercise.TaxPaymentMethod))
                    {
                        return exercise.TotalGrantPrice;
                    }
                    // If TaxPaymentMethod is in ('CASH/CHECK', 'FROMACCOUNT'),
                    // but the GrantPaymentMethod is not in ('CASH/CHECK', 'FROMACCOUNT')
                    // Total Cost = exercise.TotalTaxesDue
                    else if (qualifiedTaxPaymentMethods.Contains(exercise.TaxPaymentMethod)
                         && !qualifiedGrantPaymentMethods.Contains(exercise.GrantPaymentMethod))
                    {
                        return exercise.TotalTaxesDue;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred when getting the exercise record.", ex);
            }
            return null;
        }

        private void RecalculateAvailableShares(IEnumerable<LongSharesLot> lots)
        {
            if (lots == null || !lots.Any())
            {
                return;
            }
            var activeLotStatus = _lsEnumTranslator.TranslateLotStatus(LotStatus.Active);
            foreach (var dto in lots)
            {
                if (dto.status != activeLotStatus)
                {
                    dto.sharesPending = dto.availableshares;
                    dto.availableshares = 0;
                }
            }
        }

        private int GetFixBrokerId(int brokerId)
        {
            var broker = _brokerRepository.GetBrokerById(brokerId);
            bool useBranchBrokerId = !string.IsNullOrEmpty(broker?.CorporateOrBranchFlag) &&
                "B".Equals(broker.CorporateOrBranchFlag, StringComparison.InvariantCultureIgnoreCase);
            return useBranchBrokerId ? broker.CorporateBrokerageId : brokerId;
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
        #endregion

        private class UpdateLotDetails : UpdateLotTdaDto
        {
            public EMS_LONG_SHARES_LOT Lot { get; set; }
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
            public IEnumerable<LotTransaction> Transactions { get; set; }
        }

        private class XIgnieCredentials
        {
            public string USERNAME { get; set; }
            public string PASSWORD { get; set; }
        }

        private class EquityHolderAccountAndAdvisorId
        {
            public string AccountNumber { get; set; }
            public decimal? AdvisorId { get; set; }
        }

        private class LotSaleInfo
        {
            public EMS_ORDER Order { get; set; }
            public List<EMS_LONG_SHARES_TRANSACTION> SaleRecords { get; set; }
            public LotTransactionSummary LotTransactionSummary { get; set; }
            public decimal FillAmount { get; set; }
        }

        private enum CancelCreateContext
        {
            None,
            Cancel,
            CancelPending
        }

        private class LotUpdateManager
        {
            private Dictionary<decimal, List<decimal>> CompanyLots { get; set; }

            public LotUpdateManager()
            {
                CompanyLots = new Dictionary<decimal, List<decimal>>();
            }

            public void Add(decimal companyId, decimal lotId)
            {
                if (companyId <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
                }
                if (lotId <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(lotId), "Argument must be greater than zero.");
                }
                List<decimal> lots;
                if (CompanyLots.ContainsKey(companyId))
                {
                    lots = CompanyLots[companyId];
                }
                else
                {
                    lots = new List<decimal>();
                    CompanyLots.Add(companyId, lots);
                }
                if (!lots.Contains(lotId))
                {
                    lots.Add(lotId);
                }
            }

            public void EnqueueUpdates()
            {
                foreach (var keyValue in CompanyLots)
                {
                    BackgroundJob.Enqueue<ILongSharesRepository>(r => r.UpdateLots(keyValue.Key, keyValue.Value));
                }
            }
        }
    }
}
