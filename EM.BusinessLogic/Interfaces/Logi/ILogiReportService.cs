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
        /// Check Report Role Sync to logi
        /// </summary>
        /// <returns></returns>
        bool CheckReportRoleSyncToLogi();
    }
}
