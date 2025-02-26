using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Users.Enums;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Securities;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Http.Description;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Enums;
using EM.Entities.Repositories;
using System.Threading.Tasks;
using System.Threading;
using EM.BusinessLogic.com.netsuite.webservices;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("securities")]
    public class SecuritiesController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<SecuritiesController>();

        private readonly ICompanyRepository companyRepository;
        private readonly ISecuritiesRepository securitiesRepository;
        private readonly IUserRepository userRepository;
        private readonly IFeatureRepository featureRepository;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public SecuritiesController(
            ICompanyRepository companyRepository,
            ISecuritiesRepository securitiesRepository,
            IUserRepository userRepository,
            IFeatureRepository featureRepository
            )
        {
            this.companyRepository = companyRepository;
            this.securitiesRepository = securitiesRepository;
            this.userRepository = userRepository;
            this.featureRepository = featureRepository;
        }

        private bool IsCapTableAnalyticsEnabled
        {
            get
            {
                return companyRepository.IsCapTableAnalyticsEnabled(SessionVars.CompanyID)
                    && userRepository.IsCapTableAnalyticsEnabled(SessionVars.UserID);
            }
        }

        /// <summary>
        /// Looks for securities without a default market price set. True is a problem.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("validation")]
        [ResponseType(typeof(MetaData<string>))]
        [Trace]
        public HttpResponseMessage SecuritiesValidation()
        {
            StringBuilder alertBuilder = new StringBuilder();
            var isProblem = securitiesRepository.SecuritiesWithoutDefaultMarketPrices(SessionVars.CompanyID) > 0;
            if (isProblem)
            {
                alertBuilder.Append("A Default Market Price of either \"Closing Price\" or \"Average\" has not yet been selected ");
                alertBuilder.Append("for at least one Security.  The Market Price will be populated with the Closing Price for ");
                alertBuilder.Append("the day until a Default is set up.  To set up a Default Market Price for each security, ");
                alertBuilder.Append("go to Maintenance | Company Securities.");
            }

            return Request.CreateResponseMessage(alertBuilder.ToString());
        }

        /// <summary>
        /// Get options for drop down lists for all security detail pages
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("securityoptions")]
        [ResponseType(typeof(SecurityOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetSecurityOptions()
        {
            var options = securitiesRepository.GetSecurityOptions(SessionVars.CompanyID);
            var dtos = Mapper.Map<SecurityOptionsDTO>(options);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Finds securities list view with minimal detail 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<List<SecurityDTO>>))]
        [Trace]
        public HttpResponseMessage GetSecuritiesList()
        {
            var securities = securitiesRepository.GetSecurityList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<SecurityDTO>>(securities);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Finds securities list view with minimal detail 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("proposed")]
        [ResponseType(typeof(MetaData<List<SecurityDTO>>))]
        [Trace]
        public HttpResponseMessage GetProposedSecuritiesList()
        {
            if (!IsCapTableAnalyticsEnabled)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden);
            }

            var securities = securitiesRepository.GetProposedSecurityList(SessionVars.CompanyID, SessionVars.UserID);
            var dtos = Mapper.Map<List<SecurityDTO>>(securities);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Finds a security with top-level information. Use other calls to get full details.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{securityId:int}")]
        [ResponseType(typeof(SecurityDTO))]
        [Trace]
        public HttpResponseMessage GetSecurity(int securityId)
        {
            var security = securitiesRepository.GetSecurity(securityId, SessionVars.CompanyID);

            if (security == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }

            var dto = Mapper.Map<SecurityDTO>(security);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Finds a security with top-level information. Use other calls to get full details.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/proposed/{securityId:int}")]
        [ResponseType(typeof(SecurityDTO))]
        [Trace]
        public HttpResponseMessage GetProposedSecurity(int securityId)
        {
            if (!IsCapTableAnalyticsEnabled)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden);
            }

            var security = securitiesRepository.GetProposedSecurity(securityId, SessionVars.CompanyID, SessionVars.UserID);

            if (security == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }

            var dto = Mapper.Map<SecurityDTO>(security);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }


        /// <summary>
        /// Converts a proposed security to production security
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("convert/{securityId:int}")]
        [ResponseType(typeof(IConvertSeriesResult))]
        [Trace]
        public HttpResponseMessage ConvertProposedSecurity(int securityId)
        {
            if (!IsCapTableAnalyticsEnabled)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden);
            }

            var result = securitiesRepository.ConvertProposedSecurity(
                securityId,
                SessionVars.CompanyID,
                SessionVars.UserID,
                SessionVars.RoleID,
                SessionVars.EquityHolderID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Finds the Blackout Periods with the related details
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{securityId:int}/blackouts/{periodId:int}")]
        [ResponseType(typeof(BlackoutPeriodDTO))]
        [Trace]
        public HttpResponseMessage GetBlackouts(int securityId, int periodId)
        {
            var blackoutPeriodDetail = securitiesRepository.GetBlackoutPeriodDetails(securityId, periodId);
            var dto = Mapper.Map<BlackoutPeriodDTO>(blackoutPeriodDetail);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Deletes the Blackout Periods 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("detail/{securityId:int}/blackouts/{periodId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteBlackout(int securityId, int periodId)
        {
            try
            {
                var result = securitiesRepository.DeleteBlackoutPeriod(securityId, periodId);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while saving blackout");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating blackout.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Saves the new or updated Blackout Period 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("detail/blackouts/{securityId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateBlackouts(int securityId, BlackoutPeriodDTO model)
        {
            var bo = Mapper.Map<BlackoutPeriod>(model);
            try
            {
                var result = bo.Save(securitiesRepository, featureRepository, SessionVars.CompanyID, securityId, SessionVars.UserID);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while saving blackout");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating blackout.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Create a security
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("detail")]
        [ResponseType(typeof(ISaveResult))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage CreateSecurity(SecurityDTO model)
        {
            if (SessionVars.SecurityLevel == 1 && (SessionVars.RoleID != (int)RoleEnum.Stock_Option_Admin || !model.IsProposed))
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Not authorized");
            }
            BusinessLogic.Securities.Security security;
            try
            {
                security = Mapper.Map<BusinessLogic.Securities.Security>(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to Security");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating security.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            security.CompanyId = SessionVars.CompanyID;

            var result = security.Save(securitiesRepository, SessionVars.UserID, SessionVars.RoleID, SessionVars.EquityHolderID, companyRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update a Security
        /// </summary>
        /// <param name="model"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("detail/{securityId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage UpdateSecurity(SecurityDTO model)
        {
            if (SessionVars.SecurityLevel == 1 && SessionVars.RoleID != (int)RoleEnum.Stock_Option_Admin)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Not authorized");
            }
            BusinessLogic.Securities.Security security;
            try
            {
                security = Mapper.Map<BusinessLogic.Securities.Security>(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to Security");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error updating security.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            security.CompanyId = SessionVars.CompanyID;

            var isSaveSecurityRights = SessionVars.SecurityLevel == 1 && SessionVars.RoleID == (int)RoleEnum.Stock_Option_Admin && !model.IsProposed;
            var result = isSaveSecurityRights ? security.SaveRights(securitiesRepository, SessionVars.UserID, SessionVars.RoleID, SessionVars.EquityHolderID, companyRepository) : security.Save(securitiesRepository, SessionVars.UserID, SessionVars.RoleID, SessionVars.EquityHolderID, companyRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Save stock split
        /// </summary>
        /// <param name="securityId"></param>
        /// <param name="splits"></param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("detail/{securityId:int}/stocksplits")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveStockSplits(int securityId, List<StockSplitDTO> splits)
        {
            List<StockSplit> stockSplits;
            try
            {
                stockSplits = Mapper.Map<List<StockSplit>>(splits);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while mapping DTO to Security");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error updating security.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            foreach (var stockSplit in stockSplits)
            {
                var validatedResult = stockSplit.Validate();
                if (!validatedResult.IsValid)
                {
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Error validating stock splits");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                }
            }

            var result = securitiesRepository.SaveStockSplits(stockSplits, securityId, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Gets the market prices associated with a security
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{securityId:int}/marketprices")]
        [ResponseType(typeof(MetaData<List<MarketPriceDTO>>))]
        [SkipURLCheck]
        [Trace]
        public HttpResponseMessage GetMarketPrices(int securityId, int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            if (filters == null) filters = "";
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var count = securitiesRepository.CountMarketPrices(securityId, SessionVars.CompanyID, deserializedFilters);
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();
            var marketPrices = securitiesRepository.GetMarketPrices(securityId, SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn ?? "PriceDate", sortDto?.SortDescending ?? true);
            var dtos = Mapper.Map<List<MarketPriceDTO>>(marketPrices);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Get security market price for given as of date
        /// </summary>
        /// <param name="securityId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("detail/{securityId:int}/marketprice")]
        [ResponseType(typeof(MarketPriceDTO))]
        [Trace]
        public HttpResponseMessage GetMarketPrice(int securityId, [FromUri] DateTime asOfDate)
        {
            var marketPrice = securitiesRepository.GetMarketPrice(securityId, SessionVars.CompanyID, asOfDate);
            var dto = Mapper.Map<MarketPriceDTO>(marketPrice);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get security currency for given id
        /// </summary>
        /// <param name="securityId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("detail/{securityId:int}/securitycurrency")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public HttpResponseMessage GetSecurityCurrency(int securityId)
        {
            var currency = securitiesRepository.GetSecurityCurrency(securityId, SessionVars.CompanyID);
            var dto = new PrimitiveDTO() { Value = currency };
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get the market price associated with a security
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/marketprice")]
        [ResponseType(typeof(decimal))]
        [Trace]
        public HttpResponseMessage GetMarketPrice(DateTime asOfDate, int stockOptionPlanId, string grantType = "RS", string priceType = null)
        {
            string[] optionTypes = { "ISO", "NQSO", "CSAR", "SSAR", "PNQ" };
            if (string.IsNullOrEmpty(priceType))
            {
                priceType = optionTypes.Contains(grantType) ? "OGRANTPRICE" : "RGRANTPRICE";
            }

            if (grantType.Equals("PIU", StringComparison.OrdinalIgnoreCase))
            {
                priceType = "PGRANTPRICE";
            }

            var marketPrice = securitiesRepository.GetMarketPrice(asOfDate, stockOptionPlanId, priceType);
            var dto = new PrimitiveDTO() { Value = marketPrice };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        /// <summary>
        /// Get the market price for ESPP
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/marketpriceforESPP")]
        [ResponseType(typeof(decimal))]
        [Trace]
        public HttpResponseMessage GetMarketPriceForESPP(DateTime asOfDate, int esppPlanId, string priceType)
        {
            var marketPrice = securitiesRepository.GetMarketPriceForESPP(asOfDate, esppPlanId, priceType);
            var dto = new PrimitiveDTO() { Value = marketPrice };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        //[ResponseType(typeof(decimal))]
        //public HttpResponseMessage GetMarketPrice(DateTime asOfDate, int stockOptionPlanId)
        //{
        //    var marketPrice = _securitiesRepository.GetMarketPrice(asOfDate, stockOptionPlanId, MarketPriceTransactionType.RestrictedStockGrantPrice);
        //    var response = Request.CreateResponse(marketPrice);
        //    return response;
        //}


        /// <summary>
        /// Create Market Price
        /// </summary>
        /// <param name="securityId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("detail/{securityId:int}/marketprices")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateMarketPrice(int securityId, MarketPriceDTO model)
        {
            MarketPrice price;
            try
            {
                price = Mapper.Map<MarketPrice>(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to map DTO to MarketPrice");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while creating market price");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            price.SecurityId = securityId;
            var result = price.Save(SessionVars.CompanyID, securitiesRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update Market Price
        /// </summary>
        /// <param name="securityId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("detail/{securityId:int}/marketprices")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateMarketPrice(int securityId, MarketPriceDTO model)
        {
            MarketPrice price;
            try
            {
                price = Mapper.Map<MarketPrice>(model);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to map DTO to MarketPrice");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while updating market price");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            price.SecurityId = securityId;
            var result = price.Save(SessionVars.CompanyID, securitiesRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete a Security
        /// </summary>
        /// <param name="securityId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{securityId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteSecurity(int securityId)
        {
            var result = securitiesRepository.DeleteSecurity(securityId, SessionVars.CompanyID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete a Proposed Security
        /// </summary>
        /// <param name="securityId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("proposed/{securityId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteProposedSecurity(int securityId)
        {
            if (!IsCapTableAnalyticsEnabled)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden);
            }

            var result = securitiesRepository.DeleteProposedSecurity(securityId, SessionVars.CompanyID, SessionVars.UserID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete Market Price
        /// </summary>
        /// <param name="securityId"></param>
        /// <param name="priceDate"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("detail/{securityId:int}/marketprices")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteMarketPrice(int securityId, DateTime priceDate)
        {

            var result = securitiesRepository.DeleteMarketPrice(SessionVars.CompanyID, securityId, priceDate);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }
        /// <summary>
        /// Gets the authorized shares associated with a security
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{securityId:int}/authorizedshares")]
        [ResponseType(typeof(MetaData<List<AuthorizedSharesDTO>>))]
        [Trace]
        public HttpResponseMessage GetAuthorizedShares(int securityId)
        {
            var authShares = securitiesRepository.GetAuthorizedShares(securityId);
            var dtos = Mapper.Map<List<AuthorizedSharesDTO>>(authShares);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }


        /// <summary>
        /// Gets the blackout periods associated with a security
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{securityId:int}/blackoutperiods")]
        [ResponseType(typeof(MetaData<List<BlackoutPeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GetBlackoutPeriods(int securityId)
        {
            var periods = securitiesRepository.GetBlackoutPeriods(securityId);
            var dtos = Mapper.Map<List<BlackoutPeriodDTO>>(periods);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }


        /// <summary>
        /// Gets the stock splits associated with a security
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{securityId:int}/stocksplits")]
        [ResponseType(typeof(MetaData<List<StockSplitDTO>>))]
        [Trace]
        public HttpResponseMessage GetStockSplits(int securityId)
        {
            var splits = securitiesRepository.GetStockSplits(securityId);
            var dtos = Mapper.Map<List<StockSplitDTO>>(splits);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }


        /// <summary>
        /// Used by Partner Integration solution- End point for Partner Role only.
        /// </summary>
        /// <param name="tickerSymbol"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="500">Errors getting common stock last close price for ticker symbol.</response>
        /// <response code="404">Common stock last close price for ticker symbol not found.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("commonStockLastClosePrice")]
        [ResponseType(typeof(decimal?))]
        [Trace]
        public HttpResponseMessage GetCommonStockLastClosePriceByTickerSymbol(string tickerSymbol)
        {
            //This is a endpoint used by the partner API which does not set the company ID in the session so we need to check if the user has access to the company
            var result = userRepository.GetCompanyAccess(SessionVars.UserID, SessionVars.RoleID, tickerSymbol, out int companyid);
            if (result == CompanyAccessResult.Forbidden) return Request.CreateResponse(HttpStatusCode.Forbidden);
            if (result == CompanyAccessResult.NotFound)
            {
                Log.Warning("Ticker symbol not found (Ticker Symbol: {TickerSymbol})", tickerSymbol ?? "null");
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }

            var price = securitiesRepository.GetCommonStockLastClosePrice(companyid);
            if (!price.HasValue) return Request.CreateResponse(HttpStatusCode.NotFound);
            var response = Request.CreateResponse(HttpStatusCode.OK, price);
            return response;
        }

        [HttpGet]
        [Route("tickers")]
        [ResponseType(typeof(List<string>))]
        [Trace]
        public async Task<HttpResponseMessage> GetTickers(CancellationToken cancellationToken)
        {
            try
            {
                var tickerSymbols = await securitiesRepository.GetTickers(SessionVars.CompanyID, cancellationToken);
                return Request.CreateResponseMessage(tickerSymbols);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get tickers for the company: {companyId}", SessionVars.CompanyID);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while getting tickers");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }
    }
}
