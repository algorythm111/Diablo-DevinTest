using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// CoverData to CoverDataDTO
    /// </summary>
    public class ToCoverDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CoverData, CoverDataDTO>();
        }
    }
}
