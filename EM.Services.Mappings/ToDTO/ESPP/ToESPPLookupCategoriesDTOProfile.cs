using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPLookupCategories, ESPPLookupCategoriesDTO>();
        }
    }
}