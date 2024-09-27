using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Reports;
using EM.DTO.Logi;
using EM.LogiServices.Project.Interfaces;
using EM.LogiServices.Project.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiProjectService : ILogiProjectService
    {
        private readonly ILogiApiProjectService _logiApiProjectService;
        private readonly ILogiApiFileService _logiApiFileService;

        public LogiProjectService(ILogiApiProjectService projectService, ILogiApiFileService fileService)
        {
            this._logiApiProjectService = projectService;
            this._logiApiFileService = fileService;
        }

        public async Task<LogiAPIResponseDTO<string>> GetAllReportsFromManaged(LogiProjectDTO data, string sessionId)
        {
            var reports = await GetReportsListFromManaged(data, sessionId);

            return null;
        }

        private async Task<List<LogiReport>> GetReportsListFromManaged(LogiProjectDTO data, string sessionId)
        {
            //Calling Logi /Project/{ProjectId} API to get Dashboard Root Folder guid.
            var projectDetails = await _logiApiProjectService.GetProjectDetails(data, sessionId);

            LogiFileSystemEntriesOptionsDto fileSystemEntriesOption = null;

            if (projectDetails?.Result != null)
            {
                //Building request for File Query API call
                fileSystemEntriesOption = BuildFileSystemEntriesOptionDataFromProjectData(projectDetails.Result);
            }
            //Calling Logi /File/Query API to get list of Dashboards under Dashboard root folder.
            var allReportFiles = await _logiApiFileService.GetAllReportsFromManaged(fileSystemEntriesOption, sessionId);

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
            FileSystemQueryFilterRuleData dashboardSearchFilter = new FileSystemQueryFilterRuleData() { 
                Field = "ObjectType", Operator = "Equals", Options = "None", Value = "Dashboard" 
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
