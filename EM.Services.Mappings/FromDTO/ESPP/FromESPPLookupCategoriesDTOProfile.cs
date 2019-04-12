using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPLookupCategoriesDTO to ESPPLookupCategories
    /// </summary>
    public class FromESPPLookupCategoriesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPLookupCategoriesDTO, ESPPLookupCategories>();
        }
    }
}