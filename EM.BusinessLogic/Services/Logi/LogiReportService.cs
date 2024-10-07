using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Report.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi
{
    public class LogiReportService : ILogiReportService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiReportService>();
        private readonly ILogiApiReportService _logiApiReportService;
        private readonly ILogiReportRepository _logiReportRepository;
        private readonly ILogiGroupRepository _logiGroupRepository;
        private const string LOGI_FULL_CONTROL_PRIVILEGE = "Full Control";
        private const string LOGI_WRITE_PRIVILEGE = "Write";
        private const string LOGI_DELETE_PRIVILEGE = "Delete";
        private const string LOGI_READ_PRIVILEGE = "Read";
        private const string EXPECTED_ROLE_PRIVILEGE_ERROR_MESSAGE = "Error in Assigning Role Privileges to MVP Reports for report ";

        public LogiReportService(ILogiApiReportService reportService, ILogiReportRepository reportRepository,
                                   ILogiGroupRepository logiGroupRepository)
        {
            _logiApiReportService = reportService;
            _logiReportRepository = reportRepository;
            _logiGroupRepository = logiGroupRepository;
        }

        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <returns>bool</returns>
        public async Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges()
        {
            var roleReports = await _logiReportRepository.GetSystemGeneratedRoleReportsAsync();
            return await AssignReportRolePrivileges(roleReports);
        }

        private async Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(IList<LogiRoleReportResult> roleReports)
        {
            var response = new LogiAPIResponseDTO<bool>();
            var privileges = await _logiApiReportService.GetPrivileges();
            foreach (var roleReport in roleReports)
            {
                List<LogiPrivilegeAssignmentDataDto> privilegeAssignments = await GetPrivilegeAssignments(roleReport, privileges.Result);
                LogiSetPrivilegesOptionsDto privilegeOptions = SetLogiPrivilegeOptions(privilegeAssignments);
                response = await _logiApiReportService.AssignRolePrivileges(privilegeOptions, roleReport.LogiReportId);
                if (!response.IsSuccess)
                {
                    return GetError(roleReport.LogiReportId, response);
                }
                //Update Sync check on EM side
                var saveResult = _logiReportRepository.UpdateSyncReportPrivilegeflag(roleReport.ReportId, roleReport.LogiRoleReportPrivileges.Select(z => z.RoleId).ToList());
                if (!saveResult.Successful)
                {
                    return GetError(roleReport.LogiReportId, response);
                }
            }
            return response;
        }
        private LogiAPIResponseDTO<bool> GetError(string reportId, LogiAPIResponseDTO<bool> response)
        {
            log.Error("Error: {ErrorMessages}", $"{EXPECTED_ROLE_PRIVILEGE_ERROR_MESSAGE} {reportId}");
            return new LogiAPIResponseDTO<bool>() { Errors = response.Errors, Result = false, IsSuccess = false };
        }

        private async Task<List<LogiPrivilegeAssignmentDataDto>> GetPrivilegeAssignments(LogiRoleReportResult roleReport, IList<LogiPrivilegeDataDto> privileges)
        {
            List<LogiPrivilegeAssignmentDataDto> privilegeAssignments = new List<LogiPrivilegeAssignmentDataDto>();
            var existingReport = await _logiApiReportService.GetFilePrivileges(roleReport.LogiReportId);
            var existingReportPrivileges = existingReport.Result.Privileges?.Where(x => !(x.Assignee != null && x.Assignee.Name != null && x.Assignee.Name.Contains("Role_")));
            if (existingReportPrivileges != null && existingReportPrivileges.Count() > 0)
                privilegeAssignments.AddRange(existingReportPrivileges);
            var nonSyncLogiRoleReportPrivileges = roleReport.LogiRoleReportPrivileges.Where(z => !z.IsLogiReportPrivilegeSync);
            foreach (var logiRoleReportPrivilege in nonSyncLogiRoleReportPrivileges)
            {
                var privilegeAssignment = new LogiPrivilegeAssignmentDataDto();
                var roleGroups = await _logiGroupRepository.GetRoleLogiGroups(logiRoleReportPrivilege.RoleId);
                foreach (var group in roleGroups)
                {
                    //Read only
                    if (group.SecurityLevel == (short)LegacySecurityLevel.Read)
                    {
                        var readOnlyPrivilege = privileges.Where(x => x.DisplayName == LOGI_READ_PRIVILEGE).Select(x => x.Id).FirstOrDefault();
                        privilegeAssignments.Add(SetPrivilegeAssignmentData(readOnlyPrivilege, group.LogiGroupId));
                    }
                    //Read and Write
                    else if (group.SecurityLevel == (short)LegacySecurityLevel.ReadWrite)
                    {
                        //Set Power User Privileges
                        privilegeAssignments.AddRange(SetPowerUserSeatTypePrivileges(privileges, group.LogiGroupId));
                    }
                }
            }
            return privilegeAssignments;
        }

        private IEnumerable<LogiPrivilegeAssignmentDataDto> SetPowerUserSeatTypePrivileges(IList<LogiPrivilegeDataDto> privileges, Guid groupId)
        {
            var powerUserSeatTypePrivileges = new List<LogiPrivilegeAssignmentDataDto>();
            foreach (var privilege in privileges)
            {
                switch (privilege.DisplayName)
                {
                    case LOGI_FULL_CONTROL_PRIVILEGE:
                        powerUserSeatTypePrivileges.Add(SetPrivilegeAssignmentData(privilege.Id, groupId, LogiPrivilegeAssignmentKind.None));
                        break;
                    case LOGI_WRITE_PRIVILEGE:
                    case LOGI_DELETE_PRIVILEGE:
                        powerUserSeatTypePrivileges.Add(SetPrivilegeAssignmentData(privilege.Id, groupId, LogiPrivilegeAssignmentKind.Deny));
                        break;
                    default:
                        powerUserSeatTypePrivileges.Add(SetPrivilegeAssignmentData(privilege.Id, groupId));
                        break;
                }
            }
            return powerUserSeatTypePrivileges;
        }

        private LogiSetPrivilegesOptionsDto SetLogiPrivilegeOptions(List<LogiPrivilegeAssignmentDataDto> privilegeAssignments)
        {
            return new LogiSetPrivilegesOptionsDto()
            {
                PrivilegeAssignments = privilegeAssignments,
                PrivilegeInheritanceBehavior = LogiPrivilegeInheritanceBehavior.DoNotInherit,
                PrivilegePropagationBehavior = LogiPrivilegePropagationBehavior.None
            };
        }
        private LogiPrivilegeAssignmentDataDto SetPrivilegeAssignmentData(Guid privilegeId, Guid groupId, LogiPrivilegeAssignmentKind assignmentKind = LogiPrivilegeAssignmentKind.Grant)
        {
            return new LogiPrivilegeAssignmentDataDto()
            {
                Assignee = new LogiGetMemberInfoDto() { Id = groupId },
                AssigneeKind = LogiPrivilegeAssigneeKind.Group,
                AssignmentKind = assignmentKind,
                PrivilegeId = privilegeId
            };

        }
        /// <summary>
        /// Check Report Role Sync Flag Exist
        /// </summary>
        /// <returns></returns>
        public bool CheckReportRoleSyncToLogi()
        {
            return _logiReportRepository.CheckReportRoleSyncToLogi();
        }
    }
}
