using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// CancellationSegment to CancellationSegmentDTO
    /// </summary>
    public class ToCancellationSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CancellationSegment, CancellationSegmentDTO>();
        }
    }
}