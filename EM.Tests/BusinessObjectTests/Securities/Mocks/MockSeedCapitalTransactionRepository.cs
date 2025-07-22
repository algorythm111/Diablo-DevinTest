using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.Utilities.Extensions;

namespace EM.Tests.BusinessObjectTests.Securities.Mocks
{
    internal sealed class MockSeedCapitalTransactionRepository : ISeedCapitalTransactionRepository
    {
        public const int    DefaultCompanyId       = 154526;
        public const string DefaultClientCompanyId = "CQA002";
        public const string DefaultCompanyName     = "CapCo - Test Company";

        private readonly ISeedCapitalRepository _seedCapitalRepository;
        private readonly List<SeedCapitalIssuance> _seedCapitalIssuanceStore;

        public MockSeedCapitalTransactionRepository(ISeedCapitalRepository seedCapitalRepository,
            int companyId = DefaultCompanyId, string companyName = DefaultCompanyName,
            string clientCompanyId = DefaultClientCompanyId)
        {
            _seedCapitalRepository = seedCapitalRepository;
            _seedCapitalIssuanceStore = CreateSeedCapitalIssuanceStore(companyId, companyName, clientCompanyId);
        }

        public Task<ISaveResult> ActivatePending(int id, int companyId, int userId, int roleId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public void SetRestrictionPredicate(int userId, int companyId)
        {
            throw new NotImplementedException();
        }

        public int Count(int companyId)
        {
            return CountAsync(companyId, CancellationToken.None).Result;
        }

        public Task<int> CountAsync(int companyId, CancellationToken token = default(CancellationToken))
        {
            return Task.Run(() => _seedCapitalIssuanceStore.Count(i => i.CompanyId == companyId), token);
        }

        public Task<ISaveResult> Create(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> CreateOrUpdate(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> Delete(int id, int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public Task<SeedCapitalIssuance> Get(int id, int companyId, CancellationToken token, string[] includeProperties = null)
        {
            return Task.Run(() => _seedCapitalIssuanceStore.FirstOrDefault(i => i.Id == id && i.CompanyId == companyId), token);
        }

        public Task<List<SeedCapitalIssuance>> Get(int companyId, int pageSize, int page,
            IDictionary<string, List<object>> filters = null, string sortColumn = null, bool sortDescending = false,
            CancellationToken token = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(sortColumn)) {
                sortColumn = nameof(SeedCapitalIssuance.DateIssued);
            }

            return Task.Run(() => _seedCapitalIssuanceStore.AsQueryable()
                                .Where(i => i.CompanyId == companyId)
                                .FilterBy(filters)
                                .OrderByProperty(sortColumn, sortDescending)
                                .Skip(pageSize * (page - 1))
                                .Take(pageSize)
                                .ToList(),
                token);
        }

        public Task<ISaveResult> Update(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        #region private utility methods

        private static BusinessLogic.Companies.Company CreateCompanyObject(int companyId, string companyName,
            string clientCompanyId)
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

        private List<SeedCapitalIssuance> CreateSeedCapitalIssuanceStore(int companyId,
            string companyName, string clientCompanyId)
        {
            var list    = new List<SeedCapitalIssuance>();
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

        private SeedCapitalIssuance CreateSeedCapitalSecurityTransactionObject(int id,
            EquityHolder equityHolder, BusinessLogic.Companies.Company company, IssueType issueType, 
            DateTime issueDate, SeedCapitalSecurityIssueStatus status = SeedCapitalSecurityIssueStatus.Pending)
        {
            const int seedCapitalSecurityId = 2;
            var security = _seedCapitalRepository.GetSeedCapital(seedCapitalSecurityId, company.Id);

            return new SeedCapitalIssuance
                   {
                       ActivatedDate = null,
                       CompanyId = company.Id,
                       CertificateNumber = null,
                       Company = company,
                       ConversionDate = null,
                       ConvertedSecurityTransactionId = null,
                       PrincipalIssued = 200000m,
                       DeletedDate = null,
                       EquityHolder = equityHolder,
                       EquityHolderId = equityHolder.Id,
                       ErrorInfo = string.Empty,
                       Id = id,
                       DateIssued = issueDate,
                       InterestStartDate = issueDate.Date,
                       IssuanceType = issueType,
                       RegisteredName = string.Empty,
                       RepaymentDate = null,
                       Status = status,
                       SecurityTransaction = null,
                       SeedCapitalId = security.Id,
                       SeedCapitalSecurity = security
                   };
        }

        #endregion
    }
}