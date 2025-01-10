using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.DTO.Dividend;
using EM.Services.Helpers;
using Newtonsoft.Json;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Enums;
using EM.Services.Security;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("dividends")]
    public class DividendController : BaseController
    {
        private readonly IDividendRepository _dividendRepository;
        private readonly IDividendValidationRepository _dividendValidationRepository;
        private readonly MaskingHelper _maskingHelper;
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="dividendRepository"></param>
        /// <param name="validationRepo"></param>
        /// <param name="maskingHelper"></param>
        public DividendController(IDividendRepository dividendRepository, IDividendValidationRepository validationRepo, MaskingHelper maskingHelper)
        {
            _dividendRepository = dividendRepository;
            _dividendValidationRepository = validationRepo;
            _maskingHelper = maskingHelper;
        }

        /// <summary>
        /// Gets a list of dividends and dividend equivalents.
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="pageNum"></param>
        /// <param name="asOfDate"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <param name="loadAll"></param>
        /// <param name="isPreview"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("dividendsanddeus")]
        [ResponseType(typeof(MetaData<>))]
        [Trace]
        public HttpResponseMessage GetDividendsAndDeus(int pageSize, int pageNum, DateTime? asOfDate,
            [FromUri] string filters = "",
            [FromUri] string sort = null, [FromUri] bool loadAll = false, [FromUri] bool isPreview = false)
        {
            var dataAsOfDate = asOfDate ?? DateTime.Now.Date;
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            _dividendRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var (dividendsAndDeus, totalCount) = _dividendRepository.GetDividendsAndDeus(SessionVars.CompanyID, pageSize, pageNum,
                deserializedFilters, dataAsOfDate, sortDto.SortColumn, sortDto.SortDescending, loadAll, isPreview);

            var dtos = Mapper.Map<List<DividendAndDeuDTO>>(dividendsAndDeus);
            var response = Request.CreateResponseMessage(dtos, totalCount);
            return response;
        }

        /// <summary>
        /// Gets a list of the dividend transaction.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("transactions")]
        [ResponseType(typeof(MetaData<List<DividendTransactionDTO>>))]
        [Trace]
        public HttpResponseMessage GetTransactions(int pageSize, int page)
        {
            _dividendRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var transactions = _dividendRepository.GetDivTransactions(SessionVars.CompanyID, pageSize, page);
            var count = _dividendRepository.GetDividendTransactionsCount(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DividendTransactionDTO>>(transactions);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<DividendTransactionDTO>>(dtos);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }


        /// <summary>
        /// Gets a list of the dividend equivalent transactions.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("dividendequivalents/transactions")]
        [ResponseType(typeof(MetaData<List<DividendTransactionDTO>>))]
        [Trace]
        public HttpResponseMessage GetDividendEquivalentTransactions(int pageSize, int page)
        {
            _dividendRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var transactions = _dividendRepository.GetDivEquivTransactions(SessionVars.CompanyID, pageSize, page);
            var count = _dividendRepository.GetDividendEquivalentTransactionsCount(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DividendTransactionDTO>>(transactions);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<DividendTransactionDTO>>(dtos);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Gets detail of a dividend
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}/dividend")]
        [ResponseType(typeof(DividendDTO))]
        [FieldLevelRestrictionFilter(typeof(IDividendRepository), EquityHolderFilterLevel.Div)]
        [Trace]
        public HttpResponseMessage GetDividendDetails(int id, bool isPreviewDetail = false)
        {
            _dividendRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var dividend = _dividendRepository.GetDividendDetails(id, SessionVars.CompanyID, isPreviewDetail);
            var dto = Mapper.Map<DividendDTO>(dividend);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<DividendTransactionDTO>>(dto.Transactions);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets details of dividend equivalent
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}/dividendEquivalent")]
        [ResponseType(typeof(DEUDTO))]
        [FieldLevelRestrictionFilter(typeof(IDividendRepository), EquityHolderFilterLevel.Deu)]
        [Trace]
        public HttpResponseMessage GetDividendEquivalentDetails(int id, bool isPreviewDetail = false)
        {
            _dividendRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var dividend = _dividendRepository.GetDividendEquivalentDetails(id, SessionVars.CompanyID, isPreviewDetail);
            var dto = Mapper.Map<DEUDTO>(dividend);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<DividendTransactionDTO>>(dto.Transactions);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get the preview of a dividend to be created.
        /// </summary>
        /// <param name="dividendDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("preview")]
        [ResponseType(typeof(MetaData<List<DividendTransaction>>))]
        [Trace]
        public HttpResponseMessage CreateDividendPreview([FromBody]DividendDTO dividendDto)
        {
            var dividend = Mapper.Map<Dividend>(dividendDto);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            var result = _dividendRepository.CreateDividendPreview(dividend, SessionVars.CompanyID, SessionVars.UserID);
            var bo = Mapper.Map<List<DividendTransaction>>(result);

            // Perform Masking
            foreach (var dividendTranaction in bo)
            {
                _maskingHelper.Mask<DividendTransaction>(dividendTranaction);
            }
            var response = Request.CreateResponseMessage(bo);
            return response;
        }       

        /// <summary>
        /// Get the preview of a dividend equivalent to be created.
        /// </summary>
        /// <param name="dividendDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("dividendequivalents/preview")]
        [ResponseType(typeof(MetaData<List<DividendTransaction>>))]
        [Trace]
        public HttpResponseMessage CreateDividendEquivalentPreview([FromBody]DEUDTO dividendDto)
        {
            var dividend = Mapper.Map<DEU>(dividendDto);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            var result = _dividendRepository.CreateDividendEquivalentPreview(dividend, SessionVars.CompanyID, SessionVars.UserID);
            var bo = Mapper.Map<List<DividendTransaction>>(result);

            // Perform Masking
            foreach (var dividendTranaction in bo)
            {
                _maskingHelper.Mask<DividendTransaction>(dividendTranaction);
            }
            var response = Request.CreateResponseMessage(bo);
            return response;
        }

        /// <summary>
        /// Create a new Dividend 
        /// </summary>
        /// <param name="dividendDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("dividend")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage CreateDividend(DividendDTO dividendDto)
        {
            var dividend = Mapper.Map<Dividend>(dividendDto);
            var result = dividend.CreateNewDividend(_dividendRepository, SessionVars.CompanyID, SessionVars.UserID);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Create a new Dividend Equivalent
        /// </summary> 
        /// <param name="dividendDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("dividendequivalent")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateDividendEquivalent(DEUDTO dividendDto)
        {
            var dividend = Mapper.Map<DEU>(dividendDto);
            var result = dividend.CreateNewDividendEquivalent(_dividendRepository, SessionVars.CompanyID, SessionVars.UserID);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Save dividend Equivalent
        /// </summary>
        /// <param name="dividendDto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id}/dividendequivalent")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveDividend(DEUDTO dividendDto)
        {
            var dividend = Mapper.Map<DEU>(dividendDto);
            var result = dividend.SaveDividend(_dividendRepository);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Delete a dividend
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}/dividend")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteDividend(int id)
        {
            var result = _dividendRepository.DeleteDividend(id, SessionVars.UserID);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Delete a dividend equivalent payment, including its transactions
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}/dividendequivalent")]
        [Trace]
        public HttpResponseMessage DeleteDividendEquivalent(int id)
        {
            var result = _dividendRepository.DeleteDividendEquivalent(id, SessionVars.UserID, SessionVars.CompanyID);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Delete a dividend transaction
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}/dividendtransaction")]
        [Trace]
        public HttpResponseMessage DeleteDividendTransaction(int id)
        {
            var result = _dividendRepository.DeleteDividendTransaction(id);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Delete a dividend equivalent transaction
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}/divequivalenttransaction")]
        [Trace]
        public HttpResponseMessage DeleteDividendEquivalentTransaction(int id)
        {
            var result = _dividendRepository.DeleteDividendEquivalentTransaction(id, SessionVars.CompanyID);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Gets details of dividend equivalent vesting schedule
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}/deuvestingscheduledetails")]
        [ResponseType(typeof(DEUVestingScheduleDetailsDTO))]
        [Trace]
        public HttpResponseMessage GetDEUVestingScheduleDetails(int id)
        {
            var deuVestingScheduleDetails = _dividendRepository.GetDeuVestingScheduleDetails(id, SessionVars.CompanyID);
            var dto = Mapper.Map<DEUVestingScheduleDetailsDTO>(deuVestingScheduleDetails);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Get a list of vesting segments for deu
        /// </summary>
        /// <param name="id"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{id}/devestingsegments")]
        [ResponseType(typeof(List<DEVestingSegmentDTO>))]
        [Trace]
        public HttpResponseMessage GetDEVestingSegments(int id, DateTime asOfDate)
        {
            var deVestingSegments = _dividendRepository.GetDEVestingSegments(id, asOfDate);
            var dto = Mapper.Map<List<DEVestingSegmentDTO>>(deVestingSegments);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// This api is used to get the data for deu cancellation
        /// this api will also consider historical data before sending
        /// the result base as to support partial cancellations
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("dividendequivalent/{awardId:int}/cancellation")]
        [ResponseType(typeof(List<DeuCancellationDTO>))]
        [Trace]
        public HttpResponseMessage GetDeuDetailsForCancellations(int awardId, DateTime asOfDate)
        {
            var deuCancellations = _dividendRepository.GetDeuDetailsForCancellations(awardId, asOfDate, SessionVars.CompanyID);
            var dto = Mapper.Map<List<DeuCancellationDTO>>(deuCancellations);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="asOfDate"></param>
        /// <param name="deuVestingScheduleDetailsDTO"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id}/deuvestingscheduledetails")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateDEUVestingScheduleDetails(int id, DateTime asOfDate, [FromBody]DEUVestingScheduleDetailsDTO deuVestingScheduleDetailsDTO)
        {
            var deuVestingScheduleDetails = Mapper.Map<DEUVestingScheduleDetails>(deuVestingScheduleDetailsDTO);
            
            var result = deuVestingScheduleDetails.UpdateDeVestingScheduleSegments(_dividendRepository, _dividendValidationRepository, deuVestingScheduleDetails);
            var response = ProcessResponse(result);
            return response;
        }

        /// <summary>
        /// Delete a dividend/deu transaction preview
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isDeu"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id}/dividendanddeutransactionpreview")]
        [Trace]
        public HttpResponseMessage DeleteDividendAndDeuTransactionPreview(int id,[FromUri] bool isDeu)
        {
            var result = _dividendRepository.DeleteDividendAndDeuTransactionPreview(id, isDeu);
            var response = ProcessResponse(result);
            return response;
        }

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
    }
}