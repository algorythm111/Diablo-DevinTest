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
        /// Get All Reports from Logi Managed Dashboard.
        /// </summary>
        /// <returns>bool</returns>
        Task<LogiAPIResponseDTO<string>> GetAllReportsFromManagedDashboard(LogiProjectDTO data, string sessionId, int UserId, int CompanyId, int RoleId);
    }
}
