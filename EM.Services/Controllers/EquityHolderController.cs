using AutoMapper;
using Certent.EM.Logging;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Users.Enums;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.Equityholders;
using EM.DTO.Taxes;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Datadog.Trace.Annotations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.Services.Security;
using System.Linq.Expressions;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Equityholders.Enums;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on all equity holder type objects
    /// </summary>
    [RoutePrefix("equityholder")]
    public class EquityHolderController : BaseController
    {
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IAwardRepository _awardRepository;
        private readonly ITaxRepository _taxRepository;
        private readonly IEquityHolderValidationRepository _eqhValidationRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEquityHolderGroupRepository _equityHolderGroupRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly ILogger<EquityHolderController> _logger;
        private readonly ILongSharesRepository _lsRepo;
        private readonly IEquityHolderAttributeMappingRepository _equityHolderAttributeMappingRepo;
        private readonly MaskingHelper _maskingHelper;
        private readonly IAccountingRepository _accountingRepository;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="equityHolderRepository"></param>
        /// <param name="awardRepository"></param>
        /// <param name="taxRespository"></param>
        /// <param name="eqhValidationRepository"></param>
        /// <param name="partnerIntegrationRepository"></param>
        /// <param name="userRepository">Workflow repository</param>
        /// <param name="equityHolderGroupRepository"></param>
        /// <param name="featureRepository"></param>
        /// <param name="logger"></param>
        /// <param name="lsRepo"></param>
        /// <param name="equityHolderAttributeMappingRepo"></param>
        public EquityHolderController(IEquityHolderRepository equityHolderRepository, IAwardRepository awardRepository, ITaxRepository taxRespository,
            IEquityHolderValidationRepository eqhValidationRepository, IPartnerIntegrationRepository partnerIntegrationRepository, IUserRepository userRepository,
            IEquityHolderGroupRepository equityHolderGroupRepository, IFeatureRepository featureRepository, ILogger<EquityHolderController> logger,
            ILongSharesRepository lsRepo, IEquityHolderAttributeMappingRepository equityHolderAttributeMappingRepo, MaskingHelper maskingHelper, IAccountingRepository accountingRepository)
        {
            _equityHolderRepository = equityHolderRepository;
            _awardRepository = awardRepository;
            _taxRepository = taxRespository;
            _eqhValidationRepository = eqhValidationRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _userRepository = userRepository;
            _equityHolderGroupRepository = equityHolderGroupRepository;
            _featureRepository = featureRepository;
            _logger = logger;
            _lsRepo = lsRepo;
            _equityHolderAttributeMappingRepo = equityHolderAttributeMappingRepo;
            _maskingHelper = maskingHelper;
            _accountingRepository = accountingRepository;
        }


        /// <summary>
        /// Gets just enough data about equityholders to generate a listview.
        /// </summary>
        /// <param name="pageSize">Equityholders per page</param>
        /// <param name="page">Page number</param>
        /// <param name="asOfDate">AsOfDate</param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns>array of equityholders</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        [Route("~/equityholders")]
        [Trace]
        public HttpResponseMessage GetEquityholders(int pageSize, int page, DateTime asOfDate, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ??
                                   new SortDTO { SortColumn = null, SortDescending = false };
            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;

            var tuple = _equityHolderRepository.GetEquityholdersWithSprocNew(SessionVars.UserID, SessionVars.CompanyID, pageSize, page,
                asOfDate, deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);

            var count = tuple.Item1;
            var equityholders = tuple.Item2;

            var dtos = Mapper.Map<List<EquityHolderDTO>>(equityholders);
            // Performing Masking
            _maskingHelper.Mask(dtos);
            _maskingHelper.Mask(dtos.Select(x => x.EquityHolderInfo));
            _maskingHelper.Mask(dtos.Select(x => x.EquityHolderCompanyInfo));

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }


        /// <summary>
        /// Gets just enough data about equityholders to generate a listview.
        /// </summary>
        /// <param name="asOfDate">AsOfDate</param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns>array of equityholders</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        [Route("~/esppParticipantsForDisp")]
        [Trace]
        public HttpResponseMessage GetEsppParticipantsForDisposition(DateTime asOfDate, [FromUri] string filters = "", [FromUri] string sort = "")
        {

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ??
                                   new SortDTO { SortColumn = null, SortDescending = false };
            // validate paging inputs
            //var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            //if (page < 1) page = 1;
            //if (pageSize > maxPageSize) pageSize = maxPageSize;

            var equityholders = _equityHolderRepository.GetEsppParticipantsForDisposition(SessionVars.CompanyID, SessionVars.UserID,asOfDate, deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);

            //var count = tuple.Item1;
            //var equityholders = tuple.Item2;

            var dtos = Mapper.Map<List<EquityHolderDTO>>(equityholders);
            // Perform Masking
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            foreach (var equityHolder in dtos.Select(x => x))
            {
                _maskingHelper.Mask<EquityHolderDTO>(equityHolder);
                _maskingHelper.Mask<EquityHolderInfoDTO>(equityHolder.EquityHolderInfo);
                _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(equityHolder.EquityHolderCompanyInfo);
            }

            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// equityholder option list for purcahse
        /// </summary>
        /// <param name="purchasePeriodId">Purcahse Period Id</param>
        /// <returns>array of equityholders</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        [Route("purchaseperiods/{purchasePeriodId:int}/esppparticipantsforpurchases")]
        [Trace]
        public HttpResponseMessage GetEsppParticipantsForPurchases(int purchasePeriodId)
        {
            var equityholders = _equityHolderRepository.GetEsppParticipantsForPurchases(SessionVars.CompanyID, purchasePeriodId);
            var dtos = Mapper.Map<List<EquityHolderDTO>>(equityholders);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Bulk update
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ResponseType(typeof(SaveResult))]
        [Route("~/equityholders")]
        [Trace]
        public HttpResponseMessage BulkUpdateEquityholders(EquityHolderBulkUpdateDTO dto)
        {
            var bo = Mapper.Map<EquityHolderBulkUpdate>(dto);
            var result = _equityHolderRepository.BulkUpdate(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, bo, _eqhValidationRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;

        }

        /// <summary>
        /// Gets full details regarding an equityholder except for tax info
        /// </summary>
        /// <param name="id">EquityholderID</param>
        /// <param name="asOfDate">AsOfDate</param>
        /// <returns>equityholder</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{id}")]
        [FieldLevelRestrictionFilter(typeof(IEquityHolderRepository))]
        [ResponseType(typeof(EquityHolderDTO))]
        [Trace]
        public HttpResponseMessage GetEquityholder(int id, DateTime asOfDate)
        {
            var equityholder = _equityHolderRepository.FindById(id, SessionVars.CompanyID.ToInt(), asOfDate);
            if (equityholder == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Equityholder not found.");

            var dto = Mapper.Map<EquityHolderDTO>(equityholder);

            var participantAttributes = _equityHolderAttributeMappingRepo.GetAllEquityHolderAttributesLabels(SessionVars.CompanyID, id);
            var participantAttributesDto = Mapper.Map<IList<EquityHolderAttributeMappingDto>>(participantAttributes);
            dto.EquityHolderAttributes = participantAttributesDto;

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            _maskingHelper.Mask<EquityHolderDTO>(dto);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolderCompanyInfo);
            _maskingHelper.Mask<AddressDTO>(dto.ResidentialAddress);
            _maskingHelper.Mask<AddressDTO>(dto.BusinessAddress);
            _maskingHelper.Mask<AddressDTO>(dto.MobilityAddress);
            _maskingHelper.Mask(dto.Beneficiaries);
            _maskingHelper.MaskUserDefinedFields(dto.EquityHolderBrokerData.UserCodes);
            _maskingHelper.MaskEquityHolderAttributes(dto.EquityHolderAttributes);

            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets the equity holder ID from the equity holder code
        /// </summary>
        /// <param name="equityholderCode">Equity holder code</param>
        /// <param name="caseInsensitive">Whether comparison of equity holder code should be case insensitive (default is false)</param>case Insensitive
        /// <returns>int</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Key not found.</response>
        [HttpGet]
        [Route("byCode")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage GetEquityholder([FromUri] string equityholderCode, [FromUri] bool caseInsensitive = false)
        {
            var equityholder = _equityHolderRepository.FindByEquityholderCode(SessionVars.CompanyID, equityholderCode, caseInsensitive);
            if (equityholder.Id > 0)
            {
                return Request.CreateResponse(HttpStatusCode.OK, equityholder.Id);
            }
            return Request.CreateResponse(HttpStatusCode.NotFound);
        }

        /// <summary>
        /// Gets full details regarding an equity holder (except for tax info) by equity holder code
        /// </summary>
        /// <param name="equityholderCode">Equity holder code</param>
        /// <param name="asOfDate">AsOfDate</param>
        /// <param name="caseInsensitive">Whether comparison of equity holder code should be case insensitive (default is false)</param>case Insensitive
        /// <returns>equityholder</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Key not found.</response>
        [HttpGet]
        [Route("byEquityHolderCode")]
        [ResponseType(typeof(EquityHolderDTO))]
        [Trace]
        public HttpResponseMessage GetEquityholder([FromUri] string equityholderCode, DateTime asOfDate, bool caseInsensitive = false)
        {
            var equityholder = _equityHolderRepository.FindByEquityholderCode(SessionVars.CompanyID, equityholderCode, caseInsensitive);
            if (equityholder != null && equityholder.Id > 0)
            {
                equityholder = _equityHolderRepository.FindById(equityholder.Id, SessionVars.CompanyID.ToInt(), asOfDate);
                var dto = Mapper.Map<EquityHolderDTO>(equityholder);
                var response = Request.CreateResponse(dto);
                return response;
            }
            return Request.CreateResponse(HttpStatusCode.NotFound);
        }

        /// <summary>
        /// Gets full details regarding an equity holder (except for tax info) by qualifying information
        /// </summary>
        /// <param name="taxIdLastFour">The last four characters of the equity holder's tax ID</param>
        /// <param name="residentialPostalCodeFirstFive">The first five characters of the equity holder's residential postal code</param>
        /// <param name="dateOfBirth">Equity holder's date of birth</param>
        /// <param name="asOfDate">As of date</param>
        /// <param name="caseInsensitive">Whether comparison of equity holder code should be case insensitive (default is false)</param>
        /// <returns>equityholder</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Key not found.</response>
        [HttpGet]
        [Route("byQualifiers")]
        [ResponseType(typeof(EquityHolderDTO))]
        [Trace]
        public HttpResponseMessage GetEquityholder([FromUri] string taxIdLastFour, [FromUri] string residentialPostalCodeFirstFive, DateTime dateOfBirth, DateTime asOfDate, bool caseInsensitive = false)
        {
            var bo = new EquityHolderQualifier()
            {
                AsOfDate = asOfDate,
                CaseInsensitive = caseInsensitive,
                DateOfBirth = dateOfBirth,
                ResidentialPostalCodeFirstFive = residentialPostalCodeFirstFive,
                TaxIdLastFour = taxIdLastFour
            };
            var id = _equityHolderRepository.FindIdByQualifier(SessionVars.CompanyID, bo);
            if (id.HasValue && id.Value > 0)
            {
                var equityholder = _equityHolderRepository.FindById(id.Value, SessionVars.CompanyID.ToInt(), bo.AsOfDate);
                var dto = Mapper.Map<EquityHolderDTO>(equityholder);
                var response = Request.CreateResponse(dto);
                return response;
            }
            return Request.CreateResponse(HttpStatusCode.NotFound);
        }

        /// <summary>
        /// Gets the compensation history for an equityholder
        /// </summary>
        /// <param name="id">EquityholderID</param>
        /// <returns>equityholder</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{id}/compensation")]
        [ResponseType(typeof(MetaData<List<CompensationEntryDTO>>))]
        [Trace]
        public HttpResponseMessage GetCompensationHistory(int id)
        {
            var objs = _equityHolderRepository.GetCompensationHistory(id, SessionVars.CompanyID.ToInt());
            var dto = Mapper.Map<List<CompensationEntryDTO>>(objs);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            _maskingHelper.Mask<IList<CompensationEntryDTO>>(dto);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Gets the tax distributions for an equity holder
        /// </summary>
        /// <param name="id">EquityholderID</param>
        /// <returns>A list of tax distributions</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{id}/taxDistributions")]
        [ResponseType(typeof(MetaData<List<TaxDistributionEntryDTO>>))]
        [Trace]
        public HttpResponseMessage GetTaxDistributions(int id)
        {
            List<TaxDistributionEntry> taxDistributions = _equityHolderRepository.GetTaxDistributions(id, SessionVars.CompanyID.ToInt());
            List<TaxDistributionEntryDTO> dtos = Mapper.Map<List<TaxDistributionEntryDTO>>(taxDistributions);
            HttpResponseMessage response = this.Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Adds a new tax distribution record for an equity holder
        /// </summary>
        /// <param name="id">equityHolderId</param>
        /// <param name="newDistDto"></param>
        /// <response code="201">Created</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("{id}/taxDistributions")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateTaxDistribution(int id, TaxDistributionEntryDTO newDistDto)
        {
            TaxDistributionEntry bo = Mapper.Map<TaxDistributionEntry>(newDistDto);
            ISaveResult result = _equityHolderRepository.CreateTaxDistribution(id, this.SessionVars.CompanyID, bo, this.SessionVars.UserID);

            if (result.Successful)
            {
                return this.Request.CreateResponse(HttpStatusCode.Created, result);
            }

            return this.Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Updates an existing tax distribution entry belonging to an equity holder
        /// </summary>
        /// <param name="id">equityHolderId</param>
        /// <param name="updatedDistDto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id}/taxDistributions")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTaxDistribution(int id, TaxDistributionEntry updatedDistDto)
        {
            TaxDistributionEntry bo = Mapper.Map<TaxDistributionEntry>(updatedDistDto);
            ISaveResult result = _equityHolderRepository.UpdateTaxDistribution(id, this.SessionVars.CompanyID, bo, this.SessionVars.UserID);

            if (result.Successful)
            {
                return this.Request.CreateResponse(HttpStatusCode.OK, result);
            }

            return this.Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Delete a collection of tax distributions belonging to an equity holder
        /// </summary>
        /// <param name="id">equityHolderId</param>
        /// <param name="distributionsIds"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("{id}/taxDistributions/delete")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTaxDistributions(int id, List<decimal> distributionsIds)
        {
            ISaveResult result = _equityHolderRepository.DeleteTaxDistributions(id, this.SessionVars.CompanyID, distributionsIds);

            if (result.Successful)
            {
                return this.Request.CreateResponse(HttpStatusCode.OK, result);
            }

            return this.Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Sets the compensation amounts for an equityholder
        /// </summary>
        /// <param name="id">EquityholderID</param>
        /// <param name="compEntry"></param>
        /// <returns>equityholder</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("{id}/compensation")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SetCompensationHistory(int id, CompensationEntryDTO compEntry)
        {
            var bo = Mapper.Map<CompensationEntry>(compEntry);
            var result = _equityHolderRepository.SetCompensationEntry(SessionVars.CompanyID, bo, id);
            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Gets the tax withholding history for an equityholder
        /// </summary>
        /// <param name="id">EquityholderID</param>
        /// <returns>equityholder</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{id}/taxwithholding")]
        [ResponseType(typeof(MetaData<List<TaxWithholdingDTO>>))]
        [Trace]
        public HttpResponseMessage GetTaxWithholdingHistory(int id)
        {
            var objs = _taxRepository.GetTaxWithholdings(id, SessionVars.CompanyID.ToInt());
            var dto = Mapper.Map<List<TaxWithholdingDTO>>(objs);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            _maskingHelper.Mask<IList<TaxWithholdingDTO>>(dto);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Sets the tax withholding for an equityholder
        /// </summary>
        /// <param name="id">EquityholderID</param>
        /// <param name="withholding"></param>
        /// <param name="columnField"></param>
        /// <param name="oldValue"></param>
        /// <returns>equityholder</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("{id}/taxwithholding")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SetTaxWithholdingHistory(int id, TaxWithholdingDTO withholding, string columnField = null, string oldValue = null)
        {
            var bo = Mapper.Map<TaxWithholding>(withholding);
            var result = _taxRepository.SetTaxWithholding(SessionVars.CompanyID, bo, id, SessionVars.UserID, columnField, oldValue);
            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }


        /// <summary>
        /// Deletes the taxwithholding record 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{withholdingId:int}/taxwithholding")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTaxWithholding(int withholdingId, int equityHolderId, int taxYear, decimal ytdAmount)
        {
            ISaveResult result = _taxRepository.DeleteTaxWithholding(withholdingId, SessionVars.CompanyID, equityHolderId, taxYear, ytdAmount);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }


        /// <summary>
        /// Creates a new equityholder based on model data.
        /// </summary>
        /// <param name="model">Equityholder detailed data</param>
        /// <returns>OK</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(SaveEquityHolderResult))]
        [Trace]
        public HttpResponseMessage CreateEquityholder(EquityHolderDTO model)
        {
            using (_logger.CreateContext(lb => lb.WithPii()))
            {
                _logger.LogDebug("Creating equityholder {@EquityHolderDto}", model);
            }

            var bo = Mapper.Map<EquityHolder>(model);

            bo.EquityHolderCompanyInfo.HireDateAsOf = bo.EquityHolderCompanyInfo.HireDate.GetValueOrDefault();

            if (bo.ResidentialAddress != null)
            {
                bo.ResidentialAddress.AddressType = AddressType.Residential;
                bo.ResidentialAddress.AsOfDate = bo.EquityHolderCompanyInfo.HireDateAsOf;
            }
            if (bo.BusinessAddress != null)
            {
                bo.BusinessAddress.AddressType = AddressType.Work;
                bo.BusinessAddress.AsOfDate = bo.EquityHolderCompanyInfo.HireDateAsOf;
            }
            var result = bo.Save(_equityHolderRepository, _awardRepository, _eqhValidationRepository, _accountingRepository, _featureRepository, SessionVars.UserID, SessionVars.CompanyID); // id of 0 will trigger a create
            var response = Request.CreateResponse(result);
            return response;

        }

        /// <summary>
        /// Updates an equityholder. You MUST include all existing data, whether unchanged or not, otherwise existing
        /// data may get overwritten with default/null values. Most fields will
        /// trigger a new AsOfDate entry. Ensure you persist the Id that matches up to an existing equityholder.
        /// </summary>
        /// <param name="model">Equityholder detailed data</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [ResponseType(typeof(SaveEquityHolderResult))]
        [Route("{equityholderId:int}")]
        [Trace]
        public HttpResponseMessage UpdateEquityholder(EquityHolderDTO model, [FromUri] bool applyRetirementDatetoAllGrants, [FromUri] bool applyTaxRetirementDatetoAllGrants)
        {
            var equityholderOld = _equityHolderRepository.FindById(model.Id, SessionVars.CompanyID.ToInt(), DateTime.UtcNow);
            var equityholderDtoOld = Mapper.Map<EquityHolderDTO>(equityholderOld);

            _maskingHelper.ReplaceEquityHolderFields(
                SessionVars.CompanyID.ToInt(),
                SessionVars.UserID.ToInt(),
                model,
                equityholderDtoOld
                );

            var bo = Mapper.Map<EquityHolder>(model);
            if (bo.ResidentialAddress != null) bo.ResidentialAddress.AddressType = AddressType.Residential;
            if (bo.BusinessAddress != null) bo.BusinessAddress.AddressType = AddressType.Work;
            if (bo.MobilityAddress != null) bo.MobilityAddress.AddressType = AddressType.Mobility;
            if (bo.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
            {
                var transferResult = _equityHolderRepository.IsChildEquityHolder(model.Id, SessionVars.CompanyID.ToInt());
                if (transferResult.Errors.Any())
                {
                    return Request.CreateResponse(transferResult);
                }
            }
            var childEquityHolders = _equityHolderRepository.GetTransferChildEquityHolders(model.Id, SessionVars.CompanyID.ToInt());

            var result = bo.Save(_equityHolderRepository, _awardRepository, _eqhValidationRepository, _accountingRepository, _featureRepository, SessionVars.UserID, SessionVars.CompanyID, applyRetirementDatetoAllGrants, applyTaxRetirementDatetoAllGrants);
            if (result.Successful && bo.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
            {
                foreach (var equityHolder in childEquityHolders)
                {
                    equityHolder.EquityHolderCompanyInfo.Status = bo.EquityHolderCompanyInfo.Status;
                    equityHolder.EquityHolderCompanyInfo.StatusAsOf = bo.EquityHolderCompanyInfo.StatusAsOf;
                    equityHolder.EquityHolderCompanyInfo.TerminationTypeId = bo.EquityHolderCompanyInfo.TerminationTypeId;
                
                    var childUpdateResult = equityHolder.Save(_equityHolderRepository, _awardRepository, _eqhValidationRepository, _accountingRepository, _featureRepository, SessionVars.UserID, SessionVars.CompanyID, applyRetirementDatetoAllGrants, applyTaxRetirementDatetoAllGrants);
                    if (!childUpdateResult.Successful)
                    {
                        result.Errors.Add(childUpdateResult.Errors.Any() ? childUpdateResult.Errors[0] : "");
                        result.Warnings.Add(childUpdateResult.Warnings.Any() ? childUpdateResult.Warnings[0] : "");
                    }
                }
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the count of activ e ISO's for a equityholder
        /// </summary>
        /// <param name="equityholderId">EquityholderID</param>
        /// <returns>count</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/activeiso")]
        [ResponseType(typeof(MetaData<string>))]
        [Trace]
        public HttpResponseMessage GetActiveISOs(int equityholderId)
        {
            var count = _awardRepository.GetActiveISOs(equityholderId);
            var response = Request.CreateResponseMessage(count.ToString());
            return response;
        }

        /// <summary>
        /// Deletes an equityholder. NOT IMPLEMENTED YET.
        /// </summary>
        /// <param name="equityHolderId">EquityholderID</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [ResponseType(typeof(SaveEquityHolderResult))]
        [Route("{equityHolderId:int}")]
        [Trace]
        public HttpResponseMessage DeleteEquityholder(int equityHolderId)
        {
            var result = _equityHolderRepository.DeleteEquityHolder(equityHolderId, SessionVars.CompanyID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Delete EquityHolders.
        /// </summary>
        /// <param name="equityHolderIds">EquityHolder ids to delete.</param>
        /// <returns></returns>
        [HttpDelete]
        [ResponseType(typeof(SaveEquityHolderResult[]))]
        [Route("")]
        [Trace]
        public HttpResponseMessage DeleteEquityholders([FromBody] int[] equityHolderIds)
        {
            if (equityHolderIds == null || !equityHolderIds.All(id => int.TryParse(id.ToString(), out _)))
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid equity holder ids.");
            }
            var results = _equityHolderRepository.DeleteEquityHolders(SessionVars.CompanyID, equityHolderIds);
            if (results.All(x => x.Successful)) return Request.CreateResponse(HttpStatusCode.OK, results);
            return Request.CreateResponse(HttpStatusCode.BadRequest, results);
        }

        /// <summary>
        /// Gets a list of exercisable options for a given equityholder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(List<BaseAwardDTO>))]
        [Route("{equityholderId:int}/exercisableoptions")]
        [Trace]
        public HttpResponseMessage GetExerciseableOptions(int equityHolderId)
        {
            var options = _awardRepository.GetStockOptionsForEquityHolder(SessionVars.CompanyID, equityHolderId);
            bool is10b51Eligible = _equityHolderRepository.GetLatestAsOf10b51(equityHolderId, SessionVars.CompanyID, DateTime.Now).Value;
            bool isLsCreateLotEligible = SessionVars.RoleID == (int)RoleEnum.NewAdvisor &&
                _lsRepo.EquityHolderCreateLotEligible(SessionVars.CompanyID, equityHolderId, BusinessLogic.LongShares.Enums.LotSource.OptionExercise);

            var awardDtos = new List<BaseAwardDTO>();
            foreach (var item in options)
            {
                if (item.AwardType == AwardType.ISO)
                {
                    var optionDto = Mapper.Map<ISODTO>(item);
                    optionDto.Is10b51Eligible = is10b51Eligible;
                    optionDto.CanCreateLot = isLsCreateLotEligible;
                    awardDtos.Add(optionDto);
                }
                else if (item.AwardType == AwardType.NQSO ||
                    item.AwardType == AwardType.SSAR || item.AwardType == AwardType.CSAR)
                {
                    var optionDto = Mapper.Map<StockOptionDTO>(item);
                    optionDto.Is10b51Eligible = is10b51Eligible;
                    optionDto.CanCreateLot = isLsCreateLotEligible;
                    awardDtos.Add(optionDto);
                }
                else if (item.AwardType == AwardType.PSSB || item.AwardType == AwardType.PSSM ||
                    item.AwardType == AwardType.CPSUM || item.AwardType == AwardType.CPSUB ||
                    item.AwardType == AwardType.PSUM || item.AwardType == AwardType.PSUB)
                {
                    var perfAwardDto = Mapper.Map<PerformanceRestrictedAwardDTO>(item);
                    awardDtos.Add(perfAwardDto);
                }
                else if (item.AwardType == AwardType.PNQ)
                {
                    var perfOption = Mapper.Map<PerformanceStockOptionDTO>(item);
                    perfOption.Is10b51Eligible = is10b51Eligible;
                    perfOption.CanCreateLot = isLsCreateLotEligible;
                    awardDtos.Add(perfOption);
                }
                else
                {
                    var award = Mapper.Map<RestrictedAwardDTO>(item);
                    awardDtos.Add(award);
                }
            }

            var response = Request.CreateResponseMessage(awardDtos);
            return response;
        }

        /// <summary>
        /// Gets the possible options for equityholder details
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options")]
        [ResponseType(typeof(EquityHolderOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetEquityHolderOptions()
        {
            var options = _equityHolderRepository.GetEquityHolderOptionsWithFuture(SessionVars.CompanyID.ToInt());
            var dto = Mapper.Map<EquityHolderOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets the history of compensation sources for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/compensationsources")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetCompensationSourceHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetCompensationSourcesHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of compensation sources for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/compensationsources")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateCompensationSourceHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateCompensationSourceHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the compensation source at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/compensationsources")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteCompensationSourceHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteCompensationSourceHistory(equityHolderId, SessionVars.CompanyID, asOfDate, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of compensation sources for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/citizenship")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetCitizenshipHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetCitizenshipHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of citizenship for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/citizenship")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateCitizenshipHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateCitizenshipHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the citizenship at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/citizenship")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteCitizenshipHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteCitizenshipHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of compensation sources for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/exercisetaxtreatment")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetExerciseTaxTreatmentHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetExerciseTaxTreatmentHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of exercise tax treatments for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/exercisetaxtreatment")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateExerciseTaxTreatmentHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateExerciseTaxTreatmentHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the exercise tax treatment at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/exercisetaxtreatment")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteExerciseTaxTreatmentHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteExerciseTaxTreatmentHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Updates the history of tax group for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/taxgroup")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTaxGroupHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateTaxGroupHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the tax group at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/taxgroup")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTaxGroupHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteTaxGroupHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of compensation sources for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/homecountry")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetHomeCountryHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetHomeCountryHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of home country for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/homecountry")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateHomeCountryHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateHomeCountryHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the home country at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/homecountry")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteeHomeCountryHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteHomeCountryHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of compensation sources for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/hostcountry")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetHostCountryHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetHostCountryHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of host country for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/hostcountry")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateHostCountryHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateHostCountryHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the host country at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/hostcountry")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteHostCountryHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteHostCountryHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of compensation sources for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/expatriatetaxstatus")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetExpatriateTaxStatusHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetExpatriateTaxStatusHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of expatriate tax status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/expatriatetaxstatus")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateExpatriateTaxStatusHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateExpatriateTaxStatusHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the expatriate tax status at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/expatriatetaxstatus")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteExpatriateTaxStatusHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteExpatriateTaxStatusHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of company relationships for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/relationship")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetRelationshipHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetRelationshipHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of relationship for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/relationship")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateRelationshipHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            var translator = new EquityHolderEnumTranslator();
            var relationship = translator.TranslateEquityHolderRelationship(newIdentifier);
            ISaveResult result = _equityHolderRepository.UpdateRelationshipHistory(equityHolderId, SessionVars.CompanyID, asOfDate, relationship, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the relationship at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/relationship")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteRelationshipHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteRelationshipHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of hire dates for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/hiredate")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetHireDateHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetHireDateHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of hire date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/hiredate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateHireDateHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.UpdateHireDateHistory(equityHolderId, SessionVars.CompanyID, asOfDate, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the hire date at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/hiredate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteHireDateHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteHireDateHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of termination dates for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/terminationdate")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetTerminationDateHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetTerminationDateHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of termination date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/terminationdate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTerminationDateHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.UpdateTerminationDateHistory(equityHolderId, SessionVars.CompanyID, asOfDate, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the termination date at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/terminationdate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTerminationDateHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteTerminationDateHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of termination types for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/terminationtype")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetTerminationTypeHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetTerminationTypeHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of termination type for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/terminationtype")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTerminationTypeHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateTerminationTypeHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the termination type at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/terminationtype")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTerminationTypeHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteTerminationTypeHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of company status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/status")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetStatusHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetStatusHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/status")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateStatusHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            var translator = new EquityHolderEnumTranslator();
            var status = translator.TranslateEquityHolderStatus(newIdentifier);
            ISaveResult result = _equityHolderRepository.UpdateStatusHistory(equityHolderId, SessionVars.CompanyID, asOfDate, status, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the status at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/status")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteStatusHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteStatusHistory(equityHolderId, SessionVars.CompanyID, asOfDate, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of blackout insider for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/blackoutinsider")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetBlackoutInsiderHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetBlackoutInsiderHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of blackoutinsider for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/blackoutinsider")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateBlackoutInsiderHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            bool value = newIdentifier.ToUpper() == "Y";
            ISaveResult result = _equityHolderRepository.UpdateBlackoutInsiderHistory(equityHolderId, SessionVars.CompanyID, asOfDate, value, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the blackout insider flag at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/blackoutinsider")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteBlackoutInsiderHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteBlackoutInsiderHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of officer status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/officer")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetOfficerHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetOfficerHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of officer for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/officer")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateOfficerHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            bool value = newIdentifier.ToUpper() == "Y";
            ISaveResult result = _equityHolderRepository.UpdateOfficerHistory(equityHolderId, SessionVars.CompanyID, asOfDate, value, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the officer flag at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/officer")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteOfficerHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteOfficerHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of section 16 status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/section16insider")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetSection16History(int equityHolderId)
        {
            var items = _equityHolderRepository.GetSection16History(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of section16insider for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/section16insider")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateSection16History(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            bool value = newIdentifier.ToUpper() == "Y";
            ISaveResult result = _equityHolderRepository.UpdateSection16History(equityHolderId, SessionVars.CompanyID, asOfDate, value, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the section 16 insider flag at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/section16insider")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteSection16History(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteSection16History(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of named executive status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/namedexecutive")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetNamedExecutiveHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetNamedExecutiveHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of named executive for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/namedexecutive")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateNamedExecutiveHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            bool value = newIdentifier.ToUpper() == "Y";
            ISaveResult result = _equityHolderRepository.UpdateNamedExecutiveHistory(equityHolderId, SessionVars.CompanyID, asOfDate, value, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the named executive flag at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/namedexecutive")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteNamedExecutiveHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteNamedExecutiveHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of > 10% owner status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/over10owner")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetOver10OwnerHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetOver10OwnerHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of over 10% ownership for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/over10owner")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateOver10OwnerHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            bool value = newIdentifier.ToUpper() == "Y";
            ISaveResult result = _equityHolderRepository.UpdateOver10OwnerHistory(equityHolderId, SessionVars.CompanyID, asOfDate, value, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the over 10% owner flag at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/over10owner")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteOver10OwnerHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteOver10OwnerHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of director status for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/director")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetDirectorHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetDirectorHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of director for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/director")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateDirectorHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            bool value = newIdentifier.ToUpper() == "Y";
            ISaveResult result = _equityHolderRepository.UpdateDirectorHistory(equityHolderId, SessionVars.CompanyID, asOfDate, value, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the director flag at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/director")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteDirectorHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteDirectorHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of title for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/title")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetTitleHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetTitleHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of title for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/title")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTitleHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateTitleHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the title at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/title")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTitleHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteTitleHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of department for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/department")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetDepartmentHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetDepartmentHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of department for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/department")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateDepartmentHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateDepartmentHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the department at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/department")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteDepartmentHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteDepartmentHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of branch for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/branch")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetBranchHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetBranchHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of branch for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/branch")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateBranchHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateBranchHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the branch at an as-of-date for the given equityholder
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/branch")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteBranchHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteBranchHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of section for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/section")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetSectionHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetSectionHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of section for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/section")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateSectionHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateSectionHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the section at an as-of-date for the given equityholder
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/section")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteSectionHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteSectionHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of subsidiary for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/subsidiary")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetSubsidiaryHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetSubsidiaryHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of subsidiary for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/subsidiary")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateSubsidiaryHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateSubsidiaryHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the subsidiary at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/subsidiary")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteSubsidiaryHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteSubsidiaryHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of annual salary for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/annualsalary")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetAnnualSalaryHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetAnnualSalaryHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of annual salary for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/annualsalary")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateAnnualSalaryHistory(int equityHolderId, DateTime asOfDate, decimal salary)
        {
            ISaveResult result = _equityHolderRepository.UpdateAnnualSalaryHistory(equityHolderId, SessionVars.CompanyID, asOfDate, salary, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the annual salary at an as-of-date for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/annualsalary")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteAnnualSalaryHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteAnnualSalaryHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of assigned tax entity for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/taxentitycode")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetTaxEntityCodeHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetTaxEntityCodeHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of tax entity codes for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/taxentitycode")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTaxEntityCodeHistory(int equityHolderId, DateTime asOfDate, int newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateTaxEntityCodeHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the citizenship at an as-of-date for the given equityholder
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/taxentitycode")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTaxEntityCodeHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteTaxEntityCodeHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of experience group for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/experiencegroup")]
        [ResponseType(typeof(MetaData<List<DateSensitivePrimitiveDTO>>))]
        [Trace]
        public HttpResponseMessage GetExperienceGroupHistory(int equityHolderId)
        {
            var items = _equityHolderRepository.GetExperienceGroupHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DateSensitivePrimitiveDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of experience groups for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/experiencegroup")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateExperienceGroupHistory(int equityHolderId, DateTime asOfDate, string newIdentifier)
        {
            ISaveResult result = _equityHolderRepository.UpdateExperienceGroupHistory(equityHolderId, SessionVars.CompanyID, asOfDate, newIdentifier, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the experience group at an as-of-date for the given equityholder
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/experiencegroup")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteExperienceGroupHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteExperienceGroupHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }


        /// <summary>
        /// Gets the history of residence address for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/residenceaddress")]
        [ResponseType(typeof(MetaData<List<AddressDTO>>))]
        [Trace]
        public HttpResponseMessage GetResidenceAddressHistory(int equityHolderId)
        {
            List<Address> items = _equityHolderRepository.GetResidenceAddressHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<AddressDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of residence address for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/residenceaddress")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateResidenceAddressHistory(int equityHolderId, [FromBody] AddressDTO address)
        {
            var addressBo = Mapper.Map<Address>(address);
            ISaveResult result = _equityHolderRepository.UpdateResidenceAddressHistory(equityHolderId, SessionVars.CompanyID, addressBo, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the residenc eaddress at an as-of-date for the given equityholder
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/residenceaddress")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteResidenceAddressHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteResidenceAddressHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Gets the history of business address for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/businessaddress")]
        [ResponseType(typeof(MetaData<List<AddressDTO>>))]
        [Trace]
        public HttpResponseMessage GetBusinessAddressHistory(int equityHolderId)
        {
            List<Address> items = _equityHolderRepository.GetBusinessAddressHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<AddressDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of business address for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/businessaddress")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateBusinessAddressHistory(int equityHolderId, [FromBody] AddressDTO address)
        {
            var addressBo = Mapper.Map<Address>(address);
            ISaveResult result = _equityHolderRepository.UpdateBusinessAddressHistory(equityHolderId, SessionVars.CompanyID, addressBo, SessionVars.UserID);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the business address at an as-of-date for the given equityholder
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/businessaddress")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteBusinessAddressHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteBusinessAddressHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }
        /// <summary>
        /// Gets the history of mobility address for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/mobilityaddress")]
        [ResponseType(typeof(MetaData<List<AddressDTO>>))]
        [Trace]
        public HttpResponseMessage GetMobilityAddressHistory(int equityHolderId)
        {
            List<Address> items = _equityHolderRepository.GetMobilityAddressHistory(equityHolderId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<AddressDTO>>(items);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Updates the history of mobility address for the given equityholder
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/mobilityaddress")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateMobilityAddressHistory(int equityHolderId, [FromBody] AddressDTO address, DateTime oldAsOfDate)
        {
            var addressBo = Mapper.Map<Address>(address);
            ISaveResult result = _equityHolderRepository.UpdateMobilityAddressHistory(equityHolderId, SessionVars.CompanyID, 
                addressBo, SessionVars.UserID, oldAsOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }

        /// <summary>
        /// Deletes the mobility address at an as-of-date for the given equityholder
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{equityholderId:int}/mobilityaddress")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteMobilityAddressHistory(int equityHolderId, DateTime asOfDate)
        {
            ISaveResult result = _equityHolderRepository.DeleteMobilityAddressHistory(equityHolderId, SessionVars.CompanyID, asOfDate);
            if (result.Successful) return Request.CreateResponse(result);
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result.Errors));
        }
        /// <summary>
        /// Gets the address for the given equityholder
        /// </summary>
        /// <returns>AddressDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{equityholderId:int}/address")]
        [ResponseType(typeof(AddressDTO))]
        [Trace]
        public HttpResponseMessage GetEquityHolderAddress(int equityHolderId, DateTime asOfDate, AddressType addressType)
        {
            var address = _equityHolderRepository.GetAddress(equityHolderId, SessionVars.CompanyID, asOfDate, addressType);
            var dto = Mapper.Map<AddressDTO>(address);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="equityholderId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("report/{equityholderId}/{asOfDate}")]
        [ResponseType(typeof(SaveResult))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetEquityholderReport(int equityholderId, string asOfDate)
        {
            var day = asOfDate.Split('-')[2].ToInt();
            var month = asOfDate.Split('-')[1].ToInt();
            var year = asOfDate.Split('-')[0].ToInt();
            DateTime dt = new DateTime(year, month, day);
            var equityholderReport = _equityHolderRepository.GetEquityholderReport(SessionVars.CompanyID, equityholderId, dt);
            var response = Request.CreateResponse(equityholderReport);
            return response;
        }

        /// <summary>
        /// Gets the participant advisor record for the given equity holder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns>ParticipantAdvisorDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Partner advisor record not found</response>
        [HttpGet]
        [Route("{equityHolderId:int}/participantAdvisor")]
        [ResponseType(typeof(ParticipantAdvisorDTO))]
        [Trace]
        public HttpResponseMessage GetParticipantAdvisor(int equityHolderId)
        {
            if (!_equityHolderRepository.Exists(equityHolderId, SessionVars.CompanyID))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid equity holder ID.");
            }
            var participantAdvisor = _equityHolderRepository.GetParticipantAdvisor(equityHolderId, SessionVars.CompanyID);
            if (participantAdvisor == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
            return Request.CreateResponse(Mapper.Map<ParticipantAdvisorDTO>(participantAdvisor));
        }

        /// <summary>
        /// Gets the participant option data
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Participant record not found</response>
        [HttpGet]
        [Route("getEquityHolderId")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage GetEquityHolderIdByAccountId(string accountNumber)
        {
            Partner partner = _partnerIntegrationRepository.GetPartnerByUserId(SessionVars.UserID);
            if (partner == null) Request.CreateResponse(HttpStatusCode.Forbidden); //Partner is required to qualify by account number (account number is only unique by broker)

            // get equityholderid by account number 
            int? equityHolderId = _equityHolderRepository.GetEquityHolderByAccountNumber(accountNumber, partner.CompanyId);

            return Request.CreateResponse(equityHolderId);
        }

        /// <summary>
        /// Gets the ticker symbol of company equityholder belongs to 
        /// end point used by partner integration solution- partner role
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Participant record not found</response>
        [HttpGet]
        [Route("{equityHolderId:int}/tickerSymbolByEquityHolderId")]
        [ResponseType(typeof(string))]
        [Trace]
        public HttpResponseMessage GetTickerSymbol(int equityHolderId)
        {
            //This is a endpoint used by the partner API which does not set the company ID in the session so we need to check if the user has access to the company
            var result = _userRepository.GetCompanyAccess(SessionVars.UserID, SessionVars.RoleID, equityHolderId, out _);
            if (result != CompanyAccessResult.Authorized) return Request.CreateResponse(result == CompanyAccessResult.NotFound ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden);

            string tickerSymbol = _equityHolderRepository.GetTickerSymbolByEquityHolderId(equityHolderId);
            return Request.CreateResponse(tickerSymbol);
        }


        /// <summary>
        /// Creates a participant advisor record for the associated equity holder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="model"></param>
        /// <returns>ParticipantAdvisorDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("{equityHolderId:int}/participantAdvisor")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateParticipantAdvisor(int equityHolderId, ParticipantAdvisorDTO model)
        {
            var participantAdvisor = Mapper.Map<ParticipantAdvisor>(model);
            participantAdvisor.EquityHolderId = equityHolderId;
            IList<string> errorMessages;
            if (!_partnerIntegrationRepository.ValidatePartnership(SessionVars.UserID, SessionVars.CompanyID, out errorMessages))
            {
                var errorResult = new SaveResult();
                errorResult.Errors.AddRange(errorMessages);
                return Request.CreateResponse(errorResult);
            }
            var result = participantAdvisor.Save(_equityHolderRepository, _eqhValidationRepository, SessionVars.UserID, SessionVars.CompanyID); // id of 0 will trigger a create
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Updates the participant advisor record for the given equity holder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="model"></param>
        /// <returns>ParticipantAdvisorDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/participantAdvisor")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateParticipantAdvisor(int equityHolderId, ParticipantAdvisorDTO model)
        {
            var participantAdvisor = Mapper.Map<ParticipantAdvisor>(model);
            participantAdvisor.EquityHolderId = equityHolderId;
            IList<string> errorMessages;
            if (!_partnerIntegrationRepository.ValidatePartnership(SessionVars.UserID, SessionVars.CompanyID, out errorMessages))
            {
                var errorResult = new SaveResult();
                errorResult.Errors.AddRange(errorMessages);
                return Request.CreateResponse(errorResult);
            }
            var result = participantAdvisor.Save(_equityHolderRepository, _eqhValidationRepository, SessionVars.UserID, SessionVars.CompanyID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets the participant advisor record for the given equity holder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns>ParticipantAdvisorDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="404">Partner advisor record not found</response>
        [HttpGet]
        [Route("{equityHolderId:int}/Advisor")]
        [ResponseType(typeof(ParticipantAdvisorDTO))]
        [Trace]
        public HttpResponseMessage GetAdvisor(int equityHolderId)
        {
            if (!_equityHolderRepository.Exists(equityHolderId, SessionVars.CompanyID))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid equity holder ID.");
            }
            var participantAdvisor = _equityHolderRepository.GetAdvisor(equityHolderId, SessionVars.CompanyID, SessionVars.RoleID);
            if (participantAdvisor == null)
            {
                participantAdvisor = new ParticipantAdvisor();
                return Request.CreateResponse(Mapper.Map<ParticipantAdvisorDTO>(participantAdvisor));
            }
            return Request.CreateResponse(Mapper.Map<ParticipantAdvisorDTO>(participantAdvisor));
        }

        /// <summary>
        /// Updates the participant advisor record for the given equity holder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="model"></param>
        /// <returns>ParticipantAdvisorDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/Advisor")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateAdvisor(int equityHolderId, ParticipantAdvisorDTO model)
        {
            var participantAdvisor = Mapper.Map<ParticipantAdvisor>(model);
            participantAdvisor.EquityHolderId = equityHolderId;
            participantAdvisor.AdvisorId = SessionVars.UserID;
            IList<string> errorMessages;
            if (SessionVars.RoleID == (int)RoleEnum.NewAdvisor && model.BrokerId == 0)
            {
                participantAdvisor.BrokerId = SessionVars.AdvisorCompanyId;
            }
            if (!_partnerIntegrationRepository.ValidatePartnership(SessionVars.UserID, SessionVars.CompanyID, out errorMessages))
            {
                var errorResult = new SaveResult();
                errorResult.Errors.AddRange(errorMessages);
                return Request.CreateResponse(errorResult);
            }
            var result = participantAdvisor.SaveAdvisor(_equityHolderRepository, _eqhValidationRepository, SessionVars.UserID, SessionVars.CompanyID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Creates a participant advisor record for the associated equity holder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="model"></param>
        /// <returns>ParticipantAdvisorDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("{equityHolderId:int}/Advisor")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateAdvisor(int equityHolderId, ParticipantAdvisorDTO model)
        {
            var participantAdvisor = Mapper.Map<ParticipantAdvisor>(model);
            participantAdvisor.EquityHolderId = equityHolderId;
            participantAdvisor.AdvisorId = SessionVars.UserID;
            IList<string> errorMessages;
            if (SessionVars.RoleID == (int)RoleEnum.NewAdvisor && model.BrokerId == 0)
            {
                participantAdvisor.BrokerId = SessionVars.AdvisorCompanyId;
            }
            if (!_partnerIntegrationRepository.ValidatePartnership(SessionVars.UserID, SessionVars.CompanyID, out errorMessages))
            {
                var errorResult = new SaveResult();
                errorResult.Errors.AddRange(errorMessages);
                return Request.CreateResponse(errorResult);
            }
            var result = participantAdvisor.SaveAdvisor(_equityHolderRepository, _eqhValidationRepository, SessionVars.UserID, SessionVars.CompanyID); // id of 0 will trigger a create
            return Request.CreateResponse(result);
        }


        /// <summary>
        /// Updates the long shares information for the given equity holder
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="model"></param>
        /// <returns>ParticipantAdvisorDTO</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{equityholderId:int}/longshares")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateLongSharesInformation(int equityHolderId, ParticipantLongSharesDataDTO model)
        {
            var longSharesData = Mapper.Map<ParticipantLongSharesData>(model);
            var result = longSharesData.Save(_equityHolderRepository, equityHolderId, SessionVars.CompanyID, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Get a list of all the equity holder groups in a company.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("groups")]
        [ResponseType(typeof(MetaData<List<EquityHolderGroupDTO>>))]
        [Trace]
        public HttpResponseMessage GetEquityHolderGroups()
        {
            if (!_featureRepository.IsFeatureEnabled(FeatureCode.ParticipantUserGrouping, this.SessionVars.CompanyID).Enabled)
            {
                return Request.CreateResponse(403);
            }

            List<EquityHolderGroup> groups = _equityHolderGroupRepository.GetEquityHolderGroups(this.SessionVars.CompanyID);
            List<EquityHolderGroupDTO> dtos = Mapper.Map<List<EquityHolderGroupDTO>>(groups);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="equityHolderGroupId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("groups/{equityHolderGroupId:int}")]
        [ResponseType(typeof(EquityHolderGroupDTO))]
        [Trace]
        public HttpResponseMessage GetEquityHolderGroup(int equityHolderGroupId)
        {
            if (!_featureRepository.IsFeatureEnabled(FeatureCode.ParticipantUserGrouping, this.SessionVars.CompanyID).Enabled)
            {
                return Request.CreateResponse(403);
            }

            EquityHolderGroup group = _equityHolderGroupRepository.GetEquityHolderGroup(this.SessionVars.CompanyID, equityHolderGroupId);
            EquityHolderGroupDTO groupDto = Mapper.Map<EquityHolderGroupDTO>(group);
            return Request.CreateResponse(groupDto);
        }

        /// <summary>
        /// Create a new equity holder group
        /// </summary>
        /// <param name="newGroupDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("groups")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateEquityHolderGroup(EquityHolderGroupDTO newGroupDto)
        {
            if (!_featureRepository.IsFeatureEnabled(FeatureCode.ParticipantUserGrouping, this.SessionVars.CompanyID).Enabled)
            {
                return Request.CreateResponse(403);
            }

            _logger.LogDebug("Creating equity holder group {group}", newGroupDto);

            EquityHolderGroup newGroupBo = Mapper.Map<EquityHolderGroup>(newGroupDto);
            ISaveResult saveResult = newGroupBo.Save(_equityHolderGroupRepository, SessionVars.UserID, SessionVars.CompanyID);

            return this.Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// Update an existing equity holder group
        /// </summary>
        /// <param name="updatedGroupDto"></param>
        /// <param name="equityHolderGroupId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("groups/{equityHolderGroupId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEquityHolderGroup(EquityHolderGroupDTO updatedGroupDto, int equityHolderGroupId)
        {
            if (!_featureRepository.IsFeatureEnabled(FeatureCode.ParticipantUserGrouping, this.SessionVars.CompanyID).Enabled)
            {
                return Request.CreateResponse(403);
            }

            _logger.LogDebug("Updating equity holder group {group}", updatedGroupDto);

            EquityHolderGroup updatedGroupBo = Mapper.Map<EquityHolderGroup>(updatedGroupDto);
            ISaveResult saveResult = updatedGroupBo.Save(_equityHolderGroupRepository, SessionVars.UserID, SessionVars.CompanyID);

            return this.Request.CreateResponse(saveResult);
        }

        /// <summary>
        /// Delete an equity holder group by ID
        /// </summary>
        /// <param name="equityHolderGroupId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("groups/{equityHolderGroupId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEquityHolderGroup(int equityHolderGroupId)
        {
            if (!_featureRepository.IsFeatureEnabled(FeatureCode.ParticipantUserGrouping, this.SessionVars.CompanyID).Enabled)
            {
                return Request.CreateResponse(403);
            }

            _logger.LogDebug("Deleting equity holder group with ID {equityHolderGroupId}", equityHolderGroupId);

            ISaveResult deleteResult = _equityHolderGroupRepository.DeleteGroup(SessionVars.CompanyID, equityHolderGroupId);
            return this.Request.CreateResponse(deleteResult);
        }
    }
}
