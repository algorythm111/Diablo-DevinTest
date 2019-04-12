using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// FairMarketValueTypeDTO to FairMarketValueType
    /// </summary>
    public class FromFairMarketValueTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FairMarketValueTypeDTO, FairMarketValueType>()
                .ForMember(dest => dest.FairMarketValueCategory, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapFairMarketValueCategory(x.FairMarketValueCategory)));
        }
    }
}