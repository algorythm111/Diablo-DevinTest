using AutoMapper;
using EM.BusinessLogic.Analytics.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics.Enums
{
    /// <summary>
    /// <see cref="PayoutBasis"/> to <see cref="string"/>
    /// </summary>
    public class ToPayoutBasisDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PayoutBasis, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}