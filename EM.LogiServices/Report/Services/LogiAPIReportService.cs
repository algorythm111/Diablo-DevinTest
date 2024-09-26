using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Report.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace EM.LogiServices.Report.Services
{
    public class LogiApiReportService : ILogiApiReportService
    {
        private const string LOGI_FILE_ROUTE = "File/";
        private const string LOGI_FILE_PRIVILEGES_ROUTE = LOGI_FILE_ROUTE + "Privileges/";
        private const string LOGI_PRIVILEGE_ROUTE = "Privilege/ObjectPrivileges/";
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;

        public LogiApiReportService(ILogiAPICallHelper logiAPICallHelper, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            _logiAPICallHelper = logiAPICallHelper;
            _logiAPIUserSessionManagement = logiAPIUserSessionManagement;
        }

        /// <summary>
        /// Gets all the privileges for objects.
        /// </summary>
        /// <returns>LogiAPIResponseDTO<LogiPrivilegeDataDto></returns>
        public async Task<LogiAPIResponseDTO<IList<LogiPrivilegeDataDto>>> GetPrivileges()
        {
            var adminHeaders = await GetAdminHeader();
            var response = await _logiAPICallHelper.GetAsync<IList<LogiPrivilegeDataDto>>(LOGI_PRIVILEGE_ROUTE, adminHeaders);
            return response;
        }

        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <param name="privileges"></param>
        /// <param name="reportId"></param>
        /// <returns>bool</returns>
        public async Task<LogiAPIResponseDTO<bool>> AssignRolePrivileges(LogiSetPrivilegesOptionsDto privileges, string reportId)
        {
            var adminheaders = await GetAdminHeader();
            var response = await _logiAPICallHelper.PutAsync<LogiSetPrivilegesOptionsDto, bool>(privileges, LOGI_FILE_PRIVILEGES_ROUTE + $"/{reportId}/", adminheaders);
            if (response.IsSuccess)
                response.Result = true;
            return response;
        }
        /// <summary>
        /// Get Existing file privileges
        /// </summary>
        /// <param name="logiReportId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiFileDataDto>> GetFilePrivileges(string logiReportId)
        {
            var adminheaders = await GetAdminHeader();
            var response = await _logiAPICallHelper.GetAsync<LogiFileDataDto>(LOGI_FILE_ROUTE + $"/{logiReportId}/", adminheaders);
            return response;
        }
        private async Task<Dictionary<string, IEnumerable<string>>> GetAdminHeader()
        {
            var token = await _logiAPIUserSessionManagement.GetAdminSessionIdAsync();
            var headers = _logiAPICallHelper.GetAuthHeader(token);
            return headers;
        }

    }
}
