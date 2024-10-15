using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// CoverResponse to CoverResponseDTO
    /// </summary>
    public class ToCoverResponseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CoverResponse, CoverResponseDTO>();
        }
    }
}
