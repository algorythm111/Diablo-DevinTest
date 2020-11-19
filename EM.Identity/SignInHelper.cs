using System;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using EM.Entities;
using EM.Utilities.Extensions;
using log4net;
using Microsoft.AspNet.Identity;
using NewRelic.Api.Agent;

namespace EM.Identity
{
    /// <summary>
    /// Manages the sign-in process and handles lockouts.
    /// </summary>
    public class SignInHelper
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly EMUserManager UserManager;

        /// <summary>
        /// Interally generated EMUser after successful sign in
        /// </summary>
        public EMUser User { get; private set; }

        /// <summary>
        /// Requires a UserManager to work
        /// </summary>
        /// <param name="userManager"></param>
        public SignInHelper(EMUserManager userManager)
        {
            UserManager = userManager;
        }

        /// <summary>
        /// Signs in with a username & password then returns the corresponding EMUser
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public async Task<SignInStatusExtended> PasswordSignin(string userName, string password)
        {

            EMUser user;
            try
            {
                user = UserManager.FindByNameAsync(userName).Result;
            }
            catch (Exception ex)
            {
                log.Error("User cannot be found: " + userName,ex);
                return SignInStatusExtended.Failure;
            }
            User = user;

            bool lockedOut = await UserManager.IsLockedOutAsync(user.Id);
            if (lockedOut) return SignInStatusExtended.LockedOut;

            bool permanentDisabled = IsPermamentDisable(user.Id);
            if (permanentDisabled) 
                return SignInStatusExtended.PermanentDisabled;


            bool goodPassword = await UserManager.CheckPasswordAsync(user, password);
            if (goodPassword)
            {
                UserManager.ResetAccessFailedCount(user.Id);
                RecordLoginTimeStamp(user.Id.ToInt());
                if (TempPasswordExpired(user.Id))
                {
                    return SignInStatusExtended.TemporaryPasswordExpired;
                }
                // check to see if the password must change
                var passwordMustChange = DoesPasswordRequireChange(user.Id);
                return passwordMustChange ? SignInStatusExtended.PasswordMustChange : SignInStatusExtended.Success;
            }
            
            // bad password, incremenet failure count and let the caller know sign in failed
            var result = await UserManager.AccessFailedAsync(user.Id);
            log.Debug("User manager bad password notes: " + string.Join("|", result.Errors));    
            return SignInStatusExtended.Failure;
            
            
        }

        /// <summary>
        /// Creates a ClaimsIdentity out of the user you already signed in. Requires that you sign in first.
        /// </summary>
        /// <returns></returns>
        [Transaction]
        public async Task<ClaimsIdentity> GenerateClaimsIdentity(string authenticationType)
        {
            var identity = await User.GenerateUserIdentityAsync(UserManager, authenticationType);
            return identity;
        }

        /// <summary>
        /// Is the user's account flagged for "password must change"?
        /// </summary>
        /// <returns></returns>
        [Trace]
        private bool DoesPasswordRequireChange(string userId)
        {
            using (var context = new OracleContext())
            {
                decimal castedUserId = userId.ToDecimal();
                var userEntity = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == castedUserId);
                if (userEntity == null) throw new Exception("User cannot be found. ID = " + userId);

                bool passwordChange = userEntity.PASSWORDMUSTCHANGE == "Y" || (userEntity.PASSWORDMODIFIEDDATE.HasValue &&
                                      userEntity.PASSWORDMODIFIEDDATE < DateTime.Now.AddDays(-ConfigurationManager.AppSettings["PASSWORD_EXPIRE_DAYS"].ToInt()));
                return passwordChange;
            }
        }

        [Trace]
        private bool IsPermamentDisable(string userId)
        {
            using (var context = new OracleContext())
            {
                decimal castedUserId = userId.ToDecimal();
                var userEntity = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == castedUserId);
                if (userEntity == null) throw new Exception("User cannot be found. ID = " + userId);

                bool permanentDisabled = userEntity.ACCOUNTPERMANENTDISABLED == "Y";
                return permanentDisabled;
            }
        }

        [Trace]
        private bool TempPasswordExpired(string userId)
        {
            using (var context = new OracleContext())
            {
                var castedUserId = userId.ToDecimal();
                var userEntity = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == castedUserId);
                if (userEntity == null) throw new Exception("User not found. Id = " + userId);

                return userEntity.PASSWORDMUSTCHANGE == "Y" && !userEntity.PASSWORDMODIFIEDDATE.HasValue &&
                       userEntity.LASTMODDATETIME.HasValue &&
                       userEntity.LASTMODDATETIME.Value < DateTime.Now.AddDays(-1);
            }
        }

        [Trace]
        private void RecordLoginTimeStamp(int userId)
        {
            using (var context = new OracleContext())
            {
                var entity = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == userId);
                try
                {
                    if (entity == null) return;
                    entity.LASTLOGIN = DateTime.Now;
                    context.SaveChanges();
                }
                catch (Exception)
                {
                    return; 
                }
            }
        }
    }
}