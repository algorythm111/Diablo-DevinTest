using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Services.Attributes;
using EM.Services.Helpers;
using Newtonsoft.Json;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Entry point for search related operations
    /// </summary>
    [RoutePrefix("search")]
    public class SearchController : BaseController
    {
        private readonly ISearchRepository _searchRepo;

        /// <summary>
        /// Default ctor for DI
        /// </summary>
        public SearchController(ISearchRepository searchRepo)
        {
            _searchRepo = searchRepo;
        }


        /// <summary>
        /// Searches for restricted awards. Returns a list of IDs along with the award type.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("awards/rs")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchAwards(string searchText, [FromUri]string filters = "")
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchRestrictedAwards(SessionVars.CompanyID, searchText, deserializedFilters);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for options. Returns a list of IDs along with the award type.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("awards/option")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchOptions(string searchText, [FromUri]string filters = "")
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchOptions(SessionVars.CompanyID, searchText, deserializedFilters);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for equityholders. Returns a list of IDs.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("equityholders")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchEquityholders(string searchText, [FromUri]string filters = "")
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchEquityholders(SessionVars.CompanyID, searchText, deserializedFilters);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for reports. Returns a list of matchin report codes.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("reports")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchReports(string searchText, [FromUri]string filters = "")
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchReports(SessionVars.CompanyID, searchText, deserializedFilters, SessionVars.RoleID, SessionVars.UserID);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for analytics reports. Returns a list of matching analytics report codes.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("analyticsreports")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchAnalyticsReports(string searchText, [FromUri]string filters = "")
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchReports(SessionVars.CompanyID, searchText, deserializedFilters, SessionVars.RoleID, SessionVars.UserID, true);
            var response = Request.CreateResponseMessage(results);
            return response;
        }


        /// <summary>
        /// Searches for grants
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("grants")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchGrants(string searchText, [FromUri]string filters = "")
        {
            //var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
            //              new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchGrants(SessionVars.CompanyID, searchText);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for awards
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("awards")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchAllAwards(string searchText, [FromUri]string filters = "")
        {
            //var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
            //              new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchAwards(SessionVars.CompanyID, searchText);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for exercises
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercises")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchExercises(string searchText, [FromUri]string filters = "")
        {
            //var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
            //              new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchExercises(SessionVars.CompanyID, searchText);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for securityIssues
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("securityissues")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchIssues(string searchText, [FromUri]string filters = "")
        {
            //var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
            //              new Dictionary<string, List<string>>();
            var results = _searchRepo.SearchSecurityIssues(SessionVars.CompanyID, searchText);
            var response = Request.CreateResponseMessage(results);
            return response;
        }

        /// <summary>
        /// Searches for securityIssues
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("securities")]
        [SkipURLCheck]
        [ResponseType(typeof(List<SearchResult>))]
        [Transaction(Web = true)]
        public HttpResponseMessage SearchSecurities(string searchText, [FromUri]string filters = "")
        {
            //var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
            //              new Dictionary<string, List<string>>();
            var results = _searchRepo.GetAllSecurities(SessionVars.CompanyID, searchText);
            var response = Request.CreateResponseMessage(results);
            return response;
        }
    }
}
