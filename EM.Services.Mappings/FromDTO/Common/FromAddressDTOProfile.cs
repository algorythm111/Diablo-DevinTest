using AutoMapper;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Common
{
    /// <summary>
    /// AddressDTO to Address
    /// </summary>
    public class FromAddressDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AddressDTO, Address>()
                .ForMember(dest => dest.AddressType,
                    opt => opt.MapFrom(src => src.AddressType.ToLower() == "work" ? AddressType.Work : 
                    src.AddressType.ToLower() == "mobility" ? AddressType.Mobility :
            AddressType.Residential)).IgnoreAllNonExisting();
        }
    }
}