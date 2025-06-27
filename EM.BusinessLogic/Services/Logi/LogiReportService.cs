using Datadog.Trace.Annotations;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Report.Interfaces;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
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
        private const string LOGI_DASHBOARD = "Dashboard";
        private const string LOGI_REPORT = "Report";
        private const string QUERYOPTIONS_RECURSIVEQUERY = "RecursiveQuery";
        private const int MYREPORTS_CATEGORYID = 13;
        private const int MYREPORTS_SUBCATEGORYID = 106;
        private const string FILTER_FIELD_ISFOLDER = "IsFolder";
        private const string QUERYOPTIONS_INCLUDECHILDREN = "IncludeChildren";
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

        /// <summary>
        /// Check Attribute Exist or not on Dashboards and Reports on Managed/VDD
        /// </summary>
        /// <param name="project"></param>
        /// <param name="attributeName"></param>
        /// <returns></returns>
        public async Task<LogiCheckAttributeDto> CheckAttributeExist(LogiGetProjectItemsOptions project, string attributeName)
        {
            //Custom attribute has name with company id on logi. Please change this logic if it is change in future.
            var inManagedExist = await CheckAttributeExistInManaged(project, attributeName);
            if (inManagedExist.IsAttributeInLogi)
                return inManagedExist;
            //Check VDD flag is on in config
            var checkAttributeInVDD = bool.Parse(ConfigurationManager.AppSettings[LogiConstants.LOGI_DEFAULT_CHECK_ATTRIBUTE_IN_VDD]);
            if (checkAttributeInVDD)
            {
                var inComposerExist = await CheckAttributeExistInDiscovery(attributeName);
                return inComposerExist;
            }
            return inManagedExist;
        }

        private async Task<LogiCheckAttributeDto> CheckAttributeExistInManaged(LogiGetProjectItemsOptions project, string attributeName)
        {
            LogiCheckAttributeDto result = new LogiCheckAttributeDto();
            //Get all dashboards and reports
            var projectDashboardsandReports = await _logiProjectService.GetAllProjectDashboardsandReports(project);
            if (!projectDashboardsandReports.IsSuccess)
            {
                return result;
            }
            //Get Dashboard Ids
            var dashboardIds = GetItemIds(projectDashboardsandReports.Result, LOGI_DASHBOARD);

            if (dashboardIds.Any())
            {
                var dashboards = await _logiApiReportService.GetManagedDashboards(dashboardIds.ToArray());
                var dashboardsColumns = GetItemColumns(dashboards.Result);
                var res = CheckColumnExist(result, dashboardsColumns, attributeName);
                if (res.IsAttributeInLogi)
                    return CheckColumnExist(result, dashboardsColumns, attributeName);
            }
            //Get Report Ids
            var reportIds = GetItemIds(projectDashboardsandReports.Result, LOGI_REPORT);
            if (reportIds.Any())
            {
                var reports = await _logiApiReportService.GetManagedReports(reportIds.ToArray());
                var reportsColumns = GetItemColumns(reports.Result);
                return CheckColumnExist(result, reportsColumns, attributeName);
            }
            return result;
        }

        private static LogiCheckAttributeDto CheckColumnExist(LogiCheckAttributeDto result, IList<string> columns, string attributeName)
        {
            if (columns.Any(x => x == attributeName))
            {
                result.IsAttributeInLogi = true;
            }
            return result;
        }

        private async Task<LogiCheckAttributeDto> CheckAttributeExistInDiscovery(string attributeName)
        {
            LogiCheckAttributeDto result = new LogiCheckAttributeDto();
            //VDD replace space with underscore and convert to lower case
            attributeName = attributeName.Replace(" ", "_").ToLower();
            var dashboardsVDD = await _logiApiReportService.GetDiscoveryDashboards();
            var discoveryDashboardIds = GetDiscoveryDashboardIds(dashboardsVDD.Result);

            var dashboardDetails = await _logiApiReportService.GetExportDashboards(discoveryDashboardIds.ToArray());
            var discoveryDashboardColumns = GetDiscoveryDashboardColumns(dashboardDetails.Result);

            result.IsAttributeInLogi = discoveryDashboardColumns.Any(x => x.Contains(attributeName));
            return result;
        }

        private List<Guid> GetItemIds(List<LogiFileDataDto> projectItems, string type)
        {
            return projectItems
                .Where(z => z.ObjectType == type)
                .Select(x => x.Id)
                .ToList();
        }

        private IList<string> GetItemColumns(IList<LogiViewData> dashboards)
        {
            return dashboards
                .SelectMany(a => a.Adapters)
                .SelectMany(x => x.MetricSetBindings)
                .SelectMany(x => x.Bindings)
                .Select(y => y.ElementUsageUniqueName)
                .ToList();
        }

        private HashSet<string> GetDiscoveryDashboardIds(LogiComposerDashboardDto dashboards)
        {
            return new HashSet<string>(dashboards.Content.Select(a => a.Id));
        }

        private List<string> GetDiscoveryDashboardColumns(LogiComposerExportDashboard dashboardDetails)
        {
            return dashboardDetails.Visuals
                .Select(y => y.Source)
                .Select(z => z.Variables)
                .Where(x => x.Columns != null)
                .SelectMany(z => z.Columns)
                .Select(x => x.Name)
                .ToList();
        }

        private async Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(IList<LogiRoleReportResult> roleReports, decimal userId)
        {
            var response = new LogiAPIResponseDTO<bool>();
            var privileges = await _logiApiReportService.GetPrivileges();
            foreach (var roleReport in roleReports)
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
                    var saveResult = await _logiReportRepository.UpdateSyncReportPrivilegeflag(roleReport.ReportId, roleReport.RoleIds, userId);
                    if (!saveResult.Successful)
                    {
                        return GetError(roleReport.LogiReportId, response);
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
            if (existingReport.IsSuccess && roleReport.RoleIds.Count > 0)
            {
                var existingReportPrivileges = existingReport.Result.Privileges?.Where(x => !(x.Assignee != null && x.Assignee.Name != null && x.Assignee.Name.Contains("Role_")));
                if (existingReportPrivileges != null && existingReportPrivileges.Count() > 0)
                    privilegeAssignments.AddRange(existingReportPrivileges);
                foreach (var roleId in roleReport.RoleIds)
                {
                    var privilegeAssignment = new LogiPrivilegeAssignmentDataDto();
                    var roleGroups = await _logiGroupRepository.GetRoleLogiGroups(roleId);
                    AddPrivilegeAssignments(roleGroups, privilegeAssignments, privileges);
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


        /// <inheritdoc cref="ILogiReportService.GetDatacubeFoldersFromManagedDashboard(LogiProjectDTO, string)"/>
        [Trace]
        public async Task<LogiAPIResponseDTO<LogiFileDataDto[]>> GetDatacubeFoldersFromManagedDashboard(LogiProjectDTO data, string sessionId)
        {
            //Calling Logi /Project/{ProjectId} API to get Dashboard Root Folder guid.
            var projectDetails = await _logiProjectService.GetProjectDetails(data, sessionId);

            LogiFileSystemEntriesOptionsDto fileSystemEntriesOption = null;

            if (projectDetails?.Result != null)
            {
                //Building request for File Query API call
                fileSystemEntriesOption = BuildDatacubeQueryPayload(projectDetails.Result);
            }
            //Calling Logi /File/Query API to get list of Dashboards under Dashboard root folder.
            var datacubeDetail = await _logiFileService.QueryFilesFromManagedDashboard(fileSystemEntriesOption, sessionId);
            return datacubeDetail;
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
                Value = LOGI_DASHBOARD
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
        /// Creating File Query Request object for datacube folders from Project API Data 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private LogiFileSystemEntriesOptionsDto BuildDatacubeQueryPayload(LogiProjectDataDto data)
        {
            LogiFileSystemQueryFilterRuleDataDto datacubeSearchFilter = new LogiFileSystemQueryFilterRuleDataDto() 
            {
                Field = FILTER_FIELD_ISFOLDER,
                Operator = FILTER_OPERATOR_EQUALS,
                Options = FILTER_OPTIONS_NONE,
                Value = "true"
            };

            IList<LogiFileSystemQueryFilterRuleDataDto> filters = new List<LogiFileSystemQueryFilterRuleDataDto>();
            filters.Add(datacubeSearchFilter);

            Guid[] queryRootIds = new Guid[] { data.DataCubesRootFolder.Id };

            LogiQueryFileSystemEntriesOptionsDto queryFileSystemEntriesOptions = new LogiQueryFileSystemEntriesOptionsDto()
            {
                QueryRootIds = queryRootIds,
                Filter = filters,
                QueryOptions = QUERYOPTIONS_INCLUDECHILDREN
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
