using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Documents.DocPackages.Validation;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Providers;
using EM.BusinessLogic.Plans.Providers.Interfaces;
using EM.BusinessLogic.Services;
using EM.Entities;
using EM.Entities.BackgroundJobs;
using EM.Entities.DataAccess;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Infrastructure;
using EM.Entities.Repositories.Validation;
using EM.Services;
using EM.Services.Providers;
using EM.Tests.Helpers;
using SimpleInjector;
using SimpleInjector.Extensions.LifetimeScoping;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace EM.Tests
{
    public abstract class BaseTest : IDisposable
    {
        private readonly Container _container;

        public string DefaultUser => ConfigurationManager.AppSettings["username"];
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
        public INotificationRepository NotificationRepository => _container.GetInstance<INotificationRepository>();
        public INotificationDal NotificationDal => _container.GetInstance<INotificationDal>();
        public INotificationQualifierRepository NotificationQualifierRepository => _container.GetInstance<INotificationQualifierRepository>();
        public INotificationQualifierDal NotificationQualifierDal => _container.GetInstance<INotificationQualifierDal>();
        public ISendgrid Sendgrid => _container.GetInstance<ISendgrid>();
        public ITokenStoreRepository TokenStoreRepository => _container.GetInstance<ITokenStoreRepository>();
        public IPartnerIntegrationRepository PartnerIntegrationRepository => _container.GetInstance<IPartnerIntegrationRepository>();
        public IFeatureRepository FeatureRepository => _container.GetInstance<IFeatureRepository>();
        public IFeatureService FeatureService => _container.GetInstance<IFeatureService>();

        public IUserManagementRepository UserManagementRepository => _container.GetInstance<UserManagementRepository>();
        public ICapControlsRepository CapControlsRepository => _container.GetInstance<CapControlsRepository>();
        public ISeedCapitalRepository SeedCapitalRepository => _container.GetInstance<SeedCapitalRepository>();
        public ISessionProvider SessionProvider => _container.GetInstance<ISessionProvider>();
        public IFIXService FIXService => _container.GetInstance<IFIXService>();
        public ILongSharesRepository LongSharesRepository => _container.GetInstance<ILongSharesRepository>();
        public AwardEnumTranslator AwardEnumTranslator => _container.GetInstance<AwardEnumTranslator>();
        public ExerciseEnumTranslator ExerciseEnumTranslator => _container.GetInstance<ExerciseEnumTranslator>();
        public FeatureCodeEnumTranslator FeatureCodeEnumTranslator => _container.GetInstance<FeatureCodeEnumTranslator>();
        public LongSharesEnumTranslator LongSharesEnumTranslator => _container.GetInstance<LongSharesEnumTranslator>();
        public SecurityEnumTranslator SecurityEnumTranslator => _container.GetInstance<SecurityEnumTranslator>();
        public NotificationEnumTranslator NotificationEnumTranslator => _container.GetInstance<NotificationEnumTranslator>();
        public TaxEnumTranslator TaxEnumTranslator => _container.GetInstance<TaxEnumTranslator>();
        public TransactionEnumTranslator TransactionEnumTranslator => _container.GetInstance<TransactionEnumTranslator>();
        public WorkflowEnumTranslator WorkflowEnumTranslator => _container.GetInstance<WorkflowEnumTranslator>();
        public LookUpCategoryTranslator LookUpCategoryTranslator => _container.GetInstance<LookUpCategoryTranslator>();
        public ICompanyContactRepository CompanyContactRepository => _container.GetInstance<ICompanyContactRepository>();
        public IDocumentManagementService DocumentManagementService => _container.GetInstance<IDocumentManagementService>();
        public IDocumentManagementRepository DocumentManagementRepository => _container.GetInstance<IDocumentManagementRepository>();
        public IDistributionPackageCreateValidator DistributionCreateValidator => _container.GetInstance<IDistributionPackageCreateValidator>();
        public IExerciseAcceptancePackageCreateValidator ExerciseAcceptanceCreateValidator => _container.GetInstance<IExerciseAcceptancePackageCreateValidator>();
        public IGrantAcceptancePackageCreateValidator GrantAcceptanceCreateValidator => _container.GetInstance<IGrantAcceptancePackageCreateValidator>();
        public IGrantAcceptancePackageUpdateValidator GrantAcceptanceUpdateValidator => _container.GetInstance<IGrantAcceptancePackageUpdateValidator>();
        public IPackageDeleteValidator PackageDeleteValidator => _container.GetInstance<IPackageDeleteValidator>();
        public ILongSharesBackgroundJobs LongSharesBackgroundJobs => _container.GetInstance<ILongSharesBackgroundJobs>();
        public ISecurityCertificatePackageCreateValidator SecurityCertificatePackageCreateValidator => _container.GetInstance<ISecurityCertificatePackageCreateValidator>();
        public ISeedCapitalAcceptancePackageCreateValidator SeedCapitalAcceptanceCreateValidator => _container.GetInstance<ISeedCapitalAcceptancePackageCreateValidator>();
        public ISignaturePackageCreateValidator SignatureCreateValidator => _container.GetInstance<ISignaturePackageCreateValidator>();

        public SessionScaffolder SessionScaffolder { get; private set; }

        protected BaseTest()
        {
            if (_container == null) _container = RegisterIOC();
            _container.BeginLifetimeScope();

            var tokenGenerator = new TokenGenerator(Database);
            SessionScaffolder = new SessionScaffolder(Database, UserRepository, CompanyRepository, LegacyRepository, PathProvider, tokenGenerator, SiteRepository, SchemaPropertiesRepository,
                FeatureService);
        }

        private Container RegisterIOC()
        {
            // register IOC
            var container = new Container();
            container.Options.DefaultScopedLifestyle = new LifetimeScopeLifestyle();

            // connection
            container.Register<IOracleContext, OracleContext>(Lifestyle.Scoped);
            // replace line above with nsub registration to decouple tests from live db connection and have pure unit tests
            //container.Register(() => NSubstitute.Substitute.For<IOracleContext>(), Lifestyle.Scoped);

            //session providers
            container.Register<ISessionProvider, SessionProvider>(Lifestyle.Scoped);

            // database mappings
            container.Register<ISessionInfoRepository, SessionInfoRepository>(Lifestyle.Scoped);
            container.Register<IUserRepository, UserRepository>(Lifestyle.Scoped);
            container.Register<IAwardRepository, AwardRepository>(Lifestyle.Scoped);
            container.Register<ICompanyRepository, CompanyRepository>(Lifestyle.Scoped);
            container.Register<ITaxRepository, TaxRepository>(Lifestyle.Scoped);
            container.Register<IBrokerRepository, BrokerRepository>(Lifestyle.Scoped);
            container.Register<IConnectorRepository, ConnectorRepository>(Lifestyle.Scoped);
            container.Register<IEquityHolderRepository, EquityHolderRepository>(Lifestyle.Scoped);
            container.Register<IPlanRepository, PlanRepository>(Lifestyle.Scoped);
            container.Register<ISecuritiesRepository, SecuritiesRepository>(Lifestyle.Scoped);
            container.Register<ILegacyRepository, LegacyRepository>(Lifestyle.Scoped);
            container.Register<ITransactionRepository, TransactionRepository>(Lifestyle.Scoped);
            container.Register<IWorkflowRepository, WorkflowRepository>(Lifestyle.Scoped);
            container.Register<ISiteRepository, SiteRepository>(Lifestyle.Scoped);
            container.Register<IESPPRepository, ESPPRepository>(Lifestyle.Scoped);
            container.Register<IReportRepository, ReportRepository>(Lifestyle.Scoped);
            container.Register<IAccountingRepository, AccountingRepository>(Lifestyle.Scoped);
            container.Register<IXignite, Xignite>(Lifestyle.Scoped);
            container.Register<IAwardValidationRepository, AwardValidationRepository>(Lifestyle.Scoped);
            container.Register<IAccountingValidationRepository, AccountingValidationRepository>(Lifestyle.Scoped);
            container.Register<IEquityHolderValidationRepository, EquityHolderValidationRepository>(Lifestyle.Scoped);
            container.Register<IPlanValidationRepository, PlanValidationRepository>(Lifestyle.Scoped);
            container.Register<ICompanyValidationRepository, CompanyValidationRepository>(Lifestyle.Scoped);
            container.Register<ITaxValidationRepository, TaxValidationRepository>(Lifestyle.Scoped);
            container.Register<ITransactionValidationRepository, TransactionValidationRepository>(Lifestyle.Scoped);
            container.Register<ILookupRepository, LookupRepository>(Lifestyle.Scoped);
            container.Register<ISection16Repository, Section16Repository>(Lifestyle.Scoped);
            container.Register<IIntegrationRepository, IntegrationRepository>(Lifestyle.Scoped);
            container.Register<ILookupValidationRepository, LookupValidationRepository>(Lifestyle.Scoped);
            container.Register<ISearchRepository, SearchRepository>(Lifestyle.Scoped);
            container.Register<ICommunicationRepository, CommunicationRepository>(Lifestyle.Scoped);
            container.Register<IDocumentRepository, DocumentRepository>(Lifestyle.Scoped);
            container.Register<IEventRepository, EventRepository>(Lifestyle.Scoped);
            container.Register<IMetricsRepository, MetricsRepository>(Lifestyle.Scoped);
            container.Register<IESPPPlansRepository, ESPPPlansRepository>(Lifestyle.Scoped);
            container.Register<IESPPProviderRepository, ESPPProviderRepository>(Lifestyle.Scoped);
            container.Register<IESPPDispositionsRepository, ESPPDispositionsRepository>(Lifestyle.Scoped);
            container.Register<IESPPOfferingPeriodsRepository, ESPPOfferingPeriodsRepository>(Lifestyle.Scoped);
            container.Register<IESPPVolatilityRateRepository, ESPPVolatilityRateRepository>(Lifestyle.Scoped);
            container.Register<IESPPNotificationPreferenceRepository, ESPPNotificationPreferenceRepository>(Lifestyle.Scoped);
            container.Register<IESPPForfeitureExpPercentRepository, ESPPForfeitureExpPercentRepository>(Lifestyle.Scoped);
            container.Register<IAuditTableRepository, AuditTableRepository>(Lifestyle.Scoped);
            container.Register<ISchemaPropertiesRepository, SchemaPropertiesRepository>(Lifestyle.Scoped);
            container.Register<ICompanyInformationRepository, CompanyInformationRepository>(Lifestyle.Scoped);
            container.Register<IESPPParticipantPortalConfigRepository, ESPPParticipantPortalConfigRepository>(Lifestyle.Scoped);
            container.Register<IESPPEquityholderPayrollDataRepository, ESPPEquityholderPayrollDataRepository>(Lifestyle.Scoped);
            container.Register<IESPPEligibilityRepository, ESPPEligibilityRepository>(Lifestyle.Scoped);
            container.Register<IESPPEnrollmentRepository, ESPPEnrollmentRepository>(Lifestyle.Scoped);
            container.Register<IESPPEnrollmentPeriodRepository, ESPPEnrollmentPeriodRepository>(Lifestyle.Scoped);
            container.Register<IESPPEmployeeTransactionRepository, ESPPEmployeeTransactionRepository>(Lifestyle.Scoped);
            container.Register<IESPPPayrollElectionRepository, ESPPPayrollElectionRepository>(Lifestyle.Scoped);
            container.Register<IESPPPurchasePeriodRepository, ESPPPurchasePeriodRepository>(Lifestyle.Scoped);
            container.Register<IESPPPurchaseRepository, ESPPPurchaseRepository>(Lifestyle.Scoped);
            container.Register<IESPPTransactionsMoneyAmountRepository, ESPPTransactionsMoneyAmountRepository>(Lifestyle.Scoped);
            container.Register<IUserManagementRepository, UserManagementRepository>(Lifestyle.Scoped);
            container.Register<ICapControlsRepository, CapControlsRepository>(Lifestyle.Scoped);
            container.Register<ISeedCapitalRepository, SeedCapitalRepository>(Lifestyle.Scoped);
            container.Register<INotificationRepository, NotificationRepository>(Lifestyle.Scoped);
            container.Register<INotificationDal, NotificationDal>(Lifestyle.Scoped);
            container.Register<INotificationQualifierRepository, NotificationQualifierRepository>(Lifestyle.Scoped);
            container.Register<INotificationQualifierDal, NotificationQualifierDal>(Lifestyle.Scoped);
            container.Register<ISendgrid, Sendgrid>(Lifestyle.Scoped);
            container.Register<ITokenStoreRepository, TokenStoreRepository>(Lifestyle.Scoped);
            container.Register<IPartnerIntegrationRepository, PartnerIntegrationRepository>(Lifestyle.Scoped);
            container.Register<IFeatureRepository, FeatureRepository>(Lifestyle.Scoped);
            container.Register<ILongSharesRepository, LongSharesRepository>(Lifestyle.Scoped);
            container.Register<ILongSharesLotRepository, LongSharesLotRepository>(Lifestyle.Scoped);
            container.Register<AwardEnumTranslator, AwardEnumTranslator>(Lifestyle.Scoped);
            container.Register<ExerciseEnumTranslator, ExerciseEnumTranslator>(Lifestyle.Scoped);
            container.Register<FeatureCodeEnumTranslator, FeatureCodeEnumTranslator>(Lifestyle.Scoped);
            container.Register<LongSharesEnumTranslator, LongSharesEnumTranslator>(Lifestyle.Scoped);
            container.Register<SecurityEnumTranslator, SecurityEnumTranslator>(Lifestyle.Scoped);
            container.Register<NotificationEnumTranslator, NotificationEnumTranslator>(Lifestyle.Scoped);
            container.Register<TaxEnumTranslator, TaxEnumTranslator>(Lifestyle.Scoped);
            container.Register<TransactionEnumTranslator, TransactionEnumTranslator>(Lifestyle.Scoped);
            container.Register<WorkflowEnumTranslator, WorkflowEnumTranslator>(Lifestyle.Scoped);
            container.Register<BlackoutPeriodElectionTranslator, BlackoutPeriodElectionTranslator>(Lifestyle.Scoped);
            container.Register<LookUpCategoryTranslator, LookUpCategoryTranslator>(Lifestyle.Scoped);
            container.Register<IFIXService, FIXService>(Lifestyle.Scoped);
            container.Register<IOrderRepository, OrderRepository>(Lifestyle.Scoped);
            container.Register<ILongSharesLotUpdateManagerFactory, LongSharesLotUpdateManagerFactory>(Lifestyle.Scoped);
            container.Register<ESPPEnumTranslator, ESPPEnumTranslator>(Lifestyle.Scoped);
            container.Register<ILongSharesQueryFactory, LongSharesQueryFactory>(Lifestyle.Scoped);
            container.Register<IFeatureService, FeatureService>();
            container.Register<IFeatureFilterRepository, FeatureFilterRepository>();
            container.Collection.Register(typeof(IFeature), new List<Type>() { typeof(DocumentManagementFeature), typeof(ProfitInterestFeature) });
            container.Register<ICompanyContactRepository, CompanyContactRepository>();
            container.Register<IDocumentManagementService, DocumentManagementService>(Lifestyle.Scoped);
            container.Register<IDocumentManagementRepository, DocumentManagementRepository>(Lifestyle.Scoped);
            container.Register<IDistributionPackageCreateValidator, DistributionPackageCreateValidator>(Lifestyle.Scoped);
            container.Register<IExerciseAcceptancePackageCreateValidator, ExerciseAcceptancePackageCreateValidator>(Lifestyle.Scoped);
            container.Register<IGrantAcceptancePackageCreateValidator, GrantAcceptancePackageCreateValidator>(Lifestyle.Scoped);
            container.Register<IGrantAcceptancePackageUpdateValidator, GrantAcceptancePackageUpdateValidator>(Lifestyle.Scoped);
            container.Register<IPackageDeleteValidator, PackageDeleteValidator>(Lifestyle.Scoped);
            container.Register<ISecurityCertificatePackageCreateValidator, SecurityCertificatePackageCreateValidator>(Lifestyle.Scoped);
            container.Register<ISeedCapitalAcceptancePackageCreateValidator, SeedCapitalAcceptancePackageCreateValidator>(Lifestyle.Scoped);
            container.Register<ISignaturePackageCreateValidator, SignaturePackageCreateValidator>(Lifestyle.Scoped);
            container.Register<IPlanRoundingProvider, PlanRoundingProvider>(Lifestyle.Scoped);
            // Register Partner API client and factory
            container.RegisterSingleton<PartnerApiHttpClient>();
            container.RegisterSingleton<IPartnerAPIClientFactory, PartnerAPIClientFactory>();
            container.Register<ILongSharesBackgroundJobs, LongSharesBackgroundJobs>(Lifestyle.Scoped);
            container.Register<IEquityHolderEnumTranslator, EquityHolderEnumTranslator>(Lifestyle.Singleton);

            container.Register(typeof(ILog<>), typeof(Log4NetAdapter<>), Lifestyle.Singleton);

            // non-db dependency injection
            container.Register<IPathProvider>(() => new TestPathProvider(""));

            // verify IOC
            container.Verify();
            return container;
        }

        public void Dispose()
        {
            var currentScope = _container.GetCurrentLifetimeScope();
            currentScope?.Dispose();
        }
    }
}
