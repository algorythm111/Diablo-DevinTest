using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Reports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ILogiReportRepository
    {
        /// <summary>
        /// This methods retuns information on all the reports which exists in Logi Symphony and recorded in EM DB.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        List<LogiReport> GetAllLogiReports(int companyId, int roleId, int userId);

        /// <summary>
        /// This methods retuns information on the reports which exists in Logi Symphony and recorded in EM DB based on Logi Report Id.
        /// </summary>
        /// <param name="logiReportId"></param>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        LogiReport GetLogiReportDetails(string logiReportId, int companyId, int roleId, int userId);

        /// <summary>
        ///  Get the list of Favorite Logi Reports.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        List<LogiReport> GetFavoriteReports(int companyId, int roleId, int userId);

        /// <summary>
        /// Sets user marked favorite report in database.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="reportCode"></param>
        /// <param name="isFavorite"></param>
        /// <returns></returns>
        ISaveResult UpdateFavoriteReport(int companyId, int roleId, int userId, int reportId, bool isFavorite);

        /// <summary>
        /// Gets the List of Catagory and subcatagories
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        List<ReportCategory> GetLogiReportCatSubCat(int? categoryId);

        /// <summary>
        /// Updates Custom report Category and Subcategory in EM
        /// </summary>
        /// <param name="logiReport"></param>
        /// <returns></returns>
        ISaveResult UpdateCustomReportCatSubcat(LogiReport logiReport);

        /// <summary>
        /// Fetch all system generated Role reports.
        /// </summary>
        /// <returns>IList<LogiRoleResultResult></returns>
        Task<IList<LogiRoleReportResult>> GetSystemGeneratedRoleReportsAsync();

        /// <summary>
        /// Creates or Updates Custom Reports entry in EM
        /// </summary>
        /// <param name="logiReport"></param>
        /// <returns></returns>
        ISaveResult CreateorUpdateCustomReports(List<LogiReport> logiReports);

        /// <summary>
        /// Creates or Updates Custom Report entry in EM
        /// </summary>
        /// <param name="logiReport"></param>
        /// <returns></returns>
        ISaveResult CreateorUpdateCustomReport(LogiReport logiReport);

        /// <summary>
        /// Deletes Custom Report entry from em
        /// </summary>
        /// <param name="logiReportId"></param>
        /// <returns></returns>
        ISaveResult DeleteCustomReport(string logiReportId);
        /// <summary>
        /// Update Report Privilege Synched to Logi Symphony Flag on EM for all roles for a report
        /// </summary>
        /// <param name="reportId"></param>
        /// <param name="roles"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateSyncReportPrivilegeflag(decimal reportId, List<decimal> roles, decimal userId);
        /// <summary>
        /// Check System generated Report Role Sync to Logi Flag Exist
        /// </summary>
        /// <returns></returns>
        bool IsReportToRolePrivilegeSyncToLogiNeeded();
        /// <summary>
        /// Validates if a user has the necessary restrictions to access a specific report.
        /// </summary>
        /// <param name="companyId">The ID of the company.</param>
        /// <param name="roleId">The ID of the user's role.</param>
        /// <param name="userId">The ID of the user.</param>
        /// <param name="logiReportId">The ID of the report to be validated.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a boolean value:
        /// <c>true</c> if the user has access to the report; otherwise, <c>false</c>.
        /// </returns>
        Task<bool> ValidateUserReportRestrictions(int companyId, int roleId, int userId, string logiReportId);
    }
}
