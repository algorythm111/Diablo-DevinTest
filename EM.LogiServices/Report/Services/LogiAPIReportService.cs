using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Report.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace EM.LogiServices.Report.Services
{
    public class LogiApiReportService : ILogiApiReportService
    {
        private const string LOGI_FILE_ROUTE = "File/";
        private const string LOGI_FILE_PRIVILEGES_ROUTE = LOGI_FILE_ROUTE + "Privileges/";
        private const string LOGI_PRIVILEGE_ROUTE = "Privilege/ObjectPrivileges/";
        private const string LOGI_DASHBOARD_ROUTE = "Dashboard";
        private const string LOGI_DASHBOARDS_ROUTE = "dashboards/";
        private const string LOGI_REPORT_ROUTE = "Report";
        private const string LOGI_GET_BY_IDS_ROUTE = "GetByIds";
        private const string LOGI_EXPORT_ROUTE = "/export";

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

        /// <summary>
        /// Get mentioned managed dashboards.
        /// </summary>
        /// <returns>LogiAPIResponseDTO<LogiViewData></returns>
        public async Task<LogiAPIResponseDTO<IList<LogiViewData>>> GetManagedDashboards(Guid[] ids)
        {
            var adminHeaders = await GetAdminHeader();
            var response = await _logiAPICallHelper.PostAsync<Guid[], IList<LogiViewData>>(ids, LOGI_DASHBOARD_ROUTE + "/" + LOGI_GET_BY_IDS_ROUTE, adminHeaders);
            return response;
        }

        /// <summary>
        /// Get mentioned managed reports.
        /// </summary>
        /// <returns>LogiAPIResponseDTO<LogiViewData></returns>
        public async Task<LogiAPIResponseDTO<IList<LogiViewData>>> GetManagedReports(Guid[] ids)
        {
            var adminHeaders = await GetAdminHeader();
            var response = await _logiAPICallHelper.PostAsync<Guid[], IList<LogiViewData>>(ids, LOGI_REPORT_ROUTE + "/" + LOGI_GET_BY_IDS_ROUTE, adminHeaders);
            return response;
        }
        #region Composer Service
        /// <summary>
        /// Get All Composer dashboards
        /// </summary>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiComposerDashboardDto>> GetDiscoveryDashboards()
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();
            return await _logiAPICallHelper.GetAsync<LogiComposerDashboardDto>(LOGI_DASHBOARDS_ROUTE, token, LogiServiceTypeEnum.Composer);
        }

        /// <summary>
        /// Get mentioned dashboards details
        /// </summary>
        /// <param name="dashboardIds"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiComposerExportDashboard>> GetExportDashboards(string[] dashboardIds)
        {
            var token = await _logiAPIUserSessionManagement.GetDataDiscoveryToken();
            var queryString = string.Join("&ids=", dashboardIds);
            return await _logiAPICallHelper.GetAsync<LogiComposerExportDashboard>($"{LOGI_DASHBOARDS_ROUTE}{LOGI_EXPORT_ROUTE}?ids={queryString}", token, LogiServiceTypeEnum.Composer);
        }

        #endregion

        private async Task<Dictionary<string, IEnumerable<string>>> GetAdminHeader()
        {
            var token = await _logiAPIUserSessionManagement.GetAdminSessionIdAsync();
            return _logiAPICallHelper.GetAuthHeader(token);
        }

    }
}
