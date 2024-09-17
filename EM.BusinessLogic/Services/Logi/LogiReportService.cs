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
        private const string LOGI_READ_PRIVILEGE = "Read";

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
        public async Task<LogiAPIResponseDTO<bool>> AssignRolePrivileges()
        {
            var roleReports = await _logiReportRepository.GetGlobalRoleReportsAsync();
            return await AssignReportRolePrivileges(roleReports);
        }

        private async Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(IList<LogiRoleReportResult> roleReports)
        {
            var response = new LogiAPIResponseDTO<bool>();
            var privileges = await _logiApiReportService.GetPrivileges();
            foreach (var roleReport in roleReports)
            {
                List<PrivilegeAssignmentData> privilegeAssignments = await GetPrivilegeAssignments(roleReport, privileges.Result);
                LogiSetPrivilegesOptionsDto privilegeOptions = SetLogiPrivilegeOptions(privilegeAssignments);
                response = await _logiApiReportService.AssignRolePrivileges(privilegeOptions, roleReport.LogiReportId);
                if (!response.IsSuccess)
                {
                    var validationMessages = $"Error in Assigning Role Privileges to MVP Reports for report {roleReport.LogiReportId}";
                    log.Error("Validation Error: {ValidationMessages}", validationMessages);
                    return new LogiAPIResponseDTO<bool>() { Errors = response.Errors, Result = false, IsSuccess = false };
                }
            }
            return response;
        }

        private async Task<List<PrivilegeAssignmentData>> GetPrivilegeAssignments(LogiRoleReportResult roleReport, IList<LogiPrivilegeDataDto> privileges)
        {
            List<PrivilegeAssignmentData> privilegeAssignments = new List<PrivilegeAssignmentData>();
            var existingReport = await _logiApiReportService.GetFilePrivileges(roleReport.LogiReportId);
            var existingReportPrivileges = existingReport.Result.Privileges;

            foreach (var roleId in roleReport.RoleIds)
            {
                var privilegeAssignment = new PrivilegeAssignmentData();
                var roleGroups = await _logiGroupRepository.GetRoleLogiGroups(roleId);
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
                        var readWritePrivilege = privileges.Where(x => x.DisplayName == LOGI_FULL_CONTROL_PRIVILEGE).Select(x => x.Id).FirstOrDefault();
                        privilegeAssignments.Add(SetPrivilegeAssignmentData(readWritePrivilege, group.LogiGroupId));
                    }
                }
            }
            if (existingReportPrivileges != null && existingReportPrivileges.Count() > 0)
                privilegeAssignments.AddRange(existingReportPrivileges);
            return privilegeAssignments;
        }

        private LogiSetPrivilegesOptionsDto SetLogiPrivilegeOptions(List<PrivilegeAssignmentData> privilegeAssignments)
        {
            return new LogiSetPrivilegesOptionsDto()
            {
                PrivilegeAssignments = privilegeAssignments,
                PrivilegeInheritanceBehavior = LogiPrivilegeInheritanceBehavior.DoNotInherit,
                PrivilegePropagationBehavior = LogiPrivilegePropagationBehavior.None
            };
        }
        private PrivilegeAssignmentData SetPrivilegeAssignmentData(Guid privilegeId, Guid groupId)
        {
            return new PrivilegeAssignmentData()
            {
                Assignee = new LogiGetMemberInfoDto() { Id = groupId },
                AssigneeKind = LogiPrivilegeAssigneeKind.Group,
                AssignmentKind = LogiPrivilegeAssignmentKind.Grant,
                PrivilegeId = privilegeId
            };

        }
    }
}
