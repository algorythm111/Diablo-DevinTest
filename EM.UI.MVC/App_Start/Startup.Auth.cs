using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Datadog.Trace.Annotations;
using Owin;

namespace EM.UI.MVC
{
    public partial class Startup
    {
        [Trace]
        public void ConfigureAuth(IAppBuilder app)
        {
            // this handles our login redirects for us, even though we are using a custom cookie system
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login"),
            });


        }
    }
}