using EM.DTO.Logi;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Report.Interfaces
{
    public interface ILogiApiReportService
    {
        /// <summary>
        /// Gets all the privileges for objects.
        /// </summary>
        /// <returns>LogiAPIResponseDTO<LogiPrivilegeDataDto></returns>
        Task<LogiAPIResponseDTO<IList<LogiPrivilegeDataDto>>> GetPrivileges();
        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <param name="privileges"></param>
        /// <param name="reportId"></param>
        /// <returns>bool</returns>
        Task<LogiAPIResponseDTO<bool>> AssignRolePrivileges(LogiSetPrivilegesOptionsDto privileges, string reportId);
        /// <summary>
        /// Get Existing file privileges
        /// </summary>
        /// <param name="logiReportId"></param>
        /// <returns>LogiFileDataDTO</returns>
        Task<LogiAPIResponseDTO<LogiFileDataDto>> GetFilePrivileges(string logiReportId);
        /// <summary>
        /// Get mentioned Dashboards
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<IList<LogiViewData>>> GetManagedDashboards(Guid[] ids);
        /// <summary>
        /// Get mentioned Reports
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<IList<LogiViewData>>> GetManagedReports(Guid[] ids);
        /// <summary>
        /// Get All Composer dashboards
        /// </summary>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiComposerDashboardDto>> GetDiscoveryDashboards();
        /// <summary>
        /// Get mentioned dashboards details
        /// </summary>
        /// <param name="dashboardIds"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiComposerExportDashboard>> GetExportDashboards(string[] dashboardIds);
    }
}
