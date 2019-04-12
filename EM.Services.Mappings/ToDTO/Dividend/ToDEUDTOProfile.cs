using AutoMapper;
using EM.DTO.Dividend;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    /// <summary>
    /// DividendEquivalent to DividendEquivalentDTO
    /// </summary>
    public class ToDEUDTOProfile : Profile
    {
        /// <summary>
        /// Auto mapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Dividends.DEU, DEUDTO>();
        }
    }
}