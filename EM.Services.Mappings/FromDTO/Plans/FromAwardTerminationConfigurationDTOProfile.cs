using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using EM.Services.Mappings.FromDTO.Awards;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// AwardTerminationConfigurationDTO to AwardTerminationConfiguration
    /// </summary>
    public class FromAwardTerminationConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTerminationConfigurationDTO, AwardTerminationConfiguration>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)));
        }
    }
}