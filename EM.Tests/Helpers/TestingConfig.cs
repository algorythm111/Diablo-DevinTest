using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using EM.Entities;
using EM.Identity;
using EM.Services;
using EM.Services.Mappings;
using EM.Services.Providers;
using EM.Services.Security;
using EM.Utilities.Extensions;
using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Microsoft.Owin.Security.DataHandler;
using Microsoft.Owin.Security.OAuth;
using Owin;
using SimpleInjector.Integration.WebApi;

namespace EM.Tests.Helpers
{
    public class TestingConfig : Startup
    {
        private static bool _automapperInit;
        private static readonly object _locker = new object();

        public override void Configuration(IAppBuilder app)
        {
            // This must happen FIRST otherwise CORS will not work.
            app.UseCors(CorsOptions.AllowAll);

            app.Use(typeof(TestMiddleware));

            // wire up automapper 
            lock (_locker)
            {
                if (!_automapperInit)
                {
                    _automapperInit = true;
                    AutoMapperConfiguration.Configure();
                }
            }

            // setup our http configuration
            HttpConfiguration config = new HttpConfiguration();

            // wire up IOC
            //var container = RegisterIOC(config);
            //var resolver = new SimpleInjectorWebApiDependencyResolver(container);
            //WebApiConfig.Register(config, resolver);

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
    }
}
