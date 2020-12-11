using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.Companies;
using EM.DTO.Home;
using EM.DTO.Users;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Serilog;
using NewRelic.Api.Agent;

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
            :base(Log.Logger.ForContext<HomeController>())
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetVersionInfo()
        {
            _logger.Debug("Starting GetVersionInfo. Executing _siteRepository.GetVersionInfo()");
            string versionInfo = _siteRepository.GetVersionInfo();
            
            _logger.Debug("Creating response : versionInfo is {versionInfo}", versionInfo);
            var response = Request.CreateResponseMessage(versionInfo);

            _logger.Debug("GetVersionInfo. Response : {response}", response);
            return response;
        }

        /// <summary>
        /// Gets all the dashboards messages. 
        /// </summary>
        /// <returns></returns>
        [Route("messageslist")]
        [ResponseType(typeof(MetaData<List<DashboardMessageDTO>>))]
        [HttpGet]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDashboardMessagesList()
        {
            var bo = _siteRepository.GetAllDashboardMessages();
            var dto = Mapper.Map<List<DashboardMessageDTO>>(bo);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Gets the dashboard message based on RoleId.
        /// </summary>
        /// <returns></returns>
        [Route("messages")]
        [ResponseType(typeof(MetaData<List<DashboardMessageDTO>>))]
        [HttpGet]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDashboardMessages()
        {
            var bo = _siteRepository.GetDashboardMessages(SessionVars.RoleID);
            var dto = Mapper.Map<List<DashboardMessageDTO>>(bo);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Creates new dashboard message.
        /// </summary>
        /// <returns></returns>
        [Route("messages")]
        [ResponseType(typeof(SaveResult))]
        [HttpPut]
        [Transaction(Web = true)]
        public HttpResponseMessage PutDashboardMessages(DashboardMessageDTO dashboardMessageDto)
        {
            DashboardMessage item;
            try
            {
                item = Mapper.Map<DashboardMessage>(dashboardMessageDto);
            }
            catch (Exception ex)
            {
                log.Error("Unable to map dashboard message dto", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Problem saving dashboard message");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = _siteRepository.SaveDashboardMessage(item); ;
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Deleted the dashboard message based on given id. 
        /// </summary>
        /// <returns></returns>
        [Route("messages/{messageId:int}")]
        [ResponseType(typeof(SaveResult))]
        [HttpDelete]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteDashboardMessages(int messageId)
        {
            var result = _siteRepository.DeleteDashboardMessage(messageId);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("EsppMilestone")]
        [ResponseType(typeof(MetaData<List<ESPPMilestoneDTO>>))]
        [HttpGet]
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public HttpResponseMessage GetSiteConfiguration()
        {
            var siteSessionConfig = _siteRepository.GetSiteSessionConfiguration(Request.RequestUri,SessionVars.SUID);
            var dto = Mapper.Map<SiteSessionConfigDTO>(siteSessionConfig);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Gets the dashboard image based on the type provided. 
        /// </summary>
        /// <para name="imageType"></para>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [Route("image/{imageType}")]
        [ResponseType(typeof(byte[]))]
        [SkipURLCheck]
        [HttpGet]
        [Transaction(Web = true)]
        public HttpResponseMessage DownloadImage(int imageType)
        {
            var image = _siteRepository.DownloadImage(imageType);
            var response = Request.CreateResponseMessage(image);
            return response;
        }

        /// <summary>
        /// Uploads the dashboard image based on the type provided. 
        /// </summary>
        /// <param name="imageType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("image/{imageType}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UploadImage(int imageType)
        {
            var result = new SaveResult();
            var imageAsByteArray = await Request.Content.ReadAsByteArrayAsync();

            var response = _siteRepository.UploadImage(SessionVars.UserID, "", imageAsByteArray, imageType);
            return Request.CreateResponse(response);
        }
       
        /// <summary>
        /// Deletes the dashboard image based on the type provided. 
        /// </summary>
        /// <param name="imageType"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("image/{imageType}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteImage(int imageType)
        {
            var result = _siteRepository.DeleteImage(SessionVars.UserID, imageType);
            return Request.CreateResponse(result);
        }
                
    }
}
