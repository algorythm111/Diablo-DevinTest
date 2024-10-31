using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// FairMarketValueDefinition to FairMarketValueDefinitionDTO
    /// </summary>
    public class ToFairMarketValueDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FairMarketValueDefinition, FairMarketValueDefinitionDTO>();
        }
    }
}