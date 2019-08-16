using System;
using System.Configuration;
using System.Reflection;
using System.Web.Http;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Services;
using EM.Entities;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Validation;
using EM.Identity;
using EM.Services;
using EM.Services.Mappings;
using EM.Services.Providers;
using EM.Services.Security;
using EM.Utilities.Extensions;
using log4net;
using Microsoft.Owin;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.OAuth;
using Owin;
using SimpleInjector;
using SimpleInjector.Integration.WebApi;
using SimpleInjector.Lifestyles;

[assembly: OwinStartup("SECURE", typeof(Startup))]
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

            // pre-heat EF
            using (var context = new OracleContext())
            {
                context.Database.Initialize(false);
                log.Info("Entity Framework initialized from OWIN");
            }

            // wire up automapper 
            AutoMapperConfiguration.Configure();

            // setup our http configuration
            HttpConfiguration config = new HttpConfiguration();

            // wire up IOC
            var container = RegisterIOC(config);
            var resolver = new SimpleInjectorWebApiDependencyResolver(container);
            WebApiConfig.Register(config, resolver);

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
        /// <returns></returns>
        protected Container RegisterIOC(HttpConfiguration config)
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

            // non-db dependency injection
            container.Register<IPathProvider, ServerPathProvider>(Lifestyle.Scoped);

            // setup DI for WebAPI
            container.RegisterWebApiControllers(config);

            // verify IOC
            container.Verify();
            return container;
        }
    }
}