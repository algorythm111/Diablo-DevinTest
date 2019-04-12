using AutoMapper;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// Lookup Value DTO Profile
    /// </summary>
    public class ToLookupValueDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Lookup.LookupValueDomain, LookupValueDTO>()
                .IgnoreAllNonExisting();
        }
    }
}