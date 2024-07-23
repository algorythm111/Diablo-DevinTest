using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using EM.Entities;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using Microsoft.AspNet.Identity;
using NewRelic.Api.Agent;

namespace EM.Identity
{
    public class EMUserStore : IUserStore<EMUser>, IUserPasswordStore<EMUser>, IUserLoginStore<EMUser>, IUserSecurityStampStore<EMUser>, IUserLockoutStore<EMUser,string>, IUserEmailStore<EMUser>
    {

        private readonly OracleContext _context;

        /// <summary>
        /// Default ctor requires a context to fetch users
        /// </summary>
        public EMUserStore(OracleContext context)
        {
            _context = context;
        }

        [Transaction]
        public void Dispose()
        {
            if (_context != null)
            _context.Dispose();
        }

        [Transaction]
        public Task CreateAsync(EMUser user)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task UpdateAsync(EMUser user)
        {
            // TODO - review this and find all entry points
            return Task.FromResult(IdentityResult.Failed(new[] {"Lockout"}));
        }

        [Transaction]
        public Task DeleteAsync(EMUser user)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task<EMUser> FindByIdAsync(string userId)
        {
            // staging comparsion as you CAN'T use extension methods like this in a store query
            decimal comparisonID = userId.ToDecimal();
            var userEntity = _context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == comparisonID);
            if (userEntity == null) return Task.FromResult<EMUser>(null);

            var user = new EMUser {UserName = userEntity.LOGINID};
            user.SetId(userEntity.USERID.ToString(CultureInfo.CurrentCulture));

            return Task.FromResult(user);
        }

        [Transaction]
        public Task<EMUser> FindByNameAsync(string userName)
        {
            string searchName = userName.ToUpper().Replace("'", "''");
            // Due to Unicode to non Unicode conversion this query takes a lot of DB resources, the temporary fix is below.
            // After 18c upgrade we will need to test and see if that fixes this issue. 
            // var userEntity = _context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == searchName); 
            var userEntity = _context.Database.SqlQuery<BS__EMS_USER>($"SELECT * FROM BS__EMS_USER WHERE UPPER(loginid) = '{searchName}'").FirstOrDefault();

            if (userEntity == null)
            {
               return Task.FromResult<EMUser>(null);
            }

            var user = new EMUser
            {
                UserName = userEntity.LOGINID,
                EmailAddress =
                    _context.BS__EMS_CONTACT_INFO.Where(x => x.CONTACTINFOID == userEntity.CONTACTINFOID)
                        .Select(x => x.EMAILADDRESS)
                        .FirstOrDefault()
            };
            user.SetId(userEntity.USERID.ToString(CultureInfo.CurrentCulture));
            return Task.FromResult(user);
        }


        [Transaction]
        public Task SetPasswordHashAsync(EMUser user, string passwordHash)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task<string> GetPasswordHashAsync(EMUser user)
        {
            var password = _context.Database.SqlQuery<string>("SELECT DECRYPT(PASSWORD) FROM BS__EMS_USER WHERE USERID = :USERID", user.Id).FirstOrDefault();
            var encryptedPassword = password.Base64Encode();

            return Task.FromResult(encryptedPassword);
        }

        [Transaction]
        public Task<bool> HasPasswordAsync(EMUser user)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task AddLoginAsync(EMUser user, UserLoginInfo login)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task RemoveLoginAsync(EMUser user, UserLoginInfo login)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task<IList<UserLoginInfo>> GetLoginsAsync(EMUser user)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task<EMUser> FindAsync(UserLoginInfo login)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task SetSecurityStampAsync(EMUser user, string stamp)
        {
            return Task.Delay(0);
        }

        [Transaction]
        public Task<string> GetSecurityStampAsync(EMUser user)
        {
            return Task.FromResult(user.SecurityStamp);
        }

        [Transaction]
        public Task<IList<Claim>> GetClaimsAsync(EMUser user)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task AddClaimAsync(EMUser user, Claim claim)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task RemoveClaimAsync(EMUser user, Claim claim)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task<DateTimeOffset> GetLockoutEndDateAsync(EMUser user)
        {
            // Our Oracle table doesn't support lockouts, just disabling.
            var entity = GetUserEntity(user);
            if (entity.ACCOUNTDISABLED.ToUpper() == "Y")
            {
                return Task.FromResult(DateTimeOffset.MaxValue);    
            }
            return Task.FromResult(DateTimeOffset.MinValue);
        }

        [Transaction]
        public Task SetLockoutEndDateAsync(EMUser user, DateTimeOffset lockoutEnd)
        {
            // Our Oracle table doesn't support lockouts, just disabling. Since we're setting this, disable the account
            var entity = GetUserEntity(user);
            entity.ACCOUNTDISABLED = "Y";
            _context.SaveChanges();
            return Task.FromResult(IdentityResult.Success);
        }

        [Transaction]
        public Task<int> IncrementAccessFailedCountAsync(EMUser user)
        {
            var entity = GetUserEntity(user);
            if (entity.UNSUCCESSFULLOGINATTEMPTS.HasValue)
            {
                entity.UNSUCCESSFULLOGINATTEMPTS++;
            }
            else
            {
                entity.UNSUCCESSFULLOGINATTEMPTS = 1;
            }
            _context.SaveChanges();
            return Task.FromResult(entity.UNSUCCESSFULLOGINATTEMPTS.ToInt());
        }

        [Transaction]
        public Task ResetAccessFailedCountAsync(EMUser user)
        {
            var entity = GetUserEntity(user);
            entity.UNSUCCESSFULLOGINATTEMPTS = null;
            _context.SaveChanges();
            return Task.FromResult(IdentityResult.Success);
        }

        [Transaction]
        public Task<int> GetAccessFailedCountAsync(EMUser user)
        {
            var entity = GetUserEntity(user);
            if (entity.UNSUCCESSFULLOGINATTEMPTS.HasValue)
            {
                return Task.FromResult(entity.UNSUCCESSFULLOGINATTEMPTS.ToInt());    
            }
            return Task.FromResult(0);
        }

        [Transaction]
        public Task<bool> GetLockoutEnabledAsync(EMUser user)
        {
            // always allow account lockouts.
            return Task.FromResult(true);
        }

        [Transaction]
        public Task SetLockoutEnabledAsync(EMUser user, bool enabled)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        private BS__EMS_USER GetUserEntity(EMUser user)
        {
            decimal id = user.Id.ToDecimal();
            var entity = _context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == id);
            if (entity == null) throw new NullReferenceException("User ID " + id + " cannot be found.");
            return entity;
        }

        [Transaction]
        public Task SetEmailAsync(EMUser user, string email)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task<string> GetEmailAsync(EMUser user)
        {
            return Task.FromResult(user.EmailAddress);
        }

        [Transaction]
        public Task<bool> GetEmailConfirmedAsync(EMUser user)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task SetEmailConfirmedAsync(EMUser user, bool confirmed)
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public Task<EMUser> FindByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }
    }
}