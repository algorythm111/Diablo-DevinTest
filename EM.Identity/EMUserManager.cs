using System;
using System.Threading.Tasks;
using EM.Entities;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using NewRelic.Api.Agent;

namespace EM.Identity
{
    /// <summary>
    /// Custom implementation of the ASP.Identity user manager
    /// </summary>
    public class EMUserManager : UserManager<EMUser>
    {
        public EMUserManager(IUserStore<EMUser> store)
            : base(store)
        {
            this.PasswordHasher = new OraclePasswordHasher();
        }

        [Transaction]
        public static EMUserManager Create(IdentityFactoryOptions<EMUserManager> options, IOwinContext context)
        {
            var manager = new EMUserManager(new EMUserStore(context.Get<OracleContext>()))
            {
                // Configure user lockout defaults
                UserLockoutEnabledByDefault = false,
                // we disable accounts, not lock them out.
                DefaultAccountLockoutTimeSpan = TimeSpan.FromDays(9000),
                MaxFailedAccessAttemptsBeforeLockout = 5
            };

            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider =
                    new DataProtectorTokenProvider<EMUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }
            return manager;
        }

        [Transaction]
        public override Task<EMUser> FindAsync(string userName, string password)
        {
            var user = base.FindAsync(userName, password);
            return user;
        }
    }
}