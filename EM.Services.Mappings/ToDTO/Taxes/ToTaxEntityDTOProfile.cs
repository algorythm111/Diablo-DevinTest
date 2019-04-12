using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxEntity to TaxEntityDTO
    /// </summary>
    public class ToTaxEntityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxEntity, TaxEntityDTO>();
        }
    }
}