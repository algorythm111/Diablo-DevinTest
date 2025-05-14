using Certent.EM.AppMonitoring;
using Certent.EM.AppMonitoring.Enrichment;
using Certent.EM.AppMonitoring.Enrichment.Interfaces;
using Certent.EM.AppMonitoring.NewRelic;
using Certent.EM.AppMonitoring.NewRelic.Serialization;
using Certent.EM.DocumentManagement.Abstractions;
using Certent.EM.DocumentManagement.Abstractions.Models;
using Certent.EM.DocumentManagement.ESignGenie;
using Certent.EM.Hangfire.Abstractions;
using EM.BusinessLogic.Analytics.Validation;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Documents.DocPackages.Validation;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Envelopes.Validation;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.DomainServices.XIgnite;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Merge;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Services.Interfaces;
using EM.BusinessLogic.Services.Logi;
using EM.BusinessLogic.Services.PourOver;
using EM.DTO.GlobalCacheContracts;
using EM.Entities;
using EM.Entities.BackgroundJobs;
using EM.Entities.DataAccess;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Infrastructure;
using EM.Entities.Repositories.Logi;
using EM.Entities.Repositories.Validation;
using EM.Imports.Common.DataAccess;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.Factories;
using EM.Imports.Common.Factories.Interfaces;
using EM.Imports.Common.Services;
using EM.Imports.Common.Services.Interfaces;
using EM.Imports.LSSales.DataAccess;
using EM.Imports.LSSales.DataAccess.Interfaces;
using EM.Imports.LSSales.Services;
using EM.Imports.LSSales.Services.Interfaces;
using EM.Imports.PPTContacts.DataAccess;
using EM.Imports.PPTContacts.DataAccess.Interfaces;
using EM.Imports.PPTContacts.Services;
using EM.Imports.PPTContacts.Services.Interfaces;
using EM.Imports.UploadDocuments.DataAccess;
using EM.Imports.UploadDocuments.DataAccess.Interfaces;
using EM.Imports.UploadDocuments.Services;
using EM.Imports.UploadDocuments.Services.Interfaces;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Account.Services;
using EM.LogiServices.Common;
using EM.LogiServices.Datasource.Interfaces;
using EM.LogiServices.Datasource.Services;
using EM.LogiServices.Group.Interfaces;
using EM.LogiServices.Group.Services;
using EM.LogiServices.Report.Interfaces;
using EM.Services.Adatpers;
using EM.Services.Background;
using EM.Services.Controllers;
using EM.Services.Providers;
using EM.Services.Providers.CurrencyRates;
using EM.Services.Services;
using EM.Tests.Helpers;
using EM.Utilities;
using EM.Utilities.Interfaces;
using Medallion.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Xunit.Abstractions;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace EM.Tests
{
    public abstract class BaseTest : IDisposable
    {
        private readonly ServiceProvider _container;
        private readonly IServiceScope _scope;

        public string DefaultUser => ConfigurationManager.AppSettings["username"];
        public ILogger<T> GetLogger<T>() => _scope.ServiceProvider.GetService<ILogger<T>>();
        public IUserRepository UserRepository => _scope.ServiceProvider.GetService<IUserRepository>();
        public IUserValidationRepository UserValidationRepository => _scope.ServiceProvider.GetService<IUserValidationRepository>();
        public IAwardRepository AwardRepository => _scope.ServiceProvider.GetService<IAwardRepository>();
        public ICompanyRepository CompanyRepository => _scope.ServiceProvider.GetService<ICompanyRepository>();
        public ICompanyPlanRuleRepository CompanyPlanRuleRepository => _scope.ServiceProvider.GetService<ICompanyPlanRuleRepository>();
        public ICompanyPlanRuleService CompanyPlanRuleService => _scope.ServiceProvider.GetService<ICompanyPlanRuleService>();
        public IFxRateRepository FxRateRepository => _scope.ServiceProvider.GetService<IFxRateRepository>();
        public IEquityHolderAttributeRepository EquityHolderAttributeRepository => _scope.ServiceProvider.GetService<IEquityHolderAttributeRepository>();
        public IEquityHolderAttributeMappingRepository EquityHolderAttributeMappingRepository => _scope.ServiceProvider.GetService<IEquityHolderAttributeMappingRepository>();
        public IFieldLevelRestrictionMaskingRepository FieldLevelRestrictionMaskingRepository => _scope.ServiceProvider.GetService<IFieldLevelRestrictionMaskingRepository>();
        public IFieldLevelRestrictionFilterRepository FieldLevelRestrictionFilterRepository => _scope.ServiceProvider.GetService<IFieldLevelRestrictionFilterRepository>();
        public MaskingHelper MaskingHelper => _scope.ServiceProvider.GetService<MaskingHelper>();
        public IEquityHolderAttributeService EquityHolderAttributeService => _scope.ServiceProvider.GetService<IEquityHolderAttributeService>();
        public IEquityHolderAttributeMappingService EquityHolderAttributeMappingService => _scope.ServiceProvider.GetService<IEquityHolderAttributeMappingService>();
        public IReportRestrictionService ReportRestrictionService => _scope.ServiceProvider.GetService<IReportRestrictionService>();
        public IBulkAccountingUpdateService BulkAccountingUpdateService => _scope.ServiceProvider.GetService<IBulkAccountingUpdateService>();
        public IReportRestrictionRepository ReportRestrictionRepository => _scope.ServiceProvider.GetService<IReportRestrictionRepository>();
        public IRestrictionService RestrictionService => _scope.ServiceProvider.GetService<IRestrictionService>();
        public IRestrictionRepository RestrictionRepository => _scope.ServiceProvider.GetService<IRestrictionRepository>();
        public IGrantAttributeService GrantAttributeService => _scope.ServiceProvider.GetService<IGrantAttributeService>();
        public IGrantAttributeMappingRepository GrantAttributeMappingRepository => _scope.ServiceProvider.GetService<IGrantAttributeMappingRepository>();
        public ITransactionAttributeService TransactionAttributeService => _scope.ServiceProvider.GetService<ITransactionAttributeService>();

        public ICurrencyRatesProvider CurrencyRatesProvider => _scope.ServiceProvider.GetService<ICurrencyRatesProvider>();
        public ILegacyRepository LegacyRepository => _scope.ServiceProvider.GetService<ILegacyRepository>();
        public ITaxRepository TaxRepository => _scope.ServiceProvider.GetService<ITaxRepository>();
        public ITerminationRepository TerminationRepository => _scope.ServiceProvider.GetService<ITerminationRepository>();
        public IBrokerRepository BrokerRepository => _scope.ServiceProvider.GetService<IBrokerRepository>();
        public IConnectorRepository ConnectorRepository => _scope.ServiceProvider.GetService<IConnectorRepository>();
        public IEquityHolderRepository EquityHolderRepository => _scope.ServiceProvider.GetService<IEquityHolderRepository>();
        public ISecuritiesRepository SecuritiesRepository => _scope.ServiceProvider.GetService<ISecuritiesRepository>();
        public IPlanRepository PlanRepository => _scope.ServiceProvider.GetService<IPlanRepository>();
        public ITransactionRepository TransactionRepository => _scope.ServiceProvider.GetService<ITransactionRepository>();
        public ISiteRepository SiteRepository => _scope.ServiceProvider.GetService<ISiteRepository>();
        public IReportRepository ReportRepository => _scope.ServiceProvider.GetService<IReportRepository>();
        public IOracleContext Database => _scope.ServiceProvider.GetService<IOracleContext>();
        public IPathProvider PathProvider => _scope.ServiceProvider.GetService<IPathProvider>();
        public IAccountingRepository AccountingRepository => _scope.ServiceProvider.GetService<IAccountingRepository>();
        public IAwardValidationRepository AwardValidationRepository => _scope.ServiceProvider.GetService<IAwardValidationRepository>();
        public IAnalyticsValidationRepository AnalyticsValidationRepository => _scope.ServiceProvider.GetService<IAnalyticsValidationRepository>();
        public IAccountingValidationRepository AccountingValidationRepository => _scope.ServiceProvider.GetService<IAccountingValidationRepository>();
        public IEquityHolderValidationRepository EquityHolderValidationRepository => _scope.ServiceProvider.GetService<IEquityHolderValidationRepository>();
        public IPlanValidationRepository PlanValidationRepository => _scope.ServiceProvider.GetService<IPlanValidationRepository>();
        public ICompanyValidationRepository CompanyValidationRepository => _scope.ServiceProvider.GetService<ICompanyValidationRepository>();
        public IWorkflowRepository WorkflowRepository => _scope.ServiceProvider.GetService<IWorkflowRepository>();
        public IBatchJobStatusRepository BatchJobStatusRepository => _scope.ServiceProvider.GetService<IBatchJobStatusRepository>();
        public ILookupRepository LookupRepository => _scope.ServiceProvider.GetService<ILookupRepository>();
        public ISection16Repository Section16Repository => _scope.ServiceProvider.GetService<ISection16Repository>();
        public IIntegrationRepository IntegrationRepository => _scope.ServiceProvider.GetService<IIntegrationRepository>();
        public ILookupValidationRepository LookupValidationRepository => _scope.ServiceProvider.GetService<ILookupValidationRepository>();
        public IXignite Xiginite => _scope.ServiceProvider.GetService<IXignite>();
        public ITransactionAttributeMappingRepository TransactionAttributeMappingRepository => _scope.ServiceProvider.GetService<ITransactionAttributeMappingRepository>();
        public ITransactionValidationRepository TransactionValidationRepository => _scope.ServiceProvider.GetService<ITransactionValidationRepository>();
        public IDividendRepository DividendRepository => _scope.ServiceProvider.GetService<DividendRepository>();
        public ISearchRepository SearchRepository => _scope.ServiceProvider.GetService<ISearchRepository>();
        public ICommunicationRepository CommunicationRepository => _scope.ServiceProvider.GetService<ICommunicationRepository>();
        public IDocumentRepository DocumentRepository => _scope.ServiceProvider.GetService<IDocumentRepository>();
        public IEventRepository EventRepository => _scope.ServiceProvider.GetService<IEventRepository>();
        public IESPPRepository ESPPRepository => _scope.ServiceProvider.GetService<IESPPRepository>();
        public IESPPPlansRepository ESPPPlansRepository => _scope.ServiceProvider.GetService<IESPPPlansRepository>();
        public IESPPDispositionsRepository EsppDispositionsRepository => _scope.ServiceProvider.GetService<IESPPDispositionsRepository>();
        public IESPPOfferingPeriodsRepository EsppOfferingPeriodsRepository => _scope.ServiceProvider.GetService<IESPPOfferingPeriodsRepository>();
        public IESPPForfeitureExpPercentRepository EsppForfeitureExpPercentRepository => _scope.ServiceProvider.GetService<IESPPForfeitureExpPercentRepository>();
        public IESPPEquityholderPayrollDataRepository EsppEquityholderPayrollDataRepository => _scope.ServiceProvider.GetService<IESPPEquityholderPayrollDataRepository>();
        public IESPPVolatilityRateRepository EsppVolatilityRateRepository => _scope.ServiceProvider.GetService<IESPPVolatilityRateRepository>();
        public IESPPNotificationPreferenceRepository ESPPNotificationPreferenceRepository => _scope.ServiceProvider.GetService<IESPPNotificationPreferenceRepository>();

        public IESPPParticipantPortalConfigRepository EsppParticipantPortalConfigRepository =>
            _scope.ServiceProvider.GetService<IESPPParticipantPortalConfigRepository>();

        public IMetricsRepository MetricsRepository => _scope.ServiceProvider.GetService<IMetricsRepository>();
        public IAuditTableRepository AuditTableRepository => _scope.ServiceProvider.GetService<IAuditTableRepository>();
        public ISchemaPropertiesRepository SchemaPropertiesRepository => _scope.ServiceProvider.GetService<ISchemaPropertiesRepository>();
        public ICompanyInformationRepository CompanyInformationRepository => _scope.ServiceProvider.GetService<CompanyInformationRepository>();
        public IESPPEligibilityRepository ESPPEligibilityRepository => _scope.ServiceProvider.GetService<IESPPEligibilityRepository>();
        public IESPPEnrollmentRepository ESPPEnrollmentRepository => _scope.ServiceProvider.GetService<IESPPEnrollmentRepository>();
        public IESPPEnrollmentPeriodRepository ESPPEnrollmentPeriodRepository => _scope.ServiceProvider.GetService<IESPPEnrollmentPeriodRepository>();
        public IESPPEmployeeTransactionRepository ESPPEmployeeTransactionRepository => _scope.ServiceProvider.GetService<IESPPEmployeeTransactionRepository>();
        public IESPPPayrollElectionRepository ESPPPayrollElectionRepository => _scope.ServiceProvider.GetService<IESPPPayrollElectionRepository>();
        public IESPPPurchasePeriodRepository ESPPPurchasePeriodRepository => _scope.ServiceProvider.GetService<IESPPPurchasePeriodRepository>();
        public IESPPPurchaseRepository ESPPPurchaseRepository => _scope.ServiceProvider.GetService<IESPPPurchaseRepository>();

        public IESPPTransactionsMoneyAmountRepository EsppTransactionsMoneyAmountRepository =>
            _scope.ServiceProvider.GetService<IESPPTransactionsMoneyAmountRepository>();
        public INotificationRepository NotificationRepository => _scope.ServiceProvider.GetService<INotificationRepository>();
        public INotificationDal NotificationDal => _scope.ServiceProvider.GetService<INotificationDal>();
        public INotificationQualifierRepository NotificationQualifierRepository => _scope.ServiceProvider.GetService<INotificationQualifierRepository>();
        public INotificationQualifierDal NotificationQualifierDal => _scope.ServiceProvider.GetService<INotificationQualifierDal>();
        public IEmailService EmailService => _scope.ServiceProvider.GetService<IEmailService>();
        public ITokenStoreRepository TokenStoreRepository => _scope.ServiceProvider.GetService<ITokenStoreRepository>();
        public IPartnerIntegrationRepository PartnerIntegrationRepository => _scope.ServiceProvider.GetService<IPartnerIntegrationRepository>();
        public IFeatureRepository FeatureRepository => _scope.ServiceProvider.GetService<IFeatureRepository>();
        public IFeatureService FeatureService => _scope.ServiceProvider.GetService<IFeatureService>();

        public IUserManagementRepository UserManagementRepository => _scope.ServiceProvider.GetService<UserManagementRepository>();
        public ICapControlsRepository CapControlsRepository => _scope.ServiceProvider.GetService<ICapControlsRepository>();
        public ISeedCapitalRepository SeedCapitalRepository => _scope.ServiceProvider.GetService<ISeedCapitalRepository>();
        public ISessionProvider SessionProvider => _scope.ServiceProvider.GetService<ISessionProvider>();
        public IFIXService FIXService => _scope.ServiceProvider.GetService<IFIXService>();
        public ILongSharesRepository LongSharesRepository => _scope.ServiceProvider.GetService<ILongSharesRepository>();
        public AwardEnumTranslator AwardEnumTranslator => _scope.ServiceProvider.GetService<AwardEnumTranslator>();
        public ExerciseEnumTranslator ExerciseEnumTranslator => _scope.ServiceProvider.GetService<ExerciseEnumTranslator>();
        public FeatureCodeEnumTranslator FeatureCodeEnumTranslator => _scope.ServiceProvider.GetService<FeatureCodeEnumTranslator>();
        public LongSharesEnumTranslator LongSharesEnumTranslator => _scope.ServiceProvider.GetService<LongSharesEnumTranslator>();
        public SecurityEnumTranslator SecurityEnumTranslator => _scope.ServiceProvider.GetService<SecurityEnumTranslator>();
        public NotificationEnumTranslator NotificationEnumTranslator => _scope.ServiceProvider.GetService<NotificationEnumTranslator>();
        public TaxEnumTranslator TaxEnumTranslator => _scope.ServiceProvider.GetService<TaxEnumTranslator>();
        public TransactionEnumTranslator TransactionEnumTranslator => _scope.ServiceProvider.GetService<TransactionEnumTranslator>();
        public WorkflowEnumTranslator WorkflowEnumTranslator => _scope.ServiceProvider.GetService<WorkflowEnumTranslator>();
        public LookUpCategoryTranslator LookUpCategoryTranslator => _scope.ServiceProvider.GetService<LookUpCategoryTranslator>();
        public ICompanyContactRepository CompanyContactRepository => _scope.ServiceProvider.GetService<ICompanyContactRepository>();
        public IDocumentManagementService DocumentManagementService => _scope.ServiceProvider.GetService<IDocumentManagementService>();
        public IEnvironmentService EnvironmentService => _scope.ServiceProvider.GetService<IEnvironmentService>();
        public IDocumentManagementRepository DocumentManagementRepository => _scope.ServiceProvider.GetService<IDocumentManagementRepository>();
        public IDistributionPackageCreateValidator DistributionCreateValidator => _scope.ServiceProvider.GetService<IDistributionPackageCreateValidator>();
        public IExerciseAgreementPackageCreateValidator ExerciseAgreementCreateValidator => _scope.ServiceProvider.GetService<IExerciseAgreementPackageCreateValidator>();
        public IGrantAcceptancePackageCreateValidator GrantAcceptanceCreateValidator => _scope.ServiceProvider.GetService<IGrantAcceptancePackageCreateValidator>();
        public IGrantAcceptancePackageUpdateValidator GrantAcceptanceUpdateValidator => _scope.ServiceProvider.GetService<IGrantAcceptancePackageUpdateValidator>();
        public IPackageDeleteValidator PackageDeleteValidator => _scope.ServiceProvider.GetService<IPackageDeleteValidator>();
        public ILongSharesBackgroundJobs LongSharesBackgroundJobs => _scope.ServiceProvider.GetService<ILongSharesBackgroundJobs>();
        public ITaLetterBackgroundJobs TaLetterBackgroundJobs => _scope.ServiceProvider.GetService<ITaLetterBackgroundJobs>();
        public ICertificateRepresentationPackageCreateValidator CertificateRepresentationPackageCreateValidator => _scope.ServiceProvider.GetService<ICertificateRepresentationPackageCreateValidator>();
        public ISeedCapitalAcceptancePackageCreateValidator SeedCapitalAcceptanceCreateValidator => _scope.ServiceProvider.GetService<ISeedCapitalAcceptancePackageCreateValidator>();
        public ISignaturePackageCreateValidator SignatureCreateValidator => _scope.ServiceProvider.GetService<ISignaturePackageCreateValidator>();
        public IPersistenceHelper PersistenceHelper => _scope.ServiceProvider.GetService<IPersistenceHelper>();
        public IEquityHolderGroupRepository EquityHolderGroupRepository => _scope.ServiceProvider.GetService<IEquityHolderGroupRepository>();
        public IEquityHolderQueryFactory EquityHolderQueryFactory => _scope.ServiceProvider.GetService<IEquityHolderQueryFactory>();
        public IAnalyticsRepository AnalyticsRepository => _scope.ServiceProvider.GetService<IAnalyticsRepository>();
        public IAnalyticsValidationRepository AnalyticsValidator => _scope.ServiceProvider.GetService<IAnalyticsValidationRepository>();
        public IDocumentManagementMigrationRepository DocumentManagementMigrationRepository => _scope.ServiceProvider.GetService<IDocumentManagementMigrationRepository>();
        public IPhoneNumberUtil PhoneNumberUtil => _scope.ServiceProvider.GetService<IPhoneNumberUtil>();
        public IOracleFunctions OracleFunctions => _scope.ServiceProvider.GetService<IOracleFunctions>();
        public IGrantDal GrantDal => _scope.ServiceProvider.GetService<IGrantDal>();
        public IDocumentManagementDal DocumentManagementDal => _scope.ServiceProvider.GetService<IDocumentManagementDal>();
        public IHangfireJobs HangfireJobManager => _scope.ServiceProvider.GetService<IHangfireJobs>();
        public IMergeService MergeService => _scope.ServiceProvider.GetService<IMergeService>();
        public INotificationService NotificationService => _scope.ServiceProvider.GetService<INotificationService>();
        public INotificationBackgroundJobs NotificationBackgroundJobs => _scope.ServiceProvider.GetService<INotificationBackgroundJobs>();
        public IGrantNumberRepository GrantNumberRepository => _scope.ServiceProvider.GetService<IGrantNumberRepository>();
        #region Logi Symphony
        public ILogiReportRepository LogiReportRepository => _scope.ServiceProvider.GetService<ILogiReportRepository>();
        public ILogiGroupService LogiGroupService => _scope.ServiceProvider.GetService<ILogiGroupService>();
        public ILogiApiGroupService LogiGroupPostService => _scope.ServiceProvider.GetService<ILogiApiGroupService>();
        public ILogiAPICallHelper LogiAPICallHelper => _scope.ServiceProvider.GetService<ILogiAPICallHelper>();
        public ILogiAccountService LogiAccountService => _scope.ServiceProvider.GetService<ILogiAccountService>();
        public ILogiApiAccountService LogiApiAccountService => _scope.ServiceProvider.GetService<ILogiApiAccountService>();
        public ILogiUserRepository LogiUserRepository => _scope.ServiceProvider.GetService<ILogiUserRepository>();
        public ILogiApiSessionService LogiApiSessionService => _scope.ServiceProvider.GetService<ILogiApiSessionService>();
        public ILogiAPIUserSessionManagement LogiAPIUsersSessionManagement => _scope.ServiceProvider.GetService<ILogiAPIUserSessionManagement>();
        public ILogiReportService LogiReportService => _scope.ServiceProvider.GetService<ILogiReportService>();
        public ILogiApiReportService LogiApiReportService => _scope.ServiceProvider.GetService<ILogiApiReportService>();
        public IEMSGlobalCache EMSGlobalCache => _scope.ServiceProvider.GetService<IEMSGlobalCache>();
        public IEMSAppGlobalCacheRepository EMSAppGlobalCacheRepository => _scope.ServiceProvider.GetService<IEMSAppGlobalCacheRepository>();
        public ILogiDatasourceService LogiDatasourceService => _scope.ServiceProvider.GetService<ILogiDatasourceService>();
        public ILogiApiDatasourceService LogiAPIDatasourceService => _scope.ServiceProvider.GetService<ILogiApiDatasourceService>();
        #endregion

        #region Pour Over
        public IPourOverService PourOverService => _scope.ServiceProvider.GetService<IPourOverService>();
        #endregion
        public SessionScaffolder SessionScaffolder { get; private set; }

        protected BaseTest(ITestOutputHelper logger = null)
        {
            if (_container == null)
            {
                _container = RegisterIOC(logger);
                _scope = _container.CreateScope();
            }

            var tokenGenerator = new TokenGenerator(Database);
            SessionScaffolder = new SessionScaffolder(Database, UserRepository, CompanyRepository, LegacyRepository, PathProvider, tokenGenerator, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository);
        }

        private ServiceProvider RegisterIOC(ITestOutputHelper logger)
        {
            // register IOC
            var collection = new ServiceCollection();

            // logger
            collection.AddLogging(o => o.ClearProviders()
                    .AddProvider(new TestHelperLogProvider(logger))
                    .SetMinimumLevel(LogLevel.Trace));

            // connection
            collection.AddScoped<IOracleContext, OracleContext>();
            collection.AddSingleton<IOracleFunctions, OracleFunctionsProxy>();
            // replace line above with nsub registration to decouple tests from live db connection and have pure unit tests
            //container.Register(() => NSubstitute.Substitute.For<IOracleContext>(), );

            collection.AddSingleton<IDistributedLockProvider>(_ => NSubstitute.Substitute.For<IDistributedLockProvider>());

            //session providers
            collection.AddScoped<ISessionProvider, SessionProvider>();
            collection.AddScoped<IEMSAppGlobalCacheRepository, EMSAppGlobalCacheRepository>();
            collection.AddScoped<IEMSGlobalCache, EMSGlobalCacheProvider>();

            // database mappings
            collection.AddScoped<IEquityHolderAttributeMappingRepository, EquityHolderAttributeMappingRepository>();
            collection.AddScoped<IEquityHolderAttributeRepository, EquityHolderAttributeRepository>();
            collection.AddScoped<IEquityHolderAttributeMappingRepository, EquityHolderAttributeMappingRepository>();
            collection.AddScoped<IFieldLevelRestrictionMaskingRepository, FieldLevelRestrictionMaskingRepository>();
            collection.AddScoped<IFieldLevelRestrictionFilterRepository, FieldLevelRestrictionFilterRepository>();
            collection.AddScoped<IReportRestrictionRepository, ReportRestrictionRepository>();
            collection.AddScoped<IRestrictionRepository, RestrictionRepository>();
            collection.AddScoped<IGrantAttributeRepository, GrantAttributeRepository>();
            collection.AddScoped<ITransactionAttributeRepository, TransactionAttributeRepository>();
            collection.AddScoped<ITransactionAttributeMappingRepository, TransactionAttributeMappingRepository>();
            collection.AddScoped<IMergeService, MergeService>();
            collection.AddScoped<INotificationService, NotificationService>();
            collection.AddScoped<ISessionInfoRepository, SessionInfoRepository>();
            collection.AddScoped<IUserRepository, UserRepository>();
            collection.AddScoped<IUserValidationRepository, UserValidationRepository>();
            collection.AddScoped<IAwardRepository, AwardRepository>();
            collection.AddScoped<ICompanyRepository, CompanyRepository>();
            collection.AddScoped<IFxRateRepository, FxRateRepository>();
            collection.AddScoped<ICompanyPlanRuleRepository, CompanyPlanRuleRepository>();
            collection.AddScoped<ICompanyRuleValidationRepository, CompanyRuleValidationRepository>();
            collection.AddScoped<ICompanyPlanRuleService, CompanyPlanRuleService>();
            collection.AddScoped<ICurrencyRatesProvider, CurrencyRatesProvider>();
            collection.AddScoped<ITaxRepository, TaxRepository>();
            collection.AddScoped<IBrokerRepository, BrokerRepository>();
            collection.AddScoped<IConnectorRepository, ConnectorRepository>();
            collection.AddScoped<IEquityHolderRepository, EquityHolderRepository>();
            collection.AddScoped<IPlanRepository, PlanRepository>();
            collection.AddScoped<ISecuritiesRepository, SecuritiesRepository>();
            collection.AddScoped<ILegacyRepository, LegacyRepository>();
            collection.AddScoped<ITransactionRepository, TransactionRepository>();
            collection.AddScoped<IWorkflowRepository, WorkflowRepository>();
            collection.AddScoped<IBatchJobStatusRepository, BatchJobStatusRepository>();
            collection.AddScoped<ISiteRepository, SiteRepository>();
            collection.AddScoped<IESPPRepository, ESPPRepository>();
            collection.AddScoped<IReportRepository, ReportRepository>();
            collection.AddScoped<IAccountingRepository, AccountingRepository>();
            collection.AddScoped<IAwardValidationRepository, AwardValidationRepository>();
            collection.AddScoped<IAnalyticsValidationRepository, AnalyticsValidationRepository>();
            collection.AddScoped<IAccountingValidationRepository, AccountingValidationRepository>();
            collection.AddScoped<IEquityHolderValidationRepository, EquityHolderValidationRepository>();
            collection.AddScoped<IPlanValidationRepository, PlanValidationRepository>();
            collection.AddScoped<ICompanyValidationRepository, CompanyValidationRepository>();
            collection.AddScoped<ITransactionValidationRepository, TransactionValidationRepository>();
            collection.AddScoped<ILookupRepository, LookupRepository>();
            collection.AddScoped<ISection16Repository, Section16Repository>();
            collection.AddScoped<IIntegrationRepository, IntegrationRepository>();
            collection.AddScoped<ILookupValidationRepository, LookupValidationRepository>();
            collection.AddScoped<ISearchRepository, SearchRepository>();
            collection.AddScoped<ICommunicationRepository, CommunicationRepository>();
            collection.AddScoped<IDocumentRepository, DocumentRepository>();
            collection.AddScoped<IEventRepository, EventRepository>();
            collection.AddScoped<IMetricsRepository, MetricsRepository>();
            collection.AddScoped<IESPPPlansRepository, ESPPPlansRepository>();
            collection.AddScoped<IESPPProviderRepository, ESPPProviderRepository>();
            collection.AddScoped<IESPPDispositionsRepository, ESPPDispositionsRepository>();
            collection.AddScoped<IESPPOfferingPeriodsRepository, ESPPOfferingPeriodsRepository>();
            collection.AddScoped<IESPPVolatilityRateRepository, ESPPVolatilityRateRepository>();
            collection.AddScoped<IESPPNotificationPreferenceRepository, ESPPNotificationPreferenceRepository>();
            collection.AddScoped<IESPPForfeitureExpPercentRepository, ESPPForfeitureExpPercentRepository>();
            collection.AddScoped<IAuditTableRepository, AuditTableRepository>();
            collection.AddScoped<ISchemaPropertiesRepository, SchemaPropertiesRepository>();
            collection.AddScoped<ICompanyInformationRepository, CompanyInformationRepository>();
            collection.AddScoped<IESPPParticipantPortalConfigRepository, ESPPParticipantPortalConfigRepository>();
            collection.AddScoped<IESPPEquityholderPayrollDataRepository, ESPPEquityholderPayrollDataRepository>();
            collection.AddScoped<IESPPEligibilityRepository, ESPPEligibilityRepository>();
            collection.AddScoped<IESPPEnrollmentRepository, ESPPEnrollmentRepository>();
            collection.AddScoped<IESPPEnrollmentPeriodRepository, ESPPEnrollmentPeriodRepository>();
            collection.AddScoped<IESPPEmployeeTransactionRepository, ESPPEmployeeTransactionRepository>();
            collection.AddScoped<IESPPPayrollElectionRepository, ESPPPayrollElectionRepository>();
            collection.AddScoped<IESPPPurchasePeriodRepository, ESPPPurchasePeriodRepository>();
            collection.AddScoped<IESPPPurchaseRepository, ESPPPurchaseRepository>();
            collection.AddScoped<IESPPTransactionsMoneyAmountRepository, ESPPTransactionsMoneyAmountRepository>();
            collection.AddScoped<IUserManagementRepository, UserManagementRepository>();
            collection.AddScoped<ICapControlsRepository, CapControlsRepository>();
            collection.AddScoped<ISeedCapitalRepository, SeedCapitalRepository>();
            collection.AddScoped<ISeedCapitalCalculatorService, SeedCapitalCalculatorService>();
            collection.AddScoped<ISandboxEmailRepository, SandboxEmailRepository>();
            collection.AddScoped<INotificationRepository, NotificationRepository>();
            collection.AddScoped<INotificationDal, NotificationDal>();
            collection.AddScoped<INotificationQualifierRepository, NotificationQualifierRepository>();
            collection.AddScoped<INotificationQualifierDal, NotificationQualifierDal>();
            collection.AddScoped<IEmailService, SendGridEmailService>();
            collection.AddScoped<ITokenStoreRepository, TokenStoreRepository>();
            collection.AddScoped<IPartnerIntegrationRepository, PartnerIntegrationRepository>();
            collection.AddScoped<IFeatureRepository, FeatureRepository>();
            collection.AddSingleton<FeatureCacheRepository>();
            collection.AddScoped<ILongSharesRepository, LongSharesRepository>();
            collection.AddScoped<ILongSharesLotRepository, LongSharesLotRepository>();
            collection.AddScoped<AwardEnumTranslator>();
            collection.AddScoped<IAwardEnumTranslator, AwardEnumTranslator>();
            collection.AddScoped<ExerciseEnumTranslator>();
            collection.AddScoped<IExerciseEnumTranslator, ExerciseEnumTranslator>();
            collection.AddScoped<FeatureCodeEnumTranslator>();
            collection.AddScoped<LongSharesEnumTranslator>();
            collection.AddScoped<SecurityEnumTranslator>();
            collection.AddScoped<NotificationEnumTranslator>();
            collection.AddScoped<TaxEnumTranslator>();
            collection.AddScoped<TransactionEnumTranslator>();
            collection.AddScoped<ITransactionEnumTranslator, TransactionEnumTranslator>();
            collection.AddScoped<WorkflowEnumTranslator>();
            collection.AddScoped<BlackoutPeriodElectionTranslator>();
            collection.AddScoped<LookUpCategoryTranslator>();
            collection.AddScoped<FeatureFilterKeyEnumTranslator>();
            collection.AddScoped<IFIXService, FIXService>();
            collection.AddScoped<IOrderRepository, OrderRepository>();
            collection.AddScoped<ILongSharesLotUpdateManagerFactory, LongSharesLotUpdateManagerFactory>();
            collection.AddScoped<ESPPEnumTranslator>();
            collection.AddScoped<ILongSharesQueryFactory, LongSharesQueryFactory>();
            collection.AddScoped<IFeatureService, FeatureService>();
            collection.AddScoped<IFeatureFilterRepository, FeatureFilterRepository>();
            collection.AddScoped<IFeature, DocumentManagementFeature>();
            collection.AddScoped<IFeature, ProfitInterestFeature>();
            collection.AddScoped<IFeature, FileManagerFeature>();
            collection.AddScoped<IFeature, EnableDividendProcessingNextgen>();
            collection.AddScoped<IFeature, SecurityAdminRestrictionFeature>();
            collection.AddScoped<IFeature, EnableGrantTransfers>();
            collection.AddScoped<IFeature, EnhancedAccountingFeature>();
            collection.AddScoped<IFeature, EnhancedTerminationFeature>();
            collection.AddScoped<ICompanyContactRepository, CompanyContactRepository>();
            collection.AddScoped<ICompanyContactService, CompanyContactService>();
            collection.AddScoped<IContactInfoRepository, ContactInfoRepository>();
            collection.AddScoped<IEnvironmentService, EnvironmentService>();
            collection.AddScoped<ISeedCapitalTransactionRepository, SeedCapitalTransactionRepository>();
            collection.AddScoped<IDocumentManagementService, DocumentManagementService>();
            collection.AddScoped<IDocumentManagementRepository, DocumentManagementRepository>();
            collection.AddScoped<IDistributionPackageCreateValidator, DistributionPackageCreateValidator>();
            collection.AddScoped<IDistributionPackageUpdateValidator, DistributionPackageUpdateValidator>();
            collection.AddScoped<IEnvelopeEventValidator, EnvelopeEventValidator>();
            collection.AddScoped<IExerciseAgreementPackageCreateValidator, ExerciseAgreementPackageCreateValidator>();
            collection.AddScoped<IExerciseAgreementPackageUpdateValidator, ExerciseAgreementPackageUpdateValidator>();
            collection.AddScoped<IGrantAcceptancePackageCreateValidator, GrantAcceptancePackageCreateValidator>();
            collection.AddScoped<IGrantAcceptancePackageUpdateValidator, GrantAcceptancePackageUpdateValidator>();
            collection.AddScoped<IPackageDeleteValidator, PackageDeleteValidator>();
            collection.AddScoped<ICertificateRepresentationPackageCreateValidator, CertificateRepresentationPackageCreateValidator>();
            collection.AddScoped<ICertificateRepresentationPackageUpdateValidator, CertificateRepresentationPackageUpdateValidator>();
            collection.AddScoped<ISeedCapitalAcceptancePackageCreateValidator, SeedCapitalAcceptancePackageCreateValidator>();
            collection.AddScoped<ISeedCapitalAcceptancePackageUpdateValidator, SeedCapitalAcceptancePackageUpdateValidator>();
            collection.AddScoped<ISignaturePackageCreateValidator, SignaturePackageCreateValidator>();
            collection.AddScoped<ISignaturePackageUpdateValidator, SignaturePackageUpdateValidator>();
            collection.AddScoped<IStandAlonePackageCreateValidator, StandAlonePackageCreateValidator>();
            collection.AddSingleton<IFileService, FileService>();
            collection.AddScoped<IEquityHolderQueryFactory, EquityHolderQueryFactory>();
            collection.AddScoped<IFeature, InvestorLinkingFeature>();
            collection.AddScoped<IFeature, EnableRetirementEligibilityRule>();
            collection.AddScoped<IGrantNumberRepository, GrantNumberRepository>();
            // Register Partner API client and factory
            collection.AddSingleton<PartnerApiHttpClient>();
            collection.AddSingleton<IPartnerAPIClientFactory, PartnerAPIClientFactory>();
            collection.AddScoped<ILongSharesBackgroundJobs, LongSharesBackgroundJobs>();
            collection.AddScoped<ITaLetterBackgroundJobs, TaLetterBackgroundJobs>();
            collection.AddScoped<INotificationBackgroundJobs, NotificationBackgroundJobs>();
            collection.AddScoped<IEquityHolderEnumTranslator, EquityHolderEnumTranslator>();
            collection.AddSingleton<IPersistenceHelper, PersistenceHelper>();
            collection.AddScoped<MaskingHelper>();
            collection.AddScoped<IEquityHolderGroupRepository, EquityHolderGroupRepository>();
            collection.AddScoped<OutcomeScenarioValidator>();
            collection.AddScoped<CarveOutAllocationsValidator>();
            collection.AddScoped<AnalyticsEnumTranslator>();
            collection.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
            collection.AddScoped<IAnalyticsValidationRepository, AnalyticsValidationRepository>();
            collection.AddScoped<OutcomeScenarioValidator>();
            collection.AddScoped<CarveOutAllocationsValidator>();
            collection.AddScoped<AnalyticsEnumTranslator>();
            collection.AddScoped<IDocumentManagementMigrationRepository, DocumentManagementMigrationRepository>();
            collection.AddScoped<IMigrationScheduleDal, MigrationScheduleDal>();
            collection.AddScoped<EventServiceFactory>();
            collection.AddScoped<IEventServiceLoggerAdapter, EventServiceLoggerAdapter>();
            collection.AddScoped<IEnrichment>(isp => new Enrichment()
                .AddKeyValueEnricher("Environment", "Integration Tests")
                .AddKeyValueEnricher("MachineName", Environment.MachineName));
            collection.AddScoped<IEventService<DocumentManagementCompanyDataMigrationEvent>>(isp => isp.GetRequiredService<EventServiceFactory>()
                 .CreateNewRelicEventService<DocumentManagementCompanyDataMigrationEvent>(isp.GetRequiredService<IOptions<NewRelicConfigurationProvider>>().Value,
                     isp.GetRequiredService<IEventServiceLoggerAdapter>(),
                     isp.GetRequiredService<IHttpClientFactory>().CreateClient("general-client"),
                     isp.GetRequiredService<IEnrichment>(),
                     new List<JsonConverter>()
                     {
                        new BooleanConverter("true", "false"),
                        new DateConverter(),
                        new StringEnumConverter()
                     }));
            collection.AddScoped<IEventService<DocumentManagementDocumentMigrationEvent>>(isp => isp.GetRequiredService<EventServiceFactory>()
                .CreateNewRelicEventService<DocumentManagementDocumentMigrationEvent>(isp.GetRequiredService<IOptions<NewRelicConfigurationProvider>>().Value,
                    isp.GetRequiredService<IEventServiceLoggerAdapter>(),
                    isp.GetRequiredService<IHttpClientFactory>().CreateClient("general-client"),
                    isp.GetRequiredService<IEnrichment>(),
                    new List<JsonConverter>()
                    {
                        new BooleanConverter("true", "false"),
                        new DateConverter(),
                        new StringEnumConverter()
                    }));
            collection.AddScoped<IEventService<DocumentManagementMigrationEvent>>(isp => isp.GetRequiredService<EventServiceFactory>()
                .CreateNewRelicEventService<DocumentManagementMigrationEvent>(isp.GetRequiredService<IOptions<NewRelicConfigurationProvider>>().Value,
                    isp.GetRequiredService<IEventServiceLoggerAdapter>(),
                    isp.GetRequiredService<IHttpClientFactory>().CreateClient("general-client"),
                    isp.GetRequiredService<IEnrichment>(),
                    new List<JsonConverter>()
                    {
                        new BooleanConverter("true", "false"),
                        new DateConverter(),
                        new StringEnumConverter()
                    }));
            collection.AddScoped<IEventService<DocumentManagementAutoDeletePackageRecipientLinkEvent>>(isp => isp.GetRequiredService<EventServiceFactory>()
                .CreateNewRelicEventService<DocumentManagementAutoDeletePackageRecipientLinkEvent>(isp.GetRequiredService<IOptions<NewRelicConfigurationProvider>>().Value,
                    isp.GetRequiredService<IEventServiceLoggerAdapter>(),
                    isp.GetRequiredService<IHttpClientFactory>().CreateClient("general-client"),
                    isp.GetRequiredService<IEnrichment>(),
                    new List<JsonConverter>()
                    {
                        new BooleanConverter("true", "false"),
                        new DateConverter(),
                        new StringEnumConverter()
                    }));
            collection.AddScoped<IAppMonitoringEventService, AppMonitoringEventService>();
            collection.AddScoped<PreclearanceEnumTranslator>();
            collection.AddScoped<IDocumentManagementDal, DocumentManagementDal>();
            collection.AddScoped<IEquityHolderAttributeService, EquityHolderAttributeService>();
            collection.AddScoped<IBulkAccountingUpdateService, BulkAccountingUpdateService>();
            collection.AddScoped<IBulkAccountingUpdateRepository, BulkAccountingUpdateRepository>();
            collection.AddScoped<IServicePeriodOverrideRepository, ServicePeriodOverrideRepository>();
            collection.AddScoped<IFairValueOverrideRepository, FairValueOverrideRepository>();
            collection.AddScoped<IExpenseOverrideRepository, ExpenseOverrideRepository>();
            collection.AddScoped<IForfeitureRateOverrideRepository,ForfeitureRateOverrideRepository>();
            collection.AddScoped<IGrantCancellationRepository, GrantCancellationRepository>();
            collection.AddScoped<IGrantRepository, GrantRepository>();
            collection.AddScoped<IEquityHolderAttributeMappingService, EquityHolderAttributeMappingService>();
            collection.AddScoped<IReportRestrictionService, ReportRestrictionService>();
            collection.AddScoped<IRestrictionService, RestrictionService>();
            collection.AddScoped<IGrantAttributeService, GrantAttributeService>();
            collection.AddScoped<IGrantAttributeMappingRepository, GrantAttributeMappingRepository>();
            collection.AddScoped<ITransactionAttributeService, TransactionAttributeService>();

            // Xignite
            collection.AddScoped<IXignite, Xignite>();
            collection.AddHttpClient<IXigniteClient, XigniteClient>();
            collection.AddScoped(isp => Options.Create(isp.GetService<IConfigurationRoot>().GetSection("XigniteConfiguration").Get<XigniteConfiguration>()));
            collection.AddScoped(isp => isp.GetRequiredService<IOptions<XigniteConfiguration>>().Value);

            #region Imports
            collection.AddScoped<IHangfireJobs, HangfireJobManager>();
            collection.AddScoped<IImportDal, ImportDal>();
            collection.AddScoped<IImportFactory, ImportFactory>();
            collection.AddScoped<IImportService, ImportService>();
            collection.AddScoped<IUploadDocumentsDal, UploadDocumentsDal>();
            collection.AddScoped<IUploadDocumentsService, UploadDocumentsService>();
            collection.AddScoped<IValidateService, ValidateService>();
            collection.AddScoped<IImportLsSalesService, ImportLsSalesService>();
            collection.AddScoped<IImportLsSalesDal, ImportLsSalesDal>();
            collection.AddScoped<IImportPPTContactsDal, ImportPPTContactsDal>();
            collection.AddScoped<IImportPPTContactsService, ImportPPTContactsService>();
            #endregion

            #region Logi Symphony
            collection.AddScoped<ILogiGroupService, LogiGroupService>();
            collection.AddScoped<ILogiApiGroupService, LogiApiGroupService>();
            collection.AddHttpClient<ILogiAPICallHelper, LogiAPICallHelper>();
            collection.AddScoped<ILogiAccountService, LogiAccountService>();
            collection.AddScoped<ILogiUserRepository, LogiUserRepository>();
            collection.AddScoped<ILogiApiSessionService, LogiApiSessionService>();
            collection.AddScoped<ILogiAPIUserSessionManagement, LogiAPIUserSessionManagement>();
            collection.AddScoped<ILogiDatasourceService, LogiDatasourceService>();
            collection.AddScoped<ILogiApiDatasourceService, LogiApiDatasourceService>();
            #endregion

            #region Pour Over
            collection.AddScoped<IPourOverRepository, PourOverRepository>();
            collection.AddScoped<IPourOverService, PourOverService>();
            
            #endregion

            //Add .Net Core Style Configuration
            collection.AddScoped(isp =>
            {
                var sectionHashtable = ConfigurationManager.GetSection("coreStyleConfiguration") as System.Collections.Hashtable;
                var keyValues = sectionHashtable.Cast<System.Collections.DictionaryEntry>().Select(x => new KeyValuePair<string, string>(x.Key.ToString(), x.Value.ToString()));
                return new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddInMemoryCollection(keyValues).Build();
            });

            collection.AddScoped(isp =>
            {
                return Options.Create(isp.GetService<IConfigurationRoot>().GetSection("DocMgmtProviderClientOptions").Get<DocMgmtProviderClientOptions>());
            });
            collection.AddScoped(isp =>
            {
                return Options.Create(isp.GetService<IConfigurationRoot>().GetSection("DocMgmtEnvelopeServiceOptions").Get<DocMgmtEnvelopeServiceOptions>());
            });

            collection.AddScoped(isp => Options.Create(isp.GetService<IConfigurationRoot>().GetSection("NewRelicConfiguration").Get<NewRelicConfigurationProvider>()));
            collection.AddMemoryCache();
            collection.AddHttpClient<IProviderClient, ProviderClient>()
                .AddTransientHttpErrorPolicy(builder => builder.WaitAndRetryAsync(new[]
                {
                    TimeSpan.FromSeconds(2),
                    TimeSpan.FromSeconds(4),
                    TimeSpan.FromSeconds(8)
                }));
            collection.AddHttpClient("general-client");
            collection.AddScoped<IDocMgmtEnvelopeService, EnvelopeService>();
            collection.AddScoped<IPhoneNumberUtil, PhoneNumberUtilProxy>();
            collection.AddScoped<IContactInfoDal, ContactInfoDal>();
            collection.AddScoped<IGrantDal, GrantDal>();
            collection.AddScoped<IPlanDal, PlanDal>();
            collection.AddScoped<ITransactionDal, TransactionDal>();
            collection.AddScoped<ILookupDal, LookupDal>();
            collection.AddScoped<IEmConfiguration>(x => new EmConfigurationProvider()
            {
                EmailDomain = "@certent.com",
                Environment = "local",
            });

            collection.AddScoped<IFeatureDal, FeatureDal>();
            collection.AddScoped<IDocumentManagementNotificationRepository, DocumentManagementNotificationRepository>();

            // non-db dependency injection
            collection.AddTransient<IPathProvider>(isp => new TestPathProvider(""));

            // build and verify IOC
            return collection.BuildServiceProvider(true);
        }

        public void Dispose()
        {
            _container.Dispose();
            _scope.Dispose();
        }
    }
}
