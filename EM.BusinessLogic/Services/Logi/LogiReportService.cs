using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Project.Interfaces;
using EM.LogiServices.Report.Interfaces;
using Serilog;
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
        private const string NO_REPORT_RETURNED_FROM_LOGI_MANAGED = "No reports were returned from Logi Managed Dashboard";
        private const string FILTER_FIELD_OBJECTTYPE = "ObjectType";
        private const string FILTER_OPERATOR_EQUALS = "Equals";
        private const string FILTER_OPTIONS_NONE = "None";
        private const string FILTER_VALUE_DASHBOARD = "Dashboard";
        private const string QUERYOPTIONS_RECURSIVEQUERY = "RecursiveQuery";
        private const int MYREPORTS_CATEGORYID = 13;
        private const int MYREPORTS_SUBCATEGORYID = 106;
        //Below const has been used for Logi Managed Dashboard folder check as well as Cat & Sub-Category
        private const string MY_REPORTS = "My Reports";

        public LogiReportService(ILogiApiReportService reportService, ILogiReportRepository reportRepository,
            ILogiGroupRepository logiGroupRepository, ILogiProjectService logiProjectService, ILogiFileService logiFileService)
        {
            _logiApiReportService = reportService;
            _logiReportRepository = reportRepository;
            _logiGroupRepository = logiGroupRepository;
            _logiProjectService = logiProjectService;
            _logiFileService = logiFileService;
        }

        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>bool</returns>
        public async Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(decimal userId)
        {
            var roleReports = await _logiReportRepository.GetSystemGeneratedRoleReportsAsync();
            return await AssignReportRolePrivileges(roleReports, userId);
        }

        private async Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(IList<LogiRoleReportResult> roleReports, decimal userId)
        {
            var response = new LogiAPIResponseDTO<bool>();
            var privileges = await _logiApiReportService.GetPrivileges();
            foreach (var roleReport in roleReports)
            {
                if (roleReport.LogiRoleReportPrivileges.Any(x => !x.IsLogiReportPrivilegeSync))
                {
                    List<LogiPrivilegeAssignmentDataDto> privilegeAssignments = await GetPrivilegeAssignments(roleReport, privileges.Result);
                    if (privilegeAssignments.Count > 0)
                    {
                        LogiSetPrivilegesOptionsDto privilegeOptions = SetLogiPrivilegeOptions(privilegeAssignments);
                        response = await _logiApiReportService.AssignRolePrivileges(privilegeOptions, roleReport.LogiReportId);
                        if (!response.IsSuccess)
                        {
                            return GetError(roleReport.LogiReportId, response);
                        }
                        //Update Sync check on EM side
                        var saveResult = await _logiReportRepository.UpdateSyncReportPrivilegeflag(roleReport.ReportId, roleReport.LogiRoleReportPrivileges.Select(z => z.RoleId).ToList(), userId);
                        if (!saveResult.Successful)
                        {
                            return GetError(roleReport.LogiReportId, response);
                        }
                    }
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
            if (existingReport.IsSuccess)
            {
                var nonSyncLogiRoleReportPrivileges = roleReport.LogiRoleReportPrivileges.Where(z => !z.IsLogiReportPrivilegeSync);
                if (nonSyncLogiRoleReportPrivileges.Count() > 0)
                {
                    var existingReportPrivileges = existingReport.Result.Privileges?.Where(x => !(x.Assignee != null && x.Assignee.Name != null && x.Assignee.Name.Contains("Role_")));
                    if (existingReportPrivileges != null && existingReportPrivileges.Count() > 0)
                        privilegeAssignments.AddRange(existingReportPrivileges);
                    foreach (var logiRoleReportPrivilege in nonSyncLogiRoleReportPrivileges)
                    {
                        var privilegeAssignment = new LogiPrivilegeAssignmentDataDto();
                        var roleGroups = await _logiGroupRepository.GetRoleLogiGroups(logiRoleReportPrivilege.RoleId);
                        AddPrivilegeAssignments(roleGroups, privilegeAssignments, privileges);
                    }
                }
            }
            return privilegeAssignments;
        }

        private void AddPrivilegeAssignments(IList<LogiRoleGroupResult> roleGroups, List<LogiPrivilegeAssignmentDataDto> privilegeAssignments, IList<LogiPrivilegeDataDto> privileges)
        {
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
        /// Returns all reports from Logi Managed Dashboard by calling multiple Logi API's
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <param name="UserId"></param>
        /// <param name="CompanyId"></param>
        /// <param name="RoleId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<string>> GetAllReportsFromManagedDashboard(LogiProjectDTO data, string sessionId, int UserId, int CompanyId, int RoleId)
        {
            var reports = await GetReportsListFromManagedDashboard(data, sessionId, UserId, CompanyId, RoleId);

            return reports;
        }

        private async Task<LogiAPIResponseDTO<string>> GetReportsListFromManagedDashboard(LogiProjectDTO data, string sessionId, int UserId, int CompanyId, int RoleId)
        {
            try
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
                    logiReports = BuildLogiReportFromManagedFileData(allReportFiles.Result, UserId, CompanyId, RoleId);
                }

                //Adding the Logi retunred data in EM Database.
                if (logiReports?.Count > 0)
                {
                    var result = _logiReportRepository.CreateorUpdateCustomReports(logiReports);
                }
                else
                {
                    return new LogiAPIResponseDTO<string>()
                    {
                        StatusCode = System.Net.HttpStatusCode.InternalServerError,
                        Errors = new List<LogiAPIErrorResponseDto>() { new LogiAPIErrorResponseDto() {
                            ExceptionMessage = NO_REPORT_RETURNED_FROM_LOGI_MANAGED }},
                    };
                }

                return new LogiAPIResponseDTO<string>()
                {
                    IsSuccess = true,
                    StatusCode = System.Net.HttpStatusCode.OK
                };
            }
            catch (Exception ex)
            {
                Log.Error($"Error {ex.Message}", ex);
                return new LogiAPIResponseDTO<string>()
                {
                    StatusCode = System.Net.HttpStatusCode.InternalServerError,
                    Errors = new List<LogiAPIErrorResponseDto>() { new LogiAPIErrorResponseDto() {
                            ExceptionMessage = ex.Message }},
                };
            }
        }
        /// <summary>
        /// Creating File Query Request object from Project API Data
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private LogiFileSystemEntriesOptionsDto BuildFileSystemEntriesOptionDataFromProjectData(LogiProjectDataDto data)
        {
            LogiFileSystemQueryFilterRuleDataDto dashboardSearchFilter = new LogiFileSystemQueryFilterRuleDataDto()
            {
                Field = FILTER_FIELD_OBJECTTYPE,
                Operator = FILTER_OPERATOR_EQUALS,
                Options = FILTER_OPTIONS_NONE,
                Value = FILTER_VALUE_DASHBOARD
            };

            IList<LogiFileSystemQueryFilterRuleDataDto> filters = new List<LogiFileSystemQueryFilterRuleDataDto>();
            filters.Add(dashboardSearchFilter);

            Guid[] queryRootIds = new Guid[] { data.DashboardsRootFolder.Id };

            LogiQueryFileSystemEntriesOptionsDto queryFileSystemEntriesOptions = new LogiQueryFileSystemEntriesOptionsDto
            {
                QueryRootIds = queryRootIds,
                Filter = filters,
                QueryOptions = QUERYOPTIONS_RECURSIVEQUERY
            };

            return new LogiFileSystemEntriesOptionsDto(queryFileSystemEntriesOptions);
        }

        /// <summary>
        /// Creating Logi Report object from File Query API Data
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private List<LogiReport> BuildLogiReportFromManagedFileData(LogiFileDataDto[] data, int UserId, int CompanyId, int RoleId)
        {
            List<LogiReport> result = new List<LogiReport>();
            foreach (LogiFileDataDto file in data)
            {
                //Checking of Report belongs to "My Reports" folder which means it is a user modified report
                if (file.FriendlyLocationElements?.FirstOrDefault(x => x.Equals(MY_REPORTS)) != null)
                {
                    LogiReport report = new LogiReport()
                    {
                        LogiReportId = file.Id.ToString(),
                        Name = file.Name,
                        Description = file.Description,
                        UserId = UserId,
                        CompanyId = CompanyId,
                        CompanySpecific = true,
                        Category = MY_REPORTS,
                        CategoryId = MYREPORTS_CATEGORYID,
                        SubCategory = MY_REPORTS,
                        SubCategoryId = MYREPORTS_SUBCATEGORYID,
                        IsSystemGenerated = false,
                        IsAdhocReport = false,
                        Role = (RoleEnum)RoleId
                    };
                    result.Add(report);
                }
                else
                {
                    LogiReport report = new LogiReport()
                    {
                        Name = file.Name,
                        LogiReportId = file.Id.ToString(),
                        IsSystemGenerated = true
                    };
                    result.Add(report);
                }
            }
            return result;
        }
        /// <summary>
        /// Check System Generated Report Role Sync Flag Exist
        /// </summary>
        /// <returns></returns>
        public bool IsReportToRolePrivilegeAllocationSyncedToLogi()
        {
            return _logiReportRepository.IsReportToRolePrivilegeSyncToLogiNeeded();
        }
    }
}
