using System.Collections.Generic;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Awards;
using EM.DTO.LongShares;
using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ILongSharesRepository
    {
        SharesDepositConfirmedResponse SharesDepositConfirmed(int userId, SharesDepositConfirmed bo);
        LotDetails GetLotDetail(int companyId, string accountNumber, int roleId);
        TransferIntoOrOutOfLotResponse TransactWithLot(int companyId, int userId, Lot bo);
        List<LongShare> GetEquityHolderLongshares(int equityHolderId);
        RSSalesConfirmationResponse RSSalesConfirmation(int userId, RSSalesConfirmationRequests bo);
        void QueueLotsForProcessing();
        List<LongSharesLot> GetLongShares(int companyId, int roleId);
        LongSharesLotDetail GetLongSharesLotDetail(int companyId, int roleId, int lotId);
        GetLongSharesForEquityHolderResult GetLongSharesForEquityHolder(int companyId, int roleId, int equityHolderId);
        LongSharesLotDetail GetLongSharesDetailForEquityHolder(int companyId, int roleId, int equityHolderId, int lotId);
        bool CompleteSoldLongShareSales(decimal companyId, List<decimal> lotIds);
        ISaveResult CreateSharesDepositRequest(int companyId, List<decimal> lotIds);
        IEnumerable<LotTransactionDetails> GetLotTransactions(int lotId, int equityHolderId, int companyId);
        void CheckOrderAndUpdateSaleStatus();
        void LotSaleOrdersSplitDayAndCancelExpired();
        ISaveResult CreateLot(int companyId, int equityHolderId, int sourceId, string sourceEvent);
        ILotSaleReviewResult GetLotSaleReviewData(LotSaleRequestDto lotSalesRequest, int companyId, int equityHolderId);
        ISaveResult DeleteLot(int companyId, int lotId);
        ILotSaleSubmittedResult SubmitLotSale(
            LotSaleRequestDto lotSalesRequest, string suid, int companyId, int equityHolderId, int userId, string webserviceHost);
        string ExportAllLongShares(int companyId, int roleId);
        CoverResponse GetCoverResponse(int userId, string depositIds);
        bool HasCashBalance(int companyId, int equityHolderId, params decimal[] exerciseId);
        ISaveResult CancelLongShareSaleOrderByParticipant(
            decimal orderId, decimal equityHolderId, decimal companyId, RoleEnum role);
        (ISaveResult cancelResult, List<CompanyLotToUpdate> lotsToUpdate) CancelLongShareSaleOrders(CancelLsSaleOrderDto dto);
        ISaveResult UpdateLongSharesOrder(UpdateLongSharesOrderDto dto, decimal equityHolderId, decimal companyId, RoleEnum role, string webserviceHost, string suid);
        IGetLongShareOrderResult GetLongShareOrdersAndBrokerSettings(int companyId, int equityHolderId, RoleEnum role);
        bool HasActiveLots(int companyId, int equityholderId, int sourceId);
        IGetLongSharesForSaleResult GetLongSharesForSale(int companyId, int roleID, int proxyEquityHolderID);
        void ProcessImportedLots();
        (double lastPrice, string ticker) GetCurrentMarketPriceTdaQuote(int companyId, int equityHolderId, int? brokerId = null);
        ISaveResult CreateLotFromPptExercise(CreateLongShareLotDto dto, int companyId, int equityHolderId);
        IEnumerable<UtxLongSharesTransaction> GetUtxLongShareTransactionsForEquityHolder(int companyId, RoleEnum roleId, int equityHolderId);
        void CreateLongSharesEventError(int lotId, int eventId, int errorCode);
        List<decimal> CreateBeginProcessingEvents(decimal[] lotIds);
        UtxLotTransaction[] GetUtxLotSaleTransactions(int equityHolderId, int companyId, int orderId);
        UtxLotTransaction[] GetUtxLotTransferInOutTransactions(int equityHolderId, int companyId, int transactionId);
        UtxLotTransaction[] GetUtxLotTransferInNewLotTransactions(int equityHolderId, int companyId, int transactionId);
    }
}
