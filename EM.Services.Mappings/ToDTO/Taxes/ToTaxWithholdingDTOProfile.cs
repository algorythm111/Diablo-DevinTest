using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxWithholding to TaxWithholdingDTO
    /// </summary>
    public class ToTaxWithholdingDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxWithholding, TaxWithholdingDTO>();
        }
    }
}