using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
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

        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="notificationRepository"></param>
        /// <param name="documentManagementRepository"></param>
        public DevOpsController(
            INotificationRepository notificationRepository,
            IDocumentManagementRepository documentManagementRepository)
        {
            _notificationRepository = notificationRepository;
            _documentManagementRepository = documentManagementRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationEmailSandbox")]
        [ResponseType(typeof(MetaData<List<NotificationEmailSandbox>>))]
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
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
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetEnvelopeReleaseQueue(CancellationToken cancellationToken)
        {
            var data = await _documentManagementRepository.GetEnvelopeReleaseQueue(null, cancellationToken);
            var dto = Mapper.Map<List<ReleaseQueueItemDTO>>(data);
            return Request.CreateResponseMessage(dto);
        }
    }
}