using AutoMapper;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders.Enums
{
    /// <summary>
    /// EquityHolderStatus to string
    /// </summary>
    public class ToEquityHolderStatusEnumProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}