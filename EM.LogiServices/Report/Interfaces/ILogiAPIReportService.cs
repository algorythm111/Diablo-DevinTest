using EM.DTO.Logi;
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
        /// <returns>LogiFileDataDto</returns>
        Task<LogiAPIResponseDTO<LogiFileDataDto>> GetFilePrivileges(string logiReportId);
    }
}
