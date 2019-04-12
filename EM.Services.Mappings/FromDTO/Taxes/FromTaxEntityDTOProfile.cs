using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// TaxEntityDTO to TaxEntity
    /// </summary>
    public class FromTaxEntityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxEntityDTO, TaxEntity>().IgnoreAllNonExisting();
        }
    }
}