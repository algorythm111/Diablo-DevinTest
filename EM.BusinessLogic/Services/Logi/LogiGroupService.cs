using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Documents.Enums;
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiGroupService : ILogiGroupService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiAccountService>();
        const string READ_ONLY_GROUP_NAME = "Role_{0}_Readonly";
        const string READ_WRITE_GROUP_NAME = "Role_{0}";
        const string READ_ONLY_GROUP_NAME_DESCRIPTION = "{0} Readonly Role Group";
        const string READ_WRITE_GROUP_NAME_DESCRIPTION = "{0} Read-Write Role Group";
        const string GROUP_CREATION_FAILED_MESSAGE = "Group creation failed for: {0}";
        const string GROUP_DELETION_FAILED_MESSAGE = "Group deletion failed for: {0}";
        const string NO = "N";
        private static readonly string[] Roles = {
              "ROLE_CREATE_SOURCES",
              "ROLE_ADMINISTER_VISUALS",
              "ROLE_PERMISSION_DASHBOARDS",
              "ROLE_SAVE_FILTERS",
              "ROLE_EXPORT_VISUALS",
              "ROLE_PERMISSION_VISUALS",
              "ROLE_ADMINISTER_SOURCES",
              "ROLE_CREATE_VISUALS",
              "ROLE_EXPORT_DASHBOARDS",
              "ROLE_PERMISSION_SOURCES",
              "ROLE_MANAGE_ACTION_TEMPLATES",
              "ROLE_EDIT_FORMULAS",
              "ROLE_ADMINISTER_DASHBOARDS",
              "ROLE_CREATE_DASHBOARDS"
        };

        private const string EXPECTED_DATA_DISCOVERY_GROUP_PERMISSION_ERROR = "Data Discovery Group's  permission assignment failed.";
        private readonly ILogiApiGroupService _logiGroupService;
        private readonly ILogiGroupRepository _logiGroupRepo;
        private readonly ILogiReportService _logiReportService;
        private readonly ILogiComposerAPIGroupService _logiComposerAPIGroupService;

        public LogiGroupService(ILogiApiGroupService groupService, ILogiGroupRepository logiGroupRepo, ILogiReportService logiReportService, ILogiComposerAPIGroupService logiComposerAPIGroupService)
        {
            this._logiGroupService = groupService;
            _logiGroupRepo = logiGroupRepo;
            _logiReportService = logiReportService;
            _logiComposerAPIGroupService = logiComposerAPIGroupService;
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data)
        {
            return await this._logiGroupService.CreateGroup(data);
        }

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, LogiAddGroupMemberDTO groupData)
        {
            return await this._logiGroupService.AddGroupMember(GroupId, groupData);
        }

        /// <inheritdoc cref="ILogiGroupService.SyncRoleToGroupAsync"/>
        [Trace]
        public async Task<ISaveResult> SyncRoleToGroupAsync(int userId)
        {
            var allActiveStandardRoles = await _logiGroupRepo.GetAllActiveStandardRoleAsync();
            var allLogiGroups = await _logiGroupRepo.GetAllLogiGroupAsync();

            var logiGroupToPersist = new List<LogiGroupDbOperation>();
            await CreateLogiGroupAsync(allActiveStandardRoles, allLogiGroups, logiGroupToPersist);
            await DeleteLogiGroupAsync(allActiveStandardRoles, allLogiGroups, logiGroupToPersist);

            var response = await _logiGroupRepo.SaveLogiGroupsAsync(logiGroupToPersist, userId);

            var failedGroupCreation = logiGroupToPersist.Where(c => c.Type == LogiGroupOperationType.Create && !c.Status).Select(s => s.GroupName);
            var failedGroupDeletion = logiGroupToPersist.Where(c => c.Type == LogiGroupOperationType.Delete && !c.Status).Select(s => s.GroupName);

            if (failedGroupCreation.Any())
                response.Warnings.Add(string.Format(GROUP_CREATION_FAILED_MESSAGE, string.Join(", ", failedGroupCreation)));

            if (failedGroupDeletion.Any())
                response.Warnings.Add(string.Format(GROUP_DELETION_FAILED_MESSAGE, string.Join(", ", failedGroupDeletion)));

            return response;
        }

        public async Task<LogiAPIResponseDTO<HttpResponseMessage>> DeleteGroup(string groupId)
        {
            return await this._logiGroupService.DeleteGroup(groupId);
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveGroupMember(string groupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            return await this._logiGroupService.RemoveGroupMembers(groupId, deleteOptions);
        }

        public async Task<LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>> GetGroupMembersAsync(string groupId)
        {
            return await this._logiGroupService.GetGroupMembersAsync(groupId);
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto data)
        {
            return await this._logiGroupService.UpdateGroup(data);
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails)
        {
            return await this._logiGroupService.RemoveMemberFromGroups(id, groupDetails);
        }
        /// <summary>
        /// Gets the groups that the account/group is a member of.
        /// </summary>
        /// <param name="memberOfOptionsDto"></param>
        /// <returns>LogiMemberOfDataDto</returns>
        public async Task<LogiAPIResponseDTO<List<LogiMemberOfDataDto>>> GetMemberOf(LogiMemberOfOptionsDto memberOfOptions)
        {
            return await _logiGroupService.GetMemberOf(memberOfOptions);
        }

        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(decimal userId)
        {
            var isReportRoleSyncNeeded = _logiReportService.IsReportToRolePrivilegeAllocationSyncedToLogi();
            var response = new LogiAPIResponseDTO<bool>() { IsSuccess = true, Result = true };
            if (isReportRoleSyncNeeded)
                response = await _logiReportService.AssignReportRolePrivileges(userId);
            return response;

        }
        /// <summary>
        /// Update Composer Group Privilege Flag
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<ISaveResult> UpdateComposerGroupPrivilegeFlag(Guid groupId)
        {
            return _logiGroupRepo.UpdateComposerGroupPrivilegeFlag(groupId);
        }

        /// <summary>
        /// Set Group Datasource permission
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="datasourceDto"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<HttpResponseMessage>> SetGroupDatasourcePermissionAsync(string sourceId, List<LogiDatasourceDto> datasourceDto, decimal userId, int roleId)
        {
            var response = await _logiGroupService.SetGroupDatasourcePermissionAsync(sourceId, datasourceDto);
            var errorMessage = LogiConstants.EXPECTED_GROUP_DATASOURCE_PERMISSION_ERROR;
            // Save Data in EM DB
            if (response.IsSuccess)
            {
                var listDataSource = new List<LogiDatasourceMappingModel>();
                foreach (var item in datasourceDto)
                {
                    var datasource = new LogiDatasourceMappingModel
                    {
                        DatasourceId = sourceId,
                        RoleId = roleId,
                        SecurityLevel = GetSecurityLevel(item.Permissions),
                        LastModDateTime = DateTime.UtcNow,
                        LastModUserId = userId
                    };
                    listDataSource.Add(datasource);
                }
                var resultSet = _logiGroupRepo.AddUpdateDatasourceMapping(listDataSource);
            }
            else
            {
                return GetError<HttpResponseMessage>(log, new List<string>() { errorMessage });
            }
            return response;
        }

        /// <summary>
        /// Assign Common Privileges To ComposerGroup
        /// </summary>
        /// <param name="groupID"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> AssignCommonPrivilegesToComposerGroupAsync(string groupID)
        {
            var response = new LogiAPIResponseDTO<bool>();
            var composerGroupResult = await _logiComposerAPIGroupService.GetComposerGroup(groupID);
            var errorMessage = EXPECTED_DATA_DISCOVERY_GROUP_PERMISSION_ERROR;

            if (composerGroupResult.IsSuccess  && composerGroupResult.Result !=null)
            {
                composerGroupResult.Result.Group.Roles = Roles;
                var res = await _logiComposerAPIGroupService.UpdateComposerGroupAsync(composerGroupResult.Result);
                if (res.IsSuccess && res.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    response.IsSuccess = true;
                    response.Result = true;
                }
                else
                {
                    return GetError<bool>(log, new List<string>() { errorMessage });
                }
            }
            else
            {
                return GetError<bool>(log, new List<string>() { errorMessage });
            }

            return response;
        }

        [Trace]
        private short GetSecurityLevel(List<string> securityLevel)
        {
            if (securityLevel.Contains(DatasourcePermission.WRITE.ToString()))
            {
                return (short)LegacySecurityLevel.ReadWrite;
            }

            if (securityLevel.Contains(DatasourcePermission.READ.ToString()))
            {
                return (short)LegacySecurityLevel.Read;
            }

            return (short)LegacySecurityLevel.None;
        }
        /// <summary>
        /// Delete group(s) from LOGI when role is deleted from EM
        /// </summary>
        /// <param name="allActiveStandardRoles"></param>
        /// <param name="allLogiGroups"></param>
        /// <param name="logiGroupToPersist"></param>
        /// <returns>IList<LogiGroupDbOperation></returns>
        [Trace]
        private async Task<IList<LogiGroupDbOperation>> DeleteLogiGroupAsync(IList<EmRoleResult> allActiveStandardRoles, IList<LogiGroupResult> allLogiGroups, IList<LogiGroupDbOperation> logiGroupToPersist)
        {
            var allEmRoles = allActiveStandardRoles.Select(s => s.RoleId);
            var logiGroupToDeleteList = allLogiGroups.Where(c => !allEmRoles.Contains(c.RoleId));

            foreach (var logiGroup in logiGroupToDeleteList)
            {
                var deletedGroupResponse = await _logiGroupService.DeleteGroup(logiGroup.LogiGroupId.ToString());
                var logiGroupDbOperation = new LogiGroupDbOperation
                {
                    RoleId = logiGroup.RoleId,
                    LogiGroupId = logiGroup.LogiGroupId,
                    GroupName = logiGroup.GroupName,
                    Type = LogiGroupOperationType.Delete
                };
                if (deletedGroupResponse.IsSuccess)
                    logiGroupDbOperation.Status = true;

                logiGroupToPersist.Add(logiGroupDbOperation);
            }

            return logiGroupToPersist;
        }

        /// <summary>
        /// Create group(s) in LOGI for EM role(s)
        /// </summary>
        /// <param name="allActiveStandardRoles"></param>
        /// <param name="allLogiGroups"></param>
        /// <param name="logiGroupToPersist"></param>
        /// <returns></returns>
        [Trace]
        private async Task<IList<LogiGroupDbOperation>> CreateLogiGroupAsync(IList<EmRoleResult> allActiveStandardRoles, IList<LogiGroupResult> allLogiGroups, IList<LogiGroupDbOperation> logiGroupToPersist)
        {
            var alreadyCreatedLogiGroups = allLogiGroups.Select(s => s.RoleId);
            // Currently it will handle Readonly, Read-Write. If in future we will add any Security Level we need to handle in below condition.
            var logiGroupToCreateList = allActiveStandardRoles.Where(c => !alreadyCreatedLogiGroups.Contains(c.RoleId) || alreadyCreatedLogiGroups.Count(x => x == c.RoleId) < 2);
            var allLogiGroupsFromDundas = await _logiGroupService.GetAllGroups(); // Get All logi groups
            foreach (var logiGroup in logiGroupToCreateList)
            {
                //For each EM Role, we need to create two logi group (Read-Write, Readonly).
                if (!allLogiGroups.Any(x => x.RoleId == logiGroup.RoleId) || allLogiGroups.Any(x => x.RoleId == logiGroup.RoleId && x.SecurityLevel != (int)LegacySecurityLevel.ReadWrite))
                    await CreateLogiGroupForReadWriteAccess(logiGroupToPersist, logiGroup, allLogiGroupsFromDundas);
                if (!allLogiGroups.Any(x => x.RoleId == logiGroup.RoleId) || allLogiGroups.Any(x => x.RoleId == logiGroup.RoleId && x.SecurityLevel != (int)LegacySecurityLevel.Read))
                    await CreateLogiGroupForReadOnlyAccess(logiGroupToPersist, logiGroup, allLogiGroupsFromDundas);
            }
            return logiGroupToPersist;
        }

        [Trace]
        private async Task CreateLogiGroupForReadOnlyAccess(IList<LogiGroupDbOperation> logiGroupToPersist, EmRoleResult logiGroup, LogiAPIResponseDTO<List<LogiGroupDataDto>> allDundasGroup)
        {
            var logiReadOnlyGroupCreateData = CreateDtoForLogiGroup(logiGroup.RoleName, true);
            var logiGroupDbOperation = new LogiGroupDbOperation
            {
                RoleId = logiGroup.RoleId,
                GroupName = logiReadOnlyGroupCreateData.Name,
                SecurityLevel = (short)LegacySecurityLevel.Read,
                ComposerPrivilegesAdded= NO
            };
            if (allDundasGroup.IsSuccess && !allDundasGroup.Result.Any(x => x.Name == logiReadOnlyGroupCreateData.Name))
            {
                // If group is not in dudas group list than create new group
                var createdReadonlyGroupResponse = await _logiGroupService.CreateGroup(logiReadOnlyGroupCreateData);
                if (createdReadonlyGroupResponse.IsSuccess)
                {
                    logiGroupDbOperation.LogiGroupId = createdReadonlyGroupResponse.Result.Id;
                    logiGroupDbOperation.Status = true;
                }
            }
            else if (allDundasGroup.IsSuccess)// Group is present in Dundas
            {
                logiGroupDbOperation.LogiGroupId = new Guid(allDundasGroup.Result.First(x => x.Name == logiReadOnlyGroupCreateData.Name).Id);
                logiGroupDbOperation.Status = true;
            }

            logiGroupToPersist.Add(logiGroupDbOperation);
        }

        [Trace]
        private async Task CreateLogiGroupForReadWriteAccess(IList<LogiGroupDbOperation> logiGroupToPersist, EmRoleResult logiGroup, LogiAPIResponseDTO<List<LogiGroupDataDto>> allDundasGroup)
        {
            var logiGroupCreateData = CreateDtoForLogiGroup(logiGroup.RoleName);
            var logiGroupDbOperation = new LogiGroupDbOperation
            {
                RoleId = logiGroup.RoleId,
                GroupName = logiGroupCreateData.Name,
                SecurityLevel = (short)LegacySecurityLevel.ReadWrite
            };

            if (allDundasGroup.IsSuccess && !allDundasGroup.Result.Any(x => x.Name == logiGroupCreateData.Name))
            {
                // If group is not in dudas group list than create new group
                var createdGroupResponse = await _logiGroupService.CreateGroup(logiGroupCreateData);
                if (createdGroupResponse.IsSuccess)
                {
                    logiGroupDbOperation.LogiGroupId = createdGroupResponse.Result.Id;
                    logiGroupDbOperation.Status = true;
                }
            }
            else if (allDundasGroup.IsSuccess) // Group is present in Dundas
            {
                logiGroupDbOperation.LogiGroupId = new Guid(allDundasGroup.Result.First(x => x.Name == logiGroupCreateData.Name).Id);
                logiGroupDbOperation.Status = true;
            }
            logiGroupToPersist.Add(logiGroupDbOperation);
        }

        [Trace]
        private LogiGroupDataPostDTO CreateDtoForLogiGroup(string roleName, bool readOnly = false)
        {
            var groupName = readOnly ? string.Format(READ_ONLY_GROUP_NAME, roleName) : string.Format(READ_WRITE_GROUP_NAME, roleName);
            var groupDescription = readOnly ? string.Format(READ_ONLY_GROUP_NAME_DESCRIPTION, roleName) : string.Format(READ_WRITE_GROUP_NAME_DESCRIPTION, roleName);
            return new LogiGroupDataPostDTO
            {
                Name = groupName,
                DisplayName = groupName,
                Description = groupDescription,
            };
        }

        private LogiAPIResponseDTO<Type> GetError<Type>(Serilog.ILogger log, IList<string> validationMessages)
        {
            log.Error("Validation Error: {ValidationMessages}", validationMessages);
            return new LogiAPIResponseDTO<Type>() { ValidationMessages = validationMessages, IsSuccess = false };
        }
    }
}
