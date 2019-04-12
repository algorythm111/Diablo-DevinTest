using AutoMapper;
using EM.BusinessLogic.Lookup;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// Lookup options
    /// </summary>
    public class ToLookupOptionsDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<LookupOptions, LookupOptionsDTO>()
                .IgnoreAllNonExisting();
        }
    }
}