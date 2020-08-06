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

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="preclearanceRepository"></param>
        public PreclearanceController(IPreclearanceRepository preclearanceRepository)
        {
            _preclearanceRepository = preclearanceRepository;
        }

    }
}