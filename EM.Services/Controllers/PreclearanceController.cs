using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Preclearance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on all Preclearance type objects
    /// </summary>
    [RoutePrefix("preclearance")]
    public class PreclearanceController : BaseController
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IPreclearanceRepository _preclearanceRepository;
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="preclearanceRepository"></param>
        /// <param name="userRepository">Workflow repository</param>
        public PreclearanceController(IPreclearanceRepository preclearanceRepository, IUserRepository userRepository)
        {
            _preclearanceRepository = preclearanceRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Get Preclearance Shares for sale associated with an equity holder
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("sharesforsale")]
        [ResponseType(typeof(GetPreclearanceSharesForSalePptResponse))]
        public HttpResponseMessage GetPreclearanceSharesForSale()
        {
            int companyId = SessionVars.ProxyCompanyID > 0 ? SessionVars.ProxyCompanyID : SessionVars.CompanyID;
            var result = _preclearanceRepository.GetPreclearanceSharesForSale(
                companyId, SessionVars.RoleID, SessionVars.ProxyEquityHolderID);

            HttpResponseMessage response = Request.CreateResponse(new GetPreclearanceSharesForSalePptResponse
            {
                Shares = result.Shares,
                ErrorMessage = result.ErrorMessage
            });
            return response;
        }
    }
}