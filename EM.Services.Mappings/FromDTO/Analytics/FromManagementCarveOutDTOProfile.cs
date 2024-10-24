using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.DTO.Analytics;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOutDTO"/> to <see cref="ManagementCarveOut"/> 
    /// </summary>
    public class FromManagementCarveOutDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOutDTO, ManagementCarveOut>()
                .ForMember(dest => dest.CarveOutBasis,
                    src => src.ResolveUsing(x => EnumExtensions.GetValueFromDescription<CarveOutBasis>(x.CarveOutBasis)));

            Mapper.CreateMap<ManagementCarveOutDTO, ManagementCarveOut>()
                .ForMember(dest => dest.PayoutBasis,
                    src => src.ResolveUsing(x => EnumExtensions.GetValueFromDescription<PayoutBasis>(x.PayoutBasis)));
        }
    }
}