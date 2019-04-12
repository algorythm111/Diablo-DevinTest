using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxItem to TaxItemDTO
    /// </summary>
    public class ToTaxItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxItem, TaxItemDTO>();
        }
    }
}