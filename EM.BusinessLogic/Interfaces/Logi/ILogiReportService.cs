using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiReportService
    {
        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <returns>bool</returns>
        Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges();

        /// <summary>
        /// Returns all reports from Logi Managed Dashboard by calling multiple Logi API's
        /// </summary>
        /// <returns>bool</returns>
        Task<LogiAPIResponseDTO<string>> GetAllReportsFromManagedDashboard(LogiProjectDTO data, string sessionId, int UserId, int CompanyId, int RoleId);
    }
}
