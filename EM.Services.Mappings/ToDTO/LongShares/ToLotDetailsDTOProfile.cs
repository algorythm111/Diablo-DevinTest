using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// LotDetails to LotDetailsDTO
    /// </summary>
    public class ToLotDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LotDetails, LotDetailsDTO>();
        }
    }
}
