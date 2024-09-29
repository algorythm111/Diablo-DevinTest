using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Project.Interfaces;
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
        private readonly ILogiProjectService _logiProjectService;
        private readonly ILogiFileService _logiFileService;
        private const string LOGI_FULL_CONTROL_PRIVILEGE = "Full Control";
        private const string LOGI_WRITE_PRIVILEGE = "Write";
        private const string LOGI_DELETE_PRIVILEGE = "Delete";
        private const string LOGI_READ_PRIVILEGE = "Read";
        private const string EXPECTED_ROLE_PRIVILEGE_ERROR_MESSAGE = "Error in Assigning Role Privileges to MVP Reports for report ";

        public LogiReportService(ILogiApiReportService reportService, ILogiReportRepository reportRepository,
            ILogiGroupRepository logiGroupRepository, ILogiProjectService logiProjectService, ILogiFileService logiFileService)
        {
            _logiApiReportService = reportService;
            _logiReportRepository = reportRepository;
            _logiGroupRepository = logiGroupRepository;
            _logiGroupRepository = logiGroupRepository;
            _logiProjectService = logiProjectService;
            _logiFileService = logiFileService;
        }

        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <returns>bool</returns>
        public async Task<LogiAPIResponseDTO<bool>> AssignRolePrivileges()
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
                List<PrivilegeAssignmentData> privilegeAssignments = await GetPrivilegeAssignments(roleReport, privileges.Result);
                LogiSetPrivilegesOptionsDto privilegeOptions = SetLogiPrivilegeOptions(privilegeAssignments);
                response = await _logiApiReportService.AssignRolePrivileges(privilegeOptions, roleReport.LogiReportId);
                if (!response.IsSuccess)
                {
                    var errorMessages = $"{EXPECTED_ROLE_PRIVILEGE_ERROR_MESSAGE} {roleReport.LogiReportId}";
                    log.Error("Error: {ErrorMessages}", errorMessages);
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
                        //Set Power User Privileges
                        privilegeAssignments.AddRange(SetPowerUserSeatTypePrivileges(privileges, group.LogiGroupId));
                    }
                }
            }
            if (existingReportPrivileges != null && existingReportPrivileges.Count() > 0)
                privilegeAssignments.AddRange(existingReportPrivileges);
            return privilegeAssignments;
        }

        private IEnumerable<PrivilegeAssignmentData> SetPowerUserSeatTypePrivileges(IList<LogiPrivilegeDataDto> privileges, Guid groupId)
        {
            var powerUserSeatTypePrivileges = new List<PrivilegeAssignmentData>();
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

        private LogiSetPrivilegesOptionsDto SetLogiPrivilegeOptions(List<PrivilegeAssignmentData> privilegeAssignments)
        {
            return new LogiSetPrivilegesOptionsDto()
            {
                PrivilegeAssignments = privilegeAssignments,
                PrivilegeInheritanceBehavior = LogiPrivilegeInheritanceBehavior.DoNotInherit,
                PrivilegePropagationBehavior = LogiPrivilegePropagationBehavior.None
            };
        }
        private PrivilegeAssignmentData SetPrivilegeAssignmentData(Guid privilegeId, Guid groupId, LogiPrivilegeAssignmentKind assignmentKind = LogiPrivilegeAssignmentKind.Grant)
        {
            return new PrivilegeAssignmentData()
            {
                Assignee = new LogiGetMemberInfoDto() { Id = groupId },
                AssigneeKind = LogiPrivilegeAssigneeKind.Group,
                AssignmentKind = assignmentKind,
                PrivilegeId = privilegeId
            };

        }

        public async Task<LogiAPIResponseDTO<string>> GetAllReportsFromManagedDashboard(LogiProjectDTO data, string sessionId)
        {
            var reports = await GetReportsListFromManagedDashboard(data, sessionId);

            return null;
        }
        private async Task<List<LogiReport>> GetReportsListFromManagedDashboard(LogiProjectDTO data, string sessionId)
        {
            //Calling Logi /Project/{ProjectId} API to get Dashboard Root Folder guid.
            var projectDetails = await _logiProjectService.GetProjectDetails(data, sessionId);

            LogiFileSystemEntriesOptionsDto fileSystemEntriesOption = null;

            if (projectDetails?.Result != null)
            {
                //Building request for File Query API call
                fileSystemEntriesOption = BuildFileSystemEntriesOptionDataFromProjectData(projectDetails.Result);
            }
            //Calling Logi /File/Query API to get list of Dashboards under Dashboard root folder.
            var allReportFiles = await _logiFileService.QueryFilesFromManagedDashboard(fileSystemEntriesOption, sessionId);

            List<LogiReport> logiReports = null;
            if (allReportFiles?.Result != null)
            {
                //Converting all report files to LogiReport.
                logiReports = BuildLogiReportFromManagedFileData(allReportFiles.Result);
            }

            return logiReports;
        }

        private LogiFileSystemEntriesOptionsDto BuildFileSystemEntriesOptionDataFromProjectData(LogiProjectDataDto data)
        {
            FileSystemQueryFilterRuleData dashboardSearchFilter = new FileSystemQueryFilterRuleData()
            {
                Field = "ObjectType",
                Operator = "Equals",
                Options = "None",
                Value = "Dashboard"
            };

            IList<FileSystemQueryFilterRuleData> filters = new List<FileSystemQueryFilterRuleData>();
            filters.Add(dashboardSearchFilter);

            Guid[] queryRootIds = new Guid[] { data.DashboardsRootFolder.Id };

            QueryFileSystemEntriesOptions queryFileSystemEntriesOptions = new QueryFileSystemEntriesOptions
            {
                QueryRootIds = queryRootIds,
                Filter = filters,
                QueryOptions = "RecursiveQuery"
            };

            return new LogiFileSystemEntriesOptionsDto(queryFileSystemEntriesOptions);
        }

        private List<LogiReport> BuildLogiReportFromManagedFileData(LogiFileDataDto[] data)
        {
            List<LogiReport> result = new List<LogiReport>();
            foreach (LogiFileDataDto file in data)
            {
                LogiReport report = new LogiReport()
                {
                    LogiReportId = file.Id.ToString(),
                    Name = file.Name,
                    Description = file.Description,
                    IsAdhocReport = false,
                    CreatedBy = file.CreatedBy.DisplayName
                };
                result.Add(report);
            }
            return result;
        }
    }
}
