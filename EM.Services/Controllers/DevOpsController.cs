using System;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// to do
    /// </summary>
    [RoutePrefix("devops")]
    public class DevOpsController : BaseController
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IDocumentManagementRepository _documentManagementRepository;
        private readonly IDeveloperOperationsRepository _developerOperationsRepository;

        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="notificationRepository"></param>
        /// <param name="developerOperationsRepository"></param>
        /// <param name="documentManagementRepository"></param>
        public DevOpsController(
            INotificationRepository notificationRepository,
            IDeveloperOperationsRepository developerOperationsRepository,
            IDocumentManagementRepository documentManagementRepository)
        {
            _notificationRepository = notificationRepository;
            _documentManagementRepository = documentManagementRepository;
            _developerOperationsRepository = developerOperationsRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationEmailSandbox")]
        [ResponseType(typeof(MetaData<List<NotificationEmailSandbox>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetNotificationEmailSandboxList(
            int pageSize,
            int page,
            [FromUri] string filters = "",
            [FromUri] string sort = "",
            CancellationToken cancellationToken = default)
        {
            var filterDict = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters);
            var sortDto = JsonConvert.DeserializeObject<SortDTO>(sort);
            if (sortDto == null || sortDto.SortColumn == null)
            {
                sortDto = new SortDTO()
                {
                    SortColumn = nameof(NotificationEmailSandbox.SentAt).FormatCamelCase(),
                    SortDescending = true
                };
            }
            (int count, List<NotificationEmailSandbox> list) = await _notificationRepository
                .GetNotficationEmailSandboxList(pageSize, page, filterDict, sortDto, cancellationToken);
            return Request.CreateResponseMessage(list, totalRecords: count);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationEmailSandbox/{id:int}")]
        [Trace]
        public async Task<HttpResponseMessage> GetNotificationEmailSandbox(int id, CancellationToken cancellationToken = default)
        {
            var result = await _notificationRepository.GetNotficationEmailSandbox(id, cancellationToken);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("envelopereleases")]
        [ResponseType(typeof(MetaData<List<ReleaseQueueItemDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetEnvelopeReleaseQueue(CancellationToken cancellationToken)
        {
            var data = await _documentManagementRepository.GetEnvelopeReleaseQueue(null, cancellationToken);
            var dto = Mapper.Map<List<ReleaseQueueItemDTO>>(data);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("applicationlogs")]
        [ResponseType(typeof(MetaData<List<dynamic>>))]
        [Trace]
        public HttpResponseMessage GetApplicationLogRecords(int pageSize, int page, DateTime asOfDate, [FromUri]string filters = "", [FromUri]string sort = null)
        {
            var companyId = SessionVars.CompanyID;
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ?? new Dictionary<string, List<string>>();

            var developerOperationss = _developerOperationsRepository.GetApplicationLogs(companyId, pageSize, page, asOfDate, sortDto.SortColumn, sortDto.SortDescending);
            var count = _developerOperationsRepository.GetApplicationLogsCount(companyId, asOfDate);

            var dtos = Mapper.Map<List<dynamic>>(developerOperationss);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }
    }
}