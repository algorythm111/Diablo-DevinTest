using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// AwardProcessingDefault to AwardProcessingDefaultDTO
    /// </summary>
    public class ToAwardProcessingDefaultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardProcessingDefault, AwardProcessingDefaultDTO>();
        }
    }
}