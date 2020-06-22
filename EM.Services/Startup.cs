using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.CompanyContacts.Validators;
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
using EM.Identity;
using EM.Services.Mappings;
using EM.Services.Providers;
using EM.Services.Security;
using EM.Services.Services;
using EM.Utilities.Extensions;
using Hangfire;
using Hangfire.FluentNHibernateStorage;
using Hangfire.Storage;
using log4net;
using log4net.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Owin;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.OAuth;
using Owin;
using SimpleInjector;
using SimpleInjector.Integration.WebApi;
using SimpleInjector.Lifestyles;
using Snork.FluentNHibernateTools;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Dependencies;
using System.Web.Http.Dispatcher;
using System.Web.Mvc;
using System.Web.Services.Description;

[assembly: OwinStartup("SECURE", typeof(EM.Services.Startup))]
namespace EM.Services
{
    /// <summary>
    /// OWIN entry point. Happens slightly after Application_Start in global.asax
    /// </summary>
    public partial class Startup
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Hard coded value for EM. Will need to be better used to support DM one day.
        /// </summary>
        public static string PublicClientId = "EM";

        /// <summary>
        /// OWIN configuration
        /// </summary>
        /// <param name="app">Piped in from OWIN</param>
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


            log.Info("OWIN is starting");

            string sendgridSandboxMode = "";
            // pre-heat EF
            using (var context = new OracleContext())
            {
                context.Database.Initialize(false);
                log.Info("Entity Framework initialized from OWIN");

                sendgridSandboxMode = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_SANDBOXMODE")?.VALUE;
            }

            // wire up automapper 
            AutoMapperConfiguration.Configure();

            // setup our http configuration
            HttpConfiguration config = new HttpConfiguration();

            // wire up IOC
            //var container = RegisterIOC(config, sendgridSandboxMode);
            //var resolver = new SimpleInjectorWebApiDependencyResolver(container);
            var serviceProvider = this.GetServiceProvider(config, sendgridSandboxMode);
            WebApiConfig.Register(config, new DependencyResolver(serviceProvider));

            string hangfireProcessing = ConfigurationManager.AppSettings["hangfireProcessing"];

            try
            {
                log.Info("Setting up hangfire");
                var storage = FluentNHibernateStorageFactory.For(ProviderTypeEnum.OracleClient10Managed, "OracleContext");
                Hangfire.GlobalConfiguration.Configuration.UseStorage(storage);
                Hangfire.GlobalConfiguration.Configuration.UseActivator(new ContainerJobActivator(serviceProvider));
                GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = 5 });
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
                    log.Info("Setting up hangfire server mode for this instance");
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
                    RecurringJob.AddOrUpdate<INotificationRepository>(x => x.ProcessNotificationQueueItems(), "*/5 * * * *");
                    // TODO migrate LSRepo jobs to LongSharesBackgroundJobs
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.QueueLotsForProcessing(), "*/5 * * * *");
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.CheckOrderAndUpdateSaleStatus(), "*/1 * * * *");
                    // every day at 330pm PT
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.LotSaleOrdersSplitDayAndCancelExpired(), "30 22 * * *");
                    RecurringJob.AddOrUpdate<ILongSharesRepository>(x => x.ProcessImportedLots(), "*/10 * * * *");                      // every 10 minutes per Brad 01/22/2020
                    RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(x => x.ProcessQueuedLotTransactions(), "*/30 * * * *");
                    // every day at 2am PT
                    RecurringJob.AddOrUpdate<ILongSharesBackgroundJobs>(x => x.CancelPendingBlackoutOrders(), "0 9 * * *");
                }
                else
                {
                    log.Info("Hangfire server mode is turned off for this instance");
                }
            }
            catch (Exception e)
            {
                log.Error("This is a hangfire startup execption", e);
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

            app.UseWebApi(config);

        }

        /// <summary>
        /// Wire up DI container
        /// </summary>
        /// <param name="config"></param>
        /// /// <param name="sendgridSandboxMode"></param>
        /// <returns></returns>
        protected Container RegisterIOC(HttpConfiguration config, string sendgridSandboxMode)
        {
            log.Debug("Registering IOC");

            // register IOC
            var container = new Container();
            container.Options.DefaultScopedLifestyle = new AsyncScopedLifestyle();

            // connection
            container.Register<IOracleContext, OracleContext>();

            //session providers
            container.Register<ISessionProvider, SessionProvider>();

            // database mappings
            container.Register<ISessionInfoRepository, SessionInfoRepository>();
            container.Register<IUserRepository, UserRepository>();
            container.Register<ICompanyRepository, CompanyRepository>();
            container.Register<IAwardRepository, AwardRepository>();
            container.Register<IBrokerRepository, BrokerRepository>();
            container.Register<IConnectorRepository, ConnectorRepository>();
            container.Register<ITaxRepository, TaxRepository>();
            container.Register<IEquityHolderRepository, EquityHolderRepository>();
            container.Register<IPlanRepository, PlanRepository>();
            container.Register<ISecuritiesRepository, SecuritiesRepository>();
            container.Register<ILegacyRepository, LegacyRepository>();
            container.Register<IWorkflowRepository, WorkflowRepository>();
            container.Register<ITransactionRepository, TransactionRepository>();
            container.Register<ISiteRepository, SiteRepository>();
            container.Register<IESPPRepository, ESPPRepository>();
            container.Register<IReportRepository, ReportRepository>();
            container.Register<IXignite, Xignite>();
            container.Register<IAccountingRepository, AccountingRepository>();
            container.Register<IAwardValidationRepository, AwardValidationRepository>();
            container.Register<IAccountingValidationRepository, AccountingValidationRepository>();
            container.Register<IEquityHolderValidationRepository, EquityHolderValidationRepository>();
            container.Register<IPlanValidationRepository, PlanValidationRepository>();
            container.Register<ICompanyValidationRepository, CompanyValidationRepository>();
            container.Register<ITaxValidationRepository, TaxValidationRepository>();
            container.Register<ILookupRepository, LookupRepository>();
            container.Register<ISection16Repository, Section16Repository>();
            container.Register<IIntegrationRepository, IntegrationRepository>();
            container.Register<ILookupValidationRepository, LookupValidationRepository>();
            container.Register<ITransactionValidationRepository, TransactionValidationRepository>();
            container.Register<IDividendRepository, DividendRepository>();
            container.Register<IDividendValidationRepository, DividendValidationRepository>();
            container.Register<ISearchRepository, SearchRepository>();
            container.Register<ICommunicationRepository, CommunicationRepository>();
            container.Register<IDocumentRepository, DocumentRepository>();
            container.Register<IEventRepository, EventRepository>();
            container.Register<IESPPProviderRepository, ESPPProviderRepository>();
            container.Register<IESPPPlansRepository, ESPPPlansRepository>();
            container.Register<IESPPOfferingPeriodsRepository, ESPPOfferingPeriodsRepository>();
            container.Register<IESPPValidationRepository, ESPPValidationRepository>();
            container.Register<IMetricsRepository, MetricsRepository>();
            container.Register<IESPPDispositionsRepository, ESPPDispositionsRepository>();
            container.Register<IESPPVolatilityRateRepository, ESPPVolatilityRateRepository>();
            container.Register<IESPPForfeitureExpPercentRepository, ESPPForfeitureExpPercentRepository>();
            container.Register<IESPPEquityholderPayrollDataRepository, ESPPEquityholderPayrollDataRepository>();
            container.Register<IESPPParticipantPortalConfigRepository, ESPPParticipantPortalConfigRepository>();
            container.Register<IAuditTableRepository, AuditTableRepository>();
            container.Register<ISchemaPropertiesRepository, SchemaPropertiesRepository>();
            container.Register<ICompanyInformationRepository, CompanyInformationRepository>();
            container.Register<IESPPEligibilityRepository, ESPPEligibilityRepository>();
            container.Register<IESPPEnrollmentRepository, ESPPEnrollmentRepository>();
            container.Register<IESPPEnrollmentPeriodRepository, ESPPEnrollmentPeriodRepository>();
            container.Register<IESPPEmployeeTransactionRepository, ESPPEmployeeTransactionRepository>();
            container.Register<IESPPPayrollElectionRepository, ESPPPayrollElectionRepository>();
            container.Register<IESPPPurchasePeriodRepository, ESPPPurchasePeriodRepository>();
            container.Register<IESPPPurchaseRepository, ESPPPurchaseRepository>();
            container.Register<IESPPTransactionsMoneyAmountRepository, ESPPTransactionsMoneyAmountRepository>();
            container.Register<IUserManagementRepository, UserManagementRepository>();
            container.Register<IESPPNotificationPreferenceRepository, ESPPNotificationPreferenceRepository>();
            container.Register<ICapControlsRepository, CapControlsRepository>();
            container.Register<ISeedCapitalCalculatorService, SeedCapitalCalculatorService>();
            container.Register<ISeedCapitalRepository, SeedCapitalRepository>();
            container.Register<ISeedCapitalPaymentsRepository, SeedCapitalPaymentsRepository>();
            container.Register<ISeedCapitalTransactionRepository, SeedCapitalTransactionRepository>();
            container.Register<INotificationRepository, NotificationRepository>();
            container.Register<INotificationDal, NotificationDal>();
            container.Register<INotificationQualifierRepository, NotificationQualifierRepository>();
            container.Register<INotificationQualifierDal, NotificationQualifierDal>();
            container.Register<ITokenStoreRepository, TokenStoreRepository>();
            container.Register<IPartnerIntegrationRepository, PartnerIntegrationRepository>();
            container.Register<IFeatureRepository, FeatureRepository>();
            container.Register<ILongSharesRepository, LongSharesRepository>();
            container.Register<ILongSharesLotRepository, LongSharesLotRepository>();
            container.Register<AwardEnumTranslator>();
            container.Register<ESPPEnumTranslator>();
            container.Register<ExerciseEnumTranslator>();
            container.Register<FeatureCodeEnumTranslator>();
            container.Register<LongSharesEnumTranslator>();
            container.Register<SecurityEnumTranslator>();
            container.Register<NotificationEnumTranslator>();
            container.Register<TaxEnumTranslator>();
            container.Register<TransactionEnumTranslator>();
            container.Register<WorkflowEnumTranslator>();
            container.Register<FeatureFilterKeyEnumTranslator>();
            container.Register<BlackoutPeriodElectionTranslator>();
            container.Register<LookUpCategoryTranslator>();
            container.Register<IFIXService, FIXService>();
            container.Register<IOrderRepository, OrderRepository>();
            container.Register<ILongSharesLotUpdateManagerFactory, LongSharesLotUpdateManagerFactory>();
            container.Register<ILongSharesQueryFactory, LongSharesQueryFactory>();
            container.Register<IFeatureService, FeatureService>();
            container.Collection.Register(typeof(IFeature), new List<Type>() { typeof(DocumentManagementFeature), typeof(ProfitInterestFeature) });
            container.Register<IFeatureFilterRepository, FeatureFilterRepository>();
            container.Register<ICompanyContactService, CompanyContactService>();
            container.Register<ICompanyContactRepository, CompanyContactRepository>();
            container.Register<IContactInfoRepository, ContactInfoRepository>();
            container.Register<IDocumentManagementService, DocumentManagementService>();
            container.Register<IDocumentManagementRepository, DocumentManagementRepository>();
            container.Register<IDistributionPackageCreateValidator, DistributionPackageCreateValidator>();
            container.Register<IExerciseAcceptancePackageCreateValidator, ExerciseAcceptancePackageCreateValidator>();
            container.Register<IGrantAcceptancePackageCreateValidator, GrantAcceptancePackageCreateValidator>();
            container.Register<IGrantAcceptancePackageUpdateValidator, GrantAcceptancePackageUpdateValidator>();
            container.Register<IPackageDeleteValidator, PackageDeleteValidator>();
            container.Register<ISecurityCertificatePackageCreateValidator, SecurityCertificatePackageCreateValidator>();
            container.Register<ISeedCapitalAcceptancePackageCreateValidator, SeedCapitalAcceptancePackageCreateValidator>();
            container.Register<ISignaturePackageCreateValidator, SignaturePackageCreateValidator>();
            container.Register<IEquityHolderEnumTranslator, EquityHolderEnumTranslator>(Lifestyle.Singleton);
            container.Register<PhoneValidator>();
            // Register Partner API client and factory
            container.RegisterSingleton<PartnerApiHttpClient>();
            container.RegisterSingleton<IPartnerAPIClientFactory, PartnerAPIClientFactory>();
            container.Register<IPlanRoundingProvider, PlanRoundingProvider>();
            container.Register<ILongSharesBackgroundJobs, LongSharesBackgroundJobs>();

            //conditional registration
            if (string.IsNullOrWhiteSpace(sendgridSandboxMode) || sendgridSandboxMode.ToUpper() == "ON")
            {
                log.Info("Sendgrid sandboxmode registered");
                container.Register<ISendgrid, SendgridSandbox>();
            }
            else
            {
                container.Register<ISendgrid, Sendgrid>();
            }

            // non-db dependency injection
            container.Register<IPathProvider, ServerPathProvider>();

            // setup DI for WebAPI
            container.RegisterWebApiControllers(config);

            //register logger with container
            container.RegisterInstance(LogManager.GetLogger(typeof(object)).Logger);
            container.RegisterConditional(typeof(ILog),
                c => typeof(Log4NetAdapter<>).MakeGenericType(c.Consumer.ImplementationType),
                Lifestyle.Singleton,
                c => true);

            // verify IOC
            container.Verify();
            return container;
        }

        private ServiceProvider GetServiceProvider(HttpConfiguration config, string sendgridSandboxMode)
        {
            log.Debug("Registering IOC");

            var collection = new Microsoft.Extensions.DependencyInjection.ServiceCollection();

            // connection
            collection.AddScoped<IOracleContext, OracleContext>();

            //session providers
            collection.AddScoped<ISessionProvider, SessionProvider>();

            // database mappings
            collection.AddScoped<ISessionInfoRepository, SessionInfoRepository>();
            collection.AddScoped<IUserRepository, UserRepository>();
            collection.AddScoped<ICompanyRepository, CompanyRepository>();
            collection.AddScoped<IAwardRepository, AwardRepository>();
            collection.AddScoped<IBrokerRepository, BrokerRepository>();
            collection.AddScoped<IConnectorRepository, ConnectorRepository>();
            collection.AddScoped<ITaxRepository, TaxRepository>();
            collection.AddScoped<IEquityHolderRepository, EquityHolderRepository>();
            collection.AddScoped<IPlanRepository, PlanRepository>();
            collection.AddScoped<ISecuritiesRepository, SecuritiesRepository>();
            collection.AddScoped<ILegacyRepository, LegacyRepository>();
            collection.AddScoped<IWorkflowRepository, WorkflowRepository>();
            collection.AddScoped<ITransactionRepository, TransactionRepository>();
            collection.AddScoped<ISiteRepository, SiteRepository>();
            collection.AddScoped<IESPPRepository, ESPPRepository>();
            collection.AddScoped<IReportRepository, ReportRepository>();
            collection.AddScoped<IXignite, Xignite>();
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
            collection.AddScoped<INotificationDal, NotificationDal>();
            collection.AddScoped<INotificationQualifierRepository, NotificationQualifierRepository>();
            collection.AddScoped<INotificationQualifierDal, NotificationQualifierDal>();
            collection.AddScoped<ITokenStoreRepository, TokenStoreRepository>();
            collection.AddScoped<IPartnerIntegrationRepository, PartnerIntegrationRepository>();
            collection.AddScoped<IFeatureRepository, FeatureRepository>();
            collection.AddScoped<ILongSharesRepository, LongSharesRepository>();
            collection.AddScoped<ILongSharesLotRepository, LongSharesLotRepository>();
            collection.AddScoped<AwardEnumTranslator>();
            collection.AddScoped<ESPPEnumTranslator>();
            collection.AddScoped<ExerciseEnumTranslator>();
            collection.AddScoped<FeatureCodeEnumTranslator>();
            collection.AddScoped<LongSharesEnumTranslator>();
            collection.AddScoped<SecurityEnumTranslator>();
            collection.AddScoped<NotificationEnumTranslator>();
            collection.AddScoped<TaxEnumTranslator>();
            collection.AddScoped<TransactionEnumTranslator>();
            collection.AddScoped<WorkflowEnumTranslator>();
            collection.AddScoped<FeatureFilterKeyEnumTranslator>();
            collection.AddScoped<BlackoutPeriodElectionTranslator>();
            collection.AddScoped<LookUpCategoryTranslator>();
            collection.AddScoped<IFIXService, FIXService>();
            collection.AddScoped<IOrderRepository, OrderRepository>();
            collection.AddScoped<ILongSharesLotUpdateManagerFactory, LongSharesLotUpdateManagerFactory>();
            collection.AddScoped<ILongSharesQueryFactory, LongSharesQueryFactory>();
            collection.AddScoped<IFeatureService, FeatureService>();
            collection.AddScoped<IFeature, DocumentManagementFeature>();
            collection.AddScoped<IFeature, ProfitInterestFeature>();
            collection.AddTransient<IFeatureFilterRepository, FeatureFilterRepository>();
            collection.AddTransient<ICompanyContactService, CompanyContactService>();
            collection.AddTransient<ICompanyContactRepository, CompanyContactRepository>();
            collection.AddTransient<IContactInfoRepository, ContactInfoRepository>();
            collection.AddTransient<IDocumentManagementService, DocumentManagementService>();
            collection.AddTransient<IDocumentManagementRepository, DocumentManagementRepository>();
            collection.AddTransient<IDistributionPackageCreateValidator, DistributionPackageCreateValidator>();
            collection.AddTransient<IExerciseAcceptancePackageCreateValidator, ExerciseAcceptancePackageCreateValidator>();
            collection.AddTransient<IGrantAcceptancePackageCreateValidator, GrantAcceptancePackageCreateValidator>();
            collection.AddTransient<IGrantAcceptancePackageUpdateValidator, GrantAcceptancePackageUpdateValidator>();
            collection.AddTransient<IPackageDeleteValidator, PackageDeleteValidator>();
            collection.AddTransient<ISecurityCertificatePackageCreateValidator, SecurityCertificatePackageCreateValidator>();
            collection.AddTransient<ISeedCapitalAcceptancePackageCreateValidator, SeedCapitalAcceptancePackageCreateValidator>();
            collection.AddTransient<ISignaturePackageCreateValidator, SignaturePackageCreateValidator>();
            collection.AddSingleton<IEquityHolderEnumTranslator, EquityHolderEnumTranslator>();
            collection.AddTransient<PhoneValidator>();
            // Register Partner API client and factory
            collection.AddSingleton<PartnerApiHttpClient>();
            collection.AddSingleton<IPartnerAPIClientFactory, PartnerAPIClientFactory>();
            collection.AddTransient<IPlanRoundingProvider, PlanRoundingProvider>();
            collection.AddTransient<ILongSharesBackgroundJobs, LongSharesBackgroundJobs>();

            //conditional registration
            if (string.IsNullOrWhiteSpace(sendgridSandboxMode) || sendgridSandboxMode.ToUpper() == "ON")
            {
                log.Info("Sendgrid sandboxmode registered");
                collection.AddTransient<ISendgrid, SendgridSandbox>();
            }
            else
            {
                collection.AddTransient<ISendgrid, Sendgrid>();
            }

            // non-db dependency injection
            collection.AddTransient<IPathProvider, ServerPathProvider>();

            // setup DI for WebAPI
            IHttpControllerTypeResolver resolver = config.Services.GetHttpControllerTypeResolver();
            foreach (Type controllerType in resolver.GetControllerTypes(config.Services.GetAssembliesResolver()))
            {
                collection.AddScoped(controllerType);
            }
            //collection.AddControllersAsServices();

            //register logger with container
            collection.AddSingleton(isp => LogManager.GetLogger(typeof(object)).Logger);

            collection.AddSingleton(typeof(ILog<>), typeof(Log4NetAdapter<>));



            return collection.BuildServiceProvider(true);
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
        public override object ActivateJob(Type type)
        {
            return _container.GetService(type);
        }

        /// <summary>
        /// Override for container BeginScope
        /// </summary>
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

        public override object Resolve(Type type)
        {
            return _scope.ServiceProvider.GetService(type);
        }

        public override void DisposeScope()
        {
            _scope.Dispose();
        }
    }

    /// <summary>
    /// Override for integrating logging with hangfire
    /// </summary>
    public sealed class Log4NetAdapter<T> : LogImpl, ILog<T>
    {
        /// <summary>
        /// Override for integrating logging with hangfire
        /// </summary>
        public Log4NetAdapter() : base(LogManager.GetLogger(typeof(T)).Logger) { }
    }

    internal class DependencyResolver : System.Web.Http.Dependencies.IDependencyResolver
    {
        private ServiceProvider _serviceProvider;

        public DependencyResolver(ServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IDependencyScope BeginScope()
        {
            return new DependencyScope(_serviceProvider.CreateScope());
        }

        public void Dispose()
        {
            _serviceProvider.Dispose();
        }

        public object GetService(Type serviceType)
        {
            return _serviceProvider.GetService(serviceType);
        }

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

        public void Dispose()
        {
            _serviceScope.Dispose();
        }

        public object GetService(Type serviceType)
        {
            return _serviceScope.ServiceProvider.GetService(serviceType);
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return _serviceScope.ServiceProvider.GetServices(serviceType);
        }
    }
}