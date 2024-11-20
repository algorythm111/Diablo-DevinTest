using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using EM.DTO.Logi.Datasource;

namespace EM.Services.Controllers.LogiApiControllers
{
    [RoutePrefix("Logi/Group")]
    public class LogiGroupController : BaseController
    {
        private readonly ILogiGroupService _logiGroupService;


        public LogiGroupController(ILogiGroupService logiGroupService)
        {
            _logiGroupService = logiGroupService;
        }


        [HttpPost]
        [Route("")]
        [ResponseType(typeof(string))]
        [Trace]
        // POST: api/LogiGroup
        public async Task<HttpResponseMessage> Post([FromBody] LogiGroupDataPostDTO value)
        {
            var result = await _logiGroupService.CreatGroup(value);
            return Request.CreateResponse(result.StatusCode, result);
        }

        [HttpPost]
        [Route("AddGroupMember")]
        [ResponseType(typeof(string))]
        [Trace]
        // POST: api/LogiGroup
        public async Task<HttpResponseMessage> AddGroupMember(Guid GroupId, [FromBody] LogiAddGroupMemberDTO groupData)
        {
            var result = await _logiGroupService.AddGroupMember(GroupId, groupData);
            return Request.CreateResponse(result.StatusCode, result);
        }

        [HttpDelete]
        [Route("")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteGroup(string groupId)
        {
            var result = await _logiGroupService.DeleteGroup(groupId);
            return Request.CreateResponse(result.StatusCode, result);
        }


        [HttpPost]
        [Route("RemoveGroupMember")]
        [ResponseType(typeof(string))]
        [Trace]
        // POST: api/LogiGroup
        public async Task<HttpResponseMessage> RemoveGroupMember(string groupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            var result = await _logiGroupService.RemoveGroupMember(groupId, deleteOptions);
            return Request.CreateResponse(result.StatusCode, result);
        }

        [HttpGet]
        [Route("GetGroupMembers")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> GetGroupMembers(string groupId)
        {
            var result = await _logiGroupService.GetGroupMembersAsync(groupId);
            return Request.CreateResponse(result.StatusCode, result);
        }

        [HttpPut]
        [Route("")]
        [Trace]
        // POST: api/LogiGroup
        public async Task<HttpResponseMessage> Put([FromBody] LogiGroupDataPutDto value)
        {
            var result = await _logiGroupService.UpdateGroup(value);
            return Request.CreateResponse(result);
        }

        [HttpPost]
        [Route("RemoveMemberFromGroups")]
        [Trace]
        public async Task<HttpResponseMessage> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails)
        {
            var result = await _logiGroupService.RemoveMemberFromGroups(id, groupDetails);
            return Request.CreateResponse(result.StatusCode, result);
        }

        /// <summary>
        /// Sync EM Role(s) with Logi Group(s).
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while syncing EM role(s) with Logi group(s). See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("SyncRoleToGroup")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> SyncRoleToGroupAsync()
        {
            var result = await _logiGroupService.SyncRoleToGroupAsync(SessionVars.UserID);
            return CreateResponseFromResult(result);
        }
        /// <summary>
        /// Assign Role Privileges to MVP Reports
        /// </summary>
        /// <returns>bool</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while assign Role Privilege(s) to MVP Report(s). See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("reports/privileges")]
        [Trace]
        // POST: api/Logi/Report
        public async Task<HttpResponseMessage> AssignReportRolePrivileges()
        {
            var result = await _logiGroupService.AssignReportRolePrivileges(SessionVars.UserID);
            return Request.CreateResponse(result.StatusCode, result);
        }


        ///// <summary>
        ///// Add/Update Logi Datasource mapping
        ///// </summary>
        ///// <param name="sourceId"></param>
        ///// <param name="datasourceDto"></param>
        ///// <returns></returns>
        ///// <response code="200">OK</response>
        ///// <response code="400">Request is invalid.</response>
        ///// <response code="403">The user doesn't have privilege to do the operation.</response>
        ///// <response code="500">Unhandled exception occurred.</response>
        //[HttpPut]
        //[Route("UpdateGroupDatasourcePermission")]
        //[Trace]
        //public async Task<HttpResponseMessage> SetGroupDatasourcePermissionAsync(string sourceId, [FromBody] List<LogiDatasourceDto> datasourceDto)
        //{
        //    var res = await _logiGroupService.SetGroupDatasourcePermissionAsync(sourceId, datasourceDto, SessionVars.UserID, SessionVars.RoleID);
        //    return Request.CreateResponse(res);
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateGroupDatasourcePermission")]
        [Trace]
        public async Task<HttpResponseMessage> UpdateComposerGroup([FromBody] LogiComposerGroupDTO logiComposerGroupDTO)
        {
            var res = await _logiGroupService.UpdateComposerGroupAsync(logiComposerGroupDTO);
            return Request.CreateResponse(res);
        }
    }
}
