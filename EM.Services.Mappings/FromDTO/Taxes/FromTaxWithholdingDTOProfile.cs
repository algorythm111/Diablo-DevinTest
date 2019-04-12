using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// TaxWithholdingDTO to TaxWithholding
    /// </summary>
    public class FromTaxWithholdingDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxWithholdingDTO, TaxWithholding>().IgnoreAllNonExisting();
        }
    }
}