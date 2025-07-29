using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using LinqKit;

namespace EM.Tests.BusinessObjectTests.Securities.Mocks
{
    /// <summary>
    /// Mocked implementation of the <see cref="ITransactionRepository"/>.
    /// </summary>
    /// <inheritdoc cref="ITransactionRepository"/>
    /// <seealso cref="ITransactionRepository"/>
    internal sealed class MockTransactionRepository : ITransactionRepository
    {
        public const int    DefaultCompanyId       = 154526;
        public const string DefaultClientCompanyId = "CQA002";
        public const string DefaultCompanyName     = "CapCo - Test Company";

        private readonly List<SeedCapitalSecurityTransaction> _seedCapitalTransactionStore;

        #region ctors

        public MockTransactionRepository(int companyId = DefaultCompanyId, string companyName = DefaultCompanyName,
            string clientCompanyId = DefaultClientCompanyId)
        {
            _seedCapitalTransactionStore = CreateSeedCapitalSecurityIssuanceStore(companyId, companyName, clientCompanyId);
        }

        #endregion

        public ISaveResult AddTaxItemToExercise(int companyId, int exerciseId, int userId, bool isRate, decimal rateOrAmount, decimal? taxitempaidamount, decimal? taxitemdueamount, decimal? taxitemresidualamount, string taxItemName, string taxItemCode)
        {
            throw new NotImplementedException();
        }
        public ISaveResult AddTaxItemToRSEvent(int companyId, int rsEventId, int userId, bool isRate, decimal rateOrAmount, decimal? taxitempaidamount, decimal? taxitemdueamount, decimal? taxitemresidualamount, string taxItemName, decimal? annualSalaryLimit, int taxItemId, string taxItemCode)
        {
            throw new NotImplementedException();
        }

        public ISaveResult CancelSecurityTransactions(int companyId, List<int> cancelIds, DateTime cancellationDate)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UncancelSecurityTransactions(int companyId, List<int> uncancelIds)
        {
            throw new NotImplementedException();
        }

        public ISaveResult CreateExercise(int companyId, int userId, int roleId, ExerciseSubmission exerSubmission)
        {
            throw new NotImplementedException();
        }

        public ISaveResult CreateSecurityIssuance(int companyId, SecurityTransaction securityTransaction)
        {
            throw new NotImplementedException();
        }

        public ISaveResult CreateSeedCapitalSecurityIssuance(int companyId, int userId, int roleId,
            SeedCapitalSecurityTransaction seedCapitalSecurityTransaction)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteExercise(int companyId, int exerciseId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteRestrictedStockEvent(int companyId, int eventId, int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteSecurityTransactions(int companyId, List<int> deletionIds, int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteTaxItemFromExercise(int companyId, int exerciseId, int taxSequenceNumber, int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteTaxItemFromRSEvent(int companyId, int rsEventId, int taxSequenceNumber, int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteWarrant(int companyId, int warrantId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult ExerciseWarrant(int companyId, Warrant warrant, int roleId, int userId)
        {
            throw new NotImplementedException();
        }

        public OptionExercise GetExercise(int companyId, int exerciseId)
        {
            throw new NotImplementedException();
        }

        public List<ExerciseAndEvent> GetExerciseAndEvents(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id",
            bool sortDescending = false)
        {
            throw new NotImplementedException();
        }

        public int GetExerciseCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            throw new NotImplementedException();
        }

        public List<OptionExercise> GetExercises(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id",
            bool sortDescending = false)
        {
            throw new NotImplementedException();
        }

        public List<OptionExercise> GetExercisesForGrant(int companyId, int grantId)
        {
            throw new NotImplementedException();
        }
        public List<TransferDetails> GetTransferGrantsForGrant(int companyId, int grantId)
        {
            throw new NotImplementedException();
        }

        public TransferDetails GetTransferDetails(int companyId, int transactionId)
        {
            throw new NotImplementedException();
        }

        public List<TransferDetails> GetTransfersList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "TRANSFERID", bool sortDescending = false)
        {
            throw new NotImplementedException();
        }

        public int GetTransfersListCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            throw new NotImplementedException();
        }

        public Order GetOrder(int companyId, int orderId)
        {
            throw new NotImplementedException();
        }

        public List<Order> GetOrders(int companyId)
        {
            throw new NotImplementedException();
        }

        public List<PendingExerciseApproval> GetPendingExerciseApprovals(int companyId)
        {
            throw new NotImplementedException();
        }

        public int GetPendingExerciseByStatusCount(int companyId, string status, DateTime searchStart,
            DateTime searchEnd)
        {
            throw new NotImplementedException();
        }

        public RestrictedStockEvent GetRestrictedStockEvent(int companyId, int eventId)
        {
            throw new NotImplementedException();
        }

        public int GetRestrictedStockEventCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            throw new NotImplementedException();
        }

        public int GetPiuRepurchaseEventCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            throw new NotImplementedException();
        }

        public List<RestrictedStockEvent> GetRestrictedStockEvents(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null,string sortColumn = "Id", bool sortDescending = false)
        {
            throw new NotImplementedException();
        }

        public SecurityTransaction GetSecurityTransaction(int companyId, int securityTransactionId)
        {
            throw new NotImplementedException();
        }

        public List<SecurityTransaction> GetSecurityTransactions(int companyId, int pageSize, int page,
            Dictionary<string, List<string>> filters = null, string sortColumn = "Id",
            bool sortDescending = false)
        {
            throw new NotImplementedException();
        }

        public List<SecurityTransaction> GetSecurityTransactionsByAward(int companyId, int awardId)
        {
            throw new NotImplementedException();
        }

        public List<SecurityTransaction> GetSecurityTransactionsByExercise(int companyId, int exerciseId)
        {
            throw new NotImplementedException();
        }

        public int GetSecurityTransactionsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            throw new NotImplementedException();
        }

        #region Seed Capital Stuff

        public SeedCapitalSecurityTransaction GetSeedCapitalSecurityTransaction(int companyId,
            int seedCapitalSecurityTransactionId)
        {
            return _seedCapitalTransactionStore
                .FirstOrDefault(t => t.CompanyId == companyId &&
                                     t.Id == seedCapitalSecurityTransactionId);
        }

        public List<SeedCapitalSecurityTransaction> GetSeedCapitalSecurityTransactions(int companyId,
            int pageSize, int page, Dictionary<string, List<string>> filters = null,
            string sortColumn = "ISSUEDATE", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<SeedCapitalSecurityTransaction>()
                .And(t => t.CompanyId == companyId);

            var query = _seedCapitalTransactionStore.AsQueryable().AsExpandable()
                .Where(predicate)
                .SortBy(sortColumn, sortDescending)
                .Skip(pageSize * (page - 1))
                .Take(pageSize);

            return query.ToList();
        }

        internal List<SeedCapitalSecurityTransaction> GetSeedCapitalSecurityTransactions()
        {
            return _seedCapitalTransactionStore.ToList();
        }

        public int GetSeedCapitalSecurityTransactionsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            // TODO implement filters
            return _seedCapitalTransactionStore.Count(t => t.CompanyId == companyId);
        }

        public ISaveResult ActivatePendingSeedCapitalIssuance(int id, int companyID, int userID, int roleID)
        {
            throw new NotImplementedException();
        }

        public ISaveResult DeleteSeedCapitalSecurityTransaction(int companyID, int id, int userID)
        {
            throw new NotImplementedException();
        }

        #endregion

        public DateTime GetTransactionDate(int transactionId)
        {
            throw new NotImplementedException();
        }

        public Warrant GetWarrant(int companyId, int warrantId)
        {
            throw new NotImplementedException();
        }

        public List<Warrant> GetWarrants(int companyId)
        {
            throw new NotImplementedException();
        }

        public bool HasEnoughSharesIssued(int originalSecurityTransactionId, decimal shares)
        {
            throw new NotImplementedException();
        }

        public bool IsNotAnAward(int originalSecurityTransactionId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult ReloadTaxesForExercise(int companyId, int exerciseId, int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult ReloadTaxesForRSEvent(int companyId, int rsEventId, int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult RepurchaseSecurityIssue(int companyId, decimal existingSecTransId,
            DateTime repurchaseDate,decimal sharesToRepurchase, decimal repurchasePrice,
            bool taxPurpose = false)
        {
            throw new NotImplementedException();
        }

        public ISaveResult SaveWarrant(int companyId, Warrant warrant, bool createNew, int roleId, int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult TransferSecurityIssue(int companyId, int existingSecTransId,
            List<SecurityTransfer> securityTransfers, int roleId,int userId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdateExercise(int companyId, int userId, int roleId, OptionExercise exer, bool recalculate, bool useConnection = false)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdateExerciseApproval(int companyId, int exerciseId, bool isApproved, int userId, int roleId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdateExerciseStatus(int sessionVarsCompanyId, int sessionVarsUserId,
            int exerciseId, string status)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdateRestrictedStockEvent(int companyId, int userId, RestrictedStockEvent restrictedStockEvent)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdateSecurityIssuance(int companyId, SecurityTransaction securityTransaction)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdateSeedCapitalSecurityIssuance(int companyId, int userId, int roleId,
            SeedCapitalSecurityTransaction seedCapitalSecurityTransaction)
        {
            throw new NotImplementedException();
        }

        #region Long Shares
        public List<LongSharesTransaction> GetLongSharesTransactions(int lotId, int companyId)
        {
            throw new NotImplementedException();
        }

        public List<PiuRepurchaseEvent> GetPiuRepurchaseEvents(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id",
            bool sortDescending = false)
        {
            throw new NotImplementedException();
        }

        public int GetPiuRepurchaseEventsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            throw new NotImplementedException();
        }

        public PiuRepurchaseEvent GetPiuRepurchaseEvent(int companyId, int eventId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePiuRepurchaseEvent(PiuRepurchaseEvent piuRepurchaseEvent, int companyId, int userId)
        {
            throw new NotImplementedException();
        }

        #endregion Long Shares

        #region private utility methods

        private static BusinessLogic.Companies.Company CreateCompanyObject(int companyId, 
            string companyName, string clientCompanyId)
        {
            return new BusinessLogic.Companies.Company
                   {
                       BrokerId = 0,
                       ChannelPartnerId = 0,
                       ClientCompanyId = clientCompanyId,
                       CompanyAddress = new Address
                                        {
                                            AddressType = AddressType.Residential,
                                            AsOfDate = new DateTime(1, 1, 1),
                                            City = "city",
                                            Id = 0,
                                            State = "ST"
                                        },
                       CompanyBrokers = new List<CompanyBrokerSettings>(),
                       CompanyName = companyName,
                       ConnectorTypes = new List<string>(),
                       Currency = null,
                       CUSIP = null,
                       DateFormat = DateFormatEnum.Mmddyyyy,
                       DedicatedFixBrokerId = 0,
                       DeuPrecision = 0,
                       DTCIdentifier = null,
                       ExecutiveCompDisclosureInfo = null,
                       FiscalYearEnd = null,
                       FixExerciseSettings = null,
                       FixSettings = null,
                       FtpProfile = null,
                       GrantLabelInfo = null,
                       HasBoxApiKey = false,
                       HideEquityholderCode = "N",
                       HideInteractive = "N",
                       EnableLongShares = false,
                       Id = companyId,
                       IsActive = true,
                       IsBamlOrFidelity = false,
                       IsCapTableAnalyticsCompany = true,
                       IsProxyCompany = false,
                       LegacyHRPC = false,
                       NetsuiteInternalId = 0,
                       ParticipantLabelInfo = null,
                       ParticipantPortalChoice = 0,
                       ParticipantPortalConfiguration = null,
                       President = null,
                       PrimaryContactInfo = null,
                       PubliclyTradedFlag = false,
                       ReportParametersOnCsv = null,
                       RevertSSOonTermination = false,
                       UseAlternateOutstandingTransfers = false,
                       SecondaryContactInfo = null,
                       Secretary = null,
                       SetupPeriodEndDate = null,
                       ShowBrokerJurisdiction = false,
                       ShowChat = false,
                       StateOfIncorporation = null,
                       TaxId = null,
                       TransferAgentId = 0,
                       UseBankingForIncremental = false,
                       WebAddress = null
                   };
        }

        private static EquityHolder CreateEquityHolderObject(int id, int companyId, EquityHolderRelationship relationshipType,
            EquityHolderStatus status, int userId, DateTime? terminationDate = null)
        {
            var equityHolderCompanyInfo = CreateEquityHolderCompanyInfoObject(relationshipType, status, terminationDate);
            var asOfDate = DateTime.Now;

            return new EquityHolder
                   {
                       AsOfDate = new DateTime(2019, 1, 31),
                       BusinessAddress = new Address
                                         {
                                             AddressType = AddressType.Work,
                                             AsOfDate = new DateTime(1,1,1),
                                                Id = 0
                                         },
                       Comments = string.Empty,
                       CompanyId = companyId,
                       CompensationHistory = new List<CompensationEntry>(),
                       EmailAddress = string.Empty,
                       EquityHolderCode = "10-001",
                       EquityHolderCompanyInfo = equityHolderCompanyInfo,
                       EquityHolderInfo = new EquityHolderInfo
                                          {
                                              AnnualSalary = 0m,
                                              AnnualSalaryAsOf = asOfDate,
                                              Citizenship = string.Empty,
                                              CitizenshipAsOf = asOfDate,
                                              CompensationSource = "--None--",
                                              CompensationSourceAsOf = asOfDate,
                                              ExerciseTaxTreatment = string.Empty,
                                              ExerciseTaxTreatmentAsOf = asOfDate,
                                              ExpatriateTaxStatus = string.Empty,
                                              ExpatriateTaxStatusAsOf = asOfDate,
                                              HomeCountry = string.Empty,
                                              HomeCountryAsOf = asOfDate,
                                              HostCountry = string.Empty,
                                              HostCountryAsOf = asOfDate,
                                              SecurityHolderCategory = string.Empty,
                                              SecurityHolderCategoryAsOf = asOfDate,
                                              SecurityHolderGroup = string.Empty,
                                              SecurityHolderGroupAsOf = asOfDate
                                          },
                       FirstName = "J381916",
                       Id = id,
                       LastName = "smith",
                       MiddleName = string.Empty,
                       NickName = string.Empty,
                       OwnerName = string.Empty,
                       ReferenceField = string.Empty,
                       ResidentialAddress = new Address
                                            {
                                                AddressType = AddressType.Residential,
                                                AsOfDate = new DateTime(1,1,1),
                                                Id = 0
                                            },
                       TaxID = "XXXX",
                       TaxWithholdings = new List<TaxWithholding>(),
                       TransferAgentAccountNumber = string.Empty,
                       UserId = userId
                       //UserId = 3905520
                   };
        }


        private static EquityHolderCompanyInfo CreateEquityHolderCompanyInfoObject(EquityHolderRelationship relationshipType,
            EquityHolderStatus status, DateTime? terminationDate = null)
        {
            var asOfDate = DateTime.Now;

            return new EquityHolderCompanyInfo
                   {
                       Branch = string.Empty,
                       BranchAsOf = asOfDate,
                       Department = string.Empty,
                       DepartmentAsOf = asOfDate,
                       EarliestHireStatusAsOf = new DateTime(1, 1, 1),
                       ExperienceGroup = string.Empty,
                       ExperienceGroupAsOf = asOfDate,
                       HireDate = new DateTime(2015, 1, 1),
                       HireDateAsOf = asOfDate,
                       IsBlackoutInsider = false,
                       IsBlackoutInsiderAsOf = asOfDate,
                       IsDirector = false,
                       IsDirectorAsOf = asOfDate,
                       IsNamedExecutive = false,
                       IsNamedExecutiveAsOf = asOfDate,
                       IsOfficer = false,
                       IsOfficerAsOf = asOfDate,
                       IsOver10PercentOwnerAsOf = asOfDate,
                       IsSection16Insider = false,
                       IsSection16InsiderAsOf = asOfDate,
                       OwnershipPercent = 0m,
                       Relationship = relationshipType,
                       RelationshipAsOf = asOfDate,
                       Section = string.Empty,
                       SectionAsOf = asOfDate,
                       Status = status,
                       StatusAsOf = asOfDate,
                       Subsidiary = string.Empty,
                       SubsidiaryAsOf = asOfDate,
                       SuspendAwardVestUponTerm = false,
                       TaxEntityID = 0,
                       TaxEntityIDAsOf = asOfDate,
                       TerminationDate = terminationDate,
                       TerminationType = terminationDate.HasValue ? "T" : string.Empty,
                       TerminationTypeAsOf = asOfDate,
                       Title = string.Empty,
                       TitleAsOf = asOfDate
                   };
        }

        private static List<SeedCapitalSecurityTransaction> CreateSeedCapitalSecurityIssuanceStore(
            int companyId, string companyName, string clientCompanyId)
        {
            var list    = new List<SeedCapitalSecurityTransaction>();
            var company = CreateCompanyObject(companyId, companyName, clientCompanyId);

            var activeEmployee = CreateEquityHolderObject(40000, companyId, EquityHolderRelationship.Employee,
                EquityHolderStatus.Active, 10000);
            var activeNonEmployee = CreateEquityHolderObject(40001, companyId, EquityHolderRelationship.NonEmployee,
                EquityHolderStatus.Active, 10001);
            var termedEmployee = CreateEquityHolderObject(40002, companyId, EquityHolderRelationship.Employee,
                EquityHolderStatus.Terminated, 10002, DateTime.Now.AddDays(-60));

            list.Add(CreateSeedCapitalSecurityTransactionObject(1, activeEmployee, company, 
                IssueType.ConvertibleDebtIssuance, DateTime.Now.AddDays(-30)));
            list.Add(CreateSeedCapitalSecurityTransactionObject(2, activeNonEmployee, company, 
                IssueType.ConvertibleDebtIssuance, DateTime.Now.AddDays(-15)));
            list.Add(CreateSeedCapitalSecurityTransactionObject(3, termedEmployee, company,
                IssueType.ConvertibleDebtIssuance,DateTime.Now.AddDays(15)));

            return list;
        }

        private static SeedCapitalSecurityTransaction CreateSeedCapitalSecurityTransactionObject(int id,
            EquityHolder equityHolder, BusinessLogic.Companies.Company company, IssueType issueType, 
            DateTime issueDate, SeedCapitalSecurityIssueStatus status = SeedCapitalSecurityIssueStatus.Pending)
        {
            return new SeedCapitalSecurityTransaction
                   {
                       ActivatedDate = null,
                       CompanyId = company.Id,
                       CertificateNumber = null,
                       Company = company,
                       ConversionDate = null,
                       ConversionReferenceId = null,
                       DebtIssued = 200000m,
                       DeletedDate = null,
                       EquityHolder = equityHolder,
                       EquityHolderId = equityHolder.Id,
                       ErrorInfo = string.Empty,
                       Id = id,
                       IssueDate = issueDate,
                       IssueTypeCode = issueType,
                       RegisteredName = string.Empty,
                       RepaymentDate = null,
                       Status = status,
                       SecurityTransaction = null,
                       SeedCapitalId = 2m
                   };
        }
        #endregion

        public List<SeedCapitalSecurityTransactionWithOptions> GetSeedCapitalSecurityTransactionsWithOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            throw new NotImplementedException();
        }

        public List<SeedCapitalSecurityTransactionWithOptions> GetSeedCapitalSecurityTransactionsWithOptionsByGrantPackageCode(int companyID, int pageSize, int page, int grantPackageCode, Dictionary<string, List<string>> deserializedFilters, string sortColumn, bool sortDescending)
        {
            throw new NotImplementedException();
        }

        public List<PiuRepurchaseEvent> GetPiuRepurchaseEventsByAward(int companyId, int awardId)
        {
            throw new NotImplementedException();
        }

        public List<Order> GetOrdersForStcOrSdsByExerciseDate(int companyId, int equityHolderId, DateTime exerciseDate)
        {
            throw new NotImplementedException();
        }

        public Task<(int totalCount, List<TaLetterLog> pageData)> GetTaLetterLog(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<List<TaLetter>> GetTaLetters(int companyId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<TaLetter> GetTaLetterLogFile(int companyId, long id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<TaLetter> GetTaLetter(int companyId, long id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> CreateTaLetter(int companyId, TaLetter model, int userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> UpdateTaLetter(int companyId, TaLetter model, int userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> UpdateTaLetterControlNumber(int companyId, TaLetter model, int userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> DeleteTaLetter(int companyId, long id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> RunTaLetter(int companyId, long id, DateTime date, bool isManual = false, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> HasTransactionImport(int companyId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public void SetRestrictionPredicate(int userId, int companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdateTaxItems(int companyId, OptionExercise exer)
        {
            throw new NotImplementedException();
        }
    }
}