using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.Entities.Users;
using Datadog.Trace.Annotations;
using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EM.Entities.Repositories.Logi
{
    /// <summary>
    /// Logi Used for accessing "user" things, such as security level.
    /// </summary>
    public class LogiUserRepository : SessionInfoRepository, ILogiUserRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<LogiUserRepository>();
        private const string ERROR_MESSAGE = "Error during updating logi symphony user mapping on EM database.";
        private const int SECURITYLEVEL_READ_WRITE = 2;
        private const string YES = "Y";
        public LogiUserRepository(IOracleContext databaseContext) : base(databaseContext)
        {

        }

        /// <summary>
        /// Get Logi Account Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public async Task<Guid> GetLogiAccountId(int userId)
        {
            var result =
                await context.LOGI_EMS_USER_MAPPING
                    .Where(x => x.UserId == userId)
                    .Select(x => x.DundasUserId)
                    .FirstOrDefaultAsync();
            return result;
        }

        /// <inheritdoc cref="ILogiUserRepository.GetLogiAccountIdAsync(IList{decimal})"/>
        [Trace]
        public async Task<IList<Guid>> GetLogiAccountIdAsync(IList<decimal> userIds)
        {
            var result =
                await context.LOGI_EMS_USER_MAPPING
                    .Where(x => userIds.Contains(x.UserId))
                    .Select(x => x.DundasUserId).ToListAsync();
            return result;
        }

        /// <summary>
        /// Get Logi Group Id
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Trace]
        public async Task<LogiGroupComposerPrivilegesAddedDto> GetLogiGroupIdAndPrivilegeFlag(int roleId, int securityLevel)
        {
            //As per the discussion with SME and Team, recently we are only maintaining security level 1(Read only) and
            //2(Read Write) but in legacy we were also maintain securitylevel=10 which can come in few scenarios. 
            //security level of 10 that was implemented because of legacy and a certain situation that existed back
            //when we flipped users over from then Legacy to the new Diablo back years ago
            //if security level comes greater then 2 then provide Read & write group
            if (securityLevel > SECURITYLEVEL_READ_WRITE)
            {
                securityLevel = SECURITYLEVEL_READ_WRITE;
            }
            var result =
                await context.LOGI_EMS_ROLE_GROUP_MAPPING
                    .Where(x => x.RoleId == roleId &&
                            x.SecurityLevel == securityLevel)
                    .Select(s => new LogiGroupComposerPrivilegesAddedDto()
                    {
                        GroupId = s.LogiGroupId,
                        IsComposerGroupPrivilegesAdded = s.ComposerPrivilegesAdded == YES
                    })
                    .FirstOrDefaultAsync() ?? new LogiGroupComposerPrivilegesAddedDto();
            return result;
        }

        /// <summary>
        /// Get Name and Email of User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public LogiUserDetailDTO GetNameAndEmailOfUser(int userId)
        {
            var userDetails = new LogiUserDetailDTO();
            var userResponse = context.BS__EMS_USERS.Where(usr => usr.USERID == userId)
                               .Join(context.BS__EMS_CONTACT_INFO, user => user.CONTACTINFOID,
                                   contact => contact.CONTACTINFOID, (user, contact) => new
                                   {
                                       FirstName = contact.FIRSTNAME,
                                       LastName = contact.LASTNAME,
                                       EmailAddress = contact.EMAILADDRESS
                                   }).FirstOrDefault();
            if (userResponse != null)
            {
                userDetails.DisplayName = $"{userResponse.FirstName} {userResponse.LastName}";
                userDetails.EmailAddress = userResponse.EmailAddress;
            }
            return userDetails;
        }

        /// <summary>
        /// Update Logi User Mapping
        /// </summary>
        /// <param name="logiUser"></param>
        /// <param name="loggedInUserId"></param>
        [Trace]
        public bool UpdateLogiUserMapping(LogiUserMappingDto logiUser, int loggedInUserId)
        {
            var user = context.LOGI_EMS_USER_MAPPING
                    .Where(x => x.UserId == logiUser.UserId &&
                    x.DundasUserId == logiUser.DundasUserId)
                    .FirstOrDefaultAsync().Result;
            //If user exist then just update logi Account Id else create
            if (user != null)
            {
                user.DundasUserId = logiUser.DundasUserId;
                user.ComposerUserId = logiUser.ComposerUserId;
            }
            else
            {
                var logiUserMapping = new LOGI_EMS_USER_MAPPING
                {
                    UserId = logiUser.UserId,
                    DundasUserId = logiUser.DundasUserId,
                    LogiUserName = logiUser.LogiUserName,
                    LastModDateTime = DateTime.Now,
                    LastModUserId = loggedInUserId,
                    ComposerUserId = logiUser.ComposerUserId
                };
                context.LOGI_EMS_USER_MAPPING.Add(logiUserMapping);
            }
            try
            {
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, ERROR_MESSAGE);
                return false;
            }
        }

    }
}
