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
            var container = RegisterIOC(config, sendgridSandboxMode);
            var resolver = new SimpleInjectorWebApiDependencyResolver(container);
            WebApiConfig.Register(config, resolver);

            string hangfireProcessing = ConfigurationManager.AppSettings["hangfireProcessing"];

            try
            {
                log.Info("Setting up hangfire");
                var storage = FluentNHibernateStorageFactory.For(ProviderTypeEnum.OracleClient10Managed, "OracleContext");
                Hangfire.GlobalConfiguration.Configuration.UseStorage(storage);
                Hangfire.GlobalConfiguration.Configuration.UseActivator(new ContainerJobActivator(container));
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
            container.Register<IOracleContext, OracleContext>(Lifestyle.Scoped);

            //session providers
            container.Register<ISessionProvider, SessionProvider>(Lifestyle.Scoped);

            // database mappings
            container.Register<ISessionInfoRepository, SessionInfoRepository>(Lifestyle.Scoped);
            container.Register<IUserRepository, UserRepository>(Lifestyle.Scoped);
            container.Register<ICompanyRepository, CompanyRepository>(Lifestyle.Scoped);
            container.Register<IAwardRepository, AwardRepository>(Lifestyle.Scoped);
            container.Register<IBrokerRepository, BrokerRepository>(Lifestyle.Scoped);
            container.Register<IConnectorRepository, ConnectorRepository>(Lifestyle.Scoped);
            container.Register<ITaxRepository, TaxRepository>(Lifestyle.Scoped);
            container.Register<IEquityHolderRepository, EquityHolderRepository>(Lifestyle.Scoped);
            container.Register<IPlanRepository, PlanRepository>(Lifestyle.Scoped);
            container.Register<ISecuritiesRepository, SecuritiesRepository>(Lifestyle.Scoped);
            container.Register<ILegacyRepository, LegacyRepository>(Lifestyle.Scoped);
            container.Register<IWorkflowRepository, WorkflowRepository>(Lifestyle.Scoped);
            container.Register<ITransactionRepository, TransactionRepository>(Lifestyle.Scoped);
            container.Register<ISiteRepository, SiteRepository>(Lifestyle.Scoped);
            container.Register<IESPPRepository, ESPPRepository>(Lifestyle.Scoped);
            container.Register<IReportRepository, ReportRepository>(Lifestyle.Scoped);
            container.Register<IXignite, Xignite>(Lifestyle.Scoped);
            container.Register<IAccountingRepository, AccountingRepository>(Lifestyle.Scoped);
            container.Register<IAwardValidationRepository, AwardValidationRepository>(Lifestyle.Scoped);
            container.Register<IAccountingValidationRepository, AccountingValidationRepository>(Lifestyle.Scoped);
            container.Register<IEquityHolderValidationRepository, EquityHolderValidationRepository>(Lifestyle.Scoped);
            container.Register<IPlanValidationRepository, PlanValidationRepository>(Lifestyle.Scoped);
            container.Register<ICompanyValidationRepository, CompanyValidationRepository>(Lifestyle.Scoped);
            container.Register<ITaxValidationRepository, TaxValidationRepository>(Lifestyle.Scoped);
            container.Register<ILookupRepository, LookupRepository>(Lifestyle.Scoped);
            container.Register<ISection16Repository, Section16Repository>(Lifestyle.Scoped);
            container.Register<IIntegrationRepository, IntegrationRepository>(Lifestyle.Scoped);
            container.Register<ILookupValidationRepository, LookupValidationRepository>(Lifestyle.Scoped);
            container.Register<ITransactionValidationRepository, TransactionValidationRepository>(Lifestyle.Scoped);
            container.Register<IDividendRepository, DividendRepository>(Lifestyle.Scoped);
            container.Register<IDividendValidationRepository, DividendValidationRepository>(Lifestyle.Scoped);
            container.Register<ISearchRepository, SearchRepository>(Lifestyle.Scoped);
            container.Register<ICommunicationRepository, CommunicationRepository>(Lifestyle.Scoped);
            container.Register<IDocumentRepository, DocumentRepository>(Lifestyle.Scoped);
            container.Register<IEventRepository, EventRepository>(Lifestyle.Scoped);
            container.Register<IESPPProviderRepository, ESPPProviderRepository>(Lifestyle.Scoped);
            container.Register<IESPPPlansRepository, ESPPPlansRepository>(Lifestyle.Scoped);
            container.Register<IESPPOfferingPeriodsRepository, ESPPOfferingPeriodsRepository>(Lifestyle.Scoped);
            container.Register<IESPPValidationRepository, ESPPValidationRepository>(Lifestyle.Scoped);
            container.Register<IMetricsRepository, MetricsRepository>(Lifestyle.Scoped);
            container.Register<IESPPDispositionsRepository, ESPPDispositionsRepository>(Lifestyle.Scoped);
            container.Register<IESPPVolatilityRateRepository, ESPPVolatilityRateRepository>(Lifestyle.Scoped);
            container.Register<IESPPForfeitureExpPercentRepository, ESPPForfeitureExpPercentRepository>(Lifestyle.Scoped);
            container.Register<IESPPEquityholderPayrollDataRepository, ESPPEquityholderPayrollDataRepository>(Lifestyle.Scoped);
            container.Register<IESPPParticipantPortalConfigRepository, ESPPParticipantPortalConfigRepository>(Lifestyle.Scoped);
            container.Register<IAuditTableRepository, AuditTableRepository>(Lifestyle.Scoped);
            container.Register<ISchemaPropertiesRepository, SchemaPropertiesRepository>(Lifestyle.Scoped);
            container.Register<ICompanyInformationRepository, CompanyInformationRepository>(Lifestyle.Scoped);
            container.Register<IESPPEligibilityRepository, ESPPEligibilityRepository>(Lifestyle.Scoped);
            container.Register<IESPPEnrollmentRepository, ESPPEnrollmentRepository>(Lifestyle.Scoped);
            container.Register<IESPPEnrollmentPeriodRepository, ESPPEnrollmentPeriodRepository>(Lifestyle.Scoped);
            container.Register<IESPPEmployeeTransactionRepository, ESPPEmployeeTransactionRepository>(Lifestyle.Scoped);
            container.Register<IESPPPayrollElectionRepository, ESPPPayrollElectionRepository>(Lifestyle.Scoped);
            container.Register<IESPPPurchasePeriodRepository, ESPPPurchasePeriodRepository>(Lifestyle.Scoped);
            container.Register<IESPPPurchaseRepository, ESPPPurchaseRepository>(Lifestyle.Scoped);
            container.Register<IESPPTransactionsMoneyAmountRepository, ESPPTransactionsMoneyAmountRepository>(Lifestyle.Scoped);
            container.Register<IUserManagementRepository, UserManagementRepository>(Lifestyle.Scoped);
            container.Register<IESPPNotificationPreferenceRepository, ESPPNotificationPreferenceRepository>(Lifestyle.Scoped);
            container.Register<ICapControlsRepository, CapControlsRepository>(Lifestyle.Scoped);
            container.Register<ISeedCapitalCalculatorService, SeedCapitalCalculatorService>(Lifestyle.Scoped);
            container.Register<ISeedCapitalRepository, SeedCapitalRepository>(Lifestyle.Scoped);
            container.Register<ISeedCapitalPaymentsRepository, SeedCapitalPaymentsRepository>(Lifestyle.Scoped);
            container.Register<ISeedCapitalTransactionRepository, SeedCapitalTransactionRepository>(Lifestyle.Scoped);
            container.Register<INotificationRepository, NotificationRepository>(Lifestyle.Scoped);
            container.Register<INotificationDal, NotificationDal>(Lifestyle.Scoped);
            container.Register<INotificationQualifierRepository, NotificationQualifierRepository>(Lifestyle.Scoped);
            container.Register<INotificationQualifierDal, NotificationQualifierDal>(Lifestyle.Scoped);
            container.Register<ITokenStoreRepository, TokenStoreRepository>(Lifestyle.Scoped);
            container.Register<IPartnerIntegrationRepository, PartnerIntegrationRepository>(Lifestyle.Scoped);
            container.Register<IFeatureRepository, FeatureRepository>(Lifestyle.Scoped);
            container.Register<ILongSharesRepository, LongSharesRepository>(Lifestyle.Scoped);
            container.Register<ILongSharesLotRepository, LongSharesLotRepository>(Lifestyle.Scoped);
            container.Register<AwardEnumTranslator>(Lifestyle.Scoped);
            container.Register<ESPPEnumTranslator>(Lifestyle.Scoped);
            container.Register<ExerciseEnumTranslator>(Lifestyle.Scoped);
            container.Register<FeatureCodeEnumTranslator>(Lifestyle.Scoped);
            container.Register<LongSharesEnumTranslator>(Lifestyle.Scoped);
            container.Register<SecurityEnumTranslator>(Lifestyle.Scoped);
            container.Register<NotificationEnumTranslator>(Lifestyle.Scoped);
            container.Register<TaxEnumTranslator>(Lifestyle.Scoped);
            container.Register<TransactionEnumTranslator>(Lifestyle.Scoped);
            container.Register<WorkflowEnumTranslator>(Lifestyle.Scoped);
            container.Register<FeatureFilterKeyEnumTranslator>(Lifestyle.Scoped);
            container.Register<BlackoutPeriodElectionTranslator>(Lifestyle.Scoped);
            container.Register<LookUpCategoryTranslator>(Lifestyle.Scoped);
            container.Register<IFIXService, FIXService>(Lifestyle.Scoped);
            container.Register<IOrderRepository, OrderRepository>(Lifestyle.Scoped);
            container.Register<ILongSharesLotUpdateManagerFactory, LongSharesLotUpdateManagerFactory>(Lifestyle.Scoped);
            container.Register<ILongSharesQueryFactory, LongSharesQueryFactory>(Lifestyle.Scoped);
            container.Register<IFeatureService, FeatureService>(Lifestyle.Scoped);
            container.Collection.Register(typeof(IFeature), new List<Type>() { typeof(DocumentManagementFeature), typeof(ProfitInterestFeature) });
            container.Register<IFeatureFilterRepository, FeatureFilterRepository>(Lifestyle.Scoped);
            container.Register<ICompanyContactService, CompanyContactService>(Lifestyle.Scoped);
            container.Register<ICompanyContactRepository, CompanyContactRepository>(Lifestyle.Scoped);
            container.Register<IContactInfoRepository, ContactInfoRepository>(Lifestyle.Scoped);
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
            container.Register<IEquityHolderEnumTranslator, EquityHolderEnumTranslator>(Lifestyle.Singleton);
            container.Register<IAwardEnumTranslator, AwardEnumTranslator>(Lifestyle.Scoped);
            container.Register<PhoneValidator>(Lifestyle.Scoped);
            // Register Partner API client and factory
            container.RegisterSingleton<PartnerApiHttpClient>();
            container.RegisterSingleton<IPartnerAPIClientFactory, PartnerAPIClientFactory>();
            container.Register<IPlanRoundingProvider, PlanRoundingProvider>(Lifestyle.Scoped);
            container.Register<ILongSharesBackgroundJobs, LongSharesBackgroundJobs>(Lifestyle.Scoped);

            //conditional registration
            if (string.IsNullOrWhiteSpace(sendgridSandboxMode) || sendgridSandboxMode.ToUpper() == "ON")
            {
                log.Info("Sendgrid sandboxmode registered");
                container.Register<ISendgrid, SendgridSandbox>(Lifestyle.Scoped);
            }
            else
            {
                container.Register<ISendgrid, Sendgrid>(Lifestyle.Scoped);
            }

            // non-db dependency injection
            container.Register<IPathProvider, ServerPathProvider>(Lifestyle.Scoped);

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


    }

    /// <summary>
    /// Overrides for integrating simple injector with Hangfire
    /// </summary>
    public class ContainerJobActivator : JobActivator
    {
        private Container _container;

        /// <summary>
        /// Override for container job activator
        /// </summary>
        public ContainerJobActivator(Container container)
        {
            this._container = container;
        }

        /// <summary>
        /// Override for container ActivateJob
        /// </summary>
        public override object ActivateJob(Type type)
        {
            return _container.GetInstance(type);
        }

        /// <summary>
        /// Override for container BeginScope
        /// </summary>
        public override JobActivatorScope BeginScope()
        {
            var scope = AsyncScopedLifestyle.BeginScope(_container);
            return new SimpleInjectorScope(_container, scope);
        }
    }

    /// <summary>
    /// Override for integrating SimpleInjectorScope with hangfire
    /// </summary>
    internal class SimpleInjectorScope : JobActivatorScope
    {
        private readonly Container _container;
        private readonly Scope _scope;

        public SimpleInjectorScope(Container container, Scope scope)
        {
            this._container = container;
            this._scope = scope;
        }

        public override object Resolve(Type type)
        {
            return _container.GetInstance(type);
        }

        public override void DisposeScope()
        {
            _scope.Dispose();
        }
    }

    /// <summary>
    /// Override for integrating logging with hangfire
    /// </summary>
    public sealed class Log4NetAdapter<T> : LogImpl
    {
        /// <summary>
        /// Override for integrating logging with hangfire
        /// </summary>
        public Log4NetAdapter() : base(LogManager.GetLogger(typeof(T)).Logger) { }
    }
}