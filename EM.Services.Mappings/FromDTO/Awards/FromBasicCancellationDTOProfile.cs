using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// BasicCancellationDTO to BasicCancellation
    /// </summary>
    public class FromBasicCancellationDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BasicCancellationDTO, BasicCancellation>().IgnoreAllNonExisting();
        }
    }
}