using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.Companies;
using EM.DTO.Home;
using EM.DTO.Users;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Utilities.Extensions;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles data related to the EM home page.
    /// </summary>
    [RoutePrefix("home")]
    public class HomeController : BaseController
    {
        private static readonly log4net.ILog log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly ISiteRepository _siteRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPathProvider _pathProvider;

        /// <summary>
        /// ctor for DI
        /// </summary>
        /// <param name="siteRepository"></param>
        /// <param name="userRepository"></param>
        /// <param name="pathProvider"></param>
        public HomeController(ISiteRepository siteRepository, IUserRepository userRepository, IPathProvider pathProvider)
        {
            _pathProvider = pathProvider;
            _userRepository = userRepository;
            _siteRepository = siteRepository;
        }


        /// <summary>
        /// Retrieves the appropriate homepage text as it pertains to your logged in role.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("")]
        [HttpGet]
        [SkipURLCheck]
        public HttpResponseMessage DisplayHomePage()
        {
            string message = _siteRepository.GetHomePageText(SessionVars.RoleID, SessionVars.SUID);
            var response = Request.CreateResponseMessage(message);
            return response;
        }

        /// <summary>
        /// Indicates if the new login page design should be displayed
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [Route("login")]
        [HttpGet]
        [AllowAnonymous]
        [ResponseType(typeof(MetaData<string>))]
        public HttpResponseMessage ShouldDisplayNewLogin()
        {
            string shouldDisplayNewLogin = _siteRepository.IsNewLoginEnabled();
            var response = Request.CreateResponseMessage(shouldDisplayNewLogin);
            return response;
        }

         /// <summary>
        /// Retrieves the current version information of the Equity Manager application
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [Route("getversioninfo")]
        [AllowAnonymous]
        [ResponseType(typeof(MetaData<string>))]
        [HttpGet]
        public HttpResponseMessage GetVersionInfo()
        {
            string versionInfo = _siteRepository.GetVersionInfo();
            var response = Request.CreateResponseMessage(versionInfo);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("messageslist")]
        [ResponseType(typeof(MetaData<List<DashboardMessageDTO>>))]
        [HttpGet]
        public HttpResponseMessage GetDashboardMessagesList()
        {
            var bo = _siteRepository.GetAllDashboardMessages();
            var dto = Mapper.Map<List<DashboardMessageDTO>>(bo);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("messages")]
        [ResponseType(typeof(MetaData<List<DashboardMessageDTO>>))]
        [HttpGet]
        public HttpResponseMessage GetDashboardMessages()
        {
            var bo = _siteRepository.GetDashboardMessages(SessionVars.RoleID);
            var dto = Mapper.Map<List<DashboardMessageDTO>>(bo);
            return Request.CreateResponseMessage(dto);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("EsppMilestone")]
        [ResponseType(typeof(MetaData<List<ESPPMilestoneDTO>>))]
        [HttpGet]
        public HttpResponseMessage GetDashboarEsppMilestones()
        {
            var bo = _siteRepository.GetESPPMilestones(SessionVars.CompanyID);
            var dto = Mapper.Map<List<ESPPMilestoneDTO>>(bo);
            return Request.CreateResponseMessage(dto);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("EsppUploadStatus")]
        [ResponseType(typeof(MetaData<List<ESPPUploadStatusDTO>>))]
        [HttpGet]
        public HttpResponseMessage GetDashboarEsppUploadStatus()
        {
            var bo = _siteRepository.GetESPPUploadStatus(SessionVars.CompanyID);
            var dto = Mapper.Map<List<ESPPUploadStatusDTO>>(bo);
            return Request.CreateResponseMessage(dto);
        }


        /// <summary>
        /// Get the custom CSS/JS to load. If not logged in, you will be given only what is appropriate for your vanity URL.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [Route("config")]
        [AllowAnonymous]
        [ResponseType(typeof(MetaData<SiteSessionConfigDTO>))]
        [HttpGet]
        public HttpResponseMessage GetSiteConfiguration()
        {
            var siteSessionConfig = _siteRepository.GetSiteSessionConfiguration(Request.RequestUri,SessionVars.SUID);
            var dto = Mapper.Map<SiteSessionConfigDTO>(siteSessionConfig);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }



    }
}
