using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.LongShares;
using EM.DTO.Logi.Enums;
using EM.Entities.Results;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Logi
{
    /// <summary>
    /// Defining the contract for working with log-group repository database operation.
    /// </summary>
    public class LogiGroupRepository : SessionInfoRepository, ILogiGroupRepository
    {
        public LogiGroupRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        /// <inheritdoc cref="ILogiGroupRepository.GetAllActiveStandardRoleAsync"/>
        [Transaction]
        public async Task<IList<EmRoleResult>> GetAllActiveStandardRoleAsync()
        {
            var allActiveStandardRoles = await context.BS__EMS_ROLES
                .AsExpandable()
                .Where(c => c.ACTIVE.ToUpper().Equals("Y") && c.STANDARDROLE.ToUpper().Equals("Y"))
                .OrderBy(o => o.ROLENAME)
                .Select(s => new EmRoleResult
                {
                    RoleId = (long)s.ROLEID,
                    RoleName = s.ROLENAME
                })
                .ToListAsync();

            return allActiveStandardRoles;
        }

        /// <inheritdoc cref="ILogiGroupRepository.GetAllLogiGroupAsync"/>
        [Transaction]
        public async Task<IList<LogiGroupResult>> GetAllLogiGroupAsync()
        {
            var allLogiGroups = await context.LOGI_EMS_ROLE_GROUP_MAPPING
                .AsExpandable()
                .Select(s => new LogiGroupResult
                {
                    RoleId = (long)s.RoleId,
                    GroupId = s.LogiGroupId
                })
                .ToListAsync();

            return allLogiGroups;
        }

        /// <inheritdoc cref="ILogiGroupRepository.SaveLogiGroupsAsync"/>
        [Transaction]
        public async Task<ISaveResult> SaveLogiGroupsAsync(IEnumerable<LogiGroupDbOperation> logiGroups, int userId)
        {
            var systemDate = DateTime.Now;

            var logiGroupToCreate = logiGroups.Where(c => c.Type == LogiGroupOperationType.Create)
                                              .Select(s => new Users.LOGI_EMS_ROLE_GROUP_MAPPING
                                              {
                                                  RoleId = s.RoleId,
                                                  LogiGroupId = s.GroupId,
                                                  LogiGroupName = s.GroupName,
                                                  SecurityLevel = s.SecurityLevel,
                                                  LastModUserId = userId,
                                                  LastModDateTime = systemDate
                                              });

            var deletedLogiGroups = logiGroups.Where(c => c.Type == LogiGroupOperationType.Delete);
            var logiGroupToDelete = context.LOGI_EMS_ROLE_GROUP_MAPPING.Where(c => deletedLogiGroups.Select(s => s.RoleId).Contains(c.RoleId)
                                                                && deletedLogiGroups.Select(s => s.GroupId).Contains(c.LogiGroupId));

            var query = logiGroupToDelete.ToString();

            context.LOGI_EMS_ROLE_GROUP_MAPPING.AddRange(logiGroupToCreate);
            context.LOGI_EMS_ROLE_GROUP_MAPPING.RemoveRange(logiGroupToDelete);
            var rc = await context.SaveChangesAsync();

            return new SaveResult(rc);
        }
    }
}
