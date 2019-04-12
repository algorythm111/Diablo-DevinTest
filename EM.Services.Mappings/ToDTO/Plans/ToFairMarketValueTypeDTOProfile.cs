using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// FairMarketValueType to FairMarketValueTypeDTO
    /// </summary>
    public class ToFairMarketValueTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FairMarketValueType, FairMarketValueTypeDTO>();
        }
    }
}