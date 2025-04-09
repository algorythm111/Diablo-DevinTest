using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.Validation;
using EM.BusinessLogic.BulkAccountingUpdate.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.DTO.BulkAccountingUpdate.Override.FairValueOverride;
using EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.DTO.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides;
using EM.DTO.Common;
using EM.DTO.Equityholders;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using FluentValidation;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using ForfeitureRateOverrideDTO = EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride.ForfeitureRateOverrideDTO;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Bulk Accounting http verb end-point.
    /// </summary>
    [RoutePrefix("BulkAccountingUpdate")]
    [FeatureFlagEnabledFilter(FeatureCode.EnhancedAccounting)]
    public class BulkAccountingUpdateController : BaseController
    {
        private readonly MaskingHelper _maskingHelper;
        private const string InvalidParam = "Invalid request.";

        private readonly IBulkAccountingUpdateService _bulkAccountingUpdateService;
        private readonly IFeatureRepository _featureRepository;
        /// <summary>
        /// Injecting end-point dependency.
        /// </summary>
        public BulkAccountingUpdateController(
           IBulkAccountingUpdateService bulkAccountingUpdateService, MaskingHelper maskingHelper, IFeatureRepository featureRepository)
        {
            _bulkAccountingUpdateService = bulkAccountingUpdateService;
            _featureRepository = featureRepository;
            _maskingHelper = maskingHelper;
        }

        /// <summary>
        /// Retrieves a list of grants, including their associated options, based on the provided filters, sorting, and pagination parameters.
        /// The method handles different award types, maps them to their corresponding DTOs, and applies masking for sensitive data.
        /// </summary>
        /// <param name="pageSize">The number of grants to retrieve per page.</param>
        /// <param name="grantsLoaded">The number of grants already loaded (used for pagination).</param>
        /// <param name="awardsLoaded">The number of awards already loaded (used for pagination).</param>
        /// <param name="asOfDate">The date as of which to retrieve the grants. If null, today's date is used.</param>
        /// <param name="filters">A JSON-encoded string containing filters to apply to the grant retrieval.</param>
        /// <param name="sort">A JSON-encoded string containing the sort configuration for the grants list.</param>
        /// <param name="loadAll">Indicates whether to load all grants or only those within the specified pagination.</param>
        /// <returns>A response containing a list of mapped award DTOs and a total count of grants matching the filters.</returns>
        [HttpGet]
        [Route("GrantList")]
        [ResponseType(typeof(MetaData<List<BaseAwardDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetAllGrants(int pageSize, int grantsLoaded, int awardsLoaded, DateTime? asOfDate, [FromUri] string filters = "", [FromUri] string sort = null, [FromUri] bool loadAll = false)
        {
            var dataAsOfDate = asOfDate ?? DateTime.Now.Date;
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var optionsCount = await _bulkAccountingUpdateService.CountAllOptionsAsync(SessionVars.UserID, SessionVars.CompanyID, deserializedFilters);
            var rsCount = await _bulkAccountingUpdateService.CountAllRestrictedAwardsAsync(SessionVars.UserID, SessionVars.CompanyID, deserializedFilters);
            var totalCount = optionsCount + rsCount;
            var awardsAndOptions = await _bulkAccountingUpdateService.AwardAndOptionsListAsync(SessionVars.UserID, SessionVars.CompanyID, pageSize, grantsLoaded, awardsLoaded,
                deserializedFilters, dataAsOfDate, sortDto.SortColumn, sortDto.SortDescending, loadAll);
            var awardDtos = new List<BaseAwardDTO>();
            foreach (var awardsAndOption in awardsAndOptions)
            {
                if (awardsAndOption.AwardType == AwardType.ISO)
                {
                    var optionDto = Mapper.Map<ISODTO>(awardsAndOption);
                    awardDtos.Add(optionDto);
                }
                else if (awardsAndOption.AwardType == AwardType.NQSO ||
                    awardsAndOption.AwardType == AwardType.SSAR || awardsAndOption.AwardType == AwardType.CSAR)
                {
                    var optionDto = Mapper.Map<StockOptionDTO>(awardsAndOption);
                    awardDtos.Add(optionDto);
                }
                else if (awardsAndOption.AwardType == AwardType.PSSB || awardsAndOption.AwardType == AwardType.PSSM ||
                    awardsAndOption.AwardType == AwardType.CPSUM || awardsAndOption.AwardType == AwardType.CPSUB ||
                    awardsAndOption.AwardType == AwardType.PSUM || awardsAndOption.AwardType == AwardType.PSUB)
                {
                    var perfAwardDto = Mapper.Map<PerformanceRestrictedAwardDTO>(awardsAndOption);
                    awardDtos.Add(perfAwardDto);
                }
                else if (awardsAndOption.AwardType == AwardType.PNQ)
                {
                    var perfOption = Mapper.Map<PerformanceStockOptionDTO>(awardsAndOption);
                    awardDtos.Add(perfOption);
                }
                else if (awardsAndOption.AwardType == AwardType.PIU && awardsAndOption is IPerformanceProfitInterest)
                {
                    var ppiuOption = Mapper.Map<PerformanceProfitInterestDTO>(awardsAndOption);
                    awardDtos.Add(ppiuOption);
                }
                else if (awardsAndOption.AwardType == AwardType.PIU)
                {
                    var piuOption = Mapper.Map<ProfitInterestDTO>(awardsAndOption);
                    awardDtos.Add(piuOption);
                }
                else
                {
                    var award = Mapper.Map<RestrictedAwardDTO>(awardsAndOption);
                    awardDtos.Add(award);
                }


                _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

                _maskingHelper.Mask<EquityHolderDTO>(awardDtos.Last().EquityHolder);
                _maskingHelper.Mask<EquityHolderInfoDTO>(awardDtos.Last().EquityHolder.EquityHolderInfo);
                _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(awardDtos.Last().EquityHolder.EquityHolderCompanyInfo);
            }
            var response = Request.CreateResponseMessage(awardDtos, totalCount);
            return response;
        }

        /// <summary>
        /// Retrieves a list of experience groups for the specified company.
        /// </summary>
        /// <returns>A BulkAccountingDTO containing the experience groups.</returns>
        [HttpGet]
        [Route("ExperienceGroupList")]
        [ResponseType(typeof(MetaData<BulkAccountingDTO>))]
        [Trace]
        public async Task<HttpResponseMessage> GetExperienceGroupAsync()
        {
            var experienceGroups = await _bulkAccountingUpdateService.GetExperienceGroupAsync(SessionVars.CompanyID);
            var bulkAccountingDTO = Mapper.Map<BulkAccountingDTO>(experienceGroups);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<BulkAccountingDTO>(bulkAccountingDTO);
            var response = Request.CreateResponseMessage(bulkAccountingDTO);
            return response;
        }

        /// <summary>
        /// Gets a list of grantList Details
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("GrantInfoList")]
        [ResponseType(typeof(MetaData<IList<BulkGrantInfoDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetGrantInfo([FromBody] OverrideRequest request)
        {
            var grantinfo = await _bulkAccountingUpdateService.GetGrantInfo(SessionVars.CompanyID, request.AwardIds, request.OptionIds);
            var dto = Mapper.Map<IList<BulkGrantInfoDTO>>(grantinfo);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<BulkGrantInfoDTO>>(dto);
            return Request.CreateResponseMessage(dto);
        }


        /// <summary>
        /// Gets a list of expense overrides
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("ExpenseOverridesList")]
        [ResponseType(typeof(MetaData<IList<BulkExpenseOverrideDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetExpenseOverrides([FromBody] OverrideRequest request)
        {
            var expenseOverrides = await _bulkAccountingUpdateService.GetExpenseOverrides(SessionVars.CompanyID, request.AwardIds, request.OptionIds);
            var dto = Mapper.Map<IList<BulkExpenseOverrideDTO>>(expenseOverrides);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<BulkExpenseOverrideDTO>>(dto);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Updates a grant info
        /// </summary>
        /// <param name="updateDto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("GrantInfo")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateGrantInfoAsync(BulkGrantInfoUpdateDTO updateDto)
        {
            if (updateDto is null)
            {
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));
            }

            var grantInfoToUpdate = Mapper.Map<BulkGrantInfoToUpdate>(updateDto);
            await new BulkGrantInfoUpdateValidator().ValidateAndThrowAsync(grantInfoToUpdate);
            var result = await _bulkAccountingUpdateService.UpdateGrantInfoAsync(SessionVars.CompanyID, grantInfoToUpdate, updateDto.AwardIds, updateDto.OptionIds, SessionVars.UserID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Updates cancellation expense treatment
        /// </summary>
        ///<param name = "updateDto" > The DTO containing the cancellation expense treatment details and the list of cancellation IDs to update.</param>
        /// <returns>A response indicating the result of the update operation.</returns>
        [HttpPut]
        [Route("CancellationExpenseTreatment")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateCancellationExpenseTreatmentAsync(BulkCancellationExpenseTreatmentUpdateDTO updateDto)
        {
            if (updateDto is null)
            {
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));
            }

            var cancellationExpenseTreatmentToUpdate = Mapper.Map<BulkCancellationExpenseTreatmentToUpdate>(updateDto);
            await new BulkCancellationExpenseTreatmentUpdateValidator().ValidateAndThrowAsync(cancellationExpenseTreatmentToUpdate);
            var result = await _bulkAccountingUpdateService.UpdateCancellationExpenseTreatmentAsync(cancellationExpenseTreatmentToUpdate, updateDto.CancellationIds.ToArray(), SessionVars.CompanyID, SessionVars.UserID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get all service-period override data based on company, awards, and options And return to client.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("ServicePeriodOverridesList")]
        [ResponseType(typeof(MetaData<IList<ServicePeriodGetDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetServicePeriodOverridesAsync([FromBody] OverrideRequest request)
        {
            long[] awardIds = request.AwardIds.ToArray();
            long[] optionIds = request.OptionIds.ToArray();

            var servicePeriodOverrides = await _bulkAccountingUpdateService.GetServicePeriodOverridesAsync(SessionVars.CompanyID, awardIds, optionIds);
            var servicePeriodOverridesAsResponse = Mapper.Map<IList<ServicePeriodGetDTO>>(servicePeriodOverrides);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<ServicePeriodGetDTO>>(servicePeriodOverridesAsResponse);

            return Request.CreateResponseMessage(servicePeriodOverridesAsResponse);
        }

        /// <summary>
        /// Deletes the selected service period override(s).
        /// </summary>
        /// <returns></returns>
        /// <param name="overrideIds"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("ServicePeriodOverridesDelete")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteServicePeriodOverridesAsync([FromBody] long[] overrideIds)
        {
            var deleteServicePeriodResult = await _bulkAccountingUpdateService.DeleteServicePeriodOverridesAsync(overrideIds, SessionVars.CompanyID);
            return CreateResponseFromResult(deleteServicePeriodResult);
        }

        /// <summary>
        /// Deletes the selected fair value override(s).
        /// </summary>
        /// <returns></returns>
        /// <param name="deleteFairValueOverridesDTO"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("FairValueOverridesDelete")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteFairValueOverridesAsync([FromBody] IList<FairValueOverrideDeleteDTO> deleteFairValueOverridesDTO)
        {
            if (deleteFairValueOverridesDTO is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));

            var deleteFairValueOverrides = Mapper.Map<IList<FairValueOverrideDelete>>(deleteFairValueOverridesDTO);
            var deleteFairValueOverrideResult = await _bulkAccountingUpdateService.DeleteFairValueOverridesAsync(deleteFairValueOverrides, SessionVars.CompanyID);
            return CreateResponseFromResult(deleteFairValueOverrideResult);
        }
        /// <summary>
        /// Get all cancellation expense treatment data based on company, awards, and options And return to client.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("CancellationExpenseTreatmentList")]
        [ResponseType(typeof(MetaData<IList<CancellationExpenseTreatmentDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetCancellationExpenseTreatmentAsync([FromBody] OverrideRequest request)
        {
            long[] awardIds = request.AwardIds.ToArray();
            long[] optionIds = request.OptionIds.ToArray();

            var cancellationExpenseTreatment = await _bulkAccountingUpdateService.GetCancellationExpenseTreatmentAsync(SessionVars.CompanyID, awardIds, optionIds);
            var cancellationExpenseTreatmentAsResponse = Mapper.Map<IList<CancellationExpenseTreatmentDTO>>(cancellationExpenseTreatment);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<CancellationExpenseTreatmentDTO>>(cancellationExpenseTreatmentAsResponse);

            return Request.CreateResponseMessage(cancellationExpenseTreatmentAsResponse);
        }

        /// <summary>
        /// Get all Forfeiture Rate Override data based on company, awards, and options And return to client.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("forfeitureRateOverrideList")]
        [ResponseType(typeof(MetaData<IList<ForfeitureRateOverrideDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetForfeitureRateOverridesAsync([FromBody] OverrideRequest request)
        {
            long[] awardIds = request.AwardIds.ToArray();
            long[] optionIds = request.OptionIds.ToArray();

            var forfeitureRateOverride = await _bulkAccountingUpdateService.GetForfeitureRateOverridesAsync(SessionVars.CompanyID, awardIds, optionIds);
            var forfeitureRateOverrideAsResponse = Mapper.Map<IList<ForfeitureRateOverrideDTO>>(forfeitureRateOverride);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<ForfeitureRateOverrideDTO>>(forfeitureRateOverrideAsResponse);

            return Request.CreateResponseMessage(forfeitureRateOverrideAsResponse);
        }

        /// <summary>
        /// Delete forfeiture-rate override(s) for a company.
        /// </summary>
        /// <returns></returns>
        /// <param name="overrideIds"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("ForfeitureRateOverridesDelete")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteForfeitureRateOverridesAsync([FromBody] long[] overrideIds)
        {
            var deletedForfeitureRateResult = await _bulkAccountingUpdateService.DeleteForfeitureRateOverridesAsync(overrideIds, SessionVars.CompanyID);
            return CreateResponseFromResult(deletedForfeitureRateResult);
        }

        /// <summary>
        /// Create Service Override for selected grants
        /// </summary>
        /// <param name="servicePeriodDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ServicePeriodOverrides")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> AddNewServiceOverride(List<ServicePeriodDTO> servicePeriodDTOs)
        {
            var servicePeriods = Mapper.Map<IList<ServicePeriod>>(servicePeriodDTOs);
            await new ServicePeriodCreateValidator().ValidateAndThrowAsync(servicePeriods);
            var result = await _bulkAccountingUpdateService.CreateServiceOverridesAsync(servicePeriods, SessionVars.UserID, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Updates service period override based on company, awards and options.
        /// </summary>
        /// <param name="updateServicePeriodOverrideDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateServicePeriodOverrides")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateServicePeriodOverrideAsync(List<ServicePeriodUpdateDTO> updateServicePeriodOverrideDTOs)
        {
            var updateServicePeriodOverrides = Mapper.Map<IList<ServicePeriodUpdate>>(updateServicePeriodOverrideDTOs);
            await new ServicePeriodUpdateValidator().ValidateAndThrowAsync(updateServicePeriodOverrides);
            var result = await _bulkAccountingUpdateService.UpdateServicePeriodOverrideAsync(updateServicePeriodOverrides, SessionVars.UserID, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Create Forfeiture Rate Override for selected grants
        /// </summary>
        /// <param name="ForfeitureRateOverrideDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ForfeitureRateOverrides")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> AddNewForfeitureRate(List<ForfeitureRateOverideCreateDTO> ForfeitureRateOverrideDTOs)
        {
            var ForfeitureRateOverrides = Mapper.Map<IList<ForfeitureRateOverrideCreate>>(ForfeitureRateOverrideDTOs);
            await new ForfeitureRateOverrideCreateValidator().ValidateAndThrowAsync(ForfeitureRateOverrides);
            var result = await _bulkAccountingUpdateService.CreateForfeitureRateOverrideAsync(ForfeitureRateOverrides, SessionVars.UserID, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Updates forfeiture rate override based on 
        /// </summary>
        /// <param name="updateForfeitureRateOverrideDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateForfeitureRateOverrides")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateForfeitureRateOverrideAsync(IList<ForfeitureRateOverrideUpdateDTO> updateForfeitureRateOverrideDTOs)
        {
            var updateForfeitureRateOverrides = Mapper.Map<IList<ForfeitureRateOverrideUpdate>>(updateForfeitureRateOverrideDTOs);
            await new ForfeitureRateOverrideUpdateValidator(_featureRepository, SessionVars.CompanyID).ValidateAndThrowAsync(updateForfeitureRateOverrides);
            var result = await _bulkAccountingUpdateService.UpdateForfeitureRateOverrideAsync(updateForfeitureRateOverrides, SessionVars.UserID, SessionVars.CompanyID);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Adds a new expense override based on company, awards and options.
        /// </summary>
        /// <returns></returns>
        /// <param name="createExpenseOverridesDTO"></param>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while adding the expense override. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("ExpenseOverrides")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> AddExpenseOverridesAsync([FromBody] IList<BulkExpenseOverrideDTO> createExpenseOverridesDTO)
        {
            if (createExpenseOverridesDTO is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));

            var newExpenseOverrides = Mapper.Map<IList<BulkExpenseOverride>>(createExpenseOverridesDTO);
            await new BulkExpenseOverrrideValidator().ValidateAndThrowAsync(newExpenseOverrides);
            var addExpenseOverrideResult = await _bulkAccountingUpdateService.AddExpenseOverridesAsync(newExpenseOverrides, SessionVars.CompanyID, SessionVars.UserID);

            return CreateResponseFromResult(addExpenseOverrideResult);
        }

        /// <summary>
        /// Updates an expense override based on company, awards and options.
        /// </summary>
        /// <returns></returns>
        /// <param name="updateExpenseOverridesDTO"></param>
        /// <response code="200">OK</response>
        /// <response code="400">Error(s) while updating the expense override. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("ExpenseOverrides")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateExpenseOverridesAsync([FromBody] IList<BulkExpenseOverrideDTO> updateExpenseOverridesDTO)
        {
            if (updateExpenseOverridesDTO is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));

            var updateExpenseOverrides = Mapper.Map<IList<BulkExpenseOverride>>(updateExpenseOverridesDTO);
            await new BulkExpenseOverrrideUpdateValidator().ValidateAndThrowAsync(updateExpenseOverrides);
            var updateExpenseOverrideResult = await _bulkAccountingUpdateService.UpdateExpenseOverridesAsync(updateExpenseOverrides, SessionVars.CompanyID, SessionVars.UserID);

            return CreateResponseFromResult(updateExpenseOverrideResult);
        }

        /// <summary>
        /// Deletes the selected expense override(s).
        /// </summary>
        /// <returns></returns>
        /// <param name="deleteExpenseOverridesDTO"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("ExpenseOverridesDelete")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> DeleteExpenseOverridesAsync([FromBody] IList<BulkExpenseOverrideDeleteDTO> deleteExpenseOverridesDTO)
        {
            if (deleteExpenseOverridesDTO is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));

            var deleteExpenseOverrides = Mapper.Map<IList<BulkExpenseOverrideDelete>>(deleteExpenseOverridesDTO);
            var deleteExpenseOverrideResult = await _bulkAccountingUpdateService.DeleteExpenseOverridesAsync(deleteExpenseOverrides, SessionVars.CompanyID);
            return CreateResponseFromResult(deleteExpenseOverrideResult);
        }

        /// <summary>
        /// Gets the list of fair value overrides for a particular company
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("FairValueOverrideList")]
        [ResponseType(typeof(MetaData<IList<FairValueOverrideDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetFairValueOverridesAsync([FromBody] OverrideRequest request)
        {
            if (request is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));

            var awardIds = request.AwardIds.ToArray();
            var optionIds = request.OptionIds.ToArray();

            var fairValueOverrides = await _bulkAccountingUpdateService.GetFairValueOverridesAsync(SessionVars.CompanyID, awardIds, optionIds);
            var fairValueOverridesAsResponse = Mapper.Map<IList<FairValueOverrideDTO>>(fairValueOverrides);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask(fairValueOverridesAsResponse);

            return Request.CreateResponseMessage(fairValueOverridesAsResponse);
        }

        /// <summary>
        /// Adds new fair values override(s) for grants of a particular company.
        /// </summary>
        /// <param name="fairValueOverrideAddDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("FairValueOverrideAdd")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> AddFairValueOverridesAsync([FromBody] IList<FairValueOverrideAddDTO> fairValueOverrideAddDTOs)
        {
            if (fairValueOverrideAddDTOs is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));

            var newFairValueOverrides = Mapper.Map<IList<FairValueOverrideAdd>>(fairValueOverrideAddDTOs);
            await new FairValueOverrideAddValidator().ValidateAndThrowAsync(newFairValueOverrides);
            var addFairValueOverrideResult = await _bulkAccountingUpdateService.AddFairValueOverridesAsync(newFairValueOverrides, SessionVars.CompanyID, SessionVars.UserID);

            return CreateResponseFromResult(addFairValueOverrideResult);

        }

        /// <summary>
        /// Updates fair values override(s) for grants of a particular company.
        /// </summary>
        /// <param name="fairValueOverrideUpdateDTOs"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("FairValueOverrideUpdate")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public async Task<HttpResponseMessage> UpdateFairValueOverridesAsync([FromBody] IList<FairValueOverrideUpdateDTO> fairValueOverrideUpdateDTOs)
        {
            if (fairValueOverrideUpdateDTOs is null)
                return CreateResponseFromResult(ResultErrorFactory.GetErrorResult(InvalidParam));

            var updatedFairValueOverrides = Mapper.Map<IList<FairValueOverrideUpdate>>(fairValueOverrideUpdateDTOs);
            await new FairValueOverrideUpdateValidator().ValidateAndThrowAsync(updatedFairValueOverrides);
            var updatedFairValueOverrideResult = await _bulkAccountingUpdateService.UpdateFairValueOverridesAsync(updatedFairValueOverrides, SessionVars.CompanyID, SessionVars.UserID);

            return CreateResponseFromResult(updatedFairValueOverrideResult);

        }
    }
}