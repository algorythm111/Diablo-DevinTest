using AutoMapper;
using EM.BusinessLogic.Accounting;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;


namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPLookupCategories to ESPPLookupCategoriesDTO
    /// </summary>
    public class ToESPPLookupCategoriesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPLookupCategories, ESPPLookupCategoriesDTO>();
        }
    }
}