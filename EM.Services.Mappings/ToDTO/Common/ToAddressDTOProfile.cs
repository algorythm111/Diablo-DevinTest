using AutoMapper;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;
using EM.DTO.Common;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Common
{
    /// <summary>
    /// Mapping for Address to AddressDTO
    /// </summary>
    public class ToAddressDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Address, AddressDTO>()
                .ForMember(dest => dest.AddressType,
                    opt => opt.MapFrom(src => src.AddressType == AddressType.Residential ? "Residential" :
                    src.AddressType == AddressType.Mobility ? "mobility" : "Work"));
        }
    }
}