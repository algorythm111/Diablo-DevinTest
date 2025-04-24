using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions;
using EM.DTO.Common;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ITransactionRepository
    {
        List<ExerciseAndEvent> GetExerciseAndEvents(int companyId, int pageSize, int page,
            Dictionary<string, List<String>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int GetPendingExerciseByStatusCount(int companyId, string status, DateTime searchStart, DateTime searchEnd);
        List<OptionExercise> GetExercisesForGrant(int companyId, int grantId);
        List<TransferDetails> GetTransferGrantsForGrant(int companyId, int grantId);
        TransferDetails GetTransferDetails(int companyId, int transactionId);
        List<TransferDetails> GetTransfersList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "TRANSFERID", bool sortDescending = false);
        int GetTransfersListCount(int companyId, Dictionary<string, List<string>> filters = null);
        List<OptionExercise> GetExercises(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        List<PendingExerciseApproval> GetPendingExerciseApprovals(int companyId);
        int GetExerciseCount(int companyId, Dictionary<string, List<string>> filters = null);
        OptionExercise GetExercise(int companyId, int exerciseId);
        ISaveResult CreateExercise(int companyId, int userId, int roleId, ExerciseSubmission exerSubmission);
        ISaveResult UpdateExercise(int companyId, int userId, int roleId, OptionExercise exer, bool recalculate, bool useConnection = false);
        ISaveResult DeleteExercise(int companyId, int exerciseId);
        ISaveResult UpdateExerciseApproval(int companyId, int exerciseId, bool isApproved, int userId, int roleId);
        List<Order> GetOrders(int companyId);
        List<Order> GetOrdersForStcOrSdsByExerciseDate(int companyId, int equityHolderId, DateTime exerciseDate);
        Order GetOrder(int companyId, int orderId);
        ISaveResult AddTaxItemToExercise(int companyId, int exerciseId, int userId, bool isRate, decimal rateOrAmount, decimal? taxitempaidamount, decimal? taxitemdueamount, decimal? taxitemresidualamount, string taxItemName, string taxItemCode);
        ISaveResult ReloadTaxesForExercise(int companyId, int exerciseId, int userId);
        ISaveResult DeleteTaxItemFromExercise(int companyId, int exerciseId, int taxSequenceNumber, int userId);
        ISaveResult AddTaxItemToRSEvent(int companyId, int rsEventId, int userId, bool isRate, decimal rateOrAmount, decimal? taxitempaidamount, decimal? taxitemdueamount, decimal? taxitemresidualamount, string taxItemName, decimal? annualSalaryLimit, int taxItemId, string taxItemCode);
        ISaveResult ReloadTaxesForRSEvent(int companyId, int rsEventId, int userId);
        ISaveResult DeleteTaxItemFromRSEvent(int companyId, int rsEventId, int taxSequenceNumber, int userId);
        ISaveResult UpdateTaxItems(int companyId, OptionExercise exer);
        SecurityTransaction GetSecurityTransaction(int companyId, int securityTransactionId);
        List<SecurityTransaction> GetSecurityTransactionsByAward(int companyId, int awardId);
        List<SecurityTransaction> GetSecurityTransactionsByExercise(int companyId, int exerciseId);
        List<SecurityTransaction> GetSecurityTransactions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int GetSecurityTransactionsCount(int companyId, Dictionary<string, List<string>> filters = null);
        ISaveResult DeleteSecurityTransactions(int companyId, List<int> deletionIds, int userId);
        ISaveResult CancelSecurityTransactions(int companyId, List<int> cancelIds, DateTime cancellationDate);
        ISaveResult UncancelSecurityTransactions(int companyId, List<int> uncancelIds);
        ISaveResult RepurchaseSecurityIssue(int companyId, decimal existingSecTransId, DateTime repurchaseDate, decimal sharesToRepurchase, decimal repurchasePrice, bool taxPurpose = false);
        ISaveResult CreateSecurityIssuance(int companyId, SecurityTransaction securityTransaction);
        ISaveResult UpdateSecurityIssuance(int companyId, SecurityTransaction securityTransaction);
        ISaveResult TransferSecurityIssue(int companyId, int existingSecTransId, List<SecurityTransfer> securityTransfers, int roleId, int userId);
        bool HasEnoughSharesIssued(int originalSecurityTransactionId, decimal shares);
        bool IsNotAnAward(int originalSecurityTransactionId);
        RestrictedStockEvent GetRestrictedStockEvent(int companyId, int eventId);
        List<RestrictedStockEvent> GetRestrictedStockEvents(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int GetRestrictedStockEventCount(int companyId, Dictionary<string, List<string>> filters = null);
        ISaveResult UpdateRestrictedStockEvent(int companyId, int userId, RestrictedStockEvent restrictedStockEvent);
        ISaveResult DeleteRestrictedStockEvent(int companyId, int eventId, int userId);
        DateTime GetTransactionDate(int transactionId);

        int GetPiuRepurchaseEventCount(int companyId, Dictionary<string, List<string>> filters = null);

        List<Warrant> GetWarrants(int companyId);
        Warrant GetWarrant(int companyId, int warrantId);
        ISaveResult SaveWarrant(int companyId, Warrant warrant, bool createNew, int roleId, int userId);
        ISaveResult DeleteWarrant(int companyId, int warrantId);
        ISaveResult ExerciseWarrant(int companyId, Warrant warrant, int roleId, int userId);

        ISaveResult UpdateExerciseStatus(int sessionVarsCompanyId, int sessionVarsUserId, int exerciseId, string status);

        #region Seed Capital

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        SeedCapitalSecurityTransaction GetSeedCapitalSecurityTransaction(int companyId, int seedCapitalSecurityTransactionId);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        List<SeedCapitalSecurityTransaction> GetSeedCapitalSecurityTransactions(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        List<SeedCapitalSecurityTransactionWithOptions> GetSeedCapitalSecurityTransactionsWithOptions(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        List<SeedCapitalSecurityTransactionWithOptions> GetSeedCapitalSecurityTransactionsWithOptionsByGrantPackageCode(int companyID, int pageSize, int page, int grantPackageCode, Dictionary<string, List<string>> deserializedFilters, string sortColumn, bool sortDescending);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        ISaveResult CreateSeedCapitalSecurityIssuance(int companyId, int userId, int roleId, SeedCapitalSecurityTransaction seedCapitalSecurityTransaction);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        ISaveResult UpdateSeedCapitalSecurityIssuance(int companyId, int userId, int roleId, SeedCapitalSecurityTransaction seedCapitalSecurityTransaction);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        int GetSeedCapitalSecurityTransactionsCount(int companyId, Dictionary<string, List<string>> filters = null);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        ISaveResult ActivatePendingSeedCapitalIssuance(int id, int companyID, int userID, int roleId);

        [Obsolete("Use one of the " + nameof(ISeedCapitalTransactionRepository) + " methods instead")]
        ISaveResult DeleteSeedCapitalSecurityTransaction(int companyID, int id, int userID);

        #endregion Seed Capital

        List<LongSharesTransaction> GetLongSharesTransactions(int lotId, int companyId);

        List<PiuRepurchaseEvent> GetPiuRepurchaseEvents(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false);
        int GetPiuRepurchaseEventsCount(int companyId, Dictionary<string, List<string>> filters = null);
        PiuRepurchaseEvent GetPiuRepurchaseEvent(int companyId, int eventId);
        ISaveResult UpdatePiuRepurchaseEvent(PiuRepurchaseEvent piuRepurchaseEvent, int companyId, int userId);
        List<PiuRepurchaseEvent> GetPiuRepurchaseEventsByAward(int companyId, int awardId);

        Task<List<TaLetter>> GetTaLetters(int companyId, CancellationToken ct = default);
        Task<(int totalCount, List<TaLetterLog> pageData)> GetTaLetterLog(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default);
        Task<TaLetter> GetTaLetterLogFile(int companyId, long id, CancellationToken ct = default);
        Task<TaLetter> GetTaLetter(int companyId, long id, CancellationToken ct = default);
        Task<ISaveResult> CreateTaLetter(int companyId, TaLetter model, int userId, CancellationToken ct = default);
        Task<ISaveResult> UpdateTaLetter(int companyId, TaLetter model, int userId, CancellationToken ct = default);
        Task<ISaveResult> UpdateTaLetterControlNumber(int companyId, TaLetter model, int userId, CancellationToken ct = default);
        Task<ISaveResult> DeleteTaLetter(int companyId, long id, CancellationToken ct = default);
        Task<ISaveResult> RunTaLetter(int companyId, long id, DateTime date, bool isManual = false, CancellationToken ct = default);
        Task<bool> HasTransactionImport(int companyId, CancellationToken ct = default);
        void SetRestrictionPredicate(int userId, int companyId);
    }
}
