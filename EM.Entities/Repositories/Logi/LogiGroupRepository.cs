using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.DTO.Logi.Enums;
using EM.Entities.Datasource;
using EM.Entities.Results;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories.Logi
{
    /// <summary>
    /// Defining the contract for working with log-group repository database operation.
    /// </summary>
    public class LogiGroupRepository : SessionInfoRepository, ILogiGroupRepository
    {
        private const string YES = "Y";
        public LogiGroupRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        /// <inheritdoc cref="ILogiGroupRepository.GetAllActiveStandardRoleAsync"/>
        [Trace]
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
        [Trace]
        public async Task<IList<LogiGroupResult>> GetAllLogiGroupAsync()
        {
            var allLogiGroups = await context.LOGI_EMS_ROLE_GROUP_MAPPING
                .AsExpandable()
                .Select(s => new LogiGroupResult
                {
                    RoleId = (long)s.RoleId,
                    LogiGroupId = s.LogiGroupId,
                    GroupName = s.GroupName,
                    SecurityLevel = s.SecurityLevel
                })
                .ToListAsync();

            return allLogiGroups;
        }

        /// <inheritdoc cref="ILogiGroupRepository.SaveLogiGroupsAsync"/>
        [Trace]
        public async Task<ISaveResult> SaveLogiGroupsAsync(IEnumerable<LogiGroupDbOperation> logiGroups, int userId)
        {
            var logiGroupToCreate = logiGroups.Where(c => c.Type == LogiGroupOperationType.Create && c.Status)
                                              .Select(s => new Users.LOGI_EMS_ROLE_GROUP_MAPPING
                                              {
                                                  RoleId = s.RoleId,
                                                  LogiGroupId = s.LogiGroupId,
                                                  GroupName = s.GroupName,
                                                  SecurityLevel = s.SecurityLevel,
                                                  LastModUserId = userId,
                                                  LastModDateTime = DateTime.Now
                                              });

            var logiGroupIdToDelete = logiGroups.Where(c => c.Type == LogiGroupOperationType.Delete && c.Status)
                                                .Select(s => s.LogiGroupId);

            var logiGroupToDelete = context.LOGI_EMS_ROLE_GROUP_MAPPING
                                            .AsExpandable()
                                            .Where(c => logiGroupIdToDelete.Contains(c.LogiGroupId));

            context.LOGI_EMS_ROLE_GROUP_MAPPING.AddRange(logiGroupToCreate);
            context.LOGI_EMS_ROLE_GROUP_MAPPING.RemoveRange(logiGroupToDelete);
            var recordChanged = await context.SaveChangesAsync();

            return new SaveResult(recordChanged);
        }
        /// <inheritdoc cref="ILogiGroupRepository.GetRoleLogiGroupIds"/>
        public async Task<IList<LogiRoleGroupResult>> GetRoleLogiGroups(decimal roleId)
        {
            var roleGroups = await context.LOGI_EMS_ROLE_GROUP_MAPPING
                   .Where(x => x.RoleId == roleId)
                  .Select(s => new LogiRoleGroupResult
                  {
                      LogiGroupId = s.LogiGroupId,
                      SecurityLevel = s.SecurityLevel
                  }).ToListAsync();
            return roleGroups;
        }

        /// <summary>
        /// Add/Update Logi Datasource mapping
        /// </summary>
        /// <param name="datasourceToCreate"></param>
        /// <returns></returns>
        public async Task<ISaveResult> AddUpdateDatasourceMapping(IEnumerable<LogiDatasourceMappingModel> datasourceToCreate)
        {
            foreach (var data in datasourceToCreate)
            {
                var datasource = context.LOGI_EMS_DATASOURCE_MAPPING.FirstOrDefault(x => x.DatasourceId == data.DatasourceId);
                if (datasource == null) // Add Datasource
                {
                    var datasourceToAdd = new LOGI_EMS_DATASOURCE_MAPPING
                    {
                        DatasourceId = data.DatasourceId,
                        UserId = data.UserId,
                        RoleId = data.RoleId,
                        CompanyId = data.CompanyId,
                        SecurityLevel = data.SecurityLevel,
                        LastModDateTime = data.LastModDateTime,
                        LastModUserId = data.LastModUserId
                    };
                    context.LOGI_EMS_DATASOURCE_MAPPING.Add(datasourceToAdd);
                }
                else // Update existing Datasource
                {
                    datasource.SecurityLevel = data.SecurityLevel;
                    datasource.LastModDateTime = DateTime.UtcNow;
                    datasource.LastModUserId = data.LastModUserId;

                }

            }
            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }
        /// <summary>
        /// Add/Update Logi Datasource mapping
        /// </summary>
        /// <param name="datasourceToCreate"></param>
        /// <returns></returns>
        public async Task<ISaveResult> UpdateComposerGroupPrivilegeFlag(Guid logiGroupId)
        {
            var group = context.LOGI_EMS_ROLE_GROUP_MAPPING.FirstOrDefault(x => x.LogiGroupId == logiGroupId);
            if (group != null) //Group should exist
            {
                group.ComposerPrivilegesAdded = YES;
            }
            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }
    }
}
