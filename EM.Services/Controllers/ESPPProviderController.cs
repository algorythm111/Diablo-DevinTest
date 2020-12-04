using System;
using System.Collections.Generic;
using System.Net;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.Services.Helpers;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.ESPPProvider;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Connectors;
using EM.DTO.ESPPProvider;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("esppprovider")]
    public class ESPPProviderController : BaseController
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IESPPProviderRepository _esppProviderRepository;
        private readonly IConnectorRepository _connectorRepository;

        /// <summary>
        /// Default ctor
        /// </summary>
        /// <param name="iesppProviderRepository"></param>
        public ESPPProviderController(IESPPProviderRepository esppProviderRepository, IConnectorRepository connectorRepository)
        {
            _esppProviderRepository = esppProviderRepository;
            _connectorRepository = connectorRepository;
        }

        /// <summary>
        /// Pull ESPP providers from the ems connector table for broker types with a boomi interface
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("providerlist")]
        [HttpGet]
        [ResponseType(typeof(MetaData<List<ESPPProviderDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage ESPPProviderList()
        {
            var providers = _esppProviderRepository.GetProviderList();
            var dtos = Mapper.Map<List<ESPPProviderDTO>>(providers);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get connector relationships from database
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("relationships")]
        [HttpGet]
        [ResponseType(typeof(MetaData<List<ConnectorRelationshipDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage ConnectorRelationships()
        {
            var relationships = _connectorRepository.GetConnectorRelationships();
            relationships.RemoveAll(x => 
                x.Code.Equals("undefined", StringComparison.OrdinalIgnoreCase) ||
                x.Code.Equals("not applicable", StringComparison.OrdinalIgnoreCase));
            var dtos = Mapper.Map<List<ConnectorRelationshipDTO>>(relationships);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Save provider configuration to database
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("configuration")]
        [HttpPost]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage ProviderConfiguration(ESPPProviderDTO configuration)
        {
            var provider = Mapper.Map<ESPPProvider>(configuration);
            var result = _esppProviderRepository.SaveConfiguration(provider);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets JSON of connector companyId and companyName for connectorType Broker and connectorInterfaceType Boomi
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("transfer/files")]
        [ResponseType(typeof(MetaData<List<ESPPTransferFileDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEsppTransferFiles(int? companyId, DateTime? fromDate, DateTime? toDate)
        {
            var files = _connectorRepository.GetConnectorCompanyTransferFiles(ConnectorType.Broker, ConnectorInterfaceType.Boomi, companyId, fromDate, toDate);
            var dtos = Mapper.Map<List<ESPPTransferFileDTO>>(files);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets JSON of connector companyId and companyName for connectorType Broker and connectorInterfaceType Boomi
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        [HttpGet]
        [Route("transfer/status")]
        [ResponseType(typeof(MetaData<List<ESPPTransferStatusEventDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetEsppTransferStatus(int? companyId, int? fileId, DateTime? fromDate, DateTime? toDate)
        {
            var statuses = _connectorRepository.GetConnectorCompanyTransferStatus(ConnectorType.Broker, ConnectorInterfaceType.Boomi, companyId, fileId, fromDate, toDate);
            var dtos = Mapper.Map<List<ESPPTransferStatusEventDTO>>(statuses);
            return Request.CreateResponseMessage(dtos);
        }
    }
}

