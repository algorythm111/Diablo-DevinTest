using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Termination
{
    /// <summary>
    /// <see cref="string"/> to <see cref="ComplexTerminationAction">
    /// </summary>
    public class FromComplexTerminationActionEnumDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<string, ComplexTerminationAction>()
                .ConvertUsing(src => src.GetValueFromDescription<ComplexTerminationAction>());
        }
    }
}
