using AutoMapper;
using EM.BusinessLogic.Preclearance;
using EM.DTO.Preclearance;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Preclearance
{
    /// <summary>
    /// PreclearanceRequest to PreclearanceRequestDTO
    /// </summary>
    public class ToPreclearanceRequestDTO : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PreclearanceRequestCompany, PreclearanceRequestCompanyDTO>();
        }
    }
}
