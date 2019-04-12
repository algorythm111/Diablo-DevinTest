using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// TerminationConfiguration to TerminationConfigurationDTO
    /// </summary>
    public class ToTerminationConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationConfiguration, TerminationConfigurationDTO>();
        }
    }
}