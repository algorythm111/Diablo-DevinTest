using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.InvestorView;
using EM.DTO;
using EM.DTO.InvestorView;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles HTTP requests related to Investor Firms.
    /// </summary>
    /// <inheritdoc cref="ApiController"/>
    /// <seealso cref="ApiController"/>
    [RoutePrefix("investorfirms")]
    public class InvestorFirmsController : BaseController
    {
        private readonly IInvestorFirmsRepository _investorFirmsRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="InvestorFirmsController"/> class.
        /// </summary>
        public InvestorFirmsController(IInvestorFirmsRepository investorFirmsRepository)
        {
            _investorFirmsRepository = investorFirmsRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("links/{companyId:int}")]
        [ResponseType(typeof(MetaData<List<InvestorFirmCompanyLinkDto>>))]
        [Transaction(Web = true)]
        public async Task<IHttpActionResult> GetLinkedFirms(int companyId, CancellationToken token)
        {
            IList<InvestorFirmCompanyLink> links = await _investorFirmsRepository
                .GetLinkedFirmsAsync(companyId, token);

            IList<InvestorFirmCompanyLinkDto> dtos =
                Mapper.Map<IList<InvestorFirmCompanyLink>, IList<InvestorFirmCompanyLinkDto>>(links);

            return Ok(dtos);
        }
    }
}