using AutoMapper;
using EM.DTO.Dividend;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    /// <summary>
    /// Dividend  to Dividend Dividend DTO
    /// </summary>
    public class ToDividendDTOProfile : Profile
    {
        /// <summary>
        /// Auto mapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Dividends.Dividend, DividendDTO>();
        }
    }
}