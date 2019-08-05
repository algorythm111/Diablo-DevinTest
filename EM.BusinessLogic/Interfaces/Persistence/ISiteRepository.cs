using System;
using System.Collections.Generic;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Menus;
using EM.BusinessLogic.Users;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISiteRepository
    {
        List<MenuItem> GetMenuItems(string suid, int companyId);
        List<MenuSearchResult> SearchForLinks(string suid, int companyId, string prefixText, int searchLimit);
        string GetHomePageText(int roleId, string suid);
        string GetVersionInfo();
        IEnumerable<int> GetCustomCSSIds(string suid = "", int companyId = 0);
        int GetChannelPartnerId(string urlDomainPrefix, int companyId = 0);
        bool IsNameReserved(string dnsSubDomain);
        SiteSessionConfig GetSiteSessionConfiguration(Uri request, string suid = "");
        string IsNewLoginEnabled();
        List<string> GetAccessibleMenus(int roleId, int companyId = 0);
        List<DashboardMessage> GetDashboardMessages(int roleId);
        List<DashboardMessage> GetAllDashboardMessages();
        bool ShowClassicExperienceSwitcher(int companyId, int roleId);
        List<string> GetReadonlyMenusForRole(int roleId);
        List<ESPPMilestone> GetESPPMilestones(int companyId);
        List<ESPPUploadStatus> GetESPPUploadStatus(int companyId);
    }
}
