using AutoMapper;
using EM.BusinessLogic.Merge;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// <see cref="MergeTagInfo"/> to <see cref="MergeTagInfoDTO"/>
    /// </summary>
    public class ToMergeTagInfoDTOProfile : Profile
    {
        /// <inheritdoc/> 
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<MergeTagInfo, MergeTagInfoDTO>();
        }
    }
}
