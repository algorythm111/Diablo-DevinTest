using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Menus;
using EM.BusinessLogic.Users;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISiteRepository
    {
        List<MenuItem> GetMenuItems(string suid, int companyId);
        List<MenuSearchResult> SearchForLinks(string suid, int companyId, string prefixText, int searchLimit);
        string GetHomePageText(int roleId, string suid);
        [Obsolete]
        string GetVersionInfo();
        IEnumerable<int> GetCustomCSSIds(string suid = "", int companyId = 0);
        int GetChannelPartnerId(string urlDomainPrefix, int companyId = 0);
        bool IsNameReserved(string dnsSubDomain);
        SiteSessionConfig GetSiteSessionConfiguration(Uri request, string suid = "");
        string IsNewLoginEnabled();
        Task<List<string>> GetAccessibleMenus(int roleId, int companyId, int userId, List<FeatureCode> features, bool enableAuditUI, bool isCapTableAnalyticsEnabled, CancellationToken token = default);
        List<DashboardMessage> GetDashboardMessages(int roleId);
        ISaveResult SaveDashboardMessage(DashboardMessage messageItem);
        ISaveResult DeleteDashboardMessage(int messageId);
        List<DashboardMessage> GetAllDashboardMessages();
        bool ShowClassicExperienceSwitcher(int companyId, int roleId);
        List<string> GetReadonlyMenusForRole(int roleId);
        List<ESPPMilestone> GetESPPMilestones(int companyId);
        List<ESPPUploadStatus> GetESPPUploadStatus(int companyId);
        byte[] DownloadImage(int imageType);
        ISaveResult UploadImage(int userId, string fileName, byte[] imageAsByteArray, int imageType);
        ISaveResult DeleteImage(int userId, int imageType);
    }
}
