using Certent.EM.AppMonitoring;
using Certent.EM.AppMonitoring.Enrichment;
using Certent.EM.AppMonitoring.Enrichment.Interfaces;
using Certent.EM.AppMonitoring.NewRelic;
using Certent.EM.AppMonitoring.NewRelic.Serialization;
using Certent.EM.Correlation.Abstractions;
using Certent.EM.Correlation.NewRelic;
using Certent.EM.Correlation.NewRelicProvider;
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
using EM.BusinessLogic.FileManager;
using EM.BusinessLogic.FileManager.Base;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Merge;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Services.Interfaces;
using EM.Entities;
using EM.Entities.BackgroundJobs;
using EM.Entities.DataAccess;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Infrastructure;
using EM.Entities.Repositories.Validation;
using EM.Identity;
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
using EM.Services.Adatpers;
using EM.Services.Background;
using EM.Services.HangfireLogging;
using EM.Services.Mappings;
using EM.Services.Providers;
using EM.Services.Providers.CurrencyRates;
using EM.Services.Security;
using EM.Services.Services;
using EM.Utilities;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using EM.Utilities.Middleware;
using Hangfire;
using Hangfire.FluentNHibernateStorage;
using Hangfire.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Owin;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.OAuth;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Owin;
using Polly;
using Serilog;
using Snork.FluentNHibernateTools;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Dependencies;
using System.Web.Http.Dispatcher;
using System.Web.Mvc;
using ConfigurationManager = System.Configuration.ConfigurationManager;

[assembly: OwinStartup("SECURE", typeof(EM.Services.Startup))]
namespace EM.Services
{
    /// <summary>
    /// OWIN entry point. Happens slightly after Application_Start in global.asax
    /// </summary>
    public partial class Startup
    {
        private readonly Serilog.ILogger _logger = Log.Logger.ForContext<Startup>();

        /// <summary>
        /// Hard coded value for EM. Will need to be better used to support DM one day.
        /// </summary>
        public static string PublicClientId = "EM";

        /// <summary>
        /// OWIN configuration
        /// </summary>
        /// <param name="app">Piped in from OWIN</param>
        [Transaction]
        public virtual void Configuration(IAppBuilder app)
        {
            // This must happen FIRST otherwise CORS will not work.
            //var policy = new CorsPolicy()
            //{
            //    AllowAnyHeader = true,
            //    AllowAnyMethod = true,
            //    SupportsCredentials = true
            //};
            //policy.Origins.Add("https://app.certent.com"); // need to include the port num
            //app.UseCors(new CorsOptions
            //{
            //    PolicyProvider = new CorsPolicyProvider
            //    {
            //        PolicyResolver = context => Task.FromResult(policy);
            //    }
            //});

            //disabling cors as of 08/01/17 no need for it and being a vulnerability.
            //use the code above if we need to enable it and whitelist the allowed domains
            //app.UseCors(CorsOptions.AllowAll);


            _logger.Information("OWIN is starting...");

            string sendgridSandboxMode = "";
            // pre-heat EF
            using (var context = new OracleContext())
            {
                try
                {
                    _logger.Information("Entity Framework is initializing from OWIN...");
                    context.Database.Initialize(false);
                    _logger.Information("Entity Framework initialized from OWIN");
                }
                catch (Exception ex)
                {
                    _logger.Fatal(ex, "Entity Framework initialization error");
                    throw;
                }
                sendgridSandboxMode = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_SANDBOXMODE")?.VALUE;
            }

            // wire up automapper 
            AutoMapperConfiguration.Configure();

            // setup our http configuration
            HttpConfiguration config = new HttpConfiguration();

            // wire up IOC
            var serviceProvider = this.GetServiceProvider(config, sendgridSandboxMode);
            WebApiConfig.Register(config, new DependencyResolver(serviceProvider));

            string hangfireProcessing = ConfigurationManager.AppSettings["hangfireProcessing"];

            try
            {
                _logger.Information("Setting up Hangfire...");
                Hangfire.GlobalConfiguration.Configuration.UseLogProvider(new HangfireLogProvider());
                var storage = FluentNHibernateStorageFactory.For(ProviderTypeEnum.OracleClient10Managed, "OracleContext");
                Hangfire.GlobalConfiguration.Configuration.UseStorage(storage);
                Hangfire.GlobalConfiguration.Configuration.UseActivator(new ContainerJobActivator(serviceProvider));
                GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = 5 });
                GlobalJobFilters.Filters.Add(new LogJobAttribute());
                // Disable concurrency to avoid race conditions
                GlobalJobFilters.Filters.Add(new DisableConcurrentExecutionAttribute(timeoutInSeconds: 25 * 60));
                var captureCultureFilter = GlobalJobFilters.Filters
                    .Where(x => x.Instance is CaptureCultureAttribute)
                    .Select(x => x.Instance)
                    .FirstOrDefault();
                if (captureCultureFilter != null)
                {
                    GlobalJobFilters.Filters.Remove(captureCultureFilter);
                }

                if (hangfireProcessing != null && hangfireProcessing.ToBoolean() == true)
                {
                    _logger.Information("Setting up Hangfire server mode for this instance");
                    app.UseHangfireDashboard();
                    app.UseHangfireServer();

                    //Remove all jobs before job registrations to eliminate duplicate job registrations 
                    using (var connection = JobStorage.Current.GetConnection())
                    {
                        foreach (var recurringJob in connection.GetRecurringJobs())
                        {
                            RecurringJob.RemoveIfExists(recurringJob.Id);
                        }
                    }
                    // cron cheat sheet
                    // * * * * *    -> minute hour day month weekday
                    // */15 * * * * -> every 15 minutes
                    // 0 * * * *    -> every hour
                    // 0 1 * * *    -> every day at 1am
                    // Default timezone: UTC
                    RecurringJob.AddOrUpdate<INotificationRepository>(x => x.QueueItemsForProcessing(), "*/15 * * * *");
                    RecurringJob.AddOrUpdate<INotificationRepository>(x => x.ChangeQueueStatusOfItemsReadyToBeProcessed(), "*/3 * * * *");
                    RecurringJob.AddOrUpdate<INotificationBackgroundJobs>(x => x.ProcessNotificationQueueItems(), "*/5 * * * *");
                    RecurringJob.AddOrUpdate<IDocumentManagementService>(x => x.ProcessEnvelopeEvents(), "*/1 * * * *");
                    RecurringJob.AddOrUpdate<IDocumentManagementService>(x => x.ProcessEnvelopeReleaseQueue(), Cron.Hourly());
                    //@TODO: **** FIX BELOW JOB. See job class OptionExerciseJobs for description of issue. ****
                    //RecurringJob.AddOrUpdate<IOptionExerciseJobs>(x => x.ProcessDeletingModeledExercises(), Cron.Hourly());

                    // TODO migrate LSRepo jobs to LongSharesBackgroundJobs
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.QueueLotsForProcessing(), "*/5 * * * *");
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.CheckOrderAndUpdateSaleStatus(), "*/1 * * * *");
                    RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(x => x.QueueBatchedLotsForProcessing(), "45 12 * * *"); // every day at 12:45 PM UTC or 5:45 AM PDT/PST
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.LotSaleOrdersSplitDayAndCancelExpired(), "30 22 * * *"); // every day at 330pm PT
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.ProcessImportedLots(), "*/10 * * * *"); // every 10 minutes per Brad 01/22/2020
                    var enableQueuedLotTransactionProcessing = ConfigurationManager.AppSettings["enableQueuedLotTransactionProcessing"];
                    if (enableQueuedLotTransactionProcessing != null && enableQueuedLotTransactionProcessing.ToBoolean() == true)
                    {
                        RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(x => x.ProcessQueuedLotTransactions(), "*/30 * * * *");
                    }
                    RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(x => x.CancelPendingBlackoutOrders(), "0 9 * * *"); // every day at 2am PT
                    RecurringJob.AddOrUpdate<IDocumentManagementMigrationRepository>(x => x.MigrateCompanies(), (ConfigurationManager.GetSection("coreStyleConfiguration") as Hashtable)["DocumentManagementMigrationCron"].ToString());
                    // This job is intended to be triggered manually on demand through hangfire dashboard
                    // As defined, it will trigger around 1am every year on Dec 31
                    RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(x => x.CompleteUnprocessedSoldLsTransactions(), "0 9 31 12 *");

                    var deleteOldDeltaHistoryRecordsCron = ConfigurationManager.AppSettings["DeltaHistoryRecordsCleanupCron"];
                    RecurringJob.AddOrUpdate<IDeltaFilesBackgroundJobs>(x => x.DeleteRedundantDeltaHistoryRecords(), deleteOldDeltaHistoryRecordsCron);
                }
                else
                {
                    _logger.Information("Hangfire server mode is turned off for this instance");
                }
            }
            catch (Exception e)
            {
                _logger.Error(e, "This is a Hangfire startup exception");
            }

            // Configure the db context, user manager and signin manager to use a single instance per request
            app.CreatePerOwinContext(OracleContext.Create);
            app.CreatePerOwinContext<EMUserManager>(EMUserManager.Create);
            app.CreatePerOwinContext<EMSignInManager>(EMSignInManager.Create);

            PublicClientId = "EM";

            OAuthAuthorizationServerOptions OAuthOptions = new OAuthAuthorizationServerOptions()
            {
#if DEBUG
                AllowInsecureHttp = true,
#endif
                TokenEndpointPath = new PathString("/token"),
                // this will be used when Socious asks us to auth a user on their behalf. For now, it is not implemented.
                AuthorizeEndpointPath = new PathString("/api/Account/ExternalLogin"),
                AccessTokenExpireTimeSpan = TimeSpan.FromSeconds(ConfigurationManager.AppSettings["DefaultTimeout"].ToInt()),
                Provider = new AuthorizationServerProvider(PublicClientId),
                RefreshTokenProvider = new RefreshTokenProvider(),
                AccessTokenFormat = new TicketDataFormat(new MachineKeyDataProtector(new[] { "Access_Token" })),
                RefreshTokenFormat = new TicketDataFormat(new MachineKeyDataProtector(new[] { "Refresh_Token" }))
            };

            // Token Generation
            app.UseOAuthBearerTokens(OAuthOptions);

            app.Use<LoggingMiddleware>();
            app.UseWebApi(config);
        }

        [Trace]
        private ServiceProvider GetServiceProvider(HttpConfiguration config, string sendgridSandboxMode)
        {
            _logger.Information("Registering IoC...");
            var collection = new ServiceCollection();

            collection.AddHttpClient();

            collection.AddHttpClient("WithConnectionPerServer")
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    MaxConnectionsPerServer = 5
                });

            // logging
            collection.AddLogging(options =>
            {
                options.ClearProviders();
                options.AddSerilog(Log.Logger);
            });

            // connection
            collection.AddScoped<IOracleContext, OracleContext>();
            collection.AddSingleton<IOracleFunctions, OracleFunctionsProxy>();

            //session providers
            collection.AddScoped<ISessionProvider, SessionProvider>();

            // database mappings
            collection.AddScoped<IParticipantAttributeMappingRepository, ParticipantAttributeMappingRepository>();
            collection.AddScoped<IParticipantAttributeRepository, ParticipantAttributeRepository>();
            collection.AddScoped<IReportRestrictionRepository, ReportRestrictionRepository>();
            collection.AddScoped<ISessionInfoRepository, SessionInfoRepository>();
            collection.AddScoped<IUserRepository, UserRepository>();
            collection.AddScoped<IUserValidationRepository, UserValidationRepository>();
            collection.AddScoped<ICompanyRepository, CompanyRepository>();
            collection.AddScoped<IAwardRepository, AwardRepository>();
            collection.AddScoped<IBrokerRepository, BrokerRepository>();
            collection.AddScoped<IConnectorRepository, ConnectorRepository>();
            collection.AddScoped<IConnectorValidationRepository, ConnectorValidationRepository>();
            collection.AddScoped<ITaxRepository, TaxRepository>();
            collection.AddScoped<IEquityHolderRepository, EquityHolderRepository>();
            collection.AddScoped<IPlanRepository, PlanRepository>();
            collection.AddScoped<ISecuritiesRepository, SecuritiesRepository>();
            collection.AddScoped<ILegacyRepository, LegacyRepository>();
            collection.AddScoped<IWorkflowRepository, WorkflowRepository>();
            collection.AddScoped<ITransactionRepository, TransactionRepository>();
            collection.AddScoped<ISiteRepository, SiteRepository>();
            collection.AddScoped<IRestrictionRepository, RestrictionRepository>();
            collection.AddScoped<IFieldLevelRestrictionMaskingRepository, FieldLevelRestrictionMaskingRepository>();
            collection.AddScoped<IFieldLevelRestrictionFilterRepository, FieldLevelRestrictionFilterRepository>();
            collection.AddScoped<IMaskEntitiesValidationRepository, MaskEntitiesValidationRepository>();
            collection.AddScoped<IESPPRepository, ESPPRepository>();
            collection.AddScoped<IReportRepository, ReportRepository>();
            collection.AddScoped<IDeltaFilesRepository, DeltaFilesRepository>();

            collection.AddScoped<IAccountingRepository, AccountingRepository>();
            collection.AddScoped<IAwardValidationRepository, AwardValidationRepository>();
            collection.AddScoped<IAccountingValidationRepository, AccountingValidationRepository>();
            collection.AddScoped<IEquityHolderValidationRepository, EquityHolderValidationRepository>();
            collection.AddScoped<IPlanValidationRepository, PlanValidationRepository>();
            collection.AddScoped<ICompanyValidationRepository, CompanyValidationRepository>();
            collection.AddScoped<ITaxValidationRepository, TaxValidationRepository>();
            collection.AddScoped<ILookupRepository, LookupRepository>();
            collection.AddScoped<ISection16Repository, Section16Repository>();
            collection.AddScoped<IIntegrationRepository, IntegrationRepository>();
            collection.AddScoped<ILookupValidationRepository, LookupValidationRepository>();
            collection.AddScoped<ITransactionValidationRepository, TransactionValidationRepository>();
            collection.AddScoped<IDividendRepository, DividendRepository>();
            collection.AddScoped<IDividendValidationRepository, DividendValidationRepository>();
            collection.AddScoped<ISearchRepository, SearchRepository>();
            collection.AddScoped<ICommunicationRepository, CommunicationRepository>();
            collection.AddScoped<IDocumentRepository, DocumentRepository>();
            collection.AddScoped<IEventRepository, EventRepository>();
            collection.AddScoped<IESPPProviderRepository, ESPPProviderRepository>();
            collection.AddScoped<IESPPPlansRepository, ESPPPlansRepository>();
            collection.AddScoped<IFxRateRepository, FxRateRepository>();
            collection.AddScoped<IESPPOfferingPeriodsRepository, ESPPOfferingPeriodsRepository>();
            collection.AddScoped<IESPPValidationRepository, ESPPValidationRepository>();
            collection.AddScoped<IMetricsRepository, MetricsRepository>();
            collection.AddScoped<IESPPDispositionsRepository, ESPPDispositionsRepository>();
            collection.AddScoped<IESPPVolatilityRateRepository, ESPPVolatilityRateRepository>();
            collection.AddScoped<IESPPForfeitureExpPercentRepository, ESPPForfeitureExpPercentRepository>();
            collection.AddScoped<IESPPEquityholderPayrollDataRepository, ESPPEquityholderPayrollDataRepository>();
            collection.AddScoped<IESPPParticipantPortalConfigRepository, ESPPParticipantPortalConfigRepository>();
            collection.AddScoped<IAuditTableRepository, AuditTableRepository>();
            collection.AddScoped<ISchemaPropertiesRepository, SchemaPropertiesRepository>();
            collection.AddScoped<ICompanyInformationRepository, CompanyInformationRepository>();
            collection.AddScoped<IESPPEligibilityRepository, ESPPEligibilityRepository>();
            collection.AddScoped<IESPPEnrollmentRepository, ESPPEnrollmentRepository>();
            collection.AddScoped<IESPPEnrollmentPeriodRepository, ESPPEnrollmentPeriodRepository>();
            collection.AddScoped<IESPPEmployeeTransactionRepository, ESPPEmployeeTransactionRepository>();
            collection.AddScoped<IESPPPayrollElectionRepository, ESPPPayrollElectionRepository>();
            collection.AddScoped<IESPPPurchasePeriodRepository, ESPPPurchasePeriodRepository>();
            collection.AddScoped<IESPPPurchaseRepository, ESPPPurchaseRepository>();
            collection.AddScoped<IESPPTransactionsMoneyAmountRepository, ESPPTransactionsMoneyAmountRepository>();
            collection.AddScoped<IUserManagementRepository, UserManagementRepository>();
            collection.AddScoped<IESPPNotificationPreferenceRepository, ESPPNotificationPreferenceRepository>();
            collection.AddScoped<ICapControlsRepository, CapControlsRepository>();
            collection.AddScoped<ISeedCapitalCalculatorService, SeedCapitalCalculatorService>();
            collection.AddScoped<ISeedCapitalRepository, SeedCapitalRepository>();
            collection.AddScoped<ISeedCapitalPaymentsRepository, SeedCapitalPaymentsRepository>();
            collection.AddScoped<ISeedCapitalTransactionRepository, SeedCapitalTransactionRepository>();
            collection.AddScoped<INotificationRepository, NotificationRepository>();
            collection.AddScoped<INotificationService, NotificationService>();
            collection.AddScoped<INotificationDal, NotificationDal>();
            collection.AddScoped<INotificationQualifierRepository, NotificationQualifierRepository>();
            collection.AddScoped<INotificationQualifierDal, NotificationQualifierDal>();
            collection.AddScoped<INotificationEventRepository, NotificationEventRepository>();
            collection.AddScoped<ITokenStoreRepository, TokenStoreRepository>();
            collection.AddScoped<IPartnerIntegrationRepository, PartnerIntegrationRepository>();
            collection.AddScoped<IFeatureRepository, FeatureRepository>();
            collection.AddScoped<ILongSharesRepository, LongSharesRepository>();
            collection.AddScoped<ILongSharesLotRepository, LongSharesLotRepository>();
            collection.AddScoped<IPreclearanceRepository, PreclearanceRepository>();
            collection.AddSingleton<AwardEnumTranslator>();
            collection.AddSingleton<IAwardEnumTranslator, AwardEnumTranslator>();
            collection.AddScoped<ESPPEnumTranslator>();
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
            collection.AddScoped<FeatureFilterKeyEnumTranslator>();
            collection.AddScoped<BlackoutPeriodElectionTranslator>();
            collection.AddScoped<LookUpCategoryTranslator>();
            collection.AddScoped<PreclearanceEnumTranslator>();
            collection.AddScoped<IFIXService, FIXService>();
            collection.AddScoped<IOrderRepository, OrderRepository>();
            collection.AddScoped<ILongSharesLotUpdateManagerFactory, LongSharesLotUpdateManagerFactory>();
            collection.AddScoped<ILongSharesQueryFactory, LongSharesQueryFactory>();
            collection.AddScoped<IFeatureService, FeatureService>();
            collection.AddScoped<IFeature, DocumentManagementFeature>();
            collection.AddScoped<IFeature, ProfitInterestFeature>();
            collection.AddScoped<IFeature, FileManagerFeature>();
            collection.AddScoped<IFeature, SecurityAdminRestrictionFeature>();
            collection.AddScoped<IFeature, ParticipantUserGroupingFeature>();
            collection.AddScoped<IFeature, NotificationFeature>();
            collection.AddScoped<IFeatureFilterRepository, FeatureFilterRepository>();
            collection.AddScoped<IFeatureDal, FeatureDal>();
            collection.AddScoped<ICompanyContactService, CompanyContactService>();
            collection.AddScoped<ICompanyContactRepository, CompanyContactRepository>();
            collection.AddScoped<IContactInfoRepository, ContactInfoRepository>();
            collection.AddScoped<IEnvironmentService, EnvironmentService>();
            collection.AddScoped<IDocumentManagementService, DocumentManagementService>();
            collection.AddScoped<IDocumentManagementRepository, DocumentManagementRepository>();
            collection.AddScoped<IDocumentManagementDal, DocumentManagementDal>();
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
            collection.AddSingleton<IEquityHolderEnumTranslator, EquityHolderEnumTranslator>();
            collection.AddScoped<IFileService, FileService>();
            collection.AddScoped<IEquityHolderQueryFactory, EquityHolderQueryFactory>();
            collection.AddScoped<IMergeService, MergeService>();
            collection.AddScoped<DocumentEditorService, DocumentEditorService>();

            collection.AddScoped<IParticipantAttributeService, ParticipantAttributeService>();
            collection.AddScoped<IParticipantAttributeMappingService, ParticipantAttributeMappingService>();

            collection.AddScoped<IReportRestrictionService, ReportRestrictionService>();
            collection.AddScoped<IRestrictionService, RestrictionService>();
            collection.AddScoped<IFieldLevelRestrictionMaskingService, FieldLevelRestrictionMaskingService>();
            collection.AddScoped<IFieldLevelRestrictionFilterService, FieldLevelRestrictionFilterService>();
            // Register Partner API client and factory
            collection.AddSingleton<PartnerApiHttpClient>();
            collection.AddSingleton<IPartnerAPIClientFactory, PartnerAPIClientFactory>();
            collection.AddScoped<ILongSharesBackgroundJobs, LongSharesBackgroundJobs>();
            collection.AddScoped<INotificationBackgroundJobs, NotificationBackgroundJobs>();
            collection.AddScoped<IDeltaFilesBackgroundJobs, DeltaFilesBackgroundJobs>();
            //collection.AddScoped<IOptionExerciseJobs, OptionExerciseJobs>();
            collection.AddSingleton<IPersistenceHelper, PersistenceHelper>();
            collection.AddScoped<IEquityHolderGroupRepository, EquityHolderGroupRepository>();
            collection.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
            collection.AddScoped<IAnalyticsValidationRepository, AnalyticsValidationRepository>();
            collection.AddScoped<IDocumentManagementMigrationRepository, DocumentManagementMigrationRepository>();
            collection.AddScoped<IMigrationScheduleDal, MigrationScheduleDal>();
            collection.AddScoped<EventServiceFactory>();
            collection.AddScoped<IEventServiceLoggerAdapter, EventServiceLoggerAdapter>();
            collection.AddScoped<IEnrichment>(isp => new Enrichment()
                .AddKeyValueEnricher("Environment", isp.GetService<IConfigurationRoot>().GetSection("Environment").Value)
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

            // Xignite
            collection.AddScoped<IXignite, Xignite>();
            collection.AddHttpClient<IXigniteClient, XigniteClient>();
            collection.AddScoped(isp => Options.Create(isp.GetService<IConfigurationRoot>().GetSection("XigniteConfiguration").Get<XigniteConfiguration>()));
            collection.AddScoped(isp => isp.GetRequiredService<IOptions<XigniteConfiguration>>().Value);

            // Validators
            collection.AddScoped<OutcomeScenarioValidator>();
            collection.AddScoped<CarveOutAllocationsValidator>();

            //Enum Translators
            collection.AddScoped<AnalyticsEnumTranslator>();

            //Add .Net Core Style Configuration
            collection.AddScoped(isp =>
            {
                var sectionHashtable = ConfigurationManager.GetSection("coreStyleConfiguration") as System.Collections.Hashtable;
                var keyValues = sectionHashtable.Cast<System.Collections.DictionaryEntry>().Select(x => new KeyValuePair<string, string>(x.Key.ToString(), x.Value.ToString()));
                return new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddInMemoryCollection(keyValues).Build();
            });

            //Document Management Library (for vendor interaction)
            collection.AddScoped(isp =>
            {
                return Options.Create(isp.GetService<IConfigurationRoot>().GetSection("DocMgmtProviderClientOptions").Get<DocMgmtProviderClientOptions>());
            });
            collection.AddScoped(isp =>
            {
                return Options.Create(isp.GetService<IConfigurationRoot>().GetSection("DocMgmtEnvelopeServiceOptions").Get<DocMgmtEnvelopeServiceOptions>());
            });
            collection.AddScoped(isp => Options.Create(isp.GetService<IConfigurationRoot>().GetSection("NewRelicConfiguration").Get<NewRelicConfigurationProvider>()));
            collection.AddScoped(isp => Options.Create(isp.GetService<IConfigurationRoot>().GetSection("EmConfiguration").Get<EmConfigurationProvider>()))
                .AddScoped<IEmConfiguration>(isp => isp.GetRequiredService<IOptions<EmConfigurationProvider>>().Value);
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

            //conditional registration
            if (string.IsNullOrWhiteSpace(sendgridSandboxMode) || sendgridSandboxMode.ToUpper() == "ON")
            {
                _logger.Information("Sendgrid sandboxmode registered");
                collection.AddScoped<ISendgrid, SendgridSandbox>();
            }
            else
            {
                collection.AddScoped<ISendgrid, Sendgrid>();
            }

            // non-db dependency injection
            collection.AddScoped<IPathProvider, ServerPathProvider>();

            // setup DI for WebAPI
            // Logic taken from SimpleInjector. There exist extension method that performs this, but 
            // brings in a larger part of Core (ASPNET CORE). So leaving as this for now.
            IHttpControllerTypeResolver resolver = config.Services.GetHttpControllerTypeResolver();
            foreach (Type controllerType in resolver.GetControllerTypes(config.Services.GetAssembliesResolver()))
            {
                collection.AddScoped(controllerType);
            }
            collection.AddSingleton(config);

            //register logger with container
            collection.AddSingleton(isp => Serilog.Log.Logger);

            collection.AddScoped<ICurrencyRatesProvider, CurrencyRatesProvider>();
            collection.AddScoped<IContactInfoDal, ContactInfoDal>();
            collection.AddScoped<ICompanyContactDal, CompanyContactDal>();
            collection.AddScoped<IPlanDal, PlanDal>();
            collection.AddScoped<IGrantDal, GrantDal>();
            collection.AddScoped<ITransactionDal, TransactionDal>();
            collection.AddScoped<ILookupDal, LookupDal>();

            #region Imports
            collection.AddScoped<IHangfireJobs, HangfireJobManager>();
            collection.AddScoped<IImportDal, ImportDal>();
            collection.AddScoped<IImportFactory, ImportFactory>();
            collection.AddScoped<IImportService, ImportService>();
            collection.AddScoped<IUploadDocumentsDal, UploadDocumentsDal>();
            collection.AddScoped<IUploadDocumentsService, UploadDocumentsService>();
            collection.AddScoped<IImportLsSalesDal, ImportLsSalesDal>();
            collection.AddScoped<IImportLsSalesService, ImportLsSalesService>();
            collection.AddScoped<IImportPPTContactsDal, ImportPPTContactsDal>();
            collection.AddScoped<IImportPPTContactsService, ImportPPTContactsService>();
            collection.AddScoped<IValidateService, ValidateService>();
            #endregion

            collection.AddScoped<IDocumentManagementNotificationRepository, DocumentManagementNotificationRepository>();
            collection.AddScoped<ICorrelationProvider>(x => new NewRelicCorrelationProvider(ConfigurationManager.ConnectionStrings["OracleContext"].ConnectionString, 3000));
            collection.AddScoped<ICorrelationStorage>(x => new OracleStore(ConfigurationManager.ConnectionStrings["OracleContext"].ConnectionString));
            collection.AddScoped<ICorrelationService, CorrelationService>();

            #region Investor View

            collection.AddScoped<IFeature, InvestorLinkingFeature>();
            collection.AddScoped<IInvestorFirmsRepository, InvestorFirmsRepository>();

            #endregion

            #region File Manger

            collection.AddScoped<IPhysicalFileProviderBase, PhysicalFileProvider>();
            collection.AddScoped<IFileManagerService, FileManagerService>();
            collection.AddScoped<IFileManagerRepository, FileManagerRepository>();
            #endregion

            var serviceProvider = collection.BuildServiceProvider(true);
            _logger.Information("IoC registration complete");
         
            return serviceProvider;
        }
    }

    /// <summary>
    /// Overrides for integrating simple injector with Hangfire
    /// </summary>
    public class ContainerJobActivator : JobActivator
    {
        private IServiceProvider _container;

        //private Container _container;

        /// <summary>
        /// Override for container job activator
        /// </summary>
        public ContainerJobActivator(IServiceProvider container)
        {
            this._container = container;
        }

        /// <summary>
        /// Override for container ActivateJob
        /// </summary>
        [Transaction]
        public override object ActivateJob(Type type)
        {
            return _container.GetService(type);
        }

        /// <summary>
        /// Override for container BeginScope
        /// </summary>
        [Transaction]
        public override JobActivatorScope BeginScope()
        {
            IServiceScope scope = _container.CreateScope();
            return new ScopeResolver(scope);
        }
    }

    /// <summary>
    /// Override for integrating SimpleInjectorScope with hangfire
    /// </summary>
    internal class ScopeResolver : JobActivatorScope
    {
        private IServiceScope _scope;

        public ScopeResolver(IServiceScope scope)
        {
            this._scope = scope;
        }

        [Transaction]
        public override object Resolve(Type type)
        {
            return _scope.ServiceProvider.GetService(type);
        }

        [Transaction]
        public override void DisposeScope()
        {
            _scope.Dispose();
        }
    }

    internal class DependencyResolver : System.Web.Http.Dependencies.IDependencyResolver
    {
        private ServiceProvider _serviceProvider;

        public DependencyResolver(ServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        [Transaction]
        public IDependencyScope BeginScope()
        {
            return new DependencyScope(_serviceProvider.CreateScope());
        }

        [Transaction]
        public void Dispose()
        {
            _serviceProvider.Dispose();
        }

        [Transaction]
        public object GetService(Type serviceType)
        {
            return _serviceProvider.GetService(serviceType);
        }

        [Transaction]
        public IEnumerable<object> GetServices(Type serviceType)
        {
            return _serviceProvider.GetServices(serviceType);
        }
    }

    internal class DependencyScope : IDependencyScope
    {
        private IServiceScope _serviceScope;

        public DependencyScope(IServiceScope serviceScope)
        {
            _serviceScope = serviceScope;
        }

        [Transaction]
        public void Dispose()
        {
            _serviceScope.Dispose();
        }

        [Transaction]
        public object GetService(Type serviceType)
        {
            return _serviceScope.ServiceProvider.GetService(serviceType);
        }

        [Transaction]
        public IEnumerable<object> GetServices(Type serviceType)
        {
            return _serviceScope.ServiceProvider.GetServices(serviceType);
        }
    }
}