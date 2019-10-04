using System;
using System.Text.RegularExpressions;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Validation;
using log4net;
using SimpleInjector;
using SimpleInjector.Extensions.LifetimeScoping;

namespace EM.Tests.Core.Db
{
    public class DbSetup : IDisposable
    {
        private static readonly Regex singleLineRegex = new Regex(@"\r?\n\s*", RegexOptions.Compiled);

        private readonly Container _container;

        //public string DefaultUser => ConfigurationManager.AppSettings["username"];
        public IUserRepository UserRepository => _container.GetInstance<IUserRepository>();
        public IAwardRepository AwardRepository => _container.GetInstance<IAwardRepository>();
        public ICompanyRepository CompanyRepository => _container.GetInstance<ICompanyRepository>();
        public ILegacyRepository LegacyRepository => _container.GetInstance<ILegacyRepository>();
        public ITaxRepository TaxRepository => _container.GetInstance<ITaxRepository>();
        public IBrokerRepository BrokerRepository => _container.GetInstance<IBrokerRepository>();
        public IConnectorRepository ConnectorRepository => _container.GetInstance<IConnectorRepository>();
        public IEquityHolderRepository EquityHolderRepository => _container.GetInstance<IEquityHolderRepository>();
        public ISecuritiesRepository SecuritiesRepository => _container.GetInstance<ISecuritiesRepository>();
        public IPlanRepository PlanRepository => _container.GetInstance<IPlanRepository>();
        public ITransactionRepository TransactionRepository => _container.GetInstance<ITransactionRepository>();
        public ISiteRepository SiteRepository => _container.GetInstance<ISiteRepository>();
        public IReportRepository ReportRepository => _container.GetInstance<IReportRepository>();
        public IOracleContext Database => _container.GetInstance<IOracleContext>();
        public IPathProvider PathProvider => _container.GetInstance<IPathProvider>();
        public IAccountingRepository AccountingRepository => _container.GetInstance<IAccountingRepository>();
        public IAwardValidationRepository AwardValidationRepository => _container.GetInstance<IAwardValidationRepository>();
        public IAccountingValidationRepository AccountingValidationRepository => _container.GetInstance<IAccountingValidationRepository>();
        public IEquityHolderValidationRepository EquityHolderValidationRepository => _container.GetInstance<IEquityHolderValidationRepository>();
        public IPlanValidationRepository PlanValidationRepository => _container.GetInstance<IPlanValidationRepository>();
        public ICompanyValidationRepository CompanyValidationRepository => _container.GetInstance<ICompanyValidationRepository>();
        public IWorkflowRepository WorkflowRepository => _container.GetInstance<IWorkflowRepository>();
        public ILookupRepository LookupRepository => _container.GetInstance<ILookupRepository>();
        public ISection16Repository Section16Repository => _container.GetInstance<ISection16Repository>();
        public IIntegrationRepository IntegrationRepository => _container.GetInstance<IIntegrationRepository>();
        public ILookupValidationRepository LookupValidationRepository => _container.GetInstance<ILookupValidationRepository>();
        public IXignite Xiginite => _container.GetInstance<IXignite>();
        public ITransactionValidationRepository TransactionValidationRepository => _container.GetInstance<ITransactionValidationRepository>();
        public IDividendRepository DividendRepository => _container.GetInstance<DividendRepository>();
        public ISearchRepository SearchRepository => _container.GetInstance<ISearchRepository>();
        public ICommunicationRepository CommunicationRepository => _container.GetInstance<ICommunicationRepository>();
        public IDocumentRepository DocumentRepository => _container.GetInstance<IDocumentRepository>();
        public IEventRepository EventRepository => _container.GetInstance<IEventRepository>();
        public IESPPRepository ESPPRepository => _container.GetInstance<IESPPRepository>();
        public IESPPPlansRepository ESPPPlansRepository => _container.GetInstance<IESPPPlansRepository>();
        public IESPPDispositionsRepository EsppDispositionsRepository => _container.GetInstance<IESPPDispositionsRepository>();
        public IESPPOfferingPeriodsRepository EsppOfferingPeriodsRepository => _container.GetInstance<IESPPOfferingPeriodsRepository>();
        public IESPPForfeitureExpPercentRepository EsppForfeitureExpPercentRepository => _container.GetInstance<IESPPForfeitureExpPercentRepository>();
        public IESPPEquityholderPayrollDataRepository EsppEquityholderPayrollDataRepository => _container.GetInstance<IESPPEquityholderPayrollDataRepository>();
        public IESPPVolatilityRateRepository EsppVolatilityRateRepository => _container.GetInstance<IESPPVolatilityRateRepository>();
        public IESPPNotificationPreferenceRepository ESPPNotificationPreferenceRepository => _container.GetInstance<IESPPNotificationPreferenceRepository>();

        public IESPPParticipantPortalConfigRepository EsppParticipantPortalConfigRepository =>
            _container.GetInstance<IESPPParticipantPortalConfigRepository>();

        public IMetricsRepository MetricsRepository => _container.GetInstance<IMetricsRepository>();
        public IAuditTableRepository AuditTableRepository => _container.GetInstance<IAuditTableRepository>();
        public ISchemaPropertiesRepository SchemaPropertiesRepository => _container.GetInstance<SchemaPropertiesRepository>();
        public ICompanyInformationRepository CompanyInformationRepository => _container.GetInstance<CompanyInformationRepository>();
        public IESPPEligibilityRepository ESPPEligibilityRepository => _container.GetInstance<IESPPEligibilityRepository>();
        public IESPPEnrollmentRepository ESPPEnrollmentRepository => _container.GetInstance<IESPPEnrollmentRepository>();
        public IESPPEnrollmentPeriodRepository ESPPEnrollmentPeriodRepository => _container.GetInstance<IESPPEnrollmentPeriodRepository>();
        public IESPPEmployeeTransactionRepository ESPPEmployeeTransactionRepository => _container.GetInstance<IESPPEmployeeTransactionRepository>();
        public IESPPPayrollElectionRepository ESPPPayrollElectionRepository => _container.GetInstance<IESPPPayrollElectionRepository>();
        public IESPPPurchasePeriodRepository ESPPPurchasePeriodRepository => _container.GetInstance<IESPPPurchasePeriodRepository>();
        public IESPPPurchaseRepository ESPPPurchaseRepository => _container.GetInstance<IESPPPurchaseRepository>();

        public IESPPTransactionsMoneyAmountRepository EsppTransactionsMoneyAmountRepository =>
            _container.GetInstance<IESPPTransactionsMoneyAmountRepository>();

        public ITokenStoreRepository TokenStoreRepository => _container.GetInstance<ITokenStoreRepository>();
        public IPartnerIntegrationRepository PartnerIntegrationRepository => _container.GetInstance<IPartnerIntegrationRepository>();
        public IFeatureRepository FeatureRepository => _container.GetInstance<IFeatureRepository>();
        public ILongSharesRepository LongSharesRepository => _container.GetInstance<ILongSharesRepository>();

        public IUserManagementRepository UserManagementRepository => _container.GetInstance<UserManagementRepository>();
        public ICapControlsRepository CapControlsRepository => _container.GetInstance<CapControlsRepository>();
        public ISeedCapitalRepository SeedCapitalRepository => _container.GetInstance<SeedCapitalRepository>();
        //public ISessionProvider SessionProvider => _container.GetInstance<ISessionProvider>();

        //public SessionScaffolder SessionScaffolder { get; private set; }

        public INotificationRepository NotificationRepository => _container.GetInstance<NotificationRepository>();
        public ISendgrid Sendgrid => _container.GetInstance<Sendgrid>();

        public DbSetup(string connectionString, string defaultSchema)
        {
            _container = RegisterIOC(connectionString, defaultSchema);
            //_container.BeginLifetimeScope();

            //var tokenGenerator = new TokenGenerator(Database);
            //SessionScaffolder = new SessionScaffolder(Database, UserRepository, CompanyRepository, LegacyRepository, PathProvider, tokenGenerator, SiteRepository, SchemaPropertiesRepository);
        }

        private static Container RegisterIOC(string connectionString, string defaultSchema)
        {
            // register IOC
            var container = new Container();
            container.Options.DefaultScopedLifestyle = new LifetimeScopeLifestyle();

            // connection
            container.Register<IOracleContext>(() => new DbSetupOracleContext(connectionString, defaultSchema), Lifestyle.Singleton);

            //session providers
            //container.Register<ISessionProvider, SessionProvider>(Lifestyle.Singleton);

            // database mappings
            container.Register<ISessionInfoRepository, SessionInfoRepository>(Lifestyle.Singleton);
            container.Register<IUserRepository, UserRepository>(Lifestyle.Singleton);
            container.Register<IAwardRepository, AwardRepository>(Lifestyle.Singleton);
            container.Register<ICompanyRepository, CompanyRepository>(Lifestyle.Singleton);
            container.Register<ITaxRepository, TaxRepository>(Lifestyle.Singleton);
            container.Register<IBrokerRepository, BrokerRepository>(Lifestyle.Singleton);
            container.Register<IConnectorRepository, ConnectorRepository>(Lifestyle.Singleton);
            container.Register<IEquityHolderRepository, EquityHolderRepository>(Lifestyle.Singleton);
            container.Register<IPlanRepository, PlanRepository>(Lifestyle.Singleton);
            container.Register<ISecuritiesRepository, SecuritiesRepository>(Lifestyle.Singleton);
            container.Register<ILegacyRepository, LegacyRepository>(Lifestyle.Singleton);
            container.Register<ITransactionRepository, TransactionRepository>(Lifestyle.Singleton);
            container.Register<IWorkflowRepository, WorkflowRepository>(Lifestyle.Singleton);
            container.Register<ISiteRepository, SiteRepository>(Lifestyle.Singleton);
            container.Register<IESPPRepository, ESPPRepository>(Lifestyle.Singleton);
            container.Register<IReportRepository, ReportRepository>(Lifestyle.Singleton);
            container.Register<IAccountingRepository, AccountingRepository>(Lifestyle.Singleton);
            container.Register<IXignite, Xignite>(Lifestyle.Singleton);
            container.Register<IAwardValidationRepository, AwardValidationRepository>(Lifestyle.Singleton);
            container.Register<IAccountingValidationRepository, AccountingValidationRepository>(Lifestyle.Singleton);
            container.Register<IEquityHolderValidationRepository, EquityHolderValidationRepository>(Lifestyle.Singleton);
            container.Register<IPlanValidationRepository, PlanValidationRepository>(Lifestyle.Singleton);
            container.Register<ICompanyValidationRepository, CompanyValidationRepository>(Lifestyle.Singleton);
            container.Register<ITaxValidationRepository, TaxValidationRepository>(Lifestyle.Singleton);
            container.Register<ITransactionValidationRepository, TransactionValidationRepository>(Lifestyle.Singleton);
            container.Register<ILookupRepository, LookupRepository>(Lifestyle.Singleton);
            container.Register<ISection16Repository, Section16Repository>(Lifestyle.Singleton);
            container.Register<IIntegrationRepository, IntegrationRepository>(Lifestyle.Singleton);
            container.Register<ILookupValidationRepository, LookupValidationRepository>(Lifestyle.Singleton);
            container.Register<ISearchRepository, SearchRepository>(Lifestyle.Singleton);
            container.Register<ICommunicationRepository, CommunicationRepository>(Lifestyle.Singleton);
            container.Register<IDocumentRepository, DocumentRepository>(Lifestyle.Singleton);
            container.Register<IEventRepository, EventRepository>(Lifestyle.Singleton);
            container.Register<IMetricsRepository, MetricsRepository>(Lifestyle.Singleton);
            container.Register<IESPPPlansRepository, ESPPPlansRepository>(Lifestyle.Singleton);
            container.Register<IESPPProviderRepository, ESPPProviderRepository>(Lifestyle.Singleton);
            container.Register<IESPPDispositionsRepository, ESPPDispositionsRepository>(Lifestyle.Singleton);
            container.Register<IESPPOfferingPeriodsRepository, ESPPOfferingPeriodsRepository>(Lifestyle.Singleton);
            container.Register<IESPPVolatilityRateRepository, ESPPVolatilityRateRepository>(Lifestyle.Singleton);
            container.Register<IESPPNotificationPreferenceRepository, ESPPNotificationPreferenceRepository>(Lifestyle.Singleton);
            container.Register<IESPPForfeitureExpPercentRepository, ESPPForfeitureExpPercentRepository>(Lifestyle.Singleton);
            container.Register<IAuditTableRepository, AuditTableRepository>(Lifestyle.Singleton);
            container.Register<ISchemaPropertiesRepository, SchemaPropertiesRepository>(Lifestyle.Singleton);
            container.Register<ICompanyInformationRepository, CompanyInformationRepository>(Lifestyle.Singleton);
            container.Register<IESPPParticipantPortalConfigRepository, ESPPParticipantPortalConfigRepository>(Lifestyle.Singleton);
            container.Register<IESPPEquityholderPayrollDataRepository, ESPPEquityholderPayrollDataRepository>(Lifestyle.Singleton);
            container.Register<IESPPEligibilityRepository, ESPPEligibilityRepository>(Lifestyle.Singleton);
            container.Register<IESPPEnrollmentRepository, ESPPEnrollmentRepository>(Lifestyle.Singleton);
            container.Register<IESPPEnrollmentPeriodRepository, ESPPEnrollmentPeriodRepository>(Lifestyle.Singleton);
            container.Register<IESPPEmployeeTransactionRepository, ESPPEmployeeTransactionRepository>(Lifestyle.Singleton);
            container.Register<IESPPPayrollElectionRepository, ESPPPayrollElectionRepository>(Lifestyle.Singleton);
            container.Register<IESPPPurchasePeriodRepository, ESPPPurchasePeriodRepository>(Lifestyle.Singleton);
            container.Register<IESPPPurchaseRepository, ESPPPurchaseRepository>(Lifestyle.Singleton);
            container.Register<IESPPTransactionsMoneyAmountRepository, ESPPTransactionsMoneyAmountRepository>(Lifestyle.Singleton);
            container.Register<IUserManagementRepository, UserManagementRepository>(Lifestyle.Singleton);
            container.Register<ICapControlsRepository, CapControlsRepository>(Lifestyle.Singleton);
            container.Register<ISeedCapitalRepository, SeedCapitalRepository>(Lifestyle.Singleton);
            container.Register<IFeatureRepository, FeatureRepository>(Lifestyle.Singleton);
            container.Register<INotificationRepository, NotificationRepository>(Lifestyle.Singleton);
            container.Register<ISendgrid, Sendgrid>(Lifestyle.Singleton);
            container.Register<ITokenStoreRepository, TokenStoreRepository>(Lifestyle.Singleton);
            container.Register<IPartnerIntegrationRepository, PartnerIntegrationRepository>(Lifestyle.Singleton);

            // non-db dependency injection
            //container.Register<IPathProvider>(() => new TestPathProvider(""));

            // verify IOC
            container.Verify();
            return container;
        }

        public void Dispose()
        {
            //var currentScope = _container.GetCurrentLifetimeScope();
            //currentScope?.Dispose();
        }

        private class DbSetupOracleContext : OracleContext
        {
            private static readonly ILog log = LogManager.GetLogger("Database");
            private string defaultSchema;

            protected override string DefaultSchema => defaultSchema;

            public DbSetupOracleContext(string nameOrConnectionString, string defaultSchema)
                : base(nameOrConnectionString)
            {
                this.defaultSchema = defaultSchema;
                Database.Log = LogAction;
            }

            private static void LogAction(string message)
            {
                var singleLineMessage = singleLineRegex.Replace(message, " ");
                if (!string.IsNullOrWhiteSpace(singleLineMessage))
                {
                    log.Debug(singleLineMessage);
                }
            }
        }
    }
}
