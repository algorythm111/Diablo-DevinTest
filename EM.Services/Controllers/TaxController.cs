using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Validation;
using EM.DTO;
using EM.DTO.Taxes;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using FluentValidation;

namespace EM.Services.Controllers
{
    /// <summary>
    /// All things taxes
    /// </summary>
    [RoutePrefix("tax")]
    public class TaxController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<TaxController>();
        private readonly ITaxRepository _taxRepository;
        private readonly TaxItemTransactionListValidator _taxItemTransactionListValidator;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="taxRepository"></param>
        /// <param name="transactionEnumTranslator"></param>
        public TaxController(ITaxRepository taxRepository, ITransactionEnumTranslator transactionEnumTranslator)
        {
            _taxRepository = taxRepository;
            _taxItemTransactionListValidator = new TaxItemTransactionListValidator(transactionEnumTranslator);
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
        [Trace]
        public HttpResponseMessage GetTaxItems()
        {
            var items = _taxRepository.GetTaxItems(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<TaxItemDTO>>(items);

            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets a list of tax items for the currently logged in company, used for participant tax withholding options
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<TaxItemDTO>>))]
        [Route("simpleitems")]
        [Trace]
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
        [Trace]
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
        [Trace]
        [SaveResultErrorHandlerFilter]
        public HttpResponseMessage CreateTaxItem(TaxItemDTO taxItem)
        {
            TaxItem item = Mapper.Map<TaxItem>(taxItem);
            item.companyId = SessionVars.CompanyID;
            var result = item.Save(_taxRepository, SessionVars.UserID);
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
        [Trace]
        [SaveResultErrorHandlerFilter]
        public HttpResponseMessage SaveTaxItem(TaxItemDTO taxItem, int id)
        {
            TaxItem item = Mapper.Map<TaxItem>(taxItem);
            item.companyId = SessionVars.CompanyID;
            var result = item.Save(_taxRepository, SessionVars.UserID);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Delete Tax item
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("items/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public HttpResponseMessage DeleteTaxItem(int id)
        {
            var result = _taxRepository.DeleteTaxItem(id, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(result);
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
        [Trace]
        public async Task<HttpResponseMessage> GetTaxItemTransactions(CancellationToken cancellationToken)
        {
            var transactions = await _taxRepository.GetTaxItemTransactionsAsync(SessionVars.CompanyID, cancellationToken);
            var dtos = Mapper.Map<List<TaxItemTransactionsDTO>>(transactions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Save transactions
        /// </summary>
        /// <param name="transactions"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("items/transactions")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> SaveTaxItemTransactions(List<TaxItemTransactionsDTO> transactions, CancellationToken cancellationToken)
        {
            List<TaxItemTransaction> transactionsList = Mapper.Map<List<TaxItemTransaction>>(transactions);
            await _taxItemTransactionListValidator.ValidateAndThrowAsync(transactionsList, cancellationToken);
            var result = await _taxRepository.SaveTaxItemTransactions(transactionsList, SessionVars.CompanyID, SessionVars.UserID, cancellationToken);
            return Request.CreateResponse(result);
        }
    }
}
