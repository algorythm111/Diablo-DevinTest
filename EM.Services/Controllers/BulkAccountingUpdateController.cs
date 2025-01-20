using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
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

namespace EM.Services.Controllers
{
    [RoutePrefix("BulkAccountingUpdate")]
    [FeatureFlagEnabledFilter(FeatureCode.EnhancedAccounting)]
    public class BulkAccountingUpdateController : BaseController
    {
        private readonly MaskingHelper _maskingHelper;

        private readonly IBulkAccountingUpdateService _bulkAccountingUpdateService;

        public BulkAccountingUpdateController(
           IBulkAccountingUpdateService bulkAccountingUpdateService, MaskingHelper maskingHelper)
        {
            _bulkAccountingUpdateService = bulkAccountingUpdateService;
            _maskingHelper = maskingHelper;
        }

        // GET: GrantBulk
        [HttpGet]
        [Route("~/awardList")]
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

                // Performing Masking

                _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

                _maskingHelper.Mask<EquityHolderDTO>(awardDtos.Last().EquityHolder);
                _maskingHelper.Mask<EquityHolderInfoDTO>(awardDtos.Last().EquityHolder.EquityHolderInfo);
                _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(awardDtos.Last().EquityHolder.EquityHolderCompanyInfo);
            }
            var response = Request.CreateResponseMessage(awardDtos, totalCount);
            return response;
        }
        [HttpGet]
        [Route("~/experienceGroupList")]
        [ResponseType(typeof(MetaData<BulkAccountingDTO>))]
        [Trace]
        public BulkAccountingDTO GetExperienceGroup()
        {
            var experienceGroups = _bulkAccountingUpdateService.GetExperienceGroup(SessionVars.CompanyID);
            BulkAccountingDTO bulkAccountingDTO = new BulkAccountingDTO();
            bulkAccountingDTO.ExperienceGroups = experienceGroups;
            return bulkAccountingDTO;
        }
    }
}