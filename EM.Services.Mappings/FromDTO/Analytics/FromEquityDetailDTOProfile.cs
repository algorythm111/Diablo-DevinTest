using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="EquityDetailDTO"/> to <see cref="EquityDetail"/>
    /// </summary>
    public class FromEquityDetailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<EquityDetailDTO, EquityDetail>();
        }
    }
}