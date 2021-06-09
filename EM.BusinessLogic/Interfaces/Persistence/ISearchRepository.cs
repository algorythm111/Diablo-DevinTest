using System.Collections.Generic;
using EM.BusinessLogic.DomainServices;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISearchRepository
    {
        List<SearchResult> SearchRestrictedAwards(int companyId, string searchText, Dictionary<string, List<string>> filters);
        List<SearchResult> SearchOptions(int companyId, string searchText, Dictionary<string, List<string>> filters);
        List<SearchResult> SearchEquityholders(int companyId, string searchText, Dictionary<string, List<string>> filters);
        List<SearchResult> SearchReports(int companyId, string searchText, Dictionary<string, List<string>> filters, int roleId, int userId, bool capAnalyticsRelativeFlag = false);

        List<SearchResult> SearchGrants(int companyID, string searchText);
        //List<SearchResult> SearchGrants(int companyID, string searchText, Dictionary<string, List<string>> filters);
        List<SearchResult> SearchAwards(int companyID, string searchText);
        //List<SearchResult> SearchAwards(int companyID, string searchText, Dictionary<string, List<string>> filters);
        List<SearchResult> SearchExercises(int companyID, string searchText);
        //List<SearchResult> SearchExercises(int companyID, string searchText, Dictionary<string, List<string>> filters);
        List<SearchResult> SearchSecurityIssues(int companyID, string searchText);
        //List<SearchResult> SearchSecurityIssues(int companyID, string searchText, Dictionary<string, List<string>> filters);
        List<SearchResult> GetAllSecurities(int companyID, string searchText);
        //List<SearchResult> GetAllSecurities(int companyID, string searchText, Dictionary<string, List<string>> filters);

    }
}
