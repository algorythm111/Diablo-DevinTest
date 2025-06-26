using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiReportService
    {
        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>bool</returns>
        Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(decimal userId);
        /// <summary>
        /// Check System Generated Report Role Sync to logi
        /// </summary>
        /// <returns></returns>
        bool IsReportToRolePrivilegeAllocationSyncedToLogi();

        /// <summary>
        /// Returns all reports from Logi Managed Dashboard by calling multiple Logi API's
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <param name="UserId"></param>
        /// <param name="CompanyId"></param>
        /// <param name="RoleId"></param>
        /// <returns>string</returns>
        Task<LogiAPIResponseDTO<string>> GetAllReportsFromManagedDashboard(LogiProjectDTO data, string sessionId, int UserId, int CompanyId, int RoleId);

        /// <summary>
        /// Check Attribute Exist on Dashboard and Report on Managed/VDD
        /// </summary>
        /// <param name="project"></param>
        /// <param name="attributeName"></param>
        /// <returns></returns>
        Task<LogiCheckAttributeDto> CheckAttributeExist(LogiGetProjectItemsOptions project, string attributeName);
        
        /// <summary>
        /// Get all datacube folders inside manage dashboard
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiFileDataDto[]>> GetDatacubeFoldersFromManagedDashboard(LogiProjectDTO data, string sessionId);
    }
}
