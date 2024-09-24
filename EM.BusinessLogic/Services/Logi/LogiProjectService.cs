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
            var reports = GetReportsListFromManaged(data, sessionId);

            return null;
        }

        private List<LogiReport> GetReportsListFromManaged(LogiProjectDTO data, string sessionId)
        {
            //Calling Logi /Project/{ProjectId} API to get Dashboard Root Folder guid.
            var projectDetails = _logiApiProjectService.GetProjectDetails(data, sessionId);

            //Task.WhenAll(projectDetails);

            //Building request for File Query API call
            LogiFileSystemEntriesOptionsDto fileSystemEntriesOption = BuildFileSystemEntriesOptionDataFromProjectData(projectDetails?.Result?.Result);
            //Calling Logi /File/Query API to get list of Dashboards under Dashboard root folder.
            var allReportFiles = _logiApiFileService.GetAllReportsFromManaged(fileSystemEntriesOption, sessionId);

            //Converting all report files to LogiReport.
            List<LogiReport> logiReports = BuildLogiReportFromManagedFileData(allReportFiles?.Result?.Result);

            return logiReports;
        }

        private LogiFileSystemEntriesOptionsDto BuildFileSystemEntriesOptionDataFromProjectData(LogiProjectDataDto data)
        {
            FileSystemQueryFilterRuleData fileSystemQueryFilterRuleData = new FileSystemQueryFilterRuleData() { 
                Fields = "ObjectType", Operator = "Equals", Options = "None", Value = "Dashboard" 
            };

            IList<FileSystemQueryFilterRuleData> fileSystemQueryFilterRuleDatas = new List<FileSystemQueryFilterRuleData>();
            fileSystemQueryFilterRuleDatas.Add(fileSystemQueryFilterRuleData);

            QueryFileSystemEntriesOptions queryFileSystemEntriesOptions = new QueryFileSystemEntriesOptions
            {
                Filter = fileSystemQueryFilterRuleDatas,
                QueryOptions = "RecursiveQuery"
            };

            return new LogiFileSystemEntriesOptionsDto(new Guid[1] { data.DashboardsRootFolder.Id }, null, queryFileSystemEntriesOptions);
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
