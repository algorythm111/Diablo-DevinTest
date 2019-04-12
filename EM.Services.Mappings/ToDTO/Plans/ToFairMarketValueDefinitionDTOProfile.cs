using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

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
        protected override void Configure()
        {
            Mapper.CreateMap<FairMarketValueDefinition, FairMarketValueDefinitionDTO>();
        }
    }
}