using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Termination;
using EM.DTO;
using EM.DTO.Termination;
using EM.Services.Attributes;
using EM.Services.Helpers;

namespace EM.Services.Controllers
{
    /// <summary>
    /// TerminationController
    /// </summary>
    [RoutePrefix("termination")]
    public class TerminationController : BaseController
    {
        private readonly ITerminationRepository _terminationRepository;

        /// <summary>
        /// Creates a new instance of <see cref="TerminationController"/>.
        /// </summary>
        public TerminationController(ITerminationRepository terminationRepository)
        {
            _terminationRepository = terminationRepository;
        }

        /// <summary>
        /// Get options of termination rules for current company.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rules/options")]
        [ResponseType(typeof(TerminationRuleOptionsDTO))]
        public async Task<HttpResponseMessage> GetTerminationRuleOptions(CancellationToken ct)
        {
            var model = await _terminationRepository.GetTerminationRuleOptionsAsync(SessionVars.CompanyID, ct);
            var dto = Mapper.Map<TerminationRuleOptionsDTO>(model);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Get the list of termination rules for current company.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rules")]
        [ResponseType(typeof(MetaData<List<TerminationRuleDTO>>))]
        public async Task<HttpResponseMessage> GetTerminationRulesList(CancellationToken ct)
        {
            var model = await _terminationRepository.GetTerminationRulesListAsync(SessionVars.CompanyID, ct);
            var dtos = Mapper.Map<List<TerminationRuleDTO>>(model);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get the termination rule by id.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rules/{id:int}")]
        [ResponseType(typeof(TerminationRuleDTO))]
        public async Task<HttpResponseMessage> GetTerminationRule(int id, CancellationToken ct)
        {
            var model = await _terminationRepository.GetTerminationRuleAsync(SessionVars.CompanyID, id, ct);
            var dto = Mapper.Map<TerminationRuleDTO>(model);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Create a new termination rule.
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("rules")]
        [ResponseType(typeof(ISaveResult))]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> CreateTerminationRule(TerminationRuleDTO dto, CancellationToken ct)
        {
            var model = Mapper.Map<TerminationRule>(dto);
            model.Id = default;
            model.Validate();
            var result = await _terminationRepository.SaveTerminationRuleAsync(model, SessionVars.CompanyID, SessionVars.UserID, ct);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Update the termination rule.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("rules/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> UpdateTerminationRule([FromUri] int id, TerminationRuleDTO dto, CancellationToken ct)
        {
            var model = Mapper.Map<TerminationRule>(dto);
            model.Id = id;
            model.Validate();
            var result = await _terminationRepository.SaveTerminationRuleAsync(model, SessionVars.CompanyID, SessionVars.UserID, ct);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Update the termination rule.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("rules/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> DeleteTerminationRule(int id, CancellationToken ct)
        {
            var result = await _terminationRepository.DeleteTerminationRuleAsync(id, SessionVars.CompanyID, ct);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Retrieves proration settings for a given termination rule ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("proration/{id:int}")]
        [ResponseType(typeof(ProrationSettingsDTO))]
        public async Task<HttpResponseMessage> GetProrationSettings(int id, CancellationToken ct)
        {
            var model = await _terminationRepository.GetProrationSettingsAsync(SessionVars.CompanyID, id, ct);
            var dto = Mapper.Map<ProrationSettingsDTO>(model);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Creates new proration settings.
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("proration")]
        [ResponseType(typeof(ISaveResult))]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> CreateProrationSettings(ProrationSettingsDTO dto, CancellationToken ct)
        {
            var model = Mapper.Map<ProrationSettings>(dto);
            model.Id = default;
            var result = await _terminationRepository.SaveProrationSettingsAsync(model, SessionVars.CompanyID, SessionVars.UserID, ct);
            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Updates existing proration settings.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("proration/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [SaveResultErrorHandlerFilter]
        public async Task<HttpResponseMessage> UpdateProrationSettings([FromUri] int id, ProrationSettingsDTO dto, CancellationToken ct)
        {
            var model = Mapper.Map<ProrationSettings>(dto);
            model.Id = id;
            var result = await _terminationRepository.SaveProrationSettingsAsync(model, SessionVars.CompanyID, SessionVars.UserID, ct);
            return Request.CreateResponse(result);
        }
    }
}