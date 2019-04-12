using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// ReleaseTerm to ReleaseTermDTO
    /// </summary>
    public class ToReleaseTermDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReleaseTerm, ReleaseTermDTO>();
        }
    }
}