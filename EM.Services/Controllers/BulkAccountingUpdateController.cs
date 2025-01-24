using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.Services.Attributes;
using EM.Services.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Features.Enums;
using System.Threading.Tasks;
using EM.DTO.BulkAccountingUpdate;
using EM.BusinessLogic.DomainServices;
using Serilog;
using System.Net;

namespace EM.Services.Controllers
{
    [RoutePrefix("BulkAccountingUpdate")]
    [FeatureFlagEnabledFilter(FeatureCode.EnhancedAccounting)]
    public class BulkAccountingUpdateController : BaseController
    {
        private readonly MaskingHelper _maskingHelper;

        private const string ErrorWhileFetching = "There was an error while fetching the report restriction.";

        private readonly IBulkAccountingUpdateService _bulkAccountingUpdateService;
        public BulkAccountingUpdateController(
           IBulkAccountingUpdateService bulkAccountingUpdateService, MaskingHelper maskingHelper)
        {
            _bulkAccountingUpdateService = bulkAccountingUpdateService;
            _maskingHelper = maskingHelper;
        }

        [HttpGet]
        [Route("GrantList")]
        [ResponseType(typeof(MetaData<List<BaseAwardDTO>>))]
        [Trace]
        public HttpResponseMessage GetAllGrants(int pageSize, int grantsLoaded, int awardsLoaded, DateTime? asOfDate, [FromUri] string filters = "", [FromUri] string sort = null, [FromUri] bool loadAll = false)
        {
            var dataAsOfDate = asOfDate ?? DateTime.Now.Date;
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var optionsCount = _bulkAccountingUpdateService.CountAllOptions(SessionVars.UserID, SessionVars.CompanyID, deserializedFilters);
            var rsCount = _bulkAccountingUpdateService.CountAllRestrictedAwards(SessionVars.UserID, SessionVars.CompanyID, deserializedFilters);
            var totalCount = optionsCount + rsCount;
            var awardsAndOptions = _bulkAccountingUpdateService.AwardAndOptionsList(SessionVars.UserID, SessionVars.CompanyID, pageSize, grantsLoaded, awardsLoaded,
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
        [HttpGet]
        [Route("ExperienceGroupList")]
        [ResponseType(typeof(MetaData<BulkAccountingDTO>))]
        [Trace]
        public BulkAccountingDTO GetExperienceGroup()
        {
            var experienceGroups = _bulkAccountingUpdateService.GetExperienceGroup(SessionVars.CompanyID);
            var bulkAccountingDTO = Mapper.Map<BulkAccountingDTO>(experienceGroups);
            return bulkAccountingDTO;
        }

        /// <summary>
        /// Gets a list of grantList Details
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("GrantInfo")]
        [ResponseType(typeof(MetaData<IList<BulkGrantInfoDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetGrantInfo([FromUri] List<int> awardIds, [FromUri] List<int> optionIds)
        {
            try
            {
                var grantinfo = await _bulkAccountingUpdateService.GetGrantInfo(SessionVars.CompanyID, awardIds, optionIds);
                var dto = Mapper.Map<IList<BulkGrantInfoDTO>>(grantinfo);
                _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
                _maskingHelper.Mask<IList<BulkGrantInfoDTO>>(dto);
                return Request.CreateResponseMessage(dto);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileFetching });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

        }


        /// <summary>
        /// Gets a list of expense overrides
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("ExpenseOverrides")]
        [ResponseType(typeof(MetaData<IList<BulkExpenseOverrideDTO>>))]
        [Trace]
        public async Task<HttpResponseMessage> GetExpenseOverrides([FromUri] List<int> awardIds, [FromUri] List<int> optionIds)
        {
            try
            {
                var expenseOverrides = await _bulkAccountingUpdateService.GetExpenseOverrides(SessionVars.CompanyID, awardIds, optionIds);
                var dto = Mapper.Map<IList<BulkExpenseOverrideDTO>>(expenseOverrides);
                _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
                _maskingHelper.Mask<IList<BulkExpenseOverrideDTO>>(dto);
                return Request.CreateResponseMessage(dto);
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                Log.Error(ex, ErrorWhileFetching);
                errResult.GetErrorResult(new[] { ErrorWhileFetching });
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }
    }
}