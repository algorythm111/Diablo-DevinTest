using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using EM.DTO;
using EM.DTO.Users;
using EM.Entities.Results;
using EM.Services.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using Certent.EM.Logging;
using EM.BusinessLogic.Users.Enums;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Implementation for user management service layer
    /// </summary>
    [RoutePrefix("usermanagement")]
    public class UserManagementController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<UserManagementController>();
        private readonly IUserManagementRepository _userManagementRepository;
        private readonly IUserRepository _userRepository;
        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public UserManagementController(IUserManagementRepository userManagementRepository, IUserRepository userRepository)
        {
            _userManagementRepository = userManagementRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Gets a user.
        /// </summary>
        [HttpGet]
        [Route("user/{userId:int}")]
        [ResponseType(typeof(UserDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUser(int userId)
        {
            var bo = _userManagementRepository.GetUser(userId);
            var dto = Mapper.Map<UserDTO>(bo);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Gets the roles associated with a user.
        /// </summary>
        [HttpGet]
        [Route("user/{userId:int}/roles")]
        [ResponseType(typeof(MetaData<List<RoleDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUserRoles(int userId)
        {
            var roles = _userRepository.GetAvailableRoles(userId);
            var cleanRoles = roles.Where(role => role.Validate().IsValid).ToList();

            var dtos = Mapper.Map<List<RoleDTO>>(cleanRoles);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// create a new user
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("user")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateUser(UserDTO dto)
        {
            Log.WithPii().Debug("Creating user {LoginId}", dto.LoginId);
            var bo = Mapper.Map<User>(dto);
            var result = bo.Save(_userManagementRepository, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// update a user
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("user/{userId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateUser(UserDTO dto)
        {
            Log.Debug("Updating user {UserId}", dto.Id);
            var bo = Mapper.Map<User>(dto);
            var result = bo.Save(_userManagementRepository, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// update a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("user/{userId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteUser(int userId)
        {
            Log.Debug("Deleting the user with userId - {UserId}", userId);
            var bo = _userManagementRepository.GetUser(userId);
            var result = bo.Delete(_userManagementRepository, userId);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// assign role to a company
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("company/role/{roleId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage AssignRoleToCompany(int companyId, int roleId)
        {
            Log.Debug("Assigning a role with roleId - {RoleId} to a company with companyId - {CompanyId}", roleId, companyId);
            var result = _userManagementRepository.AssignRoleToCompany(roleId, companyId, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// remove role and company association
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("company/role/{roleId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage RemoveRoleAndCompanyAssociation(int companyId, int roleId)
        {
            Log.Debug("Remove a role association with roleId - {RoleId} and a company with companyId - {CompanyId}", roleId, companyId);
            var result = _userManagementRepository.RemoveRoleAndCompanyAssociation(roleId, companyId);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// assign user to a role
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("role/user/{userId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage AssignUserToRole(int userId, int roleId)
        {
            Log.Debug("Assigning a user with userId - {UserId} to a role with roleId - {RoleId}", userId, roleId);
            var result = _userManagementRepository.AssignUserToRole(userId, roleId, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// remove user association
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("role/user/{userId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage RemoveUserAssociation(int userId, int? roleId = null)
        {
            Log.Debug("Remove user association with userId - {UserId} and roleId - {RoleId}", userId, roleId);
            var result = _userManagementRepository.RemoveUserAssociation(userId, roleId);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// assign user and role to a company
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="isReadOnly"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("company/role/user/{userId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage AssignUserAndRoleToCompany(int userId, int roleId, int companyId, bool isReadOnly=true)
        {
            Log.Debug("Assigning a user with userId - {UserId} and role with roleId - {RoleId} to a company with companyId - {CompanyId}. The role read-only attribute will be - {IsRoleReadOnly}", userId, roleId, companyId, isReadOnly);
            var result = _userManagementRepository.AssignUserAndRoleToCompany(userId, roleId, companyId, isReadOnly, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// remove company association
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("company/role/user/{userId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage RemoveCompanyAssociation(int userId, int? roleId, int? companyId)
        {
            Log.Debug("Remove company association for userId - {UserId}, roleId - {RoleId}, companyId - {CompanyId}", userId, roleId, companyId);
            var result = _userManagementRepository.RemoveCompanyAssociation(userId, roleId, companyId);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Get User from Federation Id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("federateduser/{providerId:int}")]
        [ResponseType(typeof(UserDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetUserByFederationId(int providerId, [FromUri]string federationid)
        {
            var userId = _userManagementRepository.GetUserIdByFederationId(providerId, federationid);
            if (!userId.HasValue)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
            var bo = _userManagementRepository.GetUser(userId.Value);
            var dto = Mapper.Map<UserDTO>(bo);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Gets a federation map
        /// </summary>
        /// <param name="providerId"></param>
        /// <param name="equityHolderId"></param>
        /// <returns>FederationMapDTO</returns>
        [HttpGet]
        [Route("federationmap/provider/{providerId:int}/equityholder/{equityHolderId:int}")]
        [ResponseType(typeof(FederationMapDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFederationMap(int providerId, int equityHolderId)
        {
            var ssoMapId = _userManagementRepository.FindSsoMapIdByEquityHolder(equityHolderId, SessionVars.CompanyID, providerId);
            if (ssoMapId.HasValue)
            {
                var federationMap = _userManagementRepository.GetFederationMap(ssoMapId.Value);
                if (federationMap != null)
                {
                    return Request.CreateResponse(Mapper.Map<FederationMapDTO>(federationMap));
                }
            }
            return Request.CreateResponse(HttpStatusCode.NotFound);
        }

        /// <summary>
        /// Create federation map
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("federationmap")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateFederationMap(FederationMapDTO dto)
        {
            Log.Debug("Create federation Map - {@FederationMapDto}", dto);
            var bo = Mapper.Map<FederationMap>(dto);
            var result = _userManagementRepository.CreateFederationMap(bo, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// update a federation map
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("federationmap")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateFederationMap(FederationMapDTO dto)
        {
            Log.Debug("Update federation Map - {@FederationMapDto}", dto);
            var bo = Mapper.Map<FederationMap>(dto);
            var result = _userManagementRepository.UpdateFederationMap(bo, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }
    }
}