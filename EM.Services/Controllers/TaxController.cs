using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes;
using EM.DTO;
using EM.DTO.Taxes;
using EM.Entities.Results;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// All things taxes
    /// </summary>
    [RoutePrefix("tax")]
    public class TaxController : BaseController
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ITaxRepository _taxRepository;
        private readonly ITaxValidationRepository _taxValidationRepository;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="taxRespository"></param>
        /// <param name="taxValidationRepository"></param>
        public TaxController(ITaxRepository taxRespository, ITaxValidationRepository taxValidationRepository)
        {
            _taxRepository = taxRespository;
            _taxValidationRepository = taxValidationRepository;

        }

        /// <summary>
        /// Gets a list of tax items for the currently logged in company
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<TaxItemDTO>>))]
        [Route("items")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTaxItems()
        {
            var items = _taxRepository.GetTaxItems(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<TaxItemDTO>>(items);

            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets a list of tax items for the currently logged in company, used for participant tax withholding opitons
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<TaxItemDTO>>))]
        [Route("simpleitems")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetSimpleTaxItems()
        {
            var items = _taxRepository.GetSimpleTaxItems(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<TaxItemDTO>>(items);

            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get detail of a tax item 
        /// </summary>
        /// <param name="id">Primary Key for tax item.</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("items/{id}/detail")]
        [ResponseType(typeof(TaxItemDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTaxItemDetail(int id)
        {
            var item = _taxRepository.GetTaxItem(SessionVars.CompanyID, id);
            var dto = Mapper.Map<TaxItemDTO>(item);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Create tax item 
        /// </summary>
        /// <param name="taxItem"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("items/detail")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateTaxItem(TaxItemDTO taxItem)
        {
            TaxItem item;
            try
            {
                item = Mapper.Map<TaxItem>(taxItem);
            }
            catch (Exception ex)
            {
                log.Error("Unable to map tax item dto", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Problem saving tax item");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            item.companyId = SessionVars.CompanyID;
            var result = item.Save(_taxRepository, _taxValidationRepository, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Save an existing tax item
        /// </summary>
        /// <param name="taxItem"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("items/{id}/detail")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveTaxItem(TaxItemDTO taxItem, int id)
        {
            TaxItem item;
            try
            {
                item = Mapper.Map<TaxItem>(taxItem);
            }
            catch (Exception ex)
            {
                log.Error("Unable to map tax item dto", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Problem saving tax item");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            item.companyId = SessionVars.CompanyID;
            var result = item.Save(_taxRepository, _taxValidationRepository, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete Tax item
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("items/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteTaxItem(int id)
        {
            var result = _taxRepository.DeleteTaxItem(id, SessionVars.CompanyID, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Get List of tax item transactions for the company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("items/transactions")]
        [ResponseType(typeof(MetaData<List<TaxItemTransactionsDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTaxItemTransactions()
        {
            var transactions = _taxRepository.GetTaxItemTransactions(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<TaxItemTransactionsDTO>>(transactions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Save transactions
        /// </summary>
        /// <param name="transactions"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("items/transactions")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage SaveTaxItemTransactions(List<TaxItemTransactionsDTO> transactions)
        {
            List<TaxItemTransaction> transactionsList;
            try
            {
                transactionsList = Mapper.Map<List<TaxItemTransaction>>(transactions);
            }
            catch (Exception ex)
            {
                log.Error("Unable to map tax item transaction dto", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Problem saving tax transactions.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = _taxRepository.SaveTaxItemTransactions(transactionsList, SessionVars.CompanyID, SessionVars.UserID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }
    }
}
