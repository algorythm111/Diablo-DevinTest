using NewRelic.Api.Agent;
using System.Linq;
using System;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities.Users;

namespace EM.Entities.Repositories.Validation
{
    public class UserValidationRepository : SessionInfoRepository, IUserValidationRepository
    {
        private readonly TimeSpan ResetPasswordLinkTTL = TimeSpan.FromHours(24);

        private readonly IUserRepository _userRepository;

        public UserValidationRepository(
            IOracleContext dbContext,
            IUserRepository userRepository
            ) : base(dbContext)
        {
            _userRepository = userRepository;
        }

        [Transaction]
        public bool MeetsHistoryRequirements(string newPassword, string loginId)
        {
            var result = context.Database.SqlQuery<int>("SELECT USERID FROM BS__EMS_USER_PASSWORDS WHERE USERID = (SELECT USERID FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID)  AND PASSWORD = CRYPT(:NEWPASSWORD)", loginId.ToUpper(), newPassword);
            var count = result.FirstOrDefault();
            return count == 0;
        }

        [Transaction]
        public bool TokenTtlInvalid(string loginId)
        {
            var user = GetUserByLoginId(loginId).FirstOrDefault();

            return user != null && (!user.RESETPASSWORDKEYGENERATEDATE.HasValue ||
                user.RESETPASSWORDKEYGENERATEDATE.Value.Add(ResetPasswordLinkTTL) <= DateTime.UtcNow);
        }

        [Transaction]
        public bool IsUserExist(string loginId)
        {
            return _userRepository.IsUserExist(loginId);
        }

        [Transaction]
        public bool TempPasswordExpired(string loginId)
        {
            var user = GetUserByLoginId(loginId).FirstOrDefault();

            return user != null && TempPasswordExpired(user.USERID);
        }

        [Transaction]
        public bool OldPasswordDoesNotMatch(string loginId, string oldPassword)
        {
            var currentPassword = _userRepository.GetPassword(loginId);
            return currentPassword != oldPassword;
        }

        [Transaction]
        private bool TempPasswordExpired(decimal userId)
        {
            var userEntity = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == userId);
            if (userEntity == null) return true;
            return userEntity.PASSWORDMUSTCHANGE == "Y" && !userEntity.PASSWORDMODIFIEDDATE.HasValue &&
                   userEntity.LASTMODDATETIME.HasValue &&
                   userEntity.LASTMODDATETIME.Value < DateTime.Now.AddDays(-1);
        }

        [Trace]
        private IQueryable<BS__EMS_USER> GetUserByLoginId(string loginId)
        {
            return context.BS__EMS_USERS.Where(u => u.LOGINID.ToLower() == loginId.ToLower());
        }
    }
}
