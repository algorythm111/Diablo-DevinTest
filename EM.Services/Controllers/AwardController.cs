using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Users.Enums;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.DTO.Taxes;
using EM.DTO.Transactions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces;
using EM.DTO.GrantAttribute;
using EM.Services.Security;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.DTO.Equityholders;
using EM.DTO.Dividend;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.DomainServices;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("award")]
    public class AwardController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<AwardController>();
        private readonly IAwardRepository _awardRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IAwardValidationRepository _validationRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ITaxRepository _taxRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IUserRepository _userRepository;
        private readonly IGrantAttributeMappingRepository _grantAttributeMappingRepository;
        private readonly MaskingHelper _maskingHelper;
        private readonly IDividendRepository _dividendRepository;

        /// <summary>
        /// Default ctor for dependency injection
        /// </summary>
        /// <param name="awardRepository"></param>
        /// <param name="equityHolderRepository"></param>
        /// <param name="validationRepo"></param>
        /// <param name="transactionRepository"></param>
        /// <param name="taxRepository"></param>
        /// <param name="planRepository"></param>
        /// <param name="userRepository"></param>
        /// <param name="grantAttributeMappingRepository"></param>
        public AwardController(IAwardRepository awardRepository, IEquityHolderRepository equityHolderRepository, IAwardValidationRepository validationRepo, ITransactionRepository transactionRepository,
             ITaxRepository taxRepository, IPlanRepository planRepository, IUserRepository userRepository, IGrantAttributeMappingRepository grantAttributeMappingRepository, MaskingHelper maskingHelper, IDividendRepository dividendRepository)
        {
            _awardRepository = awardRepository;
            _equityHolderRepository = equityHolderRepository;
            _validationRepository = validationRepo;
            _transactionRepository = transactionRepository;
            _taxRepository = taxRepository;
            _planRepository = planRepository;
            _userRepository = userRepository;
            _grantAttributeMappingRepository = grantAttributeMappingRepository;
            _maskingHelper = maskingHelper;
            _dividendRepository = dividendRepository;
        }
        /// <summary>
        /// Gets every flavor of awards
        /// for paging we replace pagenum with grantsloaded and awardsloaded
        /// since we're "combining" the two tables for awards and grants we need to look at all the data when sorting. 
        /// that's a big performance hit for companies with huge amounts of data.
        /// instead of bringing all data and doing the "normal" paging and skipping pageSize*pageNum amount of data 
        /// we keep track of how many grants and how many awards are being loaded with each request and only skip
        /// awardLoaded from awardsTabel and grantLoaded from grants table.
        /// now we can just bring the sorted top pageSize data from each table combine and sort the combined data and return top pageSize
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("~/awards")]
        [ResponseType(typeof(MetaData<List<BaseAwardDTO>>))]
        [Trace]
        public HttpResponseMessage GetAllAwards(int pageSize, int grantsLoaded, int awardsLoaded, DateTime? asOfDate, [FromUri] string filters = "", [FromUri] string sort = null, [FromUri] bool loadAll = false)
        {
            var dataAsOfDate = asOfDate ?? DateTime.Now.Date;
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var optionsCount = _awardRepository.CountAllOptions(SessionVars.UserID, SessionVars.CompanyID, deserializedFilters);
            var rsCount = _awardRepository.CountAllRestrictedAwards(SessionVars.UserID, SessionVars.CompanyID, deserializedFilters);
            var totalCount = optionsCount + rsCount;
            var awardsAndOptions = _awardRepository.AwardAndOptionsList(SessionVars.UserID, SessionVars.CompanyID, pageSize, grantsLoaded, awardsLoaded,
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

        /// <summary>
        /// Gets all non-performance stock options
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options")]
        [ResponseType(typeof(MetaData<List<StockOptionDTO>>))]
        [Trace]
        public HttpResponseMessage GetOptions(int pageSize, int page, [FromUri] string filters = "", [FromUri] SortDTO sort = null, bool useFilterCount = false)
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var awards = _awardRepository.GetStockOptions(SessionVars.CompanyID, pageSize, page, deserializedFilters);
            var count = _awardRepository.CountOptions(SessionVars.CompanyID, deserializedFilters, useFilterCount);
            var dtos = Mapper.Map<List<StockOptionDTO>>(awards);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        private void VerifyAndUpdateVestingSchedule(IStockOption award)
        {
            if (!award.VestingSchedules.Any())
            {
                var verifiedSchedule = _awardRepository.VerifyAndUpdateVestingSchedule(award.Id, SessionVars.UserID, VestGrantType.StockOptions);

            }
        }

        /// <summary>
        /// Gets an individual option
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options/{id}")]
        [FieldLevelRestrictionFilter(typeof(IAwardRepository))]
        [ResponseType(typeof(StockOptionDTO))]
        [Trace]
        public HttpResponseMessage GetOption(int id)
        {
            var award = _awardRepository.GetStockOption(SessionVars.CompanyID, id);
            if (award == null) return GetPerformanceOption(id);
            if (!award.VestingSchedules.Any())
            {
                var verifiedSchedule = _awardRepository.VerifyAndUpdateVestingSchedule(id, SessionVars.UserID, VestGrantType.StockOptions);
                if (verifiedSchedule)
                {
                    award = _awardRepository.GetStockOption(SessionVars.CompanyID, id);
                    if (award == null) return GetPerformanceOption(id);
                }
            }
            var grantAttributes = _grantAttributeMappingRepository.GetAllOptionGrantAttributeLabels(SessionVars.CompanyID, id);
            var grantAttibutesDto = Mapper.Map<IList<GrantAttributeMappingDto>>(grantAttributes);

            HttpResponseMessage response;
            StockOptionDTO dto;

            switch (award.AwardType)
            {
                case AwardType.ISO:
                    dto = Mapper.Map<ISODTO>(award);
                    break;
                case AwardType.NQSO:
                    dto = Mapper.Map<NQSODTO>(award);
                    break;
                case AwardType.SSAR:
                    dto = Mapper.Map<SSARDTO>(award);
                    break;
                case AwardType.CSAR:
                    dto = Mapper.Map<CSARDTO>(award);
                    break;
                default:
                    dto = Mapper.Map<StockOptionDTO>(award);
                    break;
            }

            dto.GrantAttributes = grantAttibutesDto;

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolder.EquityHolderCompanyInfo);

            response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets list of mobility tax items for a stock option grant
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mobilitySetting"></param>
        /// <param name="isOptionGrant"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("options/{id}/mobilitytaxitems")]
        [FieldLevelRestrictionFilter(typeof(IAwardRepository))]
        [ResponseType(typeof(MetaData<List<MobilityTaxItemDTO>>))]
        [Trace]
        public HttpResponseMessage GetMobilityTaxItems([FromUri]int id, int mobilitySetting, bool isOptionGrant)
        {
            var mobilityTaxItems = _awardRepository.GetMobilityTaxItems(id, mobilitySetting, isOptionGrant);
            var dtos = Mapper.Map<List<MobilityTaxItemDTO>>(mobilityTaxItems);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<MobilityTaxItemDTO>>(dtos);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets all the exercises associated with a particular stock option grant
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options/{id}/exercises")]
        [ResponseType(typeof(MetaData<List<OptionExerciseDTO>>))]
        [Trace]
        public HttpResponseMessage GetExercisesForOption(int id)
        {
            var exercises = _transactionRepository.GetExercisesForGrant(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<OptionExerciseDTO>>(exercises);
            return Request.CreateResponseMessage(dtos);
        }

        [HttpGet]
        [Route("{id}/transfergrants")]
        [ResponseType(typeof(MetaData<List<TransferDetailsDTO>>))]
        [Trace]
        public HttpResponseMessage GetTransferGrants(int id)
        {
            var exercises = _transactionRepository.GetTransferGrantsForGrant(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<TransferDetailsDTO>>(exercises);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<TransferDetailsDTO>>(dtos);
            if (dtos.Any(dto => dto?.ChildGrants?.Any(grant => grant?.EquityHolder != null) == true))
                _maskingHelper.Mask<IList<EquityHolderDTO>>(dtos.SelectMany(dto => dto.ChildGrants).Select(grant => grant.EquityHolder).ToList());
            if (dtos.Any(dto => dto?.ParentGrant?.EquityHolder != null))
                _maskingHelper.Mask<IList<EquityHolderDTO>>(dtos.Select(dto => dto?.ParentGrant?.EquityHolder).Where(eh => eh != null).ToList());
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets a new transaction id for transfer creation process
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("newtransfertransactionid")]
        [ResponseType(typeof(TransferTransactionDTO))]
        [Trace]
        public HttpResponseMessage GetTransferTransactionId()
        {
            var transactionId = _awardRepository.GetNextTransactionId();
            var dto = new TransferTransactionDTO();
            dto.TransactionId = transactionId;
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Delete the entire transfer transaction based on id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("{id}/transfergrants")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTransferTransaction(int id)
        {
            var lstAward = _awardRepository.GetAwardListFromTransactionId(id, SessionVars.CompanyID);
            var awardIds = CheckChildeGrantCanDelete(lstAward);
            if (!string.IsNullOrEmpty(awardIds))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new SaveResult { Errors = new List<string> { $"There are Released/Exercised Shares for grant: {awardIds}" } });
            }
            var result = CleanupGeneratedData(lstAward);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Gets all the disqualifying dispositions for an iso
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{id}/transfergrants/transactionid")]
        [ResponseType(typeof(decimal))]
        [Trace]
        public HttpResponseMessage GetRelatedTransactionIdForChild(int id)
        {
            var transactionId = _awardRepository.GetTransactionIdFromGrantId(id,SessionVars.CompanyID);
            PrimitiveDTO dto = new PrimitiveDTO() { Value = transactionId };
            return Request.CreateResponse(HttpStatusCode.OK, dto);
        }

        /// <summary>
        /// Gets all the disqualifying dispositions for an iso
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options/{id}/isodd")]
        [ResponseType(typeof(MetaData<List<ISODisqualifyingDispositionDTO>>))]
        [Trace]
        public HttpResponseMessage GetISODisqualifyingDispositions(int id)
        {
            var isodds = _awardRepository.GetISODisqualifyingDispositions(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<ISODisqualifyingDispositionDTO>>(isodds);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Adds a new ISO disqualifying disposition for an ISO
        /// </summary>
        /// <param name="id">ID of the ISO</param>
        /// <param name="isodd">ISODD to create</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("options/{id}/isodd")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateISODisqualifyingDispositions(int id, ISODisqualifyingDispositionDTO isodd)
        {
            var award = _awardRepository.GetStockOption(SessionVars.CompanyID, id);
            if (award.AwardType != AwardType.ISO)

            {
                var errResult = new SaveResult();
                errResult.Errors.Add("Only ISO awards may have ISO disqualfiying dispositions");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var bo = Mapper.Map<ISODisqualifyingDisposition>(isodd);
            var result = ((ISO)award).AddDisqualifyingDisposition(bo, SessionVars.CompanyID, SessionVars.UserID, _awardRepository);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Updates an existing ISO disqualifying disposition for an ISO
        /// </summary>
        /// <param name="id">ID of the ISO</param>
        /// <param name="isodd">ISODD to create</param>
        /// <param name="isoddid">ID of the ISODD</param>
        /// <returns></returns> 
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("options/{id}/isodd/{isoddid}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateISODisqualifyingDispositions(int id, int isoddid, ISODisqualifyingDispositionDTO isodd)
        {
            var award = _awardRepository.GetStockOption(SessionVars.CompanyID, id);
            if (award.AwardType != AwardType.ISO)
            {
                var errResult = new SaveResult();
                errResult.Errors.Add("Only ISO awards may have ISO disqualfiying dispositions");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var bo = Mapper.Map<ISODisqualifyingDisposition>(isodd);
            var result = ((ISO)award).UpdateDisqualifyingDisposition(isoddid, bo, SessionVars.CompanyID, SessionVars.UserID, _awardRepository);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Deletes an existing ISO disqualifying disposition for an ISO
        /// </summary>
        /// <param name="id">ID of the ISO</param>
        /// <param name="isoddid">ID of the ISODD</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("options/{id}/isodd/{isoddid}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteISODisqualifyingDispositions(int id, int isoddid)
        {
            var result = _awardRepository.DeleteISODisqualifyingDisposition(isoddid);
            return ProcessResponse(result);
        }


        /// <summary>
        /// Splits an ISO into NQSO's and ISO's if required for IRS 422 rules
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("options/{id}/iso422adjust")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public HttpResponseMessage AdjustISO422(int id)
        {
            var msg = _awardRepository.ManualValidateAndAdjust422ISO(id, SessionVars.CompanyID, SessionVars.UserID);
            var returnObj = new PrimitiveDTO() { Value = msg };
            return Request.CreateResponse(returnObj);
        }

        /// <summary>
        /// Activates a pending option grant to include performance
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("options/{id}/activate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage ActivatePendingOption(int id)
        {
            var result = _awardRepository.ActivatePendingGrant(id, SessionVars.CompanyID, SessionVars.UserID, true);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Activates all pending option grants to include performance
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("options/activate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage ActivateAllPendingOptions()
        {
            var result = _awardRepository.ActivateAllPendingGrant(SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(result);
        }
        /// <summary>
        /// Get shares execisable for an award
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("{awardId:int}/sharesExercisable")]
        [ResponseType(typeof(decimal))]
        [Trace]
        public HttpResponseMessage GetExerciseableShares(int awardId, DateTime asOfDate)
        {
            var exerciseableShares = _awardRepository.GetExerciseableShares(awardId, asOfDate);
            var dto = new PrimitiveDTO() { Value = exerciseableShares };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        /// <summary>
        /// Updates an existing ISO stock option. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("options/iso/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateStockOptionISO(int id, ISODTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<ISO>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);

            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a new ISO stock option
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <param name="alsoValidateIRC422"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("options/iso")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateStockOptionISO(List<ISODTO> models, bool isValidateOnly = false, bool isCancelReplace = false, bool alsoValidateIRC422 = false)
        {
            var boList = Mapper.Map<List<ISO>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;

                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                if (alsoValidateIRC422 == false)
                {
                    // we want to set GrantIdModified only if we are not doing IRC 422 validation; Otherwise, it will link to an empty grant and causes errors
                    boList[0].GrantIdModified = grantIdModified;
                }
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForOptions(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);


            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;

                    // IRC 422 validation needed to be done first
                    if (alsoValidateIRC422)
                    {
                        var IRC422SaveResult = _validationRepository.Validate422ISOForNewISO(
                            SessionVars.CompanyID, SessionVars.UserID, bo);
                        if (IRC422SaveResult.Successful)
                        {
                            bo.Id = 0; // reset it to 0 since it was changed in the 422 validation
                            var validationResult = bo.Validate(_validationRepository);
                            if (!validationResult.IsValid)
                            {
                                masterResult.Errors.Add(validationResult.Errors.Any()
                                    ? validationResult.Errors[0].ToString()
                                    : "");
                                masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            }
                        }
                        else
                        {
                            masterResult.Errors.Add(IRC422SaveResult.Errors.Any() ? IRC422SaveResult.Errors[0] : "");
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                        }
                    }
                    else
                    {
                        var validationResult = bo.Validate(_validationRepository);
                        if (!validationResult.IsValid)
                        {
                            masterResult.Errors.Add(validationResult.Errors.Any()
                                ? validationResult.Errors[0].ToString()
                                : "");
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                        }
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;

                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                        SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                var award = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.ParentOptionId.ToInt());
                                VerifyAndUpdateVestingSchedule(award);

                                //Modifying vesting schedule after transfering to child grant.
                                var stockOptionData = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.OptionId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, stockOptionData.VestingScheduleId, stockOptionData.Id, VestGrantType.StockOptions);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);

                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }
            return ProcessResponse(masterResult);
        }

        [HttpGet]
        [Route("options/iso/{id}/validateIso422d")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public HttpResponseMessage ValidateISO422d(int id)
        {
            try
            {
                var isValid = _validationRepository.Validate422dISO(id);
                var returnObj = new PrimitiveDTO { Value = isValid };
                var response = Request.CreateResponse(returnObj);
                return response;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while validating ISO IRC 422(d) (GrantId = {GrantId})", id);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error while validating ISO IRC 422(d)");
            }

        }


        /// <summary>
        /// This api call will fetch the correct grant price for each iso dtos passed depending on grant date, planid and equityholder id
        /// and sets the new grant price
        /// </summary>
        /// <param name="models"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("iso/setgrantprice")]
        [ResponseType(typeof(ISaveIsoGrantPriceResult))]
        [Trace]
        public HttpResponseMessage SetIsoGrantPrice(List<ISODTO> models)
        {
            var saveResult = new SaveIsoGrantPriceResult();
            var grantPrices = new Dictionary<int, decimal>();
            var marketPrice = -1m;

            var first = models.First();
            marketPrice = _awardRepository.GetMarketPrice(first.PlanId, first.GrantDate);
            if (marketPrice < 0)
            {
                saveResult.Errors.Add($"Market price does not exists for the grant date {first.GrantDate:d}. Please add market price before you can continue");
                return ProcessResponse(saveResult);
            }

            models.Where(a => a.EquityHolder.EquityHolderCompanyInfo.Relationship.Equals("Employee"))
                .ToList()
                .ForEach(model =>
                {
                    var bo = Mapper.Map<ISO>(model);
                    bo.SetGrantPrice(_awardRepository, marketPrice);
                    grantPrices.Add(bo.EquityHolder.Id, bo.GrantPrice);
                });

            saveResult.GrantPrices = grantPrices;
            return ProcessResponse(saveResult);
        }



        /// <summary>
        /// Updates an existing NQSO stock option. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("options/nqso/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateStockOptionNQSO(int id, NQSODTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<NQSO>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a new NQSO stock option
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("options/nqso")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateStockOptionNQSO(List<NQSODTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<NQSO>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForOptions(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                var award = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.ParentOptionId.ToInt());
                                VerifyAndUpdateVestingSchedule(award);

                                //Modifying vesting schedule after transfering to child grant.
                                var stockOptionData = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.OptionId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, stockOptionData.VestingScheduleId, stockOptionData.Id, VestGrantType.StockOptions);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }
        
            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing SSAR stock option. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("options/ssar/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateStockOptionSSAR(int id, SSARDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<SSAR>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a new SSAR stock option
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("options/ssar")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateStockOptionSSAR(List<SSARDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<SSAR>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForOptions(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                var award = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.ParentOptionId.ToInt());
                                VerifyAndUpdateVestingSchedule(award);

                                //Modifying vesting schedule after transfering to child grant.
                                var stockOptionData = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.OptionId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, stockOptionData.VestingScheduleId, stockOptionData.Id, VestGrantType.StockOptions);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

        return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing CSAR stock option. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("options/csar/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateStockOptionCSAR(int id, CSARDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<CSAR>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a new CSAR stock option
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("options/csar")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateStockOptionCSAR(List<CSARDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<CSAR>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForOptions(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                var award = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.ParentOptionId.ToInt());
                                //var cancelResult = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, bo.TransferData.Cancellation);
                                VerifyAndUpdateVestingSchedule(award);

                                //Modifying vesting schedule after transfering to child grant.
                                var stockOptionData = _awardRepository.GetStockOption(SessionVars.CompanyID, bo.TransferData.OptionId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, stockOptionData.VestingScheduleId, stockOptionData.Id, VestGrantType.StockOptions);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Deletes an existing stock option. 
        /// </summary>
        /// <param name="id"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("options/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteStockOption(int id)
        {
            var lstAward = _awardRepository.GetAwardListFromTransactionId(0, SessionVars.CompanyID, id);
            ISaveResult masterResult = new SaveResult();

            var transerResult = CleanupGeneratedData(lstAward, true);
            masterResult.RecordsChanged += transerResult.RecordsChanged;
            if (transerResult.Errors.Any())
                masterResult.Errors.AddRange(transerResult.Errors);
            if (transerResult.Warnings.Any())
                masterResult.Warnings.AddRange(transerResult.Warnings);

            var award = _awardRepository.GetStockOption(SessionVars.CompanyID, id);
            var result = award.Delete(_awardRepository, SessionVars.CompanyID, SessionVars.UserID);

            result.RecordsChanged += masterResult.RecordsChanged;
            if (masterResult.Errors.Any())
                masterResult.Errors.AddRange(masterResult.Errors);
            if (masterResult.Warnings.Any())
                masterResult.Warnings.AddRange(masterResult.Warnings);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets cancellation details for a cancelled option
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("options/{id}/cancel")]
        [ResponseType(typeof(MetaData<List<StockOptionCancellation>>))]
        [Trace]
        public HttpResponseMessage GetOptionCancellationDetail(int id)
        {
            try
            {
                var cancelDetails = _awardRepository.GetStockOptionCancellationDetails(SessionVars.CompanyID, id);
                var response = Request.CreateResponseMessage(cancelDetails);
                return response;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error retrieveing cancellation records for grant ID {GrantId}", id);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error retrieveing cancellation records");
            }

        }

        /// <summary>
        /// Cancels an existing stock option. 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancelDate"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("options/{id}/cancel")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelStockOption(int id, [FromBody] DateTime cancelDate)
        {
            var award = _awardRepository.GetStockOption(SessionVars.CompanyID, id);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, cancelDate);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Cancels an existing stock option. 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("options/{id}/cancel")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelStockOption(int id, CancellationDTO dto)
        {
            var bo = Mapper.Map<Cancellation>(dto);
            var award = _awardRepository.GetStockOption(SessionVars.CompanyID, id);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, bo);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Gets all performance stock options
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("perfoptions")]
        [ResponseType(typeof(MetaData<PerformanceStockOptionDTO>))]
        [Trace]
        public HttpResponseMessage GetPerformanceOptions(int pageSize, int page, [FromUri] string filters = "", [FromUri] SortDTO sort = null, bool useFilterCount = false)
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var awards = _awardRepository.GetPerformanceStockOptions(SessionVars.CompanyID, pageSize, page, deserializedFilters);
            var count = _awardRepository.CountPerformanceOptions(SessionVars.CompanyID, deserializedFilters, useFilterCount);
            var dtos = Mapper.Map<List<PerformanceStockOptionDTO>>(awards);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Gets an individual performance option
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("perfoptions/{id}")]        
        [FieldLevelRestrictionFilter(typeof(IAwardRepository), EquityHolderFilterLevel.OptionGrant)]
        [ResponseType(typeof(PerformanceStockOptionDTO))]
        [Trace]
        public HttpResponseMessage GetPerformanceOption(int id)
        {
            var award = _awardRepository.GetPerformanceStockOption(SessionVars.CompanyID, id);
            if (!award.VestingSchedules.Any())
            {
                var verifiedSchedule = _awardRepository.VerifyAndUpdateVestingSchedule(id, SessionVars.UserID, VestGrantType.PerformanceStockOptions);
                if (verifiedSchedule)
                {
                    award = _awardRepository.GetPerformanceStockOption(SessionVars.CompanyID, id);
                }
            }
            var grantAttributes = _grantAttributeMappingRepository.GetAllOptionGrantAttributeLabels(SessionVars.CompanyID, id);
            var grantAttibutesDto = Mapper.Map<IList<GrantAttributeMappingDto>>(grantAttributes);

            HttpResponseMessage response;
            StockOptionDTO dto;

            switch (award.AwardType)
            {
                case AwardType.PNQ:
                    dto = Mapper.Map<PNQDTO>(award);
                    break;
                default:
                    dto = Mapper.Map<PerformanceStockOptionDTO>(award);
                    break;
            }
            dto.GrantAttributes = grantAttibutesDto;

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolder.EquityHolderCompanyInfo);

            response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Updates an existing performance stock option. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfoptions/pnq/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceStockOptionPNQ(int id, PNQDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<PNQ>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a new performance stock option
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfoptions/pnq")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceStockOptionPNQ(List<PNQDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<PNQ>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForOptions(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                var award = _awardRepository.GetPerformanceStockOption(SessionVars.CompanyID, bo.TransferData.ParentOptionId.ToInt());
                                VerifyAndUpdateVestingSchedule(award);

                                //Modifying vesting schedule after transfering to child grant.
                                var stockOptionData = _awardRepository.GetPerformanceStockOption(SessionVars.CompanyID, bo.TransferData.OptionId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, stockOptionData.VestingScheduleId, stockOptionData.Id, VestGrantType.PerformanceStockOptions);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Deletes an existing performance stock option. 
        /// </summary>
        /// <param name="id"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("perfoptions/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeletePerformanceStockOption(int id)
        {
            var lstAward = _awardRepository.GetAwardListFromTransactionId(0, SessionVars.CompanyID, id);
            ISaveResult masterResult = new SaveResult();

            var transerResult = CleanupGeneratedData(lstAward, true);
            masterResult.RecordsChanged += transerResult.RecordsChanged;
            if (transerResult.Errors.Any())
                masterResult.Errors.AddRange(transerResult.Errors);
            if (transerResult.Warnings.Any())
                masterResult.Warnings.AddRange(transerResult.Warnings);
            
            var result = _awardRepository.DeletePerformanceStockOption(SessionVars.CompanyID, id);

            result.RecordsChanged += masterResult.RecordsChanged;
            if (masterResult.Errors.Any())
                masterResult.Errors.AddRange(masterResult.Errors);
            if (masterResult.Warnings.Any())
                masterResult.Warnings.AddRange(masterResult.Warnings);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets cancellation details for a cancelled performance option
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("perfoptions/{id}/cancel")]
        [ResponseType(typeof(MetaData<List<StockOptionCancellation>>))]
        [Trace]
        public HttpResponseMessage GetPerformanceOptionCancellationDetail(int id)
        {
            try
            {
                var cancelDetails = _awardRepository.GetStockOptionCancellationDetails(SessionVars.CompanyID, id);
                var response = Request.CreateResponseMessage(cancelDetails);
                return response;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error retrieveing cancellation records for grant ID {GrantId}", id);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error retrieveing cancellation records");
            }
        }

        /// <summary>
        /// Cancels an existing performance stock option. 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancelDate"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfoptions/{id}/cancel")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelPerformanceStockOption(int id, [FromBody] DateTime cancelDate)
        {
            var award = _awardRepository.GetPerformanceStockOption(SessionVars.CompanyID, id);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, cancelDate);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Cancels an existing performance stock option. 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfoptions/{id}/cancel")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelPerformanceStockOption(int id, CancellationDTO dto)
        {
            var bo = Mapper.Map<Cancellation>(dto);
            var award = _awardRepository.GetPerformanceStockOption(SessionVars.CompanyID, id);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, bo);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Update Restricted Award cancellation Details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("rs/{id}/cancel/detail")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateAwardCancellationDetail(int id, BasicCancellationDTO dto)
        {
            var bo = Mapper.Map<BasicCancellation>(dto);
            var result = _awardRepository.UpdateAwardCancellationDetails(id, bo, SessionVars.UserID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Update Performance Restricted Award cancellation Details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("perfrs/{id}/cancel/detail")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceAwardCancellationDetail(int id, BasicCancellationDTO dto)
        {
            var bo = Mapper.Map<BasicCancellation>(dto);
            var result = _awardRepository.UpdateAwardCancellationDetails(id, bo, SessionVars.UserID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Update options and performance options cancellation Details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("option/{id}/cancel/detail")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateOptionsCancellationDetail(int id, BasicCancellationDTO dto)
        {
            var bo = Mapper.Map<BasicCancellation>(dto);
            var result = _awardRepository.UpdateOptionCancellationDetails(id, bo, SessionVars.UserID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Gets all non-performance restricted stock 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs")]
        [ResponseType(typeof(MetaData<RestrictedAwardDTO>))]
        [Trace]
        public HttpResponseMessage GetRestrictedAwards(int pageSize, int page, [FromUri] string filters = "", [FromUri] SortDTO sort = null, bool useFilterCount = false)
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var awards = _awardRepository.GetRestrictedAwards(SessionVars.CompanyID, pageSize, page, deserializedFilters);
            var count = _awardRepository.CountRestrictedAwards(SessionVars.CompanyID, deserializedFilters, useFilterCount);
            var dtos = Mapper.Map<List<RestrictedAwardDTO>>(awards);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }


        /// <summary>
        /// Activates a pending restricted award to include performance
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("rs/{id}/activate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage ActivatePendingRS(int id)
        {
            var result = _awardRepository.ActivatePendingRS(id, SessionVars.CompanyID, SessionVars.UserID, true);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Activates pending restricted awards.
        /// </summary>
        /// <param name="ids">Award ids to activate.</param>
        /// <returns></returns>
        [HttpPut]
        [Route("rs/activate")]
        [ResponseType(typeof(SaveResult[]))]
        [Trace]
        public HttpResponseMessage ActivatePendingRsAwards([FromBody] int[] ids)
        {
            if (ids == null || !ids.All(id => int.TryParse(id.ToString(), out _)))
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid award ids.");
            }
            var result = _awardRepository.ActivatePendingRsAwards(ids, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Activates all pending restricted awards to include performance
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("rs/activate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage ActivateAllPendingRS()
        {
            var result = _awardRepository.ActivateAllPendingRS(SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Gets an individual restricted award
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs/{id}")]
        [FieldLevelRestrictionFilter(typeof(IAwardRepository))]
        [ResponseType(typeof(RestrictedAwardDTO))]
        [Trace]
        public HttpResponseMessage GetRestrictedAward(int id)
        {
            var award = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, id);
            var grantAttributes = _grantAttributeMappingRepository.GetAllAwardGrantAttributeLabels(SessionVars.CompanyID, id);
            var grantAttibutesDto = Mapper.Map<IList<GrantAttributeMappingDto>>(grantAttributes);

            RestrictedAwardDTO dto;

            HttpResponseMessage response;
            switch (award.AwardType)
            {
                case AwardType.RSU:
                    dto = Mapper.Map<RSUDTO>(award);
                    break;
                case AwardType.RSP:
                    dto = Mapper.Map<RSPDTO>(award);
                    break;
                case AwardType.RSA:
                    dto = Mapper.Map<RSADTO>(award);
                    break;
                case AwardType.CRSU:
                    dto = Mapper.Map<CRSUDTO>(award);
                    break;
                case AwardType.PIU:
                    dto = Mapper.Map<PIUDTO>(award);
                    break;
                default:
                    dto = Mapper.Map<RestrictedAwardDTO>(award);
                    break;
            }
            dto.GrantAttributes = grantAttibutesDto;

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolder.EquityHolderCompanyInfo);

            response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets the DEU's for a restricted award
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs/{id}/deu")]
        [ResponseType(typeof(MetaData<List<DividendEquivalentDTO>>))]
        [Trace]
        public HttpResponseMessage GetDividendEquivalents(int id)
        {
            var deus = _awardRepository.GetDividendEquivalents(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<DividendEquivalentDTO>>(deus);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets the DEU cash accrued for a restricted award
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs/{id}/deuCashAccrued")]
        [ResponseType(typeof(MetaData<List<DividendEquivalentCashAccrued>>))]
        [Trace]
        public HttpResponseMessage GetDevidendEquivalentsCashAccrued(int id)
        {
            var deus = _awardRepository.GetDividendEquivalentsCashAccrued(SessionVars.CompanyID, id);
            return Request.CreateResponseMessage(deus);
        }


        /// <summary>
        /// Gets security transactions for a given award
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs/{id}/securitytransactions")]
        [ResponseType(typeof(MetaData<List<SecurityTransactionDTO>>))]
        [Trace]
        public HttpResponseMessage GetSecurityTransactions(int id)
        {
            var issues = _transactionRepository.GetSecurityTransactionsByAward(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<SecurityTransactionDTO>>(issues);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets the taxable event for a given award
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs/{id}/taxevent")]
        [ResponseType(typeof(MetaData<List<TaxableEventDTO>>))]
        [Trace]
        public HttpResponseMessage GetTaxableEvents(int id)
        {
            var taxEvents = _taxRepository.GetTaxEventsByAward(SessionVars.CompanyID, id);
            var dtos = Mapper.Map<List<TaxableEventDTO>>(taxEvents);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets PIU Repurchase events for a given award
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs/{id}/piuRepurchaseEvents")]
        [ResponseType(typeof(MetaData<List<PiuRepurchaseEventDTO>>))]
        [Trace]
        public HttpResponseMessage GetPiuRepurchaseEvents(int id)
        {
            List<PiuRepurchaseEvent> repurchaseEvents = _transactionRepository.GetPiuRepurchaseEventsByAward(SessionVars.CompanyID, id);
            List<PiuRepurchaseEventDTO> dtos = Mapper.Map<List<PiuRepurchaseEventDTO>>(repurchaseEvents);
            return Request.CreateResponseMessage(dtos);
        }


        /// <summary>
        /// Updates an existing RSU restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rs/rsu/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateRestrictedAwardRSU(int id, RSUDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<RSU>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a RSU restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rs/rsu")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateRestrictedAwardRSU(List<RSUDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<RSU>>(models);
            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                        {
                            bo.TransferData.RoleId = SessionVars.RoleID;
                            _dividendRepository.CancelTransferDEUs(SessionVars.CompanyID, bo.TransferData);
                        }
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var restrictedAwardData = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, restrictedAwardData.VestingScheduleId, restrictedAwardData.Id, VestGrantType.RestrictedAwards);

                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing RSA restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rs/rsa/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateRestrictedAwardRSA(int id, RSADTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<RSA>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a RSA restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rs/rsa")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateRestrictedAwardRSA(List<RSADTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<RSA>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var restrictedAwardData = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, restrictedAwardData.VestingScheduleId, restrictedAwardData.Id, VestGrantType.RestrictedAwards);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing RSP restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rs/rsp/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateRestrictedAwardRSP(int id, RSPDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<RSP>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a RSP restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rs/rsp")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateRestrictedAwardRSP(List<RSPDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<RSP>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var restrictedAwardData = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, restrictedAwardData.VestingScheduleId, restrictedAwardData.Id, VestGrantType.RestrictedAwards);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing CRSU restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rs/crsu/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateRestrictedAwardCRSU(int id, CRSUDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<CRSU>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a CRSU restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rs/crsu")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateRestrictedAwardCRSU(List<CRSUDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<CRSU>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                        {
                            bo.TransferData.RoleId = SessionVars.RoleID;
                            _dividendRepository.CancelTransferDEUs(SessionVars.CompanyID, bo.TransferData);
                        }
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var restrictedAwardData = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, restrictedAwardData.VestingScheduleId, restrictedAwardData.Id, VestGrantType.RestrictedAwards);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }


        /// <summary>
        /// Deletes an existing restricted award.
        /// </summary>
        /// <param name="id"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("rs/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteRestrictedAward(int id)
        {
            var lstAward = _awardRepository.GetAwardListFromTransactionId(0, SessionVars.CompanyID, id);
            ISaveResult masterResult = new SaveResult();
            
            var transerResult = CleanupGeneratedData(lstAward, true);
            masterResult.RecordsChanged += transerResult.RecordsChanged;
            if (transerResult.Errors.Any())
                masterResult.Errors.AddRange(transerResult.Errors);
            if (transerResult.Warnings.Any())
                masterResult.Warnings.AddRange(transerResult.Warnings);
            
            var award = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, id);
            var result = award.Delete(_awardRepository, SessionVars.CompanyID, id);

            result.RecordsChanged += masterResult.RecordsChanged;
            if (masterResult.Errors.Any())
                masterResult.Errors.AddRange(masterResult.Errors);
            if (masterResult.Warnings.Any())
                masterResult.Warnings.AddRange(masterResult.Warnings);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets cancellation details for a cancelled restricted awared
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("rs/{id}/cancel")]
        [ResponseType(typeof(MetaData<List<StockOptionCancellation>>))]
        [Trace]
        public HttpResponseMessage GetRestrictedAwardCancellationDetail(int id)
        {
            try
            {
                var cancelDetails = _awardRepository.GetRestrictedAwardCancellationDetails(SessionVars.CompanyID, id);
                var response = Request.CreateResponseMessage(cancelDetails);
                return response;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error retrieveing cancellation records for RS ID {AwardId}", id);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error retrieveing cancellation records");
            }
        }

        /// <summary>
        /// Cancels an existing restricted award. 
        /// </summary>
        /// <param name="id">Award ID</param>
        /// <param name="cancelDate">Date of cancellation</param>
        /// <param name="shares"># of shares to cancel</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rs/{id}/cancel/{shares}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelRestrictedAwarwd(int id, [FromBody] DateTime cancelDate, decimal shares)
        {
            var award = _awardRepository.GetRestrictedAwardForCancellation(SessionVars.CompanyID, id, cancelDate);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, cancelDate, shares);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Cancels an existing restricted award. 
        /// </summary>
        /// <param name="id">Award ID</param>
        /// <param name="dto">Cancellation details</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("rs/{id}/cancel")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelRestrictedAward(int id, CancellationDTO dto)
        {
            var bo = Mapper.Map<Cancellation>(dto);
            var award = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, id);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, bo);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// delete restricted award cancellation
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("rs/{id}/cancel/{cancellationId}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteRestrictedAwardCancellation(int id, int cancellationId)
        {
            var result = _awardRepository.DeleteAwardCancellation(id, cancellationId, SessionVars.UserID);
            return ProcessResponse(result);
        }


        /// <summary>
        /// delete performance award cancellation
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("perfrs/{id}/cancel/{cancellationId}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeletePerformanceAwardCancellation(int id, int cancellationId)
        {
            var result = _awardRepository.DeleteAwardCancellation(id, cancellationId, SessionVars.UserID);
            return ProcessResponse(result);
        }


        /// <summary>
        /// delete otion and performance option cancellation
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("options/{id}/cancel/{cancellationId}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteOptionCancellation(int id, int cancellationId)
        {
            var result = _awardRepository.DeleteOptionCancellation(id, cancellationId);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Gets profit interest units details 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("pi/piu/{id}")]
        [ResponseType(typeof(MetaData<List<PIUDTO>>))]
        [Trace]
        public HttpResponseMessage GetPIUDetails(int id)
        {
            try
            {
                var PIUDetails = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, id);
                var response = Request.CreateResponseMessage(Mapper.Map<PIUDTO>(PIUDetails));
                return response;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error retrieveing PIU details for ID {AwardId}", id);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error retrieveing PIU details");
            }
        }

        /// <summary>
        /// Saves time based profit interest units details 
        /// </summary>
        /// <param name="models">piu dto</param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("pi/piu")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateTimeBasedPIU(List<PIUDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<PIU>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var restrictedAwardData = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, restrictedAwardData.VestingScheduleId, restrictedAwardData.Id, VestGrantType.RestrictedAwards);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        private ISaveResult CleanupGeneratedData(List<IAward> awards, bool isDeleteGrant = false)
        {
            ISaveResult masterResult = new SaveResult(), transferResult = null, awardResult = null, recordResult = null;

            foreach (var award in awards)
            {
                transferResult = _awardRepository.DeleteTransferRecord(award.TransferData.TransferId ?? 0, SessionVars.CompanyID);

                if (transferResult.Successful)
                    masterResult.RecordsChanged += transferResult.RecordsChanged;
                else
                {
                    masterResult.Errors.Add((transferResult?.Errors.Any() ?? false) ? transferResult.Errors[0] : "");
                    masterResult.Warnings.Add((transferResult?.Warnings.Any() ?? false) ? transferResult.Warnings[0] : "");
                    return masterResult;
                }

                recordResult = _awardRepository.DeleteVestSegmentAtTrancheLevel(award.TransferData.TransferId ?? 0);
                if (recordResult.Successful)
                    masterResult.RecordsChanged += recordResult.RecordsChanged;
                else
                {
                    masterResult.Errors.Add(recordResult.Errors.Any() ? recordResult.Errors[0] : "");
                    masterResult.Warnings.Add(recordResult.Warnings.Any() ? recordResult.Warnings[0] : "");
                }
            }

            foreach (var award in awards.AsEnumerable().Reverse())
            {
                if (award.AwardType.IsPerformance())
                {
                    if (award is IPerformanceStockOption)
                    {
                        awardResult = _awardRepository.DeletePerformanceStockOption(award.CompanyId, award.Id);
                        if (!isDeleteGrant)
                            recordResult = _awardRepository.DeleteOptionCancellationByTranId((int)award.TransferData.ParentOptionId, award.TransferData.CancellationTranNumber ?? 0, SessionVars.UserID);
                    }
                    if (award is IPerformanceRestrictedAward)
                    {
                        awardResult = _awardRepository.DeletePerformanceRestrictedAward(award.CompanyId, award.Id);
                        if (!isDeleteGrant)
                            recordResult = _awardRepository.DeleteAwardCancellationByTranId((int)award.TransferData.ParentAwardId, award.TransferData.CancellationTranNumber ?? 0, SessionVars.UserID);
                    }
                }
                else
                {
                    if (award is IStockOption)
                    {
                        awardResult = _awardRepository.DeleteStockOption(award.CompanyId, award.Id);
                        if (!isDeleteGrant)
                            recordResult = _awardRepository.DeleteOptionCancellationByTranId((int)award.TransferData.ParentOptionId, award.TransferData.CancellationTranNumber ?? 0, SessionVars.UserID);
                    }
                    if (award is IRestrictedAward)
                    {
                        awardResult = _awardRepository.DeleteRestrictedAward(award.CompanyId, award.Id);
                        if (!isDeleteGrant)
                            recordResult = _awardRepository.DeleteAwardCancellationByTranId((int)award.TransferData.ParentAwardId, award.TransferData.CancellationTranNumber ?? 0, SessionVars.UserID);
                    }
                }

                if (awardResult != null && awardResult.Successful)
                    masterResult.RecordsChanged += awardResult.RecordsChanged;
                else
                {
                    masterResult.Errors.Add((awardResult?.Errors.Any() ?? false) ? awardResult.Errors[0] : "");
                    masterResult.Warnings.Add((awardResult?.Warnings.Any() ?? false) ? awardResult.Warnings[0] : "");
                }

                if (recordResult != null && recordResult.Successful)
                    masterResult.RecordsChanged += recordResult.RecordsChanged;
                else if (recordResult != null)
                {
                    masterResult.Errors.Add((recordResult?.Errors.Any() ?? false) ? recordResult.Errors[0] : "");
                    masterResult.Warnings.Add((recordResult?.Warnings.Any() ?? false) ? recordResult.Warnings[0] : "");
                }
            }
            return masterResult;
        }

        /// <summary>
        /// Updates an existing PIU award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("pi/piu/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTimeBasedPIU(int id, PIUDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<PIU>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Deletes an existing profit interest units 
        /// </summary>
        /// <param name="id"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("pi/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTimeBasedPIU(int id)
        {
            var lstAward = _awardRepository.GetAwardListFromTransactionId(0, SessionVars.CompanyID, id);
            ISaveResult masterResult = new SaveResult();
            
            var transerResult = CleanupGeneratedData(lstAward, true);
            masterResult.RecordsChanged += transerResult.RecordsChanged;
            if (transerResult.Errors.Any())
                masterResult.Errors.AddRange(transerResult.Errors);
            if (transerResult.Warnings.Any())
                masterResult.Warnings.AddRange(transerResult.Warnings);
            
            var award = _awardRepository.GetRestrictedAward(SessionVars.CompanyID, id);
            var result = award.Delete(_awardRepository, SessionVars.CompanyID, id);

            result.RecordsChanged += masterResult.RecordsChanged;
            if (masterResult.Errors.Any())
                masterResult.Errors.AddRange(masterResult.Errors);
            if (masterResult.Warnings.Any())
                masterResult.Warnings.AddRange(masterResult.Warnings);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// Saves performance based profit interest units details 
        /// </summary>
        /// <param name="models">ppiu dto</param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfpi/piu")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceBasedPIU(List<PPIUDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<PPIU>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var performanceAwardData = _awardRepository.GetPerformanceAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, performanceAwardData.VestingScheduleId, performanceAwardData.Id, VestGrantType.PerformanceRestrictedAwards);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }


        /// <summary>
        /// Updates an existing performance based PIU. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfpi/piu/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceBasedPIU(int id, PPIUDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<PPIU>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }


        /// <summary>
        /// Deletes an existing perfomance based profit interest units 
        /// </summary>
        /// <param name="id"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("perfpi/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeletePerformanceBasedPIU(int id)
        {
            var lstAward = _awardRepository.GetAwardListFromTransactionId(0, SessionVars.CompanyID, id);
            ISaveResult masterResult = new SaveResult();
            
            var transerResult = CleanupGeneratedData(lstAward, true);
            masterResult.RecordsChanged += transerResult.RecordsChanged;
            if (transerResult.Errors.Any())
                masterResult.Errors.AddRange(transerResult.Errors);
            if (transerResult.Warnings.Any())
                masterResult.Warnings.AddRange(transerResult.Warnings);
            
            var award = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, id);
            var result = award.Delete(_awardRepository, SessionVars.CompanyID, SessionVars.UserID);

            result.RecordsChanged += masterResult.RecordsChanged;
            if (masterResult.Errors.Any())
                masterResult.Errors.AddRange(masterResult.Errors);
            if (masterResult.Warnings.Any())
                masterResult.Warnings.AddRange(masterResult.Warnings);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }


        /// <summary>
        /// Gets all performance restricted stock 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("perfrs")]
        [ResponseType(typeof(MetaData<PerformanceRestrictedAwardDTO>))]
        [Trace]
        public HttpResponseMessage GetPerformanceAwards(int pageSize, int page, [FromUri] string filters = "", [FromUri] SortDTO sort = null, bool useFilterCount = false)
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var awards = _awardRepository.GetPerformanceRestrictedAwards(SessionVars.CompanyID, pageSize, page, deserializedFilters, sort?.SortColumn, sort?.SortDescending ?? false);
            var count = _awardRepository.CountPerformanceRestrictedAwards(SessionVars.CompanyID, deserializedFilters, useFilterCount);
            var dtos = Mapper.Map<List<PerformanceRestrictedAwardDTO>>(awards);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Gets awards outstanding share for a specific grant on a specific date
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("outstanding/awards/{awardId}")]
        [ResponseType(typeof(string))]
        [Trace]
        public HttpResponseMessage GetAwardSharesOutstanding(int awardId, DateTime asOfDate)
        {
            decimal sharesOutstanding = _awardRepository.GetAwardSharesOutstandingOnDate(SessionVars.CompanyID, awardId, asOfDate);
            var dto = new PrimitiveDTO { Value = sharesOutstanding };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }
        /// <summary>
        /// Gets outstanding share for a specific grant on a specific date
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("outstanding/options/{awardId}")]
        [ResponseType(typeof(string))]
        [Trace]
        public HttpResponseMessage GetOptionsSharesOutstanding(int awardId, DateTime asOfDate)
        {
            decimal sharesOutstanding = _awardRepository.GetOptionsSharesOutstandingOnDate(SessionVars.CompanyID, awardId, asOfDate);
            var dto = new PrimitiveDTO { Value = sharesOutstanding };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        /// <summary>
        /// Gets an individual performance restricted award
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("perfrs/{id}")]
        [FieldLevelRestrictionFilter(typeof(IAwardRepository))]
        [ResponseType(typeof(PerformanceRestrictedAwardDTO))]
        [Trace]
        public HttpResponseMessage GetPerformanceAward(int id)
        {
            var award = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, id);
            var grantAttributes = _grantAttributeMappingRepository.GetAllAwardGrantAttributeLabels(SessionVars.CompanyID, id);
            var grantAttibutesDto = Mapper.Map<IList<GrantAttributeMappingDto>>(grantAttributes);

            RestrictedAwardDTO dto;
            HttpResponseMessage response;

            switch (award.AwardType)
            {
                case AwardType.CPSUB:
                    dto = Mapper.Map<CPSUBDTO>(award);
                    break;
                case AwardType.CPSUM:
                    dto = Mapper.Map<CPSUMDTO>(award);
                    break;
                case AwardType.PSSB:
                    dto = Mapper.Map<PSSBDTO>(award);
                    break;
                case AwardType.PSSM:
                    dto = Mapper.Map<PSSMDTO>(award);
                    break;
                case AwardType.PSUB:
                    dto = Mapper.Map<PSUBDTO>(award);
                    break;
                case AwardType.PSUM:
                    dto = Mapper.Map<PSUMDTO>(award);
                    break;
                case AwardType.PIU:
                    dto = Mapper.Map<PPIUDTO>(award);
                    break;
                default:
                    dto = Mapper.Map<PerformanceRestrictedAwardDTO>(award);
                    break;
            }
            dto.GrantAttributes = grantAttibutesDto;

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolder.EquityHolderCompanyInfo);

            response = Request.CreateResponse(dto);
            return response;
        }


        /// <summary>
        /// Updates an existing CPSUB performance restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfrs/cpsub/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceRestrictedAwardCPSUB(int id, CPSUBDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<CPSUB>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a CPSUB performance restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfrs/cpsub")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceRestrictedAwardCPSUB(List<CPSUBDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<CPSUB>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                        {
                            bo.TransferData.RoleId = SessionVars.RoleID;
                            _dividendRepository.CancelTransferDEUs(SessionVars.CompanyID, bo.TransferData);
                        }
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var performanceRestrictedAwardData = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, performanceRestrictedAwardData.VestingScheduleId, performanceRestrictedAwardData.Id, VestGrantType.PerformanceRestrictedAwards);
                            }
                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing CPSUM performance restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfrs/cpsum/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceRestrictedAwardCPSUM(int id, CPSUMDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<CPSUM>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a CPSUM performance restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfrs/cpsum")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceRestrictedAwardCPSUM(List<CPSUMDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<CPSUM>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                        {
                            bo.TransferData.RoleId = SessionVars.RoleID;
                            _dividendRepository.CancelTransferDEUs(SessionVars.CompanyID, bo.TransferData);
                        }
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var performanceRestrictedAwardData = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, performanceRestrictedAwardData.VestingScheduleId, performanceRestrictedAwardData.Id, VestGrantType.PerformanceRestrictedAwards);
                            }

                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing PSSB performance restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfrs/pssb/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceRestrictedAwardPSSB(int id, PSSBDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<PSSB>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a PSSB performance restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfrs/pssb")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceRestrictedAwardPSSB(List<PSSBDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<PSSB>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var performanceRestrictedAwardData = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, performanceRestrictedAwardData.VestingScheduleId, performanceRestrictedAwardData.Id, VestGrantType.PerformanceRestrictedAwards);
                            }

                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing PSSM performance restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfrs/pssm/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceRestrictedAwardPSSM(int id, PSSMDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<PSSM>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a PSSM performance restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfrs/pssm")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceRestrictedAwardPSSM(List<PSSMDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<PSSM>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                            bo.TransferData.RoleId = SessionVars.RoleID;
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var performanceRestrictedAwardData = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, performanceRestrictedAwardData.VestingScheduleId, performanceRestrictedAwardData.Id, VestGrantType.PerformanceRestrictedAwards);
                            }

                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing PSUB performance restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfrs/psub/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceRestrictedAwardPSUB(int id, PSUBDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<PSUB>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a PSUB performance restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfrs/psub")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceRestrictedAwardPSUB(List<PSUBDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<PSUB>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                        {
                            bo.TransferData.RoleId = SessionVars.RoleID;
                            _dividendRepository.CancelTransferDEUs(SessionVars.CompanyID, bo.TransferData);
                        }
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var performanceRestrictedAwardData = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, performanceRestrictedAwardData.VestingScheduleId, performanceRestrictedAwardData.Id, VestGrantType.PerformanceRestrictedAwards);
                            }

                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }

                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Updates an existing PSUM performance restricted award. Partial updates are unsupported.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfrs/psum/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceRestrictedAwardPSUM(int id, PSUMDTO model)
        {
            var equityholder = _equityHolderRepository.FindById(model.EquityHolder.Id, SessionVars.CompanyID.ToInt(), DateTime.Now);
            model.EquityHolder = Mapper.Map<EquityHolderDTO>(equityholder);

            var bo = Mapper.Map<PSUM>(model);
            var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID, SessionVars.CompanyID);
            return ProcessResponse(result);
        }

        /// <summary>
        /// Creates a PSUM performance restricted award
        /// </summary>
        /// <param name="models"></param>
        /// <param name="isValidateOnly"></param>
        /// <param name="isCancelReplace"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfrs/psum")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceRestrictedAwardPSUM(List<PSUMDTO> models, bool isValidateOnly = false, bool isCancelReplace = false)
        {
            var boList = Mapper.Map<List<PSUM>>(models);

            ISaveResult masterResult;
            if (isCancelReplace)
            {
                var grantIdModified = boList[0].Id;
                masterResult = CheckIfOriginalGrantCancelled(grantIdModified, boList[0].GrantTypeModified);
                if (!masterResult.Successful) return ProcessResponse(masterResult);
                boList[0].GrantIdModified = grantIdModified;
                boList[0].Id = 0; //set Id to 0 to treat it as a new grant
            }

            masterResult = CheckEnoughSharesForRS(boList);
            if (!masterResult.Successful) return ProcessResponse(masterResult);

            if (isValidateOnly)
            {
                foreach (var bo in boList)
                {
                    bo.CompanyId = SessionVars.CompanyID;
                    var validationResult = bo.Validate(_validationRepository);
                    if (!validationResult.IsValid)
                    {
                        masterResult.Errors.Add(validationResult.Errors.Any()
                            ? validationResult.Errors[0].ToString()
                            : "");
                        masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                    }
                }
            }
            else
            {
                var isSkip = false;
                foreach (var bo in boList)
                {
                    //Skip the grant for transfer process if any of the previous grant with same transaction id failed
                    isSkip = bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString());
                    if (!isSkip)
                    {
                        if (bo.TransferData != null)
                        {
                            bo.TransferData.RoleId = SessionVars.RoleID;
                            _dividendRepository.CancelTransferDEUs(SessionVars.CompanyID, bo.TransferData);
                        }
                        var result = bo.Save(_awardRepository, _validationRepository, _planRepository, SessionVars.UserID,
                            SessionVars.CompanyID);

                        if (result.Successful)
                        {
                            if (bo.TransferData != null)
                            {
                                //Modifying vesting schedule after transfering to child grant.
                                var performanceRestrictedAwardData = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, bo.TransferData.AwardId.ToInt());
                                UpdateShareAtTrancheLevel(bo.TransferData, performanceRestrictedAwardData.VestingScheduleId, performanceRestrictedAwardData.Id, VestGrantType.PerformanceRestrictedAwards);
                            }

                            masterResult.Messages.Add("");
                            masterResult.CreatedIds.Add(result.CreatedIds[0]);
                        }
                        else
                        {
                            if (result.Errors.Any())
                                masterResult.Errors.Add(result.Errors[0]);
                            if (bo.TransferData != null && masterResult.Errors.Any())
                            {
                                result.Warnings.Add(bo.TransferData.TransactionId.ToString());
                                var updatedErrors = new List<string>();
                                foreach (var error in masterResult.Errors)
                                {
                                    updatedErrors.Add(error.Contains("Grant date") ? error.Replace("Grant date", "Transfer date") : error);
                                }
                                masterResult.Errors = updatedErrors;
                            }
                            masterResult.CreatedIds.Add(bo.EquityHolder.Id);
                            masterResult.Warnings.Add(result.Warnings.Any() ? result.Warnings[0] : "");
                            if (bo.TransferData != null && masterResult.Warnings.Contains(bo.TransferData.TransactionId.ToString()))
                            {
                                // Check in DB if any child addedd for same TransactionId than cleanup data for that child
                                var lstAward = _awardRepository.GetAwardListFromTransactionId(bo.TransferData.TransactionId, SessionVars.CompanyID);
                                CleanupGeneratedData(lstAward);
                            }
                        }
                        masterResult.RecordsChanged += result.RecordsChanged;
                    }
                }
            }

            return ProcessResponse(masterResult);
        }

        /// <summary>
        /// Deletes an existing performance restricted award.
        /// </summary>
        /// <param name="id"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("perfrs/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeletePerformanceRestrictedAward(int id)
        {
            var lstAward = _awardRepository.GetAwardListFromTransactionId(0, SessionVars.CompanyID, id);
            ISaveResult masterResult = new SaveResult();
            
            var transerResult = CleanupGeneratedData(lstAward, true);
            masterResult.RecordsChanged += transerResult.RecordsChanged;
            if (transerResult.Errors.Any())
                masterResult.Errors.AddRange(transerResult.Errors);
            if (transerResult.Warnings.Any())
                masterResult.Warnings.AddRange(transerResult.Warnings);
            
            var award = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, id);
            var result = award.Delete(_awardRepository, SessionVars.CompanyID, SessionVars.UserID);

            result.RecordsChanged += masterResult.RecordsChanged;
            if (masterResult.Errors.Any())
                masterResult.Errors.AddRange(masterResult.Errors);
            if (masterResult.Warnings.Any())
                masterResult.Warnings.AddRange(masterResult.Warnings);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Gets cancellation details for a cancelled performance restricted awared
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("perfrs/{id}/cancel")]
        [ResponseType(typeof(MetaData<List<StockOptionCancellation>>))]
        [Trace]
        public HttpResponseMessage GetPerformanceRestrictedAwardCancellationDetail(int id)
        {
            try
            {
                var cancelDetails = _awardRepository.GetRestrictedAwardCancellationDetails(SessionVars.CompanyID, id);
                var response = Request.CreateResponseMessage(cancelDetails);
                return response;
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error retrieveing cancellation records for RS ID {AwardId}", id);
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Error retrieveing cancellation records");
            }
        }

        /// <summary>
        /// Cancels an existing performance restricted award. 
        /// </summary>
        /// <param name="id">Award ID</param>
        /// <param name="cancelDate">Date of Cancel</param>
        /// <param name="shares"># of shares to cancel</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfrs/{id}/cancel/{shares}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelPerformanceRestrictedAward(int id, [FromBody] DateTime cancelDate, decimal shares)
        {
            var award = _awardRepository.GetPerformanceRestrictedAwardForCancellation(SessionVars.CompanyID, id, cancelDate);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, cancelDate, shares);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Cancels an existing performance restricted award. 
        /// </summary>
        /// <param name="id">Award ID</param>
        /// <param name="dto">Cancellation details</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfrs/{id}/cancel")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CancelPerformanceRestrictedAward(int id, CancellationDTO dto)
        {
            var bo = Mapper.Map<Cancellation>(dto);
            var award = _awardRepository.GetPerformanceRestrictedAward(SessionVars.CompanyID, id);
            var result = award.Cancel(_awardRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, bo);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;

        }

        /// <summary>
        /// Gets award options
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("awardoptions")]
        [ResponseType(typeof(AwardOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetAwardOptions()
        {
            var options = _awardRepository.GetAwardOptions(SessionVars.CompanyID);
            var dtos = Mapper.Map<AwardOptionsDTO>(options);
            return Request.CreateResponse(dtos);
        }


        /// <summary>
        /// Gets a count of options that are expiring within a given time range
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("options/count/expiring")]
        [ResponseType(typeof(MetaData<string>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetExpiringOptionsCount(DateTime? startDate = null, DateTime? endDate = null)
        {
            DateTime searchStart = startDate ?? DateTime.MinValue;
            DateTime searchEnd = endDate ?? DateTime.Now;
            var count = _awardRepository.GetExpiringOptionsCount(SessionVars.CompanyID, searchStart, searchEnd);
            return Request.CreateResponseMessage(count.ToString());
        }

        /// <summary>
        /// Gets a count of RS awards that are vesting within a given time range
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("rs/count/vesting")]
        [ResponseType(typeof(MetaData<string>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetVestingAwardsCount(DateTime? startDate = null, DateTime? endDate = null)
        {
            DateTime searchStart = startDate ?? DateTime.MinValue;
            DateTime searchEnd = endDate ?? DateTime.Now;
            var count = _awardRepository.GetVestingAwardsCount(SessionVars.CompanyID, searchStart, searchEnd);
            return Request.CreateResponseMessage(count.ToString());
        }

        /// <summary>
        /// get a list of performance cycle parameters
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("perfcycles")]
        [ResponseType(typeof(MetaData<List<PerformanceCycleParameterDTO>>))]
        [Trace]
        public HttpResponseMessage GetPerformanceCycleParameters()
        {
            var perfcycles = _awardRepository.GetPerformanceCycleParameters(SessionVars.CompanyID);
            var dto = Mapper.Map<List<PerformanceCycleParameterDTO>>(perfcycles);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        [HttpGet]
        [Route("perfcycles/hybridmetrices")]
        [ResponseType(typeof(MetaData<List<PerformanceMetricSegmentDTO>>))]
        [Trace]
        public HttpResponseMessage GetHybridMetrices()
        {
            var metrices = _awardRepository.GetHybridMetrices(SessionVars.CompanyID);
            var dto = Mapper.Map<List<PerformanceMetricSegmentDTO>>(metrices);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// create a new performance cycle paramter
        /// </summary>
        /// <param name="perfcycleDTO">perfcycleDTO to create</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("perfcycles")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreatePerformanceCycleParameter(PerformanceCycleParameterDTO perfcycleDTO)
        {
            PerformanceCycleParameter perfcycle;
            try
            {
                perfcycle = Mapper.Map<PerformanceCycleParameter>(perfcycleDTO);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map performance cycle parameter DTO");
                var errResult = new SaveResult();
                errResult.AddError("Error during saving due to invalid fields");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = perfcycle.Save(_awardRepository, _validationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return !result.Successful ? CreateErrorResponse(result.Errors.ToList()) : Request.CreateResponse(HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Update a new performance cycle paramter
        /// </summary>
        /// <param name="perfcycleDTO">perfcycleDTO to update</param>
        /// <param name="id">Id of the perfcycle </param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("perfcycles/{id}/detail")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceCycleParameter(PerformanceCycleParameterDTO perfcycleDTO, int id)
        {
            PerformanceCycleParameter perfcycle;
            try
            {
                perfcycle = Mapper.Map<PerformanceCycleParameter>(perfcycleDTO);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map performance cycle parameter DTO");
                var errResult = new SaveResult();
                errResult.AddError("Error during saving due to invalid fields");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = perfcycle.Save(_awardRepository, _validationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return !result.Successful ? CreateErrorResponse(result.Errors.ToList()) : Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// delete a performance cycle parameter
        /// </summary>
        /// <param name="id">id of the performance cycle paramter deleted</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpDelete]
        [Route("perfcycles/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeletePerformanceCycleParameter(int id)
        {
            var result = _awardRepository.DeletePerformanceCycleParameter(SessionVars.CompanyID, id);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// get a performance cycle parameter
        /// </summary>
        /// <param name="id">id of the performance cycle paramter</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("perfcycles/{id}")]
        [ResponseType(typeof(PerformanceCycleParameterDTO))]
        [Trace]
        public HttpResponseMessage GetPerformanceCycleParameter(int id)
        {
            var perfcycle = _awardRepository.GetPerformanceCycleParameter(SessionVars.CompanyID, id);
            var dto = Mapper.Map<PerformanceCycleParameterDTO>(perfcycle);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// get a list of stock option plans for performance cycle parameter
        /// </summary>
        /// <returns>
        /// directionary as key-value pairs
        /// </returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("perfcycles/plans")]
        [ResponseType(typeof(Dictionary<int, string>))]
        [Trace]
        public HttpResponseMessage GetStockOptionPlansForCycle()
        {
            var plans = _awardRepository.GetStockOptionPlansForCycle(SessionVars.CompanyID);
            var response = Request.CreateResponse(plans);
            return response;
        }

        /// <summary>
        /// Modify Vesting Schedule
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("vestingschedules/modify")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage ModifyVestingSchedule(VestingScheduleDTO dto)
        {
            VestingSchedule vestingSchedule;
            try
            {
                vestingSchedule = Mapper.Map<VestingSchedule>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping DTO to Vesting Schedule Domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping DTO to Vesting Schedule Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            var result = vestingSchedule.ModifyVestingSchedule(_awardRepository, SessionVars.CompanyID, SessionVars.UserID);
            if (result.Successful && vestingSchedule.GrantType == VestGrantType.StockOptions)
            {
                var msg = _awardRepository.ISO422AutoAdjustment(vestingSchedule.AwardId, SessionVars.CompanyID,
                    SessionVars.UserID);
                if (msg.ToUpper() == "ISO" || msg.ToUpper() == "NQSO")
                {
                    result.Warnings.Add("IRC 422(d) non - compliance detected.");
                }
            }

            return ProcessResponse(result);
        }

        /// <summary>
        /// Add new Vesting Schedule
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("vestingschedules/add")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateNewVestingSchedule(VestingScheduleDTO dto)
        {
            VestingSchedule vestingSchedule;
            try
            {
                vestingSchedule = Mapper.Map<VestingSchedule>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping DTO to Vesting Schedule Domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping DTO to Vesting Schedule Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            var result = vestingSchedule.CreateNewVestingSchedule(_awardRepository, _validationRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            if (result.Successful && vestingSchedule.GrantType == VestGrantType.StockOptions)
            {
                var msg = _awardRepository.ISO422AutoAdjustment(vestingSchedule.AwardId, SessionVars.CompanyID,
                    SessionVars.UserID);
                if (msg.ToUpper() == "ISO" || msg.ToUpper() == "NQSO")
                {
                    result.Warnings.Add("IRC 422(d) non - compliance detected.");
                }
            }
            return ProcessResponse(result);
        }


        /// <summary>
        /// Deletes a vesting schddule
        /// </summary>
        /// <param name="id">ID of the ISO</param>
        /// <param name="asOf">Vesting schedule ASOF date</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("vestingschedules/{id}/vestingschedule")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteVestingSchedule(int id, DateTime asOf)
        {
            var result = _awardRepository.DeleteVestingSchedule(id, asOf, SessionVars.UserID);
            return ProcessResponse(result);
        }


        /// <summary>
        /// Gets a list of available vesting templates for this company
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("vestingtemplates")]
        [ResponseType(typeof(MetaData<List<VestingTemplateDTO>>))]
        [Trace]
        public HttpResponseMessage GetVestingTemplates()
        {
            var templates = _awardRepository.GetVestingTemplates(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<VestingTemplateDTO>>(templates);
            return Request.CreateResponseMessage(dtos);

        }

        /// <summary>
        /// Delete a Vesting Template
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("vestingtemplates/{vestingtemplatId}/vestingtemplate")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteVestingTemplate(int vestingtemplatId)
        {
            var result = _awardRepository.DeleteVestingTemplate(vestingtemplatId, SessionVars.CompanyID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Gets options for vesting templates
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("vestingtemplates/options")]
        [ResponseType(typeof(VestingTemplateOptionDTO))]
        [Trace]
        public HttpResponseMessage GetVestingTemplateOptions()
        {
            var option = _awardRepository.GetVestingTemplateOptions();
            var dtos = Mapper.Map<VestingTemplateOptionDTO>(option);
            return Request.CreateResponseMessage(dtos);
        }


        /// <summary>
        /// Get vesting template by vesting temaplate id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("vestingtemplates/detail/{vestingTemplateId:int}")]
        [ResponseType(typeof(VestingTemplateDTO))]
        [Trace]
        public HttpResponseMessage GetVestingTemplateDetail(int vestingTemplateId)
        {
            var template = _awardRepository.GetVestingTemplateDetail(SessionVars.CompanyID, vestingTemplateId);
            var dtos = Mapper.Map<VestingTemplateDTO>(template);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Save Vesting template
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("vestingtemplates/save")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SaveVestingTemplateChanges(VestingTemplateDTO dto, bool recalculate)
        {
            VestingTemplate vestingTemplate;
            try
            {
                vestingTemplate = Mapper.Map<VestingTemplate>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping DTO to Vesting Template Domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping DTO to Vesting Template Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = vestingTemplate.Save(_awardRepository, _validationRepository, SessionVars.CompanyID,
                SessionVars.UserID, SessionVars.RoleID, SessionVars.EquityHolderID, recalculate);

            return ProcessResponse(result);
        }


        /// <summary>
        /// get share balance for awards based on cancellation date
        /// </summary>
        /// <param name="cancellationDate"></param>
        /// <param name="awardId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("cancellation/availablesharestocancel")]
        [ResponseType(typeof(decimal))]
        [Trace]
        public HttpResponseMessage GetAvailableSharesToCancelForAwards(DateTime? cancellationDate, int awardId)
        {
            var availableShares = cancellationDate.HasValue
                ? _awardRepository.GetAvailableSharesToCancelForAwards(awardId, cancellationDate.GetValueOrDefault())
                : 0;
            var dto = new PrimitiveDTO { Value = availableShares };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }


        #region reset banking event for performance banking records

        /// <summary>
        /// Get processed banking events for the selected company
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("bankingevents")]
        [ResponseType(typeof(List<ProcessedBankingEventDTO>))]
        [Trace]
        public HttpResponseMessage GetProcessedBankingEvents()
        {
            _awardRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var bankingEvents = _awardRepository.GetProcessedBankingCycles(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ProcessedBankingEventDTO>>(bankingEvents);

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            foreach (var dto in dtos)
            {
                _maskingHelper.Mask<ProcessedBankingEventDTO>(dto);
            }

            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Reset performance banking event
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("bankingevents/reset")]
        [ResponseType(typeof(SaveBankingResetResult))]
        [Trace]
        public HttpResponseMessage ResetPerformanceBankingEvent(List<ProcessedBankingEventDTO> dtos)
        {
            List<ProcessedBankingEvent> processedEvents;
            try
            {
                processedEvents = Mapper.Map<List<ProcessedBankingEvent>>(dtos);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping DTO to Banking Event Domain.");
                var errResult = new SaveBankingResetResult();
                errResult.Errors.Add("Error while mapping DTO to Banking Event Domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = _awardRepository.ResetPerformanceBankingEvent(SessionVars.CompanyID, SessionVars.UserID, processedEvents);
            return ProcessResponse(result);
        }
        #endregion reset banking event for performance banking records

        #region reset incremental true up event for piu performance banking records

        /// <summary>
        /// Get processed incremental true up events for the selected company
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("performanceTrueUpEvents")]
        [ResponseType(typeof(List<ProcessedPerformanceTrueUpEventDTO>))]
        [Trace]
        public HttpResponseMessage GetProcessedTrueUpEvents()
        {
            _awardRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var processedTrueUpEvents = _awardRepository.GetProcessedTrueUpEvents(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ProcessedPerformanceTrueUpEventDTO>>(processedTrueUpEvents);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Reset incremental true up event
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("performanceTrueUpEvents/reset")]
        [ResponseType(typeof(SaveBankingResetResult))]
        [Trace]
        public HttpResponseMessage ResetTrueUpEvent(List<int> vestingScheduleIds)
        {
            var result = _awardRepository.ResetTrueUpEvent(SessionVars.CompanyID, SessionVars.UserID, vestingScheduleIds);
            return ProcessResponse(result);
        }
        #endregion reset banking event for performance banking records


        #region pnq vesting events
        /// <summary>
        /// this function returns pnq vesting events
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("pnqvestingevents")]
        [ResponseType(typeof(MetaData<PerformanceStockOptionDTO>))]
        [Trace]
        public HttpResponseMessage GetPnqVestedEvents(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            _awardRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var pnqEvents = _awardRepository.GetPerformanceStockOptionVestedEvents(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _awardRepository.CountPerformanceStockOptionVestedEvents(SessionVars.CompanyID, deserializedFilters);

            var dtos = Mapper.Map<List<PerformanceStockOptionDTO>>(pnqEvents);

            // Performing Masking

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());

            foreach (var dto in dtos)
            {
                _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            }



            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Reset performance banking event
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("pnqvestingevents/reset")]
        [ResponseType(typeof(SaveBankingResetResult))]
        [Trace]
        public HttpResponseMessage ResetPnqVestedEvent(List<int> pnqIds)
        {
            var result = _awardRepository.ResetPnqVestedEvents(SessionVars.CompanyID, SessionVars.UserID, pnqIds);
            return ProcessResponse(result);
        }

        #region Update vesting schedule

        [HttpPut]
        [Route("vestingschedules/dateperformancefactor/{vestingScheduleId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateDatePerformanceFactorApplied(BasicVestingSegmentDTO basicVestingSegmentDTO, int vestingScheduleId)
        {
            BasicVestingSegment basicVestingSegment;
            try
            {
                basicVestingSegment = Mapper.Map<BasicVestingSegment>(basicVestingSegmentDTO);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map basic vesting segment DTO");
                var errResult = new SaveResult();
                errResult.AddError("Error during saving due to invalid fields");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = basicVestingSegment.UpdateDatePerformanceFactorApplied(_awardRepository, _validationRepository, SessionVars.UserID);
            return !result.Successful
                ? CreateErrorResponse(result.Errors.ToList())
                : Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion

        [HttpGet]
        [Route("getvestingschedulesbyid")]
        [ResponseType(typeof(List<VestingScheduleDTO>))]
        [Trace]
        public HttpResponseMessage GetVestingSchedulesById([FromUri] int[] vestingScheduleIds)
        {
            var result = new List<VestingScheduleDTO>();
            foreach (int id in vestingScheduleIds)
            {
                var schedules = _awardRepository.GetVestingSchedulesById(id);
                var dtos = Mapper.Map<List<VestingScheduleDTO>>(schedules);
                result.AddRange(dtos);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion pnq vesting events

        #region get options, rs grants by EquityHolderID

        /// <summary>
        /// get award options associated with EquityHolderId
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{equityholderId:int}/getequityholderoptions")]
        [ResponseType(typeof(List<EquityHolderOptionDTO>))]
        [Trace]
        public HttpResponseMessage GetEquityHolderOptions(int equityHolderId)
        {
            //This is a endpoint used by the partner API which does not set the company ID in the session so we need to check if the user has access to the company
            var result = _userRepository.GetCompanyAccess(SessionVars.UserID, SessionVars.RoleID, equityHolderId, out _);
            if (result != CompanyAccessResult.Authorized) return Request.CreateResponse(result == CompanyAccessResult.NotFound ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden);

            List<EquityHolderOption> equityHolderOptions = _awardRepository.GetEquityHolderOptions(equityHolderId);
            var dtos = Mapper.Map<List<EquityHolderOptionDTO>>(equityHolderOptions);
            HttpResponseMessage response = Request.CreateResponse(dtos);
            return response;
        }


        /// <summary>
        /// get rsgrants associated with EquityHolderId
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{equityholderId:int}/getequityholderrsgrants")]
        [ResponseType(typeof(List<EquityHolderRSGrantDTO>))]
        [Trace]
        public HttpResponseMessage GetEquityHolderRSGrants(int equityHolderId)
        {
            //This is a endpoint used by the partner API which does not set the company ID in the session so we need to check if the user has access to the company
            var result = _userRepository.GetCompanyAccess(SessionVars.UserID, SessionVars.RoleID, equityHolderId, out _);
            if (result != CompanyAccessResult.Authorized) return Request.CreateResponse(result == CompanyAccessResult.NotFound ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden);

            List<EquityHolderRSGrant> equityHolderRSGrants = _awardRepository.GetEquityHolderRSGrants(equityHolderId);
            var dtos = Mapper.Map<List<EquityHolderRSGrantDTO>>(equityHolderRSGrants);
            HttpResponseMessage response = Request.CreateResponse(dtos);
            return response;
        }

        #endregion
        [Trace]
        private HttpResponseMessage ProcessResponse(ISaveResult result)
        {
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(result);
            return response;
        }

        [Trace]
        private ISaveResult CheckEnoughSharesForOptions<T>(List<T> grantDTOs) where T : IStockOption
        {
            ISaveResult masterResult = new SaveResult();
            var reserveShares = _validationRepository.GetReserveShares(grantDTOs[0].PlanId, grantDTOs[0].GrantDate);

            foreach (var model in grantDTOs)
            {
                var bo = Mapper.Map<T>(model);
                var factoredShares = _planRepository.GetFactoredShares(bo.GrantDate, bo.PlanId, bo.SharesGranted, bo.AwardType);
                reserveShares = factoredShares == 0 ? reserveShares - bo.SharesGranted : reserveShares - factoredShares;
            }

            if (reserveShares < 0)
            {
                foreach (var model in grantDTOs)
                {
                    masterResult.Errors.Add("Insufficient reserve shares");
                    masterResult.CreatedIds.Add(model.EquityHolder.Id);
                }

            }
            return masterResult;
        }

        [Trace]
        private ISaveResult CheckEnoughSharesForRS<T>(List<T> grantDTOs) where T : IRestrictedAward
        {
            ISaveResult masterResult = new SaveResult();
            var reserveShares = _validationRepository.GetReserveShares(grantDTOs[0].PlanId, grantDTOs[0].GrantDate);

            foreach (var model in grantDTOs)
            {
                var bo = Mapper.Map<T>(model);
                var factoredShares = _planRepository.GetFactoredShares(bo.GrantDate, bo.PlanId, bo.SharesGranted, bo.AwardType);
                reserveShares = factoredShares == 0 ? reserveShares - bo.SharesGranted : reserveShares - factoredShares;
            }

            if (reserveShares < 0)
            {
                foreach (var model in grantDTOs)
                {
                    masterResult.Errors.Add("Insufficient reserve shares");
                    masterResult.CreatedIds.Add(model.EquityHolder.Id);
                }

            }
            return masterResult;
        }
        
        [Trace]
        private ISaveResult CheckIfOriginalGrantCancelled(int awardId, string awardType)
        {
            ISaveResult masterResult = new SaveResult();
            var grantCancelled = _validationRepository.ValidateIfOriginalGrantCancelled(awardId, awardType);
            if (grantCancelled)
            {
                masterResult.Errors.Add("Cancelled grant cannot be modified");
                masterResult.CreatedIds.Add(awardId);
            }
            return masterResult;
        }
        /// <summary>
        /// Overriding default algorithm of dividing share in case of transfer to child grant.
        /// </summary>
        /// <param name="transferData"></param>
        /// <param name="vestingScheduleId"></param>
        /// <param name="awardId"></param>
        /// <param name="grantType"></param>
        [Trace]
        private void UpdateShareAtTrancheLevel(TransferData transferData, int vestingScheduleId, int awardId, VestGrantType grantType)
        {
            var vestingSchedule = transferData.VestingSchedules.FirstOrDefault();
            var transferSegments = transferData.Cancellation.VestingSegments;
            var deuTransferSegments = transferData.DeuCancellationSegments;
            if (vestingSchedule == null || !transferSegments.Any())
                return;

            vestingSchedule.Id = vestingScheduleId;
            vestingSchedule.AwardId = awardId;
            vestingSchedule.GrantType = grantType;
            var segmentNumber = 0;
            var transferSegmentNumbers = transferSegments.Select(s => s.SegmentNumber);
            var totalTransferSegments = vestingSchedule.VestingSegments.Where(c => transferSegmentNumbers.Contains(c.SegmentNumber)).ToList();
            foreach (var vs in totalTransferSegments)
            {
                var ts = transferSegments.First(f => f.SegmentNumber == vs.SegmentNumber);
                var deuTsShares = deuTransferSegments.FirstOrDefault(s => s.SegmentNumber == ts.SegmentNumber)?.CancelShares ?? 0;
                vs.Shares = ts.CancelShares + deuTsShares;
                vs.SegmentNumber = ++segmentNumber;
            }
            vestingSchedule.VestingSegments = totalTransferSegments;
            _awardRepository.ModifyVestingSchedule(vestingSchedule, SessionVars.CompanyID, SessionVars.UserID);
        }

        #region Transfers
        /// <summary>
        /// Gets the combined DEU's for a restricted award for Transfer Process
        /// </summary>
        /// <param name="awardIds"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("gettransferdeuvestingschedulesbyid")]
        [ResponseType(typeof(MetaData<List<DEUTransferVestingScheduleDTO>>))]
        [Trace]
        public HttpResponseMessage GetTransferDividendVestingSchedules([FromUri] int[] awardIds)
        {
            var result = new List<DEUTransferVestingScheduleDTO>();

            foreach (var id in awardIds)
            {
                List<DEUTransferVestingSchedule> deuTransferVestingSchedules = new List<DEUTransferVestingSchedule>();
                List<DEVestingSegment> deVestingSegments = new List<DEVestingSegment>();
                var deus = _awardRepository.GetDividendEquivalents(SessionVars.CompanyID, id);

                foreach (var deu in deus)
                {
                    DEUVestingScheduleDetails vestingScheduleDetails = _dividendRepository.GetDeuVestingScheduleDetails(deu.Id, SessionVars.CompanyID);
                    foreach (var vs in vestingScheduleDetails.DEVestingSegments)
                    {
                        if (!deVestingSegments.Any(v => v.Seg == vs.Seg))
                        {
                            deVestingSegments.Add(vs);
                        }
                        else
                        {
                            deVestingSegments.Find(v => v.Seg == vs.Seg).Shares += vs.Shares;
                        }
                    }
                }
                DEUTransferVestingSchedule deuTransferVestingSchedule = new DEUTransferVestingSchedule();
                deuTransferVestingSchedule.AwardId = id;
                deuTransferVestingSchedule.DEVestingSegments = deVestingSegments;
                deuTransferVestingSchedules.Add(deuTransferVestingSchedule);

                var dto = Mapper.Map<List<DEUTransferVestingScheduleDTO>>(deuTransferVestingSchedules);
                result.AddRange(dto);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// get created child grants post transfer
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetChildGrantNumbersPostTransfer")]
        [ResponseType(typeof(MetaData<List<ChildGrantResponseDTO>>))]
        [Trace]
        public HttpResponseMessage GetCreatedChildGrantNumbersAfterTransfer(ChildGrantNumberDTO data)
        {
            var result = _awardRepository.GetCreatedChildGrantNumbers(data);
            return Request.CreateResponseMessage(result);
        }

        [Trace]
        private string CheckChildeGrantCanDelete(List<IAward> lstAward)
        {
            var errorAwardNo = string.Empty;
            foreach (var award in lstAward)
            {
                if ((award is PerformanceRestrictedAward performanceAward && performanceAward.SharesReleased > 0) ||
                    (award is StockOption stockOption && stockOption.ExercisedShares > 0) ||
                    (award is RestrictedAward restrictedAward && restrictedAward.SharesReleased > 0))
                {
                    errorAwardNo = string.IsNullOrWhiteSpace(errorAwardNo)
                                   ? award.AwardNumber
                                   : $"{errorAwardNo}, {award.AwardNumber}";
                }
            }
            return errorAwardNo;
        }
        #endregion
    }
}
