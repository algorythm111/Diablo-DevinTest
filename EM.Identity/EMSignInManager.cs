using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using NewRelic.Api.Agent;

namespace EM.Identity
{
    public class EMSignInManager : SignInManager<EMUser, string>
    {
        public EMSignInManager(EMUserManager userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
        }

        [Transaction]
        public override Task<ClaimsIdentity> CreateUserIdentityAsync(EMUser user)
        {
            return user.GenerateUserIdentityAsync((EMUserManager)UserManager, OAuthDefaults.AuthenticationType);
        }

        [Transaction]
        public override async Task<SignInStatus> PasswordSignInAsync(string userName, string password, bool isPersistent, bool shouldLockout)
        {
            if (UserManager == null)
            {
                return SignInStatus.Failure;
            }

            // retrieve the user
            var user = await UserManager.FindByNameAsync(userName);
            if (user == null)
            {
                return SignInStatus.Failure;
            }

            // are we locked out?
            if (UserManager.SupportsUserLockout && UserManager.IsLockedOutAsync(user.Id).Result)
            {
                return SignInStatus.LockedOut;
            }

            // let's sign in!
            if (UserManager.SupportsUserPassword &&  UserManager.CheckPasswordAsync(user, password).Result)
            {
                //return await PasswordSignInAsync(userName,password,isPersistent,shouldLockout);
                return await SignInOrTwoFactor(user, isPersistent);
            }

            if (shouldLockout && UserManager.SupportsUserLockout)
            {
                // If lockout is requested, increment access failed count
                // which might lock out the user
                await UserManager.AccessFailedAsync(user.Id);
                if (await UserManager.IsLockedOutAsync(user.Id))
                {
                    return SignInStatus.LockedOut;
                }
            }
            return SignInStatus.Failure;
        }

        [Trace]
        private async Task<SignInStatus> SignInOrTwoFactor(EMUser user, bool isPersistent)
        {
            var id = Convert.ToString(user.Id);

            if (UserManager.SupportsUserTwoFactor
                && await UserManager.GetTwoFactorEnabledAsync(user.Id)
                && (await UserManager.GetValidTwoFactorProvidersAsync(user.Id)).Count > 0
                    && !await AuthenticationManager.TwoFactorBrowserRememberedAsync(id))
            {
                var identity = new ClaimsIdentity(
                    DefaultAuthenticationTypes.TwoFactorCookie);

                identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, id));

                AuthenticationManager.SignIn(identity);

                return SignInStatus.RequiresVerification;
            }
            // note that the password has already been validated by the caller
            await SignInAsync(user, isPersistent, false);
            return SignInStatus.Success;
        }


        [Transaction]
        public static EMSignInManager Create(IdentityFactoryOptions<EMSignInManager> options, IOwinContext context)
        {
            return new EMSignInManager(context.GetUserManager<EMUserManager>(), context.Authentication);
        }
    }
}