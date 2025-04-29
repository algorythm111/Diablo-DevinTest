using EM.BusinessLogic.Interfaces.Persistence;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPDataParameters
    {
        public bool ById { get; private set; }
        public int CompanyId { get; private set; }
        public string EquityHolderCode { get; private set; }
        public ICompanyRepository CompanyRepository { get; private set; }
        public IEquityHolderRepository EquityHolderRepository { get; private set; }
        public IESPPDispositionsRepository EsppDispositionsRepository { get; private set; }
        public IESPPEligibilityRepository EsppEligibilityRepository { get; private set; }
        public IESPPEmployeeTransactionRepository EsppEmployeeTransactionRepository { get; private set; }
        public IESPPEnrollmentRepository EsppEnrollmentRepository { get; private set; }
        public IESPPEnrollmentPeriodRepository EsppEnrollmentPeriodRepository { get; private set; }
        public IESPPEquityholderPayrollDataRepository EsppEquityholderPayrollDataRepository { get; private set; }
        public IESPPOfferingPeriodsRepository EsppOfferingPeriodsRepository { get; private set; }
        public IESPPPlansRepository EsppPlansRepository { get; private set; }
        public IESPPPayrollElectionRepository EsppPayrollElectionRepository { get; private set; }
        public IESPPPurchasePeriodRepository EsppPurchasePeriodRepository { get; private set; }
        public IESPPPurchaseRepository EsppPurchaseRepository { get; private set; }
        public bool IncludeCompanyExtended { get; private set; }
        public bool IncludeDeletedPayrollElections { get; private set; }
        public bool IncludeDispositions { get; private set; }
        public bool IncludeEligibilities { get; private set; }
        public bool IncludeEmployeeEnrollments { get; private set; }
        public bool IncludeEmployeeTransactions { get; private set; }
        public bool IncludeEnrollmentPeriods { get; private set; }
        public bool IncludeEquityHolderData { get; private set; }
        public bool IncludeEquityHolderPayrollData { get; private set; }
        public bool IncludeOfferingPeriods { get; private set; }
        public bool IncludePayrollElections { get; private set; }
        public bool IncludePlans { get; private set; }
        public bool IncludePurchasePeriods { get; private set; }
        public bool IncludePurchases { get; private set; }
        public bool IncludeResetOfferingPeriods { get; private set; }
        public ESPPDataParameters(int companyId, string equityHolderCode, ICompanyRepository companyRepository, IEquityHolderRepository equityHolderRepository,
            IESPPDispositionsRepository esppDispositionsRepository, IESPPEligibilityRepository esppEligibilityRepository, IESPPEmployeeTransactionRepository esppEmployeeTransactionRepository,
            IESPPEnrollmentRepository esppEnrollmentRepository, IESPPEnrollmentPeriodRepository esppEnrollmentPeriodRepository,
            IESPPEquityholderPayrollDataRepository esppEquityholderPayrollDataRepository, IESPPOfferingPeriodsRepository esppOfferingPeriodsRepository,
            IESPPPlansRepository esppPlansRepository, IESPPPayrollElectionRepository esppPayrollElectionRepository, IESPPPurchasePeriodRepository esppPurchasePeriodRepository,
            IESPPPurchaseRepository esppPurchaseRepository, bool byId, bool includedCompanyExtended, bool includeDeletedPayrollElections, bool includeDispositions, bool includeEligibilities,
            bool includeEmployeeEnrollments, bool includeEmployeeTransactions, bool includeEnrollmentPeriods, bool includeEquityHolderData, bool includeEquityHolderPayrollData,
            bool includeOfferingPeriods, bool includePayrollElections, bool includePlans, bool includePurchasePeriods, bool includePurchases, bool includeResetOfferingPeriods)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (string.IsNullOrWhiteSpace(equityHolderCode))
            {
                throw new ArgumentException("Argument is null or white space.", nameof(equityHolderCode));
            }
            if (companyRepository == null)
            {
                throw new ArgumentNullException(nameof(companyRepository));
            }
            if (equityHolderRepository == null)
            {
                throw new ArgumentNullException(nameof(equityHolderRepository));
            }
            if (esppDispositionsRepository == null)
            {
                throw new ArgumentNullException(nameof(esppDispositionsRepository));
            }
            if (esppEligibilityRepository == null)
            {
                throw new ArgumentNullException(nameof(esppEligibilityRepository));
            }
            if (esppEmployeeTransactionRepository == null)
            {
                throw new ArgumentNullException(nameof(esppEmployeeTransactionRepository));
            }
            if (esppEnrollmentPeriodRepository == null)
            {
                throw new ArgumentNullException(nameof(esppEnrollmentPeriodRepository));
            }
            if (esppEnrollmentRepository == null)
            {
                throw new ArgumentNullException(nameof(esppEnrollmentRepository));
            }
            if (esppEquityholderPayrollDataRepository == null)
            {
                throw new ArgumentNullException(nameof(esppEquityholderPayrollDataRepository));
            }
            if (esppOfferingPeriodsRepository == null)
            {
                throw new ArgumentNullException(nameof(esppOfferingPeriodsRepository));
            }
            if (esppPayrollElectionRepository == null)
            {
                throw new ArgumentNullException(nameof(esppPayrollElectionRepository));
            }
            if (esppPlansRepository == null)
            {
                throw new ArgumentNullException(nameof(esppPlansRepository));
            }
            if (esppPurchasePeriodRepository == null)
            {
                throw new ArgumentNullException(nameof(esppPurchasePeriodRepository));
            }
            CompanyId = companyId;
            CompanyRepository = companyRepository;
            ById = byId;
            EquityHolderCode = equityHolderCode;
            EquityHolderRepository = equityHolderRepository;
            EsppDispositionsRepository = esppDispositionsRepository;
            EsppEligibilityRepository = esppEligibilityRepository;
            EsppEmployeeTransactionRepository = esppEmployeeTransactionRepository;
            EsppEnrollmentPeriodRepository = esppEnrollmentPeriodRepository;
            EsppEnrollmentRepository = esppEnrollmentRepository;
            EsppEquityholderPayrollDataRepository = esppEquityholderPayrollDataRepository;
            EsppOfferingPeriodsRepository = esppOfferingPeriodsRepository;
            EsppPayrollElectionRepository = esppPayrollElectionRepository;
            EsppPlansRepository = esppPlansRepository;
            EsppPurchasePeriodRepository = esppPurchasePeriodRepository;
            EsppPurchaseRepository = esppPurchaseRepository;
            IncludeCompanyExtended = includedCompanyExtended;
            IncludeDeletedPayrollElections = includeDeletedPayrollElections;
            IncludeDispositions = includeDispositions;
            IncludeEligibilities = includeEligibilities;
            IncludeEmployeeEnrollments = includeEmployeeEnrollments;
            IncludeEmployeeTransactions = includeEmployeeTransactions;
            IncludeEnrollmentPeriods = includeEnrollmentPeriods;
            IncludeEquityHolderData = includeEquityHolderData;
            IncludeEquityHolderPayrollData = includeEquityHolderPayrollData;
            IncludeOfferingPeriods = includeOfferingPeriods;
            IncludePayrollElections = includePayrollElections;
            IncludePlans = includePlans;
            IncludePurchasePeriods = includePurchasePeriods;
            IncludePurchases = includePurchases;
            IncludeResetOfferingPeriods = includeResetOfferingPeriods;
        }
    }
}
