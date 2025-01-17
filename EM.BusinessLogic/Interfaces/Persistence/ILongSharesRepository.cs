using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.DTO.LongShares;
using Hangfire;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ILongSharesRepository
    {
        SharesDepositConfirmedResponse SharesDepositConfirmed(int userId, SharesDepositConfirmed bo);
        LotDetails GetLotDetail(int companyId, string accountNumber, int roleId);
        TransferIntoOrOutOfLotResponse TransactWithLot(int companyId, int userId, Lot bo);
        List<LongShare> GetEquityHolderLongshares(int equityHolderId);
        RSSalesConfirmationResponse RSSalesConfirmation(int userId, RSSalesConfirmationRequests bo);
        [Queue(JobNames.EMQueueId)]
        void QueueLotsForProcessing();
        List<LongSharesLot> GetLongShares(int companyId, int roleId);
        LongSharesLotDetail GetLongSharesLotDetail(int companyId, int roleId, int lotId);
        GetLongSharesForEquityHolderResult GetLongSharesForEquityHolder(int companyId, int roleId, int equityHolderId, string[] statusFilter = null);
        LongSharesLotDetail GetLongSharesDetailForEquityHolder(int companyId, int roleId, int equityHolderId, int lotId);
        bool CompleteSoldLongShareSales(decimal companyId, List<decimal> lotIds);
        ISaveResult CreateSharesDepositRequest(int companyId, List<decimal> lotIds, bool IsBackgroundJob);
        IEnumerable<LotTransactionDetails> GetLotTransactions(int lotId, int equityHolderId, int companyId);
        [Queue(JobNames.EMQueueId)]
        void CheckOrderAndUpdateSaleStatus();
        [Queue(JobNames.EMQueueId)]
        void LotSaleOrdersSplitDayAndCancelExpired();
        ISaveResult CreateLot(int companyId, int equityHolderId, int sourceId, string sourceEvent);
        ILotSaleReviewResult GetLotSaleReviewData(LotSaleRequestDto lotSalesRequest, int companyId, int equityHolderId);
        ISaveResult DeleteLot(int companyId, int lotId);

        /// <param name="isHistoricRecord">A <see cref="bool"/> value indicating whether or not the sale request
        /// was for historical purposes; i.e. manually enterred by the New Advisor role.</param>
        /// <returns></returns>
        /// <remarks>If <paramref name="isHistoricRecord"/> is <c>true</c> then an order will not be created and
        /// the transaction will not go through FIX.</remarks>
        ILotSaleSubmittedResult SubmitLotSale(LotSaleRequestDto lotSalesRequest, string suid, int companyId,
            int equityHolderId, int userId, string webserviceHost, bool isHistoricRecord);

        CoverResponse GetCoverResponse(int userId, string depositIds);
        bool HasCashBalance(int companyId, int equityHolderId, params decimal[] exerciseId);
        ISaveResult CancelLongShareSaleOrderByParticipant(
            decimal orderId, decimal equityHolderId, decimal companyId, RoleEnum role);
        (ISaveResult cancelResult, List<CompanyLotToUpdate> lotsToUpdate) CancelLongShareSaleOrders(CancelLsSaleOrderDto dto);
        ISaveResult UpdateLongSharesOrder(UpdateLongSharesOrderDto dto, decimal equityHolderId, decimal companyId, RoleEnum role, string webserviceHost, string suid);
        IGetLongShareOrderResult GetLongShareOrdersAndBrokerSettings(int companyId, int equityHolderId, RoleEnum role);
        bool HasActiveLots(int companyId, int equityholderId, int sourceId);
        [Queue(JobNames.EMQueueId)]
        IGetLongSharesForSaleResult GetLongSharesForSale(int companyId, int roleID, int proxyEquityHolderID);
        [Queue(JobNames.EMQueueId)]
        void ProcessImportedLots();
        (double lastPrice, string ticker) GetCurrentMarketPriceTdaQuote(int companyId, int equityHolderId, int? brokerId = null);
        ISaveResult CreateLotFromPptExercise(CreateLongShareLotDto dto, int companyId, int equityHolderId);
        IEnumerable<UtxLongSharesTransaction> GetUtxLongShareTransactionsForEquityHolder(int companyId, RoleEnum roleId, int equityHolderId);
        void CreateLongSharesEventError(int lotId, int eventId, int errorCode);
        List<decimal> CreateBeginProcessingEvents(decimal[] lotIds);
        UtxLotTransaction[] GetUtxLotSaleTransactions(int equityHolderId, int companyId, int orderOrTransactionId, bool isHistoric);
        UtxLotTransaction[] GetUtxLotTransferInOutTransactions(int equityHolderId, int companyId, int transactionId);
        UtxLotTransaction[] GetUtxLotTransferInNewLotTransactions(int equityHolderId, int companyId, int transactionId);
        bool EquityHolderCreateLotEligible(decimal companyId, decimal equityHolderId, LotSource lotSource);
        void HandleCompletedAndSoldLsTransactions(IEnumerable<decimal> transactionIds);
        DateTime GetLongSharesMartketCloseTimeWithOffset();
        decimal GetOutstandingSharesInLot(decimal lotId);
        decimal CreateLongShareSaleTransaction(decimal numberOfShares, decimal lotId, decimal salePrice, DateTime? saleDate);
    }
}