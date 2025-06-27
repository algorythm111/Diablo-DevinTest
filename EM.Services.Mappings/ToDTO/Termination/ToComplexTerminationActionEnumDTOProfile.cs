using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Termination
{
    /// <summary>
    /// <see cref="ComplexTerminationAction"> to <see cref="string"/> 
    /// </summary>
    public class ToComplexTerminationActionEnumDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ComplexTerminationAction, string>()
                .ConvertUsing(src => src.GetDescription());
        }
    }
}