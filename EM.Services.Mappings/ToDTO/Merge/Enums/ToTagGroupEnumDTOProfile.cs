using AutoMapper;
using EM.BusinessLogic.Merge;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Merge.Enums
{
    /// <summary>
    /// <see cref="TagGroup"/> to <see cref="string"/>
    /// </summary>
    public class ToTagGroupEnumDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TagGroup, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}