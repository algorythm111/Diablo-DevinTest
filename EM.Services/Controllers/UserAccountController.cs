using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Users;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using EM.BusinessLogic.Users.Validation;
using NewRelic.Api.Agent;
using Microsoft.Extensions.Hosting;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Implementation for user accounts service layer
    /// </summary>
    [RoutePrefix("useraccounts")]
    public class UserAccountController : BaseController
    {
        private readonly IUserRepository _userRepository;
        
        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public UserAccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Get user accounts for the compnay id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<List<UserAccountDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUserAccountDetails(int pageSize, int page, [FromUri]string filters = "", [FromUri]string sort = null)
        {

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;


            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var userAccounts = _userRepository.GetUserAccounts(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? false);
            var count = _userRepository.CountAllUserAccounts(SessionVars.CompanyID, deserializedFilters);

            var dtos = Mapper.Map<List<UserAccountDTO>>(userAccounts);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }


        /// <summary>
        /// Get user accounts for the compnay id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateUserAccounts(List<UserAccountDTO> dtos)
        {
            //map dto object to bo object
            var bo = Mapper.Map<List<SimpleUserAccount>>(dtos);
            //update unlock, lock and sso revert
            var result = _userRepository.UpdateUserAccounts(bo, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);

            ////return bad result if the update is not successful
            //if (!result.Successful)
            //{
            //    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            //}

            ////set the user account dto's list to update the selected users
            //result.UserAccountDtos = Mapper.Map<List<UserAccountDTO>>(result.UserAccountResults);

            ////create response
            //var response = Request.CreateResponseMessage(result);
            ////return response
            //return response;
        }

        /// <summary>
        /// Get user accounts for the compnay id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("reset")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage ResetUserAccountPassword(List<UserAccountDTO> dtos)
        {
            //map dto object to bo object
            var bo = Mapper.Map<List<SimpleUserAccount>>(dtos);

            //reset user account password
            var result = _userRepository.ResetUserAccountPassword(bo, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);

            ////return bad result if the update is not successful
            //if (!result.Successful)
            //{
            //    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            //}

            ////set the user account dto's list to update the selected users
            //result.UserAccountDtos = Mapper.Map<List<UserAccountDTO>>(result.UserAccountResults);

            ////create response
            //var response = Request.CreateResponseMessage(result);
            ////return response
            //return response;
        }

        /// <summary>
        /// Gets the possible options for equityholder details
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options")]
        [ResponseType(typeof(UserAccountOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUserAccountOptions()
        {
            var options = _userRepository.GetUserAccountOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<UserAccountOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// send notification about the user account changes
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("notification")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SendNotification(UserAccountNotificationDTO dtos)
        {
            //map dto object to bo object
            var bo = Mapper.Map<UserAccountNotification>(dtos);

            // validate
            var userAccountNotificatinoValidator = new UserAccountNotificationValidator();
            var validateResult = userAccountNotificatinoValidator.Validate(bo);
            if (validateResult.IsValid)
            {
                var host = Request.RequestUri.DnsSafeHost;
                string url = Request.RequestUri.Scheme + @"://" + host;

                //send notifiation
                var result = _userRepository.SendNotification(
                    bo.UserIds, 
                    SessionVars.CompanyID, 
                    bo.FromEmailAddress,
                    bo.Subject, 
                    bo.EmailBody, 
                    bo.TargetGroup,
                    url);
                return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
            }

            var errResult = new ResultErrorFactory();
            return Request.CreateResponse(HttpStatusCode.OK, errResult.GetErrorResult(validateResult));


            ////return bad result if the update is not successful
            //if (!result.Successful)
            //{
            //    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            //}

            ////set the user account dto's list to update the selected users
            //result.UserAccountDtos = Mapper.Map<List<UserAccountDTO>>(result.UserAccountResults);

            ////create response
            //var response = Request.CreateResponseMessage(result);
            ////return response
            //return response;
        }
    }
}
